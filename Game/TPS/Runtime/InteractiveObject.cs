// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractiveObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using Pathfinding;
using Pathfinding.RVO;
using RootMotion.FinalIK;
using System;
using System.Collections;
using TPS.RunTime.Battle;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InteractiveObject : BeAIObject, IBeObjectConfig<InteractionAsset>
{
  private EntityUnit _linkEntityUnit;
  private HMRVOSquareObstacle _obstale;
  private NavmeshCut _navmeshCut;
  private AimIK _aimIK;
  private Rigidbody rigibody;
  private bool oriKinematic;
  public Rigidbody Rigidbody;
  private int linkEntityIndex;
  private Optimizer2 optimizer;
  private bool optimizerEnable;
  private bool hitFly;
  private bool fixedBuff;
  private bool aiActive;

  public override ScriptableObject objectAsset => (ScriptableObject) this.ObjectConfig;

  protected override float gravity
  {
    get
    {
      return !((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null) ? this.ObjectConfig.gravity : base.gravity;
    }
  }

  protected override float parabolaHeight
  {
    get
    {
      return !((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null) ? this.ObjectConfig.parabolaHeight : base.parabolaHeight;
    }
  }

  public int LinkEntityIndex
  {
    get => this.linkEntityIndex;
    set => this.linkEntityIndex = value;
  }

  public InteractiveUnit beUnit
  {
    get => (InteractiveUnit) base.beUnit;
    set => base.beUnit = (BeAIUnit) value;
  }

  public InteractionAsset ObjectConfig { get; set; }

  public string AssetPath => AssetPathUtility.GetInteractiveAssetPath(this.beUnit.ExcelID);

  protected override void SetAStart()
  {
    base.SetAStart();
    this.InitFly();
  }

  public void OnLoadAsset(InteractionAsset asset)
  {
    this.ObjectConfig = asset;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<InteractionAsset>((object) this.beUnit, "LoadAssetSucc", this.ObjectConfig);
  }

  public void Register(object userData)
  {
    this.OnInit(userData);
    this.OnShow(userData);
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    if (!(bool) (UnityEngine.Object) this.HurtBox)
      return;
    this.HurtBox.gameObject.CustomActive(true);
  }

  protected internal override void OnShow(object userData)
  {
    this.RefreshBeUnit(userData);
    base.OnShow(userData);
    this.beUnit.OnInit();
    this.beUnit.OnCreate();
    if ((bool) (UnityEngine.Object) this.Colliders)
      this.Colliders.SetLayerRecursively(this.CollidersLayer);
    this.OnObjectCreate();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.beUnit, "OnInteractionChangeEntity", new Action<int>(this.ChangeEntity));
    this.transform.SetPositionAndRotation(this.beUnit.BornPos, this.beUnit.BornQuaternion);
    this.beUnit.OnShowCallBack((BeObject) this);
    if ((bool) (UnityEngine.Object) this.optimizer)
      this.optimizer.enabled = this.optimizerEnable;
    this.beUnit.AddSkillBuff(this.beUnit.InteractionLevelSht.SkillPs);
    this.CreateEntity();
    this.SetAStart();
  }

  protected override void OnDestroy()
  {
    this.optimizer = (Optimizer2) null;
    base.OnDestroy();
  }

  private void RefreshBeUnit(object userData)
  {
    this.beUnit = userData as InteractiveUnit;
    this.beUnit.beObject = this;
  }

  private void SetName()
  {
    if (this.gameObject.name.Contains("@"))
      return;
    this.gameObject.name = $"[Interactive]@{this.beUnit.ExcelID}@{this.beUnit?.UID}";
  }

  protected override void InitLayerByCamp()
  {
    if (this.beUnit.InteractionLevelSht.IsHitboxModifiedByCamp != 1)
      return;
    base.InitLayerByCamp();
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this._obstale = this.gameObject.GetComponentInChildren<HMRVOSquareObstacle>();
    this._navmeshCut = this.gameObject.GetComponent<NavmeshCut>();
    this.Animator = this.gameObject.SafeAddComponent<AnimatorMonitor>();
    this.AnimStateController = this.gameObject.SafeAddComponent<AnimStateController>();
    this.rigibody = this.gameObject.GetComponentInChildren<Rigidbody>();
    if ((bool) (UnityEngine.Object) this.rigibody)
      this.oriKinematic = this.rigibody.isKinematic;
    this._aimIK = this.gameObject.GetComponent<AimIK>();
    this.optimizer = this.gameObject.GetComponent<Optimizer2>();
    this.Rigidbody = this.transform.GetComponent<Rigidbody>();
    if ((bool) (UnityEngine.Object) this.optimizer)
      this.optimizerEnable = this.optimizer.enabled;
    if ((UnityEngine.Object) this.BodyIK != (UnityEngine.Object) null)
      this.BodyIK.enabled = false;
    this.SetGrounderIKEnable(false);
    this.FindHurtBoxComponent();
  }

  public bool IsCulled()
  {
    return (UnityEngine.Object) this.optimizer != (UnityEngine.Object) null && this.optimizer.enabled && this.optimizer.IsCulled;
  }

  protected override void ReadyStartJump()
  {
    base.ReadyStartJump();
    if (!(bool) (UnityEngine.Object) this.rigibody)
      return;
    this.rigibody.isKinematic = true;
  }

  protected override IEnumerator EndLinkJump(Vector3 finalPos)
  {
    yield return (object) base.EndLinkJump(finalPos);
    if ((bool) (UnityEngine.Object) this.rigibody)
      this.rigibody.isKinematic = this.oriKinematic;
    yield return (object) null;
  }

  public override void TakeDamageAfter(DamageProcessInfo damageProcessInfo)
  {
  }

  protected override void LoadScriptableObject()
  {
    if (string.IsNullOrEmpty(this.AssetPath))
      return;
    InteractionAsset data = Singleton<InteractiveManager>.GetInstance().GetData(this.beUnit.ExcelID);
    if ((UnityEngine.Object) data == (UnityEngine.Object) null)
      ResourceManager.LoadAsset<InteractionAsset>(this.AssetPath, (CallBack<InteractionAsset>) (asset =>
      {
        Singleton<InteractiveManager>.GetInstance().AddData(this.beUnit.ExcelID, asset);
        this.OnLoadAsset(asset);
      }));
    else
      this.OnLoadAsset(data);
  }

  protected override Vector3 GetPosOnGround()
  {
    return !((UnityEngine.Object) this.AI == (UnityEngine.Object) null) ? this.AI.GetGroundPos(this.transform.position) : base.GetPosOnGround();
  }

  public override float GetEffectScale() => 1f;

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit hitInfo,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    if ((UnityEngine.Object) this.HurtBox == (UnityEngine.Object) null)
    {
      LogManager.LogError($"[{this.gameObject.name}] 缺少hurtbox");
      return false;
    }
    if ((UnityEngine.Object) this.HurtBox.hurtCollider == (UnityEngine.Object) null)
    {
      LogManager.LogError($"[{this.gameObject.name}] 缺少 hurtCollider");
      return false;
    }
    CapsuleCollider hurtCollider = this.HurtBox.hurtCollider as CapsuleCollider;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    MathUtility.CapsuleColliderEndCaps(hurtCollider, this.transform.position, this.transform.rotation, out firstEndCap, out secondEndCap);
    float radius = hurtCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) hurtCollider);
    return Physics.CapsuleCast(firstEndCap + offset, secondEndCap + offset, radius, direction.normalized, out hitInfo, direction.magnitude, layers, triggerInteraction);
  }

  private void CreateEntity()
  {
    if (this._linkEntityUnit != null)
    {
      if (!((UnityEngine.Object) this._linkEntityUnit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) this._linkEntityUnit.beObject.transform != (UnityEngine.Object) null))
        return;
      this._linkEntityUnit.beObject.transform.SetPositionAndRotation(this.transform.position, this.transform.rotation);
    }
    else
    {
      try
      {
        int id = this.beUnit.InteractionLevelSht.LinkEntity[this.linkEntityIndex];
        if (id <= 0)
          return;
        float interactTime = this.beUnit.InteractionLevelSht.InteractTime;
        this._linkEntityUnit = Singleton<EntityManager>.GetInstance().CreateEntityAsync(id, this.transform.position, this.transform.rotation, (BeObject) this, callBack: (CreateBeObjectSuccessCallback) (beObject =>
        {
          ((EntityUnit) beObject.beUnit).SharedDestParamsArray = SharedParamsArray.New(this.beUnit.LinkEntityDestParamsArray);
          ((EntityUnit) beObject.beUnit).SharedDestParamsArray.Use();
          ((EntityUnit) beObject.beUnit).linkInteractiveUnit = this.beUnit;
          BeUnitSnapShot.SnapShotAndUse(beObject.beUnit);
          ((EntityUnit) beObject.beUnit).SetAttrValue(EntityAttr.AttrType.InteractCD, interactTime);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) this.beUnit, "OnLinkEntityCreate", (BeUnit) this.beUnit);
        }));
        if (!this.beUnit.InteractionLevelSht.IsLinkEntityInjurious)
          return;
        Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this.beUnit, "OnEntityDestroy", new Action<EntityUnit>(this.OnLinkEntityUnitDestroy));
      }
      catch (Exception ex)
      {
        LogManager.LogError(ex.ToString() + $"beUnitID: {this.beUnit.ExcelID} InteractionLevelShtID:{this.beUnit.InteractionLevelSht.ID} LinkEntity.Length {this.beUnit.InteractionLevelSht.LinkEntity.Length}  ,index:{this.linkEntityIndex}");
        throw;
      }
    }
  }

  private void ChangeEntity(int index)
  {
    if (this.beUnit == null || this.beUnit.InteractionLevelSht == null)
      return;
    if (index >= this.beUnit.InteractionLevelSht.LinkEntity.Length)
      LogManager.LogError($"切换实体出错id{this.beUnit.ExcelID}, index:{index}, length:{this.beUnit.InteractionLevelSht.LinkEntity.Length}");
    else if (this._linkEntityUnit == null)
    {
      this.linkEntityIndex = index;
    }
    else
    {
      if (this._linkEntityUnit != null)
        this._linkEntityUnit.SetDestroyed();
      int id = this.beUnit.InteractionLevelSht.LinkEntity[index];
      if (id <= 0)
        return;
      this._linkEntityUnit = Singleton<EntityManager>.GetInstance().CreateEntityAsync(id, this.transform.position, this.transform.rotation, (BeObject) this, callBack: (CreateBeObjectSuccessCallback) (beObject =>
      {
        ((EntityUnit) beObject.beUnit).SharedDestParamsArray = SharedParamsArray.New(this.beUnit.LinkEntityDestParamsArray);
        ((EntityUnit) beObject.beUnit).SharedDestParamsArray.Use();
        ((EntityUnit) beObject.beUnit).linkInteractiveUnit = this.beUnit;
        BeUnitSnapShot.SnapShotAndUse(beObject.beUnit);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) this.beUnit, "OnLinkEntityCreate", (BeUnit) this.beUnit);
      }));
      if (!this.beUnit.InteractionLevelSht.IsLinkEntityInjurious)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this.beUnit, "OnEntityDestroy", new Action<EntityUnit>(this.OnLinkEntityUnitDestroy));
    }
  }

  public void MultiplayerSetLinkEntity(EntityUnit e) => this._linkEntityUnit = e;

  private void OnLinkEntityUnitDestroy(EntityUnit entityUnit)
  {
    if (entityUnit != this._linkEntityUnit)
      return;
    this.beUnit.SetDead();
  }

  public override void OnDead()
  {
    base.OnDead();
    if ((UnityEngine.Object) this._aimIK != (UnityEngine.Object) null)
      this._aimIK.enabled = false;
    this.linkEntityIndex = 0;
  }

  protected internal override void OnRecycle()
  {
    this.linkEntityIndex = 0;
    this._linkEntityUnit = (EntityUnit) null;
    if ((bool) (UnityEngine.Object) this.optimizer)
      this.optimizer.enabled = false;
    base.OnRecycle();
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    if (this.beUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.beUnit, "OnInteractionChangeEntity", new Action<int>(this.ChangeEntity));
  }

  public EntityUnit GetLinkEntity() => this._linkEntityUnit;

  public override string GetVisualPath()
  {
    return $"Data/VisualData/VisualGraphs/InteractiveUnit/RuntimeData/Visual_{this.beUnit.ExcelID}";
  }

  public override float GetBeObjectDisOffset()
  {
    return math.max(this.GetAIRadius(), this.GetNavmeshCutDisOffset());
  }

  public float GetSeekDisOffset()
  {
    return !(bool) (UnityEngine.Object) this._obstale ? 0.0f : this._obstale.DisOffset;
  }

  public float GetNavmeshCutDisOffset()
  {
    if (!(bool) (UnityEngine.Object) this._navmeshCut)
      return 0.0f;
    switch ((int) this._navmeshCut.type)
    {
      case 0:
      case 3:
        return (float) (((double) this._navmeshCut.rectangleSize.x + (double) this._navmeshCut.rectangleSize.y) / 4.0);
      case 1:
      case 4:
      case 5:
        return this._navmeshCut.circleRadius;
      default:
        return 0.0f;
    }
  }

  public override void StopSkill(int skillId, float fadeOut = 0.0f)
  {
    base.StopSkill(skillId, fadeOut);
    this.beUnit.SetStateMachine("STATE_IDLE");
  }

  public void CullingSetVisible(bool visible)
  {
    if (!this.Visible)
      return;
    this.InternalSetVisible(visible);
  }

  public override void UpdateAnim(float timer)
  {
    if (!this.Visible)
      return;
    base.UpdateAnim(timer);
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    base.OnUpdate(elapseSeconds, realElapseSeconds);
    this.UpdateWangCai();
  }

  private void UpdateWangCai()
  {
    if (!((UnityEngine.Object) this.Rigidbody != (UnityEngine.Object) null) || this.beUnit == null || this.beUnit.ExcelID != EffectTools.ExcelID_WANGCAI)
      return;
    if (this.fixedBuff && (double) this.transform.up.y < 0.5)
    {
      Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) this.beUnit, BuffConfig.FixedUp);
      this.fixedBuff = false;
    }
    if (!this.hitFly && (double) this.transform.up.y < 0.5 && !this.fixedBuff)
    {
      Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this.beUnit, BuffConfig.FixedUp);
      this.fixedBuff = true;
    }
    bool flag = false;
    Vector3 vector3 = this.Rigidbody.velocity.WithY(0.0f);
    if ((double) vector3.magnitude > 2.0)
    {
      vector3 = this.Rigidbody.velocity;
      double magnitude = (double) vector3.magnitude;
      if (!this.Animator.HasFlag(AnimatorMonitor.AnimatorState.InRunning))
        flag = true;
    }
    if (this.hitFly == flag)
      return;
    this.hitFly = flag;
    if (flag)
      Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) this.beUnit, BuffConfig.RigidbodyBuffID);
    else
      Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) this.beUnit, BuffConfig.RigidbodyBuffID);
  }

  protected override void InternalSetVisible(bool visible)
  {
    if ((UnityEngine.Object) this.behaviorTree != (UnityEngine.Object) null)
    {
      if (!visible)
        this.aiActive = this.behaviorTree.isActiveAndEnabled;
      if (visible)
      {
        if (this.aiActive)
          this.behaviorTree.EnableBehavior();
        else
          this.behaviorTree.DisableBehavior();
      }
    }
    this.VisibleEvent(visible);
    base.InternalSetVisible(visible);
  }

  protected override void IgnoreColliderOnDead()
  {
    if (!((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null))
      return;
    this.Colliders.SetLayerRecursively(LayerManager.SubCharacter);
  }
}
