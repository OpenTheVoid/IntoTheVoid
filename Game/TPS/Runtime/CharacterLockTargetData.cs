// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterLockTargetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterLockTargetData
{
  private const string SmartAimAssistPath = "PlayerCanvas/AimFocus/SmartAimAssist";
  public static readonly LayerMask AllObjectLayers = (LayerMask) (1 << LayerManager.Water | 1 << LayerManager.FollowArea | 1 << LayerManager.Neutral | 1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility | 1 << LayerManager.Wall | 1 << LayerManager.Enemy | 1 << LayerManager.MovingPlatform | 1 << LayerManager.SubCharacter);
  public static readonly LayerMask lockTargetLayers = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.NeutralHostility | 1 << LayerManager.Wall | 1 << LayerManager.Enemy | 1 << LayerManager.MovingPlatform);
  public static readonly LayerMask blockLayers = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.Neutral);
  private GameObject smartAim;
  private Transform smartScale;
  private RectTransform smartMark;
  private Animator smartMarkAnim;
  private Vector3 smartAimArea;
  public bool UseSmartAimAssist;
  private bool m_BlockSmartAim;
  private RectTransform canvasRect;
  private bool oldActive;
  private float findTimer;
  private const float FindCD = 0.2f;
  private float _rayCastMaxDistance;
  private RaycastHit[] _hitInfo;
  private int _hitCount;
  private int _hitCountWithBlock;
  private LayerMask layer;
  private RaycastHit[] m_HitInfos;
  private ActionRef<int> callBack;
  private ActionRef<int> _actionRef;
  private RaycastHit[] _hitInfoBuffer;
  private HashSet<BeUnit> _filterBeUnit;
  private BeUnit oldLockTarget;
  private GameObject followTarget;
  private BeUnit oldAimFocusUITarget;
  private BeUnit oldOutOfRangeUnit;
  private GameObject oldMark;
  private static readonly int smartOnHash = Animator.StringToHash("SmartOn");
  private static readonly int smartHitHash = Animator.StringToHash("SmartHit");
  private const float cos20Deg = 0.9396926f;
  private const float cos160Deg = -0.9396926f;
  private const float screenWidth = 1920f;
  private const float screenHeight = 1080f;
  private static readonly int CapsulePosC = Shader.PropertyToID("_CapsulePosC");
  private static readonly int Intensity = Shader.PropertyToID("_ClipIntensity");
  private static readonly int Dist = Shader.PropertyToID("_ClipDist");
  private Dictionary<int, bool> _isFarDic;

  private SelfObject CharacterObj => Singleton<CharacterManager>.GetInstance().CharacterObj;

  private SelfUnit Character => Singleton<CharacterManager>.GetInstance().Character;

  private UnityEngine.Camera mainCamera => Singleton<CameraManager>.instance.MainCamera;

  public void Init()
  {
    this._hitInfo = new RaycastHit[200];
    this._hitInfoBuffer = new RaycastHit[200];
    this._filterBeUnit = new HashSet<BeUnit>();
    this._isFarDic = new Dictionary<int, bool>();
    this.UseSmartAimAssist = true;
    this.InitSmartAimAssist();
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("OffFocusState", new Action(this.OffFocusState));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(this.UpdateSmartAimPosition));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.SmartAimBeHit));
  }

  public void UnInit()
  {
    this._hitInfo = (RaycastHit[]) null;
    this._hitInfoBuffer = (RaycastHit[]) null;
    this._filterBeUnit?.Clear();
    this._filterBeUnit = (HashSet<BeUnit>) null;
    this._isFarDic?.Clear();
    this._isFarDic = (Dictionary<int, bool>) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadCF2", new Action(this.OnLoadCF2));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OffFocusState", new Action(this.OffFocusState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(this.UpdateSmartAimPosition));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(this.SmartAimBeHit));
  }

  private void InitSmartAimAssist()
  {
    if ((UnityEngine.Object) Singleton<SkillUIManager>.instance.GetCanvasRoot() == (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadCF2", new Action(this.OnLoadCF2));
    else
      this.OnLoadCF2();
  }

  private void OnLoadCF2()
  {
    Transform transform = Singleton<SkillUIManager>.instance.GetCanvasRoot().Find("PlayerCanvas/AimFocus/SmartAimAssist");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return;
    this.smartAim = transform.gameObject;
    this.smartScale = transform.Find("Scale");
    this.smartMark = transform.Find("Mark")?.GetComponent<RectTransform>();
    if ((bool) (UnityEngine.Object) this.smartMark)
    {
      this.smartMarkAnim = this.smartMark.GetComponent<Animator>();
      this.canvasRect = this.smartMark.GetComponentInParent<Canvas>()?.GetComponent<RectTransform>();
    }
    if ((UnityEngine.Object) this.smartScale == (UnityEngine.Object) null)
    {
      LogManager.LogError("PlayerCanvas/AimFocus/SmartAimAssist下的总父集 Scale 丢失");
    }
    else
    {
      RectTransform component = this.smartScale.Find("AreaImage")?.GetComponent<RectTransform>();
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
        LogManager.LogError("PlayerCanvas/AimFocus/SmartAimAssist/Scale下的 智能辅助瞄准 UI的 AreaImage 丢失");
      else
        this.smartAimArea = (Vector3) component.rect.size;
    }
  }

  private void OnFocusState()
  {
    if (this.m_BlockSmartAim)
      return;
    this.m_BlockSmartAim = true;
  }

  private void OffFocusState()
  {
    if (!this.m_BlockSmartAim)
      return;
    this.m_BlockSmartAim = false;
  }

  private void RefreshSmartAimScale(float scale)
  {
    if ((UnityEngine.Object) this.smartScale == (UnityEngine.Object) null || this.smartScale.localScale == scale * Vector3.one)
      return;
    this.smartScale.localScale = scale * Vector3.one;
  }

  private void RefreshSmartAimActive(bool active)
  {
    if (this.oldActive == active)
      return;
    this.oldActive = active;
    this.smartAim.UICustomActive(active);
  }

  public void FindTargets(float deltaTime)
  {
    this.findTimer += deltaTime;
    if ((double) this.findTimer < 0.20000000298023224)
      return;
    this.findTimer -= 0.2f;
    float attrValue1 = this.Character.GetAttrValue(AttributeType.AutoFireDistance, AttributeStateType.Final, false);
    float attrValue2 = this.Character.GetAttrValue(AttributeType.OutOfDistance, AttributeStateType.Final, false);
    this._rayCastMaxDistance = Mathf.Max(attrValue2 + 10f, 100f);
    this.CastAll();
    this.FindFollowTarget(attrValue1);
    BeUnit targetUnit1;
    int num = this.SelectLockEnemy(attrValue1, out targetUnit1) ? 1 : 0;
    BeUnit targetUnit2;
    bool flag1 = this.SelectAttackTarget(attrValue1, out targetUnit2);
    BeUnit targetUnit3;
    bool flag2 = this.SelectAttackTarget(attrValue2, out targetUnit3);
    GameObject targetObject;
    bool flag3 = this.UpdateSmartAimTarget(attrValue1, out targetObject);
    BeUnit targetUnit4;
    bool flag4 = this.SelectAttackTarget(this._rayCastMaxDistance, out targetUnit4);
    if (num == 0)
      targetUnit1 = (BeUnit) null;
    if (!flag1)
      targetUnit2 = (BeUnit) null;
    if (!flag2)
      targetUnit3 = (BeUnit) null;
    if (!flag3)
      targetObject = (GameObject) null;
    if (!flag4)
      targetUnit4 = (BeUnit) null;
    this.FindTargetForAimFocusUI(targetUnit2, targetObject, targetUnit3);
    this.FindTarget(targetUnit1, targetUnit2, targetObject);
    this.ExecuteEvent(targetUnit4, targetObject);
    this.TransparentAllied();
  }

  private void CastAll()
  {
    this._hitCount = 0;
    this._hitCountWithBlock = 0;
    if ((UnityEngine.Object) this.Character?.beObject == (UnityEngine.Object) null || this.Character.HasState(StateFlag.BlockAim))
      return;
    WeaponAsset weaponObjectAsset = (WeaponAsset) this.Character.beObject.weaponObjectAsset;
    if ((UnityEngine.Object) weaponObjectAsset == (UnityEngine.Object) null)
      return;
    if (!this.CastByAimAreaType(weaponObjectAsset.aimAreaType, out this._hitCount))
    {
      this.CharacterObj.SetHitPos(Vector3.positiveInfinity);
    }
    else
    {
      this._hitCountWithBlock = this._hitCount;
      if (this._hitCount > 1)
        this.QuickSortHitInfo(0, this._hitCount - 1);
      this.CharacterObj.SetHitPos(this._hitInfo[0].point);
      for (int index = 0; index < this._hitCount; ++index)
      {
        if ((1 << this._hitInfo[index].collider.gameObject.layer & (int) CharacterLockTargetData.blockLayers) != 0)
        {
          this._hitCountWithBlock = index + 1;
          break;
        }
      }
    }
  }

  private bool CastByAimAreaType(IAimAreaType aimAreaType, out int hitCount)
  {
    hitCount = 0;
    switch (aimAreaType)
    {
      case AimAreaRayType _:
        this.layer = CharacterLockTargetData.AllObjectLayers;
        this.m_HitInfos = this._hitInfo;
        this.callBack = this.UpdateHitInfo();
        break;
      case AimAreaCircleType _:
      case AimAreaBoxType _:
        this.layer = CharacterLockTargetData.lockTargetLayers;
        this.m_HitInfos = this._hitInfoBuffer;
        this.callBack = new ActionRef<int>(this.FilterBeUnitWithOutBlock);
        break;
      default:
        LogManager.LogError($"未实现类型:{aimAreaType}");
        return false;
    }
    hitCount = aimAreaType.CameraCast(this._rayCastMaxDistance, this.layer, this.m_HitInfos);
    ActionRef<int> callBack = this.callBack;
    if (callBack != null)
      callBack(ref hitCount);
    return hitCount != 0;
  }

  private ActionRef<int> UpdateHitInfo()
  {
    if (this._actionRef == null)
      this._actionRef = (ActionRef<int>) ((ref int _) => this._hitInfo = this.m_HitInfos);
    return this._actionRef;
  }

  private void FilterBeUnitWithOutBlock(ref int hitCount)
  {
    if (hitCount <= 0)
      return;
    int index1 = -1;
    this._filterBeUnit.Clear();
    for (int index2 = 0; index2 < hitCount; ++index2)
    {
      RaycastHit hitInfo = this._hitInfoBuffer[index2];
      if (this.FilterBeUnitWithOutBlockCond(hitInfo))
      {
        ++index1;
        this._hitInfo[index1] = hitInfo;
      }
    }
    hitCount = index1 + 1;
  }

  private bool FilterBeUnitWithOutBlockCond(RaycastHit hitInfo)
  {
    HurtBox cachedComponent1 = GameObjectExtensions.GetCachedComponent<HurtBox>(hitInfo.collider.gameObject);
    if ((UnityEngine.Object) cachedComponent1 == (UnityEngine.Object) null)
      return false;
    BeUnit beUnit1 = cachedComponent1.TryGetOwnerBeObject()?.beUnit;
    if (beUnit1 == null || beUnit1.IsCharacterCamp() || (UnityEngine.Object) beUnit1.beObject == (UnityEngine.Object) null || !this._filterBeUnit.Add(beUnit1))
      return false;
    Vector3 origin = Utility.CameraPosition();
    Vector3 direction = beUnit1.beObject.GetPointPos(TPSData.PointType.chest) - origin;
    RaycastHit hitInfo1;
    if (!Physics.Raycast(origin, direction, out hitInfo1, this._rayCastMaxDistance, (int) CharacterLockTargetData.lockTargetLayers, QueryTriggerInteraction.Ignore))
      return false;
    HurtBox cachedComponent2 = GameObjectExtensions.GetCachedComponent<HurtBox>(hitInfo1.collider.gameObject);
    if ((UnityEngine.Object) cachedComponent2 == (UnityEngine.Object) null)
      return false;
    BeUnit beUnit2 = cachedComponent2.TryGetOwnerBeObject()?.beUnit;
    return beUnit2 != null && beUnit2 == beUnit1;
  }

  private void FindTarget(BeUnit lockUnit, BeUnit targetUnit, GameObject smartAimTarget)
  {
    if ((UnityEngine.Object) this.CharacterObj == (UnityEngine.Object) null)
      return;
    bool flag1 = lockUnit != null;
    bool flag2 = targetUnit != null;
    bool bActive = (UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null;
    if ((bool) (UnityEngine.Object) this.smartMark)
      this.smartMark.gameObject.UICustomActive(bActive);
    if (bActive)
    {
      BeUnit beUnit = smartAimTarget.TryGetBeUnit();
      int num = this.oldLockTarget != beUnit ? 1 : 0;
      this.CharacterObj.SetTargetEnemy(beUnit, smartAimTarget);
      if (num != 0)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>("UIOnLockEnemy", beUnit);
        this.oldLockTarget = beUnit;
      }
      this.SetAimAssistRatio((BeUnit) null);
      this.UpdateSmartAimAnim(smartAimTarget);
    }
    else
    {
      BeUnit beUnit1 = flag2 ? targetUnit : (BeUnit) null;
      BeUnit beUnit2 = flag2 ? targetUnit : (flag1 ? lockUnit : (BeUnit) null);
      int num = this.oldLockTarget != beUnit2 ? 1 : 0;
      this.CharacterObj.SetTargetEnemy(beUnit1);
      if (num != 0)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>("UIOnLockEnemy", beUnit2);
        this.oldLockTarget = beUnit2;
      }
      this.SetAimAssistRatio(beUnit1);
      this.UpdateSmartAimAnim((GameObject) null);
    }
  }

  private bool SelectAttackTarget(float maxDistance, out BeUnit targetUnit)
  {
    targetUnit = (BeUnit) null;
    for (int index = 0; index < this._hitCountWithBlock; ++index)
    {
      RaycastHit raycastHit = this._hitInfo[index];
      if ((1 << raycastHit.collider.gameObject.layer & (int) CharacterLockTargetData.lockTargetLayers) != 0)
      {
        if ((double) raycastHit.distance > (double) maxDistance)
          return false;
        HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(raycastHit.collider.gameObject);
        if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
          return false;
        targetUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit;
        if (targetUnit == null || targetUnit.IsDead || targetUnit.IsCharacterCamp())
          return false;
        if (!((UnityEngine.Object) targetUnit.beObject == (UnityEngine.Object) null))
          return true;
        LogManager.LogError("Dont Find TargetLockUtil Error!!!");
        return false;
      }
    }
    return false;
  }

  private bool SelectLockEnemy(float maxDistance, out BeUnit targetUnit)
  {
    targetUnit = (BeUnit) null;
    for (int index = 0; index < this._hitCountWithBlock; ++index)
    {
      RaycastHit raycastHit = this._hitInfo[index];
      if ((double) raycastHit.distance <= (double) maxDistance && (bool) (UnityEngine.Object) raycastHit.collider)
      {
        GameObject gameObject = raycastHit.collider.gameObject;
        if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<AimLockTriggerMark>(gameObject) == (UnityEngine.Object) null))
        {
          targetUnit = gameObject.TryGetBeUnit();
          if (targetUnit != null && !targetUnit.IsDead && !targetUnit.IsCharacterCamp())
          {
            if (!((UnityEngine.Object) targetUnit.beObject == (UnityEngine.Object) null))
              return true;
            LogManager.LogError("[TryFindLockEnemy] Dont Find TargetLockUtil Error!!!");
          }
        }
      }
    }
    return false;
  }

  private void FindFollowTarget(float maxDistance)
  {
    GameObject targetGameObject1;
    GameObject targetGameObject2 = this.SelectFollowTarget(maxDistance, out targetGameObject1) ? targetGameObject1 : (GameObject) null;
    this.SetAimAssistTarget(targetGameObject2);
    this.followTarget = targetGameObject2;
  }

  private void FindTargetForAimFocusUI(
    BeUnit aimUnit,
    GameObject smartAimTarget,
    BeUnit outOfRangeUnit)
  {
    BeUnit beUnit1 = aimUnit;
    if ((UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null)
    {
      BeUnit beUnit2 = smartAimTarget.TryGetBeUnit();
      if (beUnit2 != null)
        beUnit1 = beUnit2;
    }
    if ((this.oldAimFocusUITarget != beUnit1 ? 1 : (this.oldOutOfRangeUnit != outOfRangeUnit ? 1 : 0)) == 0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, BeUnit>("UIOnAimFocus", beUnit1, outOfRangeUnit);
    this.oldAimFocusUITarget = beUnit1;
    this.oldOutOfRangeUnit = outOfRangeUnit;
  }

  private void SetAimAssistTarget(GameObject targetGameObject)
  {
    AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
    if ((UnityEngine.Object) aimAssist == (UnityEngine.Object) null)
      LogManager.LogError("辅助瞄准没找到");
    else if ((UnityEngine.Object) targetGameObject == (UnityEngine.Object) null)
    {
      if (aimAssist.HasTarget())
        aimAssist.SetTarget((Transform) null);
      if (!aimAssist.HasAdsorbTarget())
        return;
      aimAssist.SetAdsorbTarget((Transform) null);
    }
    else
    {
      aimAssist.SetTarget(targetGameObject.transform);
      aimAssist.SetAdsorbTarget(targetGameObject.transform);
    }
  }

  private void SetAimAssistRatio(BeUnit target)
  {
    AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
    if ((UnityEngine.Object) aimAssist == (UnityEngine.Object) null)
      LogManager.LogError("辅助瞄准没找到");
    else
      aimAssist.SetAimAssistRatio(target);
  }

  public GameObject GetFollowTarget() => this.followTarget;

  private void UpdateSmartAimAnim(GameObject target)
  {
    if ((UnityEngine.Object) this.smartMark == (UnityEngine.Object) null || (UnityEngine.Object) this.oldMark == (UnityEngine.Object) target)
      return;
    if ((bool) (UnityEngine.Object) this.smartMarkAnim)
      this.smartMarkAnim.CrossFade(CharacterLockTargetData.smartOnHash, 0.0f, -1, 0.0f);
    this.oldMark = target;
  }

  private void SmartAimBeHit(DamageProcessInfo damageProcessInfo)
  {
    if ((UnityEngine.Object) this.smartMarkAnim == (UnityEngine.Object) null || damageProcessInfo == null)
      return;
    BeUnit attacker = damageProcessInfo.Attacker;
    BeUnit receiver = damageProcessInfo.Receiver;
    if (attacker == null || receiver == null || attacker != this.Character || receiver != this.oldMark.TryGetBeUnit())
      return;
    this.smartMarkAnim.CrossFade(CharacterLockTargetData.smartHitHash, 0.0f, -1, 0.0f);
  }

  private void UpdateSmartAimPosition(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.smartMark == (UnityEngine.Object) null || (UnityEngine.Object) this.oldMark == (UnityEngine.Object) null)
      return;
    Vector2 screenPoint = (Vector2) this.mainCamera.WorldToScreenPoint(this.oldMark.transform.position);
    screenPoint.x *= this.canvasRect.rect.width / (float) this.mainCamera.pixelWidth;
    screenPoint.y *= this.canvasRect.rect.height / (float) this.mainCamera.pixelHeight;
    this.smartMark.anchoredPosition = screenPoint - this.canvasRect.sizeDelta / 2f;
  }

  private bool SelectFollowTarget(float maxDistance, out GameObject targetGameObject)
  {
    targetGameObject = (GameObject) null;
    GameSettingAsset settingAsset = Singleton<GameSettingManager>.GetInstance().settingAsset;
    if ((UnityEngine.Object) settingAsset == (UnityEngine.Object) null)
      return false;
    AnimationCurve disWeightCurve = settingAsset.DisWeightCurve;
    AnimationCurve angleWeightCurve = settingAsset.AngleWeightCurve;
    Vector3 position1 = this.mainCamera.transform.position;
    float num1 = 0.0f;
    for (int index = 0; index < this._hitCountWithBlock; ++index)
    {
      RaycastHit raycastHit = this._hitInfo[index];
      if (raycastHit.collider.gameObject.layer == LayerManager.FollowArea)
      {
        BeUnit beUnit = raycastHit.collider.gameObject.TryGetBeUnit();
        if (beUnit != null && !beUnit.IsDead && !beUnit.IsCharacterCamp())
        {
          Vector3 position2 = raycastHit.collider.gameObject.transform.position;
          Vector3 forward = this.mainCamera.transform.forward;
          float num2 = Vector3.Distance(position1, position2);
          Vector3 rhs = position2 - position1;
          float time = Vector3.Dot(forward, rhs) / (position2 - position1).magnitude;
          float num3 = disWeightCurve.Evaluate(num2 / maxDistance) + angleWeightCurve.Evaluate(time);
          if ((double) num1 <= (double) num3)
          {
            num1 = num3;
            targetGameObject = raycastHit.collider.gameObject;
          }
        }
      }
    }
    return (UnityEngine.Object) targetGameObject != (UnityEngine.Object) null;
  }

  private void QuickSortHitInfo(int start, int end, bool isAscend = true)
  {
    if (start >= end)
      return;
    RaycastHit raycastHit = this._hitInfo[start];
    int index1 = start;
    int index2 = end;
    while (index1 < index2)
    {
      while (index1 < index2 && (double) this._hitInfo[index2].distance >= (double) raycastHit.distance)
        --index2;
      this._hitInfo[index1] = this._hitInfo[index2];
      while (index1 < index2 && (double) this._hitInfo[index1].distance <= (double) raycastHit.distance)
        ++index1;
      this._hitInfo[index2] = this._hitInfo[index1];
    }
    this._hitInfo[index1] = raycastHit;
    this.QuickSortHitInfo(start, index1 - 1);
    this.QuickSortHitInfo(index1 + 1, end);
  }

  private GameObject FindSmartAimTarget(float maxDistance)
  {
    SelfObject beObject = this.Character?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return (GameObject) null;
    GameObject minObject = (GameObject) null;
    float maxValue = float.MaxValue;
    float enemy = this.FindEnemy(maxDistance, (CharacterObject) beObject, maxValue, ref minObject);
    minObject = this.FindInteractive(maxDistance, (CharacterObject) beObject, enemy, minObject);
    return minObject;
  }

  private GameObject FindInteractive(
    float maxDistance,
    CharacterObject charaObject,
    float minViewDis,
    GameObject minObject)
  {
    Vector3 pointPos = charaObject.GetPointPos(TPSData.PointType.chest);
    Vector3 position1 = this.mainCamera.transform.position;
    Vector3 forward = this.mainCamera.transform.forward;
    Vector3 vector3 = this.smartAimArea * this.aaRange;
    float num1 = vector3.x * 0.5f;
    float num2 = vector3.y * 0.5f;
    Vector3 up = charaObject.transform.up;
    IReadOnlyList<InteractiveUnit> allUnit = Singleton<InteractiveManager>.GetInstance().GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<InteractiveUnit>) allUnit).Count; ++index)
    {
      InteractiveUnit interactiveUnit = allUnit[index];
      if (!((UnityEngine.Object) interactiveUnit?.beObject == (UnityEngine.Object) null) && !interactiveUnit.IsDead && !interactiveUnit.IsCharacterCamp() && interactiveUnit.beObject.Available && interactiveUnit.InteractionSht?.AAPoint != null)
      {
        InteractiveObject beObject = interactiveUnit.beObject;
        if (!beObject.IsCulled())
        {
          foreach (int key in interactiveUnit.InteractionSht.AAPoint)
          {
            AttachPointSht attachPointSht = Singleton<ExcelDataLoader>.GetInstance().Get<AttachPointSht>(key);
            if (attachPointSht != null)
            {
              GameObject pointObjByName = beObject.GetPointObjByName(attachPointSht.AttachPointName, true);
              if (!((UnityEngine.Object) pointObjByName == (UnityEngine.Object) null))
              {
                Vector3 position2 = pointObjByName.transform.position;
                float num3 = Vector3.Dot((position2 - pointPos).normalized, up);
                if ((double) num3 <= 0.93969261646270752 && (double) num3 >= -0.93969261646270752)
                {
                  Vector3 lhs = position2 - position1;
                  if ((double) Vector3.Dot(lhs, forward) > 0.0)
                  {
                    Vector2 viewportPoint = (Vector2) this.mainCamera.WorldToViewportPoint(position2);
                    float f1 = (float) (((double) viewportPoint.x - 0.5) * 1920.0);
                    float f2 = (float) (((double) viewportPoint.y - 0.5) * 1080.0);
                    if ((double) Mathf.Abs(f1) <= (double) num1 && (double) Mathf.Abs(f2) <= (double) num2)
                    {
                      float num4 = (float) ((double) f1 * (double) f1 + (double) f2 * (double) f2);
                      if ((double) num4 < (double) minViewDis)
                      {
                        this._hitCount = Physics.RaycastNonAlloc(position1, lhs.normalized, this._hitInfo, maxDistance, 1 << LayerManager.InteractiveObject | (int) CharacterLockTargetData.blockLayers, QueryTriggerInteraction.Ignore);
                        if (this._hitCount != 0)
                        {
                          if (this._hitCount > 1)
                            this.QuickSortHitInfo(0, this._hitCount - 1);
                          if (this._hitInfo[0].collider.gameObject.TryGetBeUnit() == interactiveUnit)
                          {
                            minViewDis = num4;
                            minObject = pointObjByName;
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    return minObject;
  }

  private float FindEnemy(
    float maxDistance,
    CharacterObject charaObject,
    float minViewDis,
    ref GameObject minObject)
  {
    Vector3 pointPos = charaObject.GetPointPos(TPSData.PointType.chest);
    Vector3 position1 = this.mainCamera.transform.position;
    Vector3 forward = this.mainCamera.transform.forward;
    Vector3 vector3 = this.smartAimArea * this.aaRange;
    float num1 = vector3.x * 0.5f;
    float num2 = vector3.y * 0.5f;
    Vector3 up = charaObject.transform.up;
    Vector3 charaDir = pointPos - position1;
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.GetInstance().GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EnemyUnit>) allUnit).Count; ++index)
    {
      EnemyUnit enemyUnit = allUnit[index];
      if (!((UnityEngine.Object) enemyUnit?.beObject == (UnityEngine.Object) null) && !enemyUnit.IsDead && !enemyUnit.IsCharacterCamp() && enemyUnit.beObject.Available)
      {
        if (enemyUnit.EnemyLevelSht != null && enemyUnit.EnemyLevelSht.EnmType != EnmType.Epic)
          this.MakeTransparent((BeUnit) enemyUnit, charaDir, position1, forward);
        if (enemyUnit.EnemySht?.AASkeleton != null)
        {
          foreach (string pointName in enemyUnit.EnemySht.AASkeleton)
          {
            GameObject pointObjByName = enemyUnit.beObject.GetPointObjByName(pointName, true);
            if (!((UnityEngine.Object) pointObjByName == (UnityEngine.Object) null) && pointObjByName.activeInHierarchy)
            {
              Vector3 position2 = pointObjByName.transform.position;
              float num3 = Vector3.Dot((position2 - pointPos).normalized, up);
              if ((double) num3 <= 0.93969261646270752 && (double) num3 >= -0.93969261646270752)
              {
                Vector3 lhs = position2 - position1;
                if ((double) Vector3.Dot(lhs, forward) > 0.0)
                {
                  Vector2 viewportPoint = (Vector2) this.mainCamera.WorldToViewportPoint(position2);
                  float f1 = (float) (((double) viewportPoint.x - 0.5) * 1920.0);
                  float f2 = (float) (((double) viewportPoint.y - 0.5) * 1080.0);
                  if ((double) Mathf.Abs(f1) <= (double) num1 && (double) Mathf.Abs(f2) <= (double) num2)
                  {
                    float num4 = (float) ((double) f1 * (double) f1 + (double) f2 * (double) f2);
                    if ((double) num4 < (double) minViewDis)
                    {
                      this._hitCount = Physics.RaycastNonAlloc(position1, lhs.normalized, this._hitInfo, maxDistance, 1 << LayerManager.Enemy | (int) CharacterLockTargetData.blockLayers, QueryTriggerInteraction.Ignore);
                      if (this._hitCount != 0)
                      {
                        if (this._hitCount > 1)
                          this.QuickSortHitInfo(0, this._hitCount - 1);
                        if (this._hitInfo[0].collider.gameObject.TryGetBeUnit() == enemyUnit)
                        {
                          minViewDis = num4;
                          minObject = pointObjByName;
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    return minViewDis;
  }

  private void SetSmartAimAssistTarget(GameObject targetGameObject)
  {
    AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
    if ((UnityEngine.Object) aimAssist == (UnityEngine.Object) null)
      LogManager.LogError("辅助瞄准没找到");
    else if ((UnityEngine.Object) targetGameObject == (UnityEngine.Object) null)
    {
      if (!aimAssist.HasSmartAdsorbTarget())
        return;
      aimAssist.SetSmartAdsorbTarget((Transform) null);
    }
    else
      aimAssist.SetSmartAdsorbTarget(targetGameObject.transform);
  }

  private float aaRange
  {
    get
    {
      SelfUnit character = this.Character;
      return character == null ? 0.0f : (character.GetAttrValue(AttributeType.AARange, AttributeStateType.Final, false));
    }
  }

  private bool UpdateSmartAimTarget(float maxDistance, out GameObject targetObject)
  {
    targetObject = (GameObject) null;
    bool active = this.UseSmartAimAssist && !this.m_BlockSmartAim && (double) this.aaRange > 0.0;
    this.RefreshSmartAimScale(this.aaRange);
    this.RefreshSmartAimActive(active);
    if (!active)
    {
      this.SetSmartAimAssistTarget((GameObject) null);
      return false;
    }
    if (this.Character == null || this.Character.HasState(StateFlag.BlockAim))
    {
      this.SetSmartAimAssistTarget((GameObject) null);
      return false;
    }
    targetObject = this.FindSmartAimTarget(maxDistance);
    this.SetSmartAimAssistTarget(targetObject);
    return (UnityEngine.Object) targetObject != (UnityEngine.Object) null;
  }

  private void ExecuteEvent(BeUnit raycastUnit, GameObject smartAimTarget)
  {
    BeUnit beUnit1 = raycastUnit;
    if ((UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null)
    {
      BeUnit beUnit2 = smartAimTarget.TryGetBeUnit();
      if (beUnit2 != null)
        beUnit1 = beUnit2;
    }
    if (beUnit1 == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit1, "BeUnitBeAim");
    Singleton<BarDataManager>.instance.BeAim(beUnit1);
  }

  private void TransparentAllied()
  {
    SelfObject beObject = this.Character?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    Vector3 pointPos = beObject.GetPointPos(TPSData.PointType.chest);
    Vector3 position = this.mainCamera.transform.position;
    Vector3 forward = this.mainCamera.transform.forward;
    Vector3 vector3 = position;
    Vector3 charaDir = pointPos - vector3;
    foreach (AlliedUnit alliedUnit in (IEnumerable<AlliedUnit>) Singleton<AlliedManager>.GetInstance().GetAllUnit())
    {
      if (alliedUnit != null && !((UnityEngine.Object) alliedUnit.beObject == (UnityEngine.Object) null) && !alliedUnit.IsDead && alliedUnit.beObject.Available && !((UnityEngine.Object) alliedUnit.beObject.ObjectConfig == (UnityEngine.Object) null))
        this.MakeTransparent((BeUnit) alliedUnit, charaDir, position, forward, alliedUnit.beObject.ObjectConfig.intensity, alliedUnit.beObject.ObjectConfig.dist);
    }
  }

  private void MakeTransparent(
    BeUnit beUnit,
    Vector3 charaDir,
    Vector3 cameraPos,
    Vector3 cameraForward,
    float _intensity = 1.5f,
    float _dist = -0.5f)
  {
    Dictionary<string, List<SkinRender>> skinRenderDic = beUnit.beObject.skinRenderGroup?.SkinRenderDic;
    if (skinRenderDic == null || skinRenderDic.Count == 0)
      return;
    Vector3 vector3 = beUnit.beObject.GetPointPos(TPSData.PointType.chest) - cameraPos;
    if ((double) Vector3.Dot(vector3.normalized, cameraForward) < 0.0)
      return;
    float magnitude = vector3.magnitude;
    bool flag1 = 1.0 - (double) _dist * 0.10000000149011612 < (double) magnitude;
    bool flag2;
    bool flag3;
    if (this._isFarDic.TryGetValue(beUnit.UID, out flag2))
    {
      flag3 = !flag1 || !flag2;
      if (flag2 != flag1)
        this._isFarDic[beUnit.UID] = flag1;
    }
    else
    {
      flag3 = true;
      this._isFarDic.Add(beUnit.UID, flag1);
    }
    if (!flag3)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        for (int index = 0; index < skinRenderList2.Count; ++index)
        {
          Material[] materials = skinRenderList2[index].Materials;
          if (materials != null)
          {
            foreach (Material material in materials)
            {
              if ((bool) (UnityEngine.Object) material)
              {
                material.SetFloat(CharacterLockTargetData.CapsulePosC, magnitude);
                material.SetFloat(CharacterLockTargetData.Intensity, _intensity);
                material.SetFloat(CharacterLockTargetData.Dist, _dist);
              }
            }
          }
        }
      }
    }
  }
}
