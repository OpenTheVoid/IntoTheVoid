// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterLockTargetDataJobs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterLockTargetDataJobs
{
  private TargetManager targetManager;
  private SmartAimUIController uiController;
  private RaycastHit[] _hitInfo;
  private int _hitCount;
  private int _hitCountWithBlock;
  private float _rayCastMaxDistance;
  private RaycastHit[] _hitInfoBuffer;
  private HashSet<BeUnit> _filterBeUnit;
  private float findTimer;
  private GameObject followTarget;
  private Dictionary<int, bool> isFarDic;
  public bool UseSmartAimAssist;
  private bool blockSmartAim;
  private LayerMask layer;
  private RaycastHit[] m_HitInfos;
  private ActionRef<int> callBack;
  private ActionRef<int> _actionRef;
  private BeUnit oldLockTarget;
  private static readonly int CapsulePosC = Shader.PropertyToID("_CapsulePosC");
  private static readonly int Intensity = Shader.PropertyToID("_ClipIntensity");
  private static readonly int Dist = Shader.PropertyToID("_ClipDist");

  private SelfObject CharacterObj => Singleton<CharacterManager>.GetInstance().CharacterObj;

  public SelfUnit Character => Singleton<CharacterManager>.GetInstance().Character;

  public UnityEngine.Camera mainCamera => Singleton<CameraManager>.instance.MainCamera;

  public Vector3 GetSmartAimArea()
  {
    SmartAimUIController uiController = this.uiController;
    return uiController == null ? Vector3.zero : uiController.SmartAimArea;
  }

  public GameObject GetFollowTarget() => this.followTarget;

  public void Init()
  {
    this._hitInfo = new RaycastHit[200];
    this._hitInfoBuffer = new RaycastHit[200];
    this._filterBeUnit = new HashSet<BeUnit>();
    this.isFarDic = new Dictionary<int, bool>();
    this.targetManager = new TargetManager(this);
    this.uiController = new SmartAimUIController();
    this.UseSmartAimAssist = true;
    this.InitSmartAimAssist();
    this.RegisterEvent();
  }

  public void UnInit()
  {
    this._hitInfo = (RaycastHit[]) null;
    this._hitInfoBuffer = (RaycastHit[]) null;
    this._filterBeUnit?.Clear();
    this._filterBeUnit = (HashSet<BeUnit>) null;
    this.isFarDic?.Clear();
    this.isFarDic = (Dictionary<int, bool>) null;
    this.targetManager?.UnInit();
    this.targetManager = (TargetManager) null;
    this.uiController?.UnInit();
    this.uiController = (SmartAimUIController) null;
    this.UnregisterEvent();
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("OffFocusState", new Action(this.OffFocusState));
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadCF2", new Action(this.OnLoadCF2));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OffFocusState", new Action(this.OffFocusState));
  }

  private void InitSmartAimAssist()
  {
    if ((UnityEngine.Object) Singleton<SkillUIManager>.instance.GetCanvasRoot() == (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadCF2", new Action(this.OnLoadCF2));
    else
      this.OnLoadCF2();
  }

  private void OnLoadCF2() => this.uiController.Init();

  private void OnFocusState() => this.blockSmartAim = true;

  private void OffFocusState() => this.blockSmartAim = false;

  public void FindTargets(float deltaTime)
  {
    this.findTimer += deltaTime;
    if ((double) this.findTimer < 0.20000000298023224)
      return;
    this.findTimer -= 0.2f;
    this._rayCastMaxDistance = Mathf.Max(this.Character.GetAttrValue(AttributeType.OutOfDistance, AttributeStateType.Final, false) + 10f, 100f);
    SelfUnit character = this.Character;
    // ISSUE: explicit non-virtual call
    float aaRange = character != null ? (character.GetAttrValue(AttributeType.AARange, AttributeStateType.Final, false)) : 0.0f;
    bool finalUseSmartAim = !this.blockSmartAim && (double) aaRange > 0.0 && this.UseSmartAimAssist;
    TargetResults results;
    if (this.Character == null || this.Character.HasState(StateFlag.BlockAim))
    {
      results = new TargetResults();
    }
    else
    {
      this.CastAll();
      results = this.targetManager.FindTargets(this._hitInfo, this._hitCount, this._hitCountWithBlock, finalUseSmartAim);
    }
    this.ApplyTargetResults(results, aaRange, finalUseSmartAim);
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
        if ((1 << this._hitInfo[index].collider.gameObject.layer & (int) TargetingConstants.BLOCK_LAYERS) != 0)
        {
          this._hitCountWithBlock = index + 1;
          break;
        }
      }
    }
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

  private bool CastByAimAreaType(IAimAreaType aimAreaType, out int hitCount)
  {
    hitCount = 0;
    switch (aimAreaType)
    {
      case AimAreaRayType _:
        this.layer = TargetingConstants.ALL_OBJECT_LAYERS;
        this.m_HitInfos = this._hitInfo;
        this.callBack = this.UpdateHitInfo();
        break;
      case AimAreaCircleType _:
      case AimAreaBoxType _:
        this.layer = TargetingConstants.LOCK_TARGET_LAYERS;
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
    if (!Physics.Raycast(origin, direction, out hitInfo1, this._rayCastMaxDistance, (int) TargetingConstants.LOCK_TARGET_LAYERS, QueryTriggerInteraction.Ignore))
      return false;
    HurtBox cachedComponent2 = GameObjectExtensions.GetCachedComponent<HurtBox>(hitInfo1.collider.gameObject);
    if ((UnityEngine.Object) cachedComponent2 == (UnityEngine.Object) null)
      return false;
    BeUnit beUnit2 = cachedComponent2.TryGetOwnerBeObject()?.beUnit;
    return beUnit2 != null && beUnit2 == beUnit1;
  }

  private void ApplyTargetResults(TargetResults results, float aaRange, bool finalUseSmartAim)
  {
    this.SetAimAssistTarget(results.followTarget);
    this.followTarget = results.followTarget;
    this.uiController?.RefreshSmartAimActive(finalUseSmartAim);
    this.uiController?.Update(results.aimTarget, results.smartAimTarget, results.outOfRangeTarget, aaRange);
    this.FindTarget(results.lockTarget, results.aimTarget, results.smartAimTarget);
    this.ExecuteEvent(results.raycastTarget, results.smartAimTarget);
    this.SetSmartAimAssistTarget(results.smartAimTarget);
    this.Transparent();
  }

  private void FindTarget(BeUnit lockUnit, BeUnit targetUnit, GameObject smartAimTarget)
  {
    if ((UnityEngine.Object) this.CharacterObj == (UnityEngine.Object) null)
      return;
    bool flag1 = lockUnit != null;
    bool flag2 = targetUnit != null;
    if ((UnityEngine.Object) smartAimTarget != (UnityEngine.Object) null)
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
      this.uiController?.UpdateSmartTarget(smartAimTarget);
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
      this.uiController?.UpdateSmartTarget((GameObject) null);
    }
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

  private void SetAimAssistRatio(BeUnit target)
  {
    AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
    if ((UnityEngine.Object) aimAssist == (UnityEngine.Object) null)
      LogManager.LogError("辅助瞄准没找到");
    else
      aimAssist.SetAimAssistRatio(target);
  }

  private void Transparent()
  {
    if ((UnityEngine.Object) this.Character?.beObject == (UnityEngine.Object) null)
      return;
    Vector3 position = this.mainCamera.transform.position;
    Vector3 forward = this.mainCamera.transform.forward;
    IReadOnlyList<EnemyUnit> allUnit1 = Singleton<EnemyManager>.GetInstance().GetAllUnit();
    int count1 = ((IReadOnlyCollection<EnemyUnit>) allUnit1).Count;
    for (int index = 0; index < count1; ++index)
    {
      EnemyUnit enemyUnit = allUnit1[index];
      if (enemyUnit != null && !((UnityEngine.Object) enemyUnit.beObject == (UnityEngine.Object) null) && !enemyUnit.IsDead && enemyUnit.beObject.Available && !enemyUnit.IsCharacterCamp() && enemyUnit.EnemyLevelSht != null && enemyUnit.EnemyLevelSht.EnmType != EnmType.Epic)
        this.MakeTransparent((BeUnit) enemyUnit, position, forward);
    }
    IReadOnlyList<AlliedUnit> allUnit2 = Singleton<AlliedManager>.GetInstance().GetAllUnit();
    int count2 = ((IReadOnlyCollection<AlliedUnit>) allUnit2).Count;
    for (int index = 0; index < count2; ++index)
    {
      AlliedUnit alliedUnit = allUnit2[index];
      if (alliedUnit != null && !((UnityEngine.Object) alliedUnit.beObject == (UnityEngine.Object) null) && !alliedUnit.IsDead && alliedUnit.beObject.Available && !((UnityEngine.Object) alliedUnit.beObject.ObjectConfig == (UnityEngine.Object) null))
        this.MakeTransparent((BeUnit) alliedUnit, position, forward, alliedUnit.beObject.ObjectConfig.intensity, alliedUnit.beObject.ObjectConfig.dist);
    }
  }

  private void SetAimAssistTarget(GameObject targetGameObject)
  {
    AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
    if ((UnityEngine.Object) aimAssist == (UnityEngine.Object) null)
      Debug.LogError((object) "辅助瞄准没找到");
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

  private void MakeTransparent(
    BeUnit beUnit,
    Vector3 cameraPos,
    Vector3 cameraForward,
    float intensity = 1.5f,
    float dist = -0.5f)
  {
    Dictionary<string, List<SkinRender>> skinRenderDic = beUnit.beObject.skinRenderGroup?.SkinRenderDic;
    if (skinRenderDic == null || skinRenderDic.Count == 0)
      return;
    Vector3 vector3 = beUnit.beObject.GetPointPos(TPSData.PointType.chest) - cameraPos;
    if ((double) Vector3.Dot(vector3.normalized, cameraForward) < 0.0)
      return;
    float magnitude = vector3.magnitude;
    bool flag1 = 1.0 - (double) dist * 0.10000000149011612 < (double) magnitude;
    bool flag2;
    bool flag3;
    if (this.isFarDic.TryGetValue(beUnit.UID, out flag2))
    {
      flag3 = !flag1 || !flag2;
      if (flag2 != flag1)
        this.isFarDic[beUnit.UID] = flag1;
    }
    else
    {
      flag3 = true;
      this.isFarDic.Add(beUnit.UID, flag1);
    }
    if (!flag3)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (skinRenderList2 != null && skinRenderList2.Count != 0)
      {
        int count = skinRenderList2.Count;
        for (int index = 0; index < count; ++index)
        {
          Material[] materials = skinRenderList2[index].Materials;
          if (materials != null)
          {
            foreach (Material material in materials)
            {
              if ((bool) (UnityEngine.Object) material)
              {
                material.SetFloat(CharacterLockTargetDataJobs.CapsulePosC, magnitude);
                material.SetFloat(CharacterLockTargetDataJobs.Intensity, intensity);
                material.SetFloat(CharacterLockTargetDataJobs.Dist, dist);
              }
            }
          }
        }
      }
    }
  }
}
