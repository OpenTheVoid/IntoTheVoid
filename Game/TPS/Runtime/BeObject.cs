// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using RootMotion.FinalIK;
using System;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[DisallowMultipleComponent]
public abstract class BeObject : BaseObject, IBuffTargetView
{
  private GameObject m_Target;
  protected BeUnit m_TargetUnit;
  protected BeObjectPoint BeObjectPoint;
  private NamePointConfig _namePointConfig;
  protected AnimatorMonitor Animator;
  private ITargetStateControl _modifyTargetStateCtrl;
  protected GrounderFBBIK GrounderFbbik;
  protected FullBodyBipedIK BodyIK;
  protected Transform Colliders;
  protected int CollidersLayer;
  protected Transform Blocks;
  protected int BlocksLayer;
  private CoroutineHandle _resurgenceEndTimer;
  private bool _lastSkinInvisibleState;
  private bool _firstEnter = true;
  protected float moveSpd;
  protected float moveScale = 1f;
  private const int PositionBufferMaxCount = 5;
  private bool m_IsClipLoaded;

  public abstract ScriptableObject objectAsset { get; }

  public BeUnit beUnit { get; set; }

  public HurtBox HurtBox { get; protected set; }

  public GameObject Target
  {
    get => this.m_Target;
    set => this.m_Target = value;
  }

  public AnimatorMonitor AnimatorMonitor => this.Animator;

  public AnimStateController AnimStateController { get; protected set; }

  public SkinRendererGroup skinRenderGroup { get; protected set; }

  public DissolveScript dissolveScript { get; private set; }

  public DropTriggerEnterHandler DropTriggerEnterHandler { get; set; }

  public Transform DropCollider { get; set; }

  public SphereCollider DropSphereCollider { get; set; }

  private Outline[] outlines { get; set; }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    this.OnInitComponent(userData);
    this.InitPositionBuffer();
  }

  protected internal virtual void OnInitComponent(object userData)
  {
    this.InitSkinRendererGroup();
    this.FindComponent();
    this.FindPoint();
  }

  protected internal virtual void InitSkinRendererGroup()
  {
    this.InitSkinRendererGroup<SkinRendererGroup>();
  }

  protected void InitSkinRendererGroup<T>() where T : SkinRendererGroup, new()
  {
    this.skinRenderGroup = (SkinRendererGroup) new T();
    this.skinRenderGroup.InitSkinnedMeshRenderer(this.transform);
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    this.ResetDissolve();
  }

  private void ResetDissolve()
  {
    if (!(bool) (UnityEngine.Object) this.dissolveScript)
      return;
    this.dissolveScript.ResetDissollve();
  }

  protected virtual void FindComponent()
  {
    this.Animator = this.transform.GetComponent<AnimatorMonitor>();
    this.AnimStateController = this.gameObject.GetComponent<AnimStateController>();
    this._namePointConfig = this.gameObject.SafeAddComponent<NamePointConfig>();
    this.dissolveScript = this.gameObject.GetComponentInChildren<DissolveScript>();
    this.outlines = this.gameObject.GetComponentsInChildren<Outline>();
    this.GrounderFbbik = this.gameObject.GetComponent<GrounderFBBIK>();
    if ((UnityEngine.Object) this.GrounderFbbik != (UnityEngine.Object) null && !(this is CharacterObject))
      this.GrounderFbbik.solver.quality = Grounding.Quality.Best;
    this.BodyIK = this.gameObject.GetComponent<FullBodyBipedIK>();
    this.DropTriggerEnterHandler = this.gameObject.GetComponent<DropTriggerEnterHandler>();
    this.DropCollider = this.gameObject.transform.Find("DroppingAbsorb");
    if ((UnityEngine.Object) this.DropCollider != (UnityEngine.Object) null)
      this.DropSphereCollider = this.DropCollider.GetComponent<SphereCollider>();
    this.FindHurtBoxComponent();
  }

  protected virtual void FindHurtBoxComponent()
  {
    this.Colliders = this.transform.Find("Colliders");
    if ((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null)
      this.CollidersLayer = this.Colliders.gameObject.layer;
    this.HurtBox = this.transform.GetComponentInChildren<HurtBox>();
    if (!((UnityEngine.Object) this.HurtBox != (UnityEngine.Object) null))
      return;
    this.HurtBox.Init(this);
  }

  protected virtual void InitNormalHurtBox()
  {
    if (!((UnityEngine.Object) this.HurtBox != (UnityEngine.Object) null))
      return;
    this.HurtBox.SetOwnerBeObject(this);
  }

  protected virtual void InitDrop()
  {
    if (!((UnityEngine.Object) this.DropTriggerEnterHandler != (UnityEngine.Object) null))
      return;
    this.DropTriggerEnterHandler.OnAttach(this);
  }

  public override void OnObjectCreate()
  {
    base.OnObjectCreate();
    this.RefreshBeObject();
    this.LoadScriptableObject();
    this.StartAnim();
  }

  protected virtual void StartAnim()
  {
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
      this.Animator.OnAttachBeUnit(this.beUnit);
    if (!((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null))
      return;
    this.AnimStateController.StartAnim(new CondCheckSkillIDDelegate(this.beUnit.CheckSkillID), new CondCheckFrameIDDelegate(this.beUnit.CheckFrameID));
  }

  public virtual void UpdateAnim(float timer)
  {
    if (!((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null))
      return;
    this.AnimStateController.UpdateAnim(timer);
  }

  protected void PreLoadAnim()
  {
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
      this.Animator.OnAttachBeUnit(this.beUnit);
    if (!((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null))
      return;
    this.AnimStateController.StartAnim();
    this.AnimStateController.Pause();
  }

  public override void OnObjectRecycle()
  {
    base.OnObjectRecycle();
    this.ResetPlayable();
    this.ResetSkinGroup();
    this.ResetDissolve();
    this.ResetModifyState();
    this.ResetBuffer();
    this.RecycleBeObject();
    this.ResetAnimator();
  }

  protected virtual void ResetAnimator()
  {
  }

  private void ResetBuffer()
  {
    if (this.PositionBuffer != null)
    {
      for (int index = 0; index < this.PositionBuffer.Length; ++index)
        this.PositionBuffer[index] = Vector3.zero;
    }
    if (this.VectorBuffer == null)
      return;
    for (int index = 0; index < this.VectorBuffer.Length; ++index)
      this.VectorBuffer[index] = Vector3.zero;
  }

  private void RecycleBeObject()
  {
    this._firstEnter = true;
    this._lastSkinInvisibleState = false;
    if (this.Entity.Id != 0)
      EntityExtension.HideEntityWithLoading(this.Entity);
    this.beUnit.beObject = (BeObject) null;
  }

  private void ResetSkinGroup() => this.skinRenderGroup?.ResetSkinRendersOnDead();

  protected override void OnDestroy()
  {
    this.skinRenderGroup?.DestroySkinRenders();
    this.skinRenderGroup = (SkinRendererGroup) null;
    this.PositionBuffer = (Vector3[]) null;
    this.VectorBuffer = (Vector3[]) null;
    this.BeObjectPoint?.OnDestroy();
    this.BeObjectPoint = (BeObjectPoint) null;
  }

  protected void ResetModifyState()
  {
    this._modifyTargetStateCtrl?.Dispose();
    this._modifyTargetStateCtrl = (ITargetStateControl) null;
  }

  protected virtual void ResetPlayable()
  {
    if ((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null)
      this.AnimStateController.Exit();
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.Exit();
  }

  protected void InitRimMccColorListenerAndInvoke()
  {
    Color rimColor;
    if (Singleton<MapManager>.GetInstance().TryGetRimColor(out rimColor))
      this.RimMccColor(rimColor);
    Opsive.Shared.Events.EventHandler.RegisterEvent<Color>("ChangeCharacterRimMCColor", new Action<Color>(this.RimMccColor));
  }

  protected void UnInitRimMccColorListenerAndInvoke()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Color>("ChangeCharacterRimMCColor", new Action<Color>(this.RimMccColor));
  }

  private void RimMccColor(Color color)
  {
    if ((UnityEngine.Object) this == (UnityEngine.Object) null || (UnityEngine.Object) this.transform == (UnityEngine.Object) null)
      return;
    this.skinRenderGroup?.RimMccColor(color);
  }

  public virtual void ChangeCharaAllMatProperty(string propertyName, float value)
  {
    this.skinRenderGroup.ChangeMatProperty(propertyName, value);
  }

  public virtual void ChangeCharaAllMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (this.skinRenderGroup == null)
      return;
    if ((double) duration > 0.0)
      this.skinRenderGroup.ChangeMatProperty(propertyName, value, duration, easeType, overShoot, period);
    else
      this.skinRenderGroup.ChangeMatProperty(propertyName, value);
  }

  public virtual void ChangeCharaAllMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    if ((double) duration > 0.0)
      this.skinRenderGroup.ChangeMatProperty(propertyName, value, duration, easeType);
    else
      this.skinRenderGroup.ChangeMatProperty(propertyName, value);
  }

  public virtual void ChangeCharaAllMatProperty(string propertyName, Color color)
  {
    this.skinRenderGroup.ChangeMatProperty(propertyName, color);
  }

  public virtual void ChangeCharaAllMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    this.skinRenderGroup.ChangeMatProperty(propertyName, color, duration, easeType);
  }

  public virtual void ChangeCharaAllMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if ((double) duration > 0.0)
      this.skinRenderGroup.ChangeMatProperty(propertyName, color, duration, easeType, overShoot, period);
    else
      this.skinRenderGroup.ChangeMatProperty(propertyName, color);
  }

  protected virtual void RefreshBeObject()
  {
    this.InitNormalHurtBox();
    this.InitDrop();
  }

  protected virtual void LoadScriptableObject()
  {
  }

  public void ModifyState()
  {
    if (this._modifyTargetStateCtrl == null)
      this._modifyTargetStateCtrl = ModifyTargetStateBaseCtrl.GetBeUnitStateCtrl(this.beUnit);
    this._modifyTargetStateCtrl?.ModifyState();
  }

  public virtual bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit result,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    return false;
  }

  public Vector3 GetPointPosByName(string pointName)
  {
    Transform trans;
    return (bool) (UnityEngine.Object) this._namePointConfig && this._namePointConfig.TryGetOrAddPointObj(pointName, out trans) ? trans.position : Vector3.zero;
  }

  public GameObject GetPointObjByName(string pointName, bool allowNull = false)
  {
    if ((UnityEngine.Object) this._namePointConfig == (UnityEngine.Object) null)
      return this.gameObject;
    Transform trans;
    if (!this._namePointConfig.TryGetOrAddPointObj(pointName, out trans))
    {
      this._namePointConfig.SavePoint(pointName, allowNull);
      return !allowNull ? this.gameObject : (GameObject) null;
    }
    if (!((UnityEngine.Object) trans == (UnityEngine.Object) null))
      return trans.gameObject;
    return !allowNull ? this.gameObject : (GameObject) null;
  }

  public GameObject GetPointObjByNameForJob(string pointName)
  {
    if ((UnityEngine.Object) this._namePointConfig == (UnityEngine.Object) null)
      return this.gameObject;
    Transform trans;
    if (!this._namePointConfig.TryGetOrAddPointObjForJob(pointName, out trans))
    {
      this._namePointConfig.SavePoint(pointName, true);
      return (GameObject) null;
    }
    return (UnityEngine.Object) trans == (UnityEngine.Object) null ? (GameObject) null : trans.gameObject;
  }

  public void SetPointActiveByName(string pointName, bool active)
  {
    if (!this.CanChangeGameObjectActiveState(pointName, active))
      return;
    Transform trans;
    if ((bool) (UnityEngine.Object) this._namePointConfig && this._namePointConfig.TryGetOrAddPointObj(pointName, out trans) && (bool) (UnityEngine.Object) trans)
      trans.gameObject.CustomActive(active);
    this.skinRenderGroup?.SetActiveByName(pointName, active);
  }

  protected virtual bool CanChangeGameObjectActiveState(string objName, bool targetState) => true;

  public void SetPointSkinEnableByName(string pointName, bool active)
  {
    if (!(bool) (UnityEngine.Object) this._namePointConfig || !this._namePointConfig.TryGetSkin(pointName, out Renderer _) || !this.CanChangeGameObjectActiveState(pointName, active))
      return;
    this.skinRenderGroup.UpdateInitialState(pointName, active);
    this.skinRenderGroup.SetInvisible(active);
  }

  public GameObject GetBeObjectGameObject() => this.gameObject;

  public Vector3 GetBeObjectPos() => this.gameObject.transform.position;

  public Vector3 GetNormalPointPos()
  {
    BeObjectPoint beObjectPoint = this.BeObjectPoint;
    return beObjectPoint == null ? this.transform.position : beObjectPoint.GetNormalPointPos();
  }

  public GameObject GetNormalPointGameObject()
  {
    return this.BeObjectPoint?.GetNormalPointGameObject() ?? this.gameObject;
  }

  public virtual Vector3 GetPointPos(TPSData.PointType pointType)
  {
    return this.beUnit.HasState(StateFlag.Ghost) && Singleton<GameEventManager>.GetInstance().GetSpecifyGameEvents((BaseUnit) this.beUnit, "GameEventGhostState") is GameEventGhostState specifyGameEvents ? specifyGameEvents.GetGhostPos(pointType) : this.GetPointPosIgnoreCache(pointType);
  }

  public Vector3 GetPointPosIgnoreCache(TPSData.PointType pointType)
  {
    if (pointType == TPSData.PointType.hitPoint && (UnityEngine.Object) this.beUnit.LastDamageInfo?.hurtBox != (UnityEngine.Object) null)
      return this.beUnit.LastDamageInfo.hurtBox.hitPoint;
    switch (pointType)
    {
      case TPSData.PointType.posOnGround:
        return this.GetPosOnGround();
      case TPSData.PointType.AimLockPoint:
        Vector3? dynamicHitPos = this.GetDynamicHitPos();
        if (dynamicHitPos.HasValue)
          return dynamicHitPos.Value;
        GameObject aimLockGameObject = this.GetAimLockGameObject();
        return (UnityEngine.Object) aimLockGameObject != (UnityEngine.Object) null ? aimLockGameObject.transform.position : this.gameObject.transform.position;
      default:
        GameObject pointGameObject = this.GetPointGameObject(pointType);
        return !((UnityEngine.Object) pointGameObject == (UnityEngine.Object) null) ? pointGameObject.transform.position : Vector3.zero;
    }
  }

  public virtual GameObject GetPointGameObject(TPSData.PointType pointType)
  {
    return this.BeObjectPoint?.GetPointGameObject(pointType) ?? this.gameObject;
  }

  protected virtual Vector3 GetPosOnGround()
  {
    BeObjectPoint beObjectPoint = this.BeObjectPoint;
    return beObjectPoint == null ? this.transform.position : beObjectPoint.GetPosOnGround();
  }

  protected virtual Vector3? GetDynamicHitPos() => new Vector3?(this.GetNormalPointPos());

  protected virtual GameObject GetAimLockGameObject() => this.GetNormalPointGameObject();

  protected virtual GameObject GetWeaponGameObject(TPSData.PointType pointType)
  {
    return this.GetNormalPointGameObject();
  }

  protected virtual void FindPoint()
  {
    this.BeObjectPoint = new BeObjectPoint(this);
    this.BeObjectPoint.FindPoint();
  }

  Transform IBuffTargetView.BuffUISpawnerPos
  {
    get
    {
      GameObject pointGameObject = this.GetPointGameObject(TPSData.PointType.head);
      return (UnityEngine.Object) pointGameObject != (UnityEngine.Object) null ? pointGameObject.transform : this.transform;
    }
  }

  public virtual float GetEffectScale() => 1f;

  public virtual float GetBeHitEffectScale() => 1f;

  public virtual void SetColliderSize(float finalScale)
  {
  }

  public virtual void TakeDamageAfter(DamageProcessInfo damageProcessInfo)
  {
    this.OnHitAnimator(damageProcessInfo);
  }

  protected virtual void OnHitAnimator(DamageProcessInfo damageProcessInfo)
  {
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.SetHit(true);
  }

  public virtual void ResetFocusIK()
  {
  }

  public void SetFocusIK()
  {
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.inSkillLogicIkTrack = true;
    if (this.Animator.IKTarget != AnimatorMonitor.IKTargetType.None && this.Animator.iKPriority > AnimatorMonitor.IKPriority.Skill)
      return;
    this.Animator.IKTarget = AnimatorMonitor.IKTargetType.Crosshair;
    this.Animator.skillLogicIKBlendInTime = 0.2f;
    this.Animator.IKLayerMask = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.Wall | 1 << LayerManager.Enemy | 1 << LayerManager.MovingPlatform);
    if (this.Animator.IKTarget != AnimatorMonitor.IKTargetType.None)
      return;
    this.Animator.IkIgnoreDistance = 0.0f;
  }

  public void SetInteract(bool interact, int interactData)
  {
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.SetInteract(interact, interactData);
  }

  public virtual void SetPDAPose(bool inPose, int poseType)
  {
  }

  public AnimatorMonitor.AnimatorState GetAnimatorState() => this.Animator.animatorFlag;

  public void SetAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.animatorFlag = state;
  }

  public virtual void OnFalter(bool isFalter)
  {
    if (isFalter)
    {
      this.Animator.SetInCombat(false);
      this.Animator.SetAnimatorIdle();
      this.beUnit.AddStateFlagByStateType(StateType.Falter);
    }
    else
      this.beUnit.RemoveStateFlagByStateType(StateType.Falter);
    this.Animator.SetOnFalter(isFalter);
  }

  public virtual float ResurgenceEndDelay { get; }

  public virtual void OnResurgence(ResurgenceState state)
  {
    if (state == ResurgenceState.None)
    {
      this.beUnit.AddState(StateFlag.StopAITree);
      this.beUnit.AddState(StateFlag.InterruptSkills);
      this.beUnit.AddState(StateFlag.BlockSkill);
    }
    else if (state == ResurgenceState.Complete)
    {
      if (this._resurgenceEndTimer.IsValid)
        Timing.KillCoroutines(this._resurgenceEndTimer);
      this._resurgenceEndTimer = Timing.CallDelayed(this.ResurgenceEndDelay, (Action) (() =>
      {
        this.beUnit.RemoveState(StateFlag.StopAITree);
        this.beUnit.RemoveState(StateFlag.InterruptSkills);
        this.beUnit.RemoveState(StateFlag.BlockSkill);
      }));
    }
    if (state != ResurgenceState.Complete)
    {
      this.Animator.SetInCombat(false);
      this.Animator.SetAnimatorIdle();
    }
    this.Animator.SetResurgence(true, state);
  }

  public virtual void StateStun(bool stun)
  {
    AnimatorMonitor animatorMonitor = this.beUnit.beObject.AnimatorMonitor;
    if (!(bool) (UnityEngine.Object) animatorMonitor)
      return;
    animatorMonitor.SetStun(stun);
    if (!stun)
      return;
    animatorMonitor.SetInCombat(false);
  }

  public virtual float GetBeObjectDisOffset() => 0.0f;

  public virtual float GetFlyDisOffset() => 0.0f;

  public virtual void OnHitRecover(DamageProcessInfo damageProcessInfo)
  {
    this.Animator.SetHitRecover(true);
  }

  public virtual void SetInvulnerable()
  {
    this.Animator.SetInvulnerable(this.beUnit.HasState(StateFlag.Invincible));
  }

  public virtual void SetSkinInvisible(bool state)
  {
    if (this._firstEnter)
      this._firstEnter = false;
    else if (this._lastSkinInvisibleState == state)
      return;
    this._lastSkinInvisibleState = state;
    this.VisibleEvent(state);
    this.skinRenderGroup.SetInvisible(state);
    Singleton<CharacterManager>.instance.VisibleFX(this._namePointConfig, state);
  }

  public virtual void ForceClearAIMeshPath()
  {
  }

  public virtual void Resurrect()
  {
    this.ResumeCollider();
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.SetDead(false);
  }

  public virtual void OnDemiDead()
  {
    this.IgnoreColliderOnDead();
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.SetDead(true);
  }

  public virtual void OnDead()
  {
    this.IgnoreColliderOnDead();
    this.OnDeadAnimator();
    Singleton<CutSceneManager>.instance.ReleaseTimelineBind(this.beUnit.UID);
  }

  protected virtual void IgnoreColliderOnDead()
  {
    if (!((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null))
      return;
    this.Colliders.gameObject.CustomActive(false);
  }

  protected virtual void ResumeCollider()
  {
    if (!((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null))
      return;
    this.Colliders.gameObject.CustomActive(true);
  }

  public virtual void OnDeadAnimator()
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.OnDead();
  }

  public virtual BeUnit GetAttackTarget()
  {
    if (this.beUnit.Invalid())
      return (BeUnit) null;
    if ((bool) (UnityEngine.Object) this.m_Target)
    {
      BeObject beObject = this.m_Target.TryGetBeObject();
      if ((bool) (UnityEngine.Object) beObject && !beObject.beUnit.Invalid())
        return beObject.beUnit;
    }
    return this.m_TargetUnit != null && !this.m_TargetUnit.Invalid() ? this.m_TargetUnit : (BeUnit) null;
  }

  public virtual void SetVfx(SkinRender.ShaderVfxType type) => this.skinRenderGroup.SetVfx(type);

  public void AddMatIceProperty() => this.SetVfx(SkinRender.ShaderVfxType.AddIce);

  public void RemoveMatIceProperty() => this.SetVfx(SkinRender.ShaderVfxType.RemoveIce);

  public virtual void UpdateRunScale(float finalValue)
  {
    if ((UnityEngine.Object) this.Animator == (UnityEngine.Object) null)
      return;
    this.moveScale = finalValue;
    this.UpdateAnimatorSpd();
  }

  public virtual void UpdateMoveSpd(float finalValue)
  {
    if ((UnityEngine.Object) this.Animator == (UnityEngine.Object) null)
      return;
    this.moveSpd = finalValue;
    this.UpdateAnimatorSpd();
  }

  protected virtual void UpdateAnimatorSpd()
  {
    float num = this.moveSpd * this.moveScale;
    this.Animator.RunSpdMult = num;
    this.Animator.MoveSpdMult = num;
  }

  public SkillControlDefinition GetSkillControlDef(
    int id,
    int index,
    out int totalFrames,
    out int logicEndFrame,
    out int restartFrame,
    out SkillMotionDefinition[] skillMotionDef)
  {
    if ((UnityEngine.Object) this.AnimStateController == (UnityEngine.Object) null)
      LogManager.LogError($"[{this.beUnit.ExcelID}] @{this.gameObject.name} _animStateController == null");
    return this.AnimStateController.GetSkillControlDef(id, index, out totalFrames, out logicEndFrame, out restartFrame, out skillMotionDef);
  }

  public void StopSkill(int skillID, SkillUnitBase skillUnit, int frame)
  {
    if ((UnityEngine.Object) this.AnimStateController == (UnityEngine.Object) null)
      LogManager.LogError($"[{this.beUnit.ExcelID}] @{this.gameObject.name} _animStateController == null");
    this.AnimStateController.StopSkill(skillID, skillUnit, frame);
  }

  public virtual void TryLoadGraph()
  {
  }

  public virtual string GetVisualPath() => "";

  public virtual bool SetIK(
    AnimStateController animStateController,
    ref AimIKTranslateBase aimIKTranslate)
  {
    return false;
  }

  public virtual void SetAimIKActive(bool active)
  {
  }

  public bool SetAnimatorState(
    AnimatorMonitor.AnimatorState type,
    bool state,
    int useData = 0,
    bool forceUpdate = false)
  {
    if ((UnityEngine.Object) this.Animator == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@策划 缺少组件【AnimatorMonitor】 BeObject:[{this.gameObject.name}}}]");
      return false;
    }
    this.Animator.SetAnimatorState(type, state, useData);
    if (forceUpdate)
      this.ForceUpdate();
    return true;
  }

  public void ForceUpdate()
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.ForceUpdate();
  }

  public bool SetCombatAnimIndex(int index)
  {
    if ((UnityEngine.Object) this.Animator == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@策划 缺少组件【AnimatorMonitor】 BeObject:[{this.gameObject.name}}}]");
      return false;
    }
    this.Animator.CombatIndex = index;
    return true;
  }

  public bool SetAnimatorIdle()
  {
    return (UnityEngine.Object) this.Animator != (UnityEngine.Object) null && this.Animator.SetAnimatorIdle();
  }

  public void StartSkillAnim(int skillId, SkillIndex skillIndex, SkillFrameData frameData)
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.StartSkillAnim(skillId, skillIndex, frameData);
  }

  public void UpdateSkillAnim(
    int skillId,
    int skillGroupIndex,
    SkillFrameData frameData,
    bool force = false)
  {
    if ((UnityEngine.Object) this.Animator != (UnityEngine.Object) null)
      this.Animator.UpdateSkillAnim(skillId, skillGroupIndex, frameData);
    if (!force)
      return;
    this.Animator.ForceUpdate();
  }

  public virtual void StopSkill(int skillId, float fadeOut = 0.0f)
  {
    if (!((UnityEngine.Object) this.Animator != (UnityEngine.Object) null))
      return;
    this.Animator.StopSkill(skillId, fadeOut);
  }

  public virtual void UpdateTimeScale(float timeScale) => this.Animator.TimeScale = timeScale;

  public void ShowOutLine(bool showOutLine)
  {
    if (this.outlines == null)
      return;
    for (int index = 0; index < this.outlines.Length; ++index)
      this.outlines[index].ShowOutLine(showOutLine);
  }

  public float airborneThreshold { get; set; } = 0.6f;

  public float spherecastRadius { get; set; } = 0.1f;

  public LayerMask groundLayers { get; set; } = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform);

  public bool GroundCheck()
  {
    return UnityEngine.Physics.Raycast(this.transform.position + Vector3.up * this.airborneThreshold, Vector3.down, out RaycastHit _, this.airborneThreshold * 2f, (int) this.groundLayers);
  }

  public Vector3[] PositionBuffer { get; set; }

  public Vector3[] VectorBuffer { get; set; }

  private float RecordTimer { get; set; }

  public float RecordIntervalTime { get; private set; }

  protected virtual void InitPositionBuffer()
  {
    this.PositionBuffer = new Vector3[5];
    this.VectorBuffer = new Vector3[5];
    this.RecordIntervalTime = UnityEngine.Random.Range(0.2f, 0.3f);
    this.RecordTimer = 0.0f;
  }

  private bool CanUpdatePositionBuffer()
  {
    return this.PositionBuffer != null && !LevelManager.InCity && this.Visible;
  }

  protected virtual void UpdatePositionBuffer(float timer)
  {
    this.RecordTimer += timer;
    if ((double) this.RecordTimer < (double) this.RecordIntervalTime)
      return;
    for (int index = this.VectorBuffer.Length - 1; index > 0; --index)
      this.VectorBuffer[index] = this.VectorBuffer[index - 1];
    this.VectorBuffer[0] = (this.transform.position - this.PositionBuffer[0]) / this.RecordIntervalTime;
    for (int index = this.PositionBuffer.Length - 1; index > 0; --index)
      this.PositionBuffer[index] = this.PositionBuffer[index - 1];
    this.PositionBuffer[0] = this.transform.position;
    this.RecordTimer -= this.RecordIntervalTime;
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    if (this.CanUpdatePositionBuffer())
      this.UpdatePositionBuffer(elapseSeconds);
    base.OnUpdate(elapseSeconds, realElapseSeconds);
  }

  public bool IsClipLoaded => this.m_IsClipLoaded;

  public virtual void AfterLoadClip() => this.m_IsClipLoaded = true;

  public void SetLocalScale(Vector3 scale)
  {
    this.transform.localScale = scale;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnBeUnitChangeScale");
  }

  protected void VisibleEvent(bool visible)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, bool>("OnEffectVisible", this.beUnit, visible);
  }

  public virtual void AfterBorn()
  {
  }

  public void ReloadRuntime()
  {
    if ((bool) (UnityEngine.Object) this.AnimStateController)
      this.AnimStateController.ReloadRuntime();
    if (!(bool) (UnityEngine.Object) this.AnimatorMonitor)
      return;
    this.AnimatorMonitor.ReloadRuntime();
  }

  public string GetParentName()
  {
    return (UnityEngine.Object) this.transform.parent != (UnityEngine.Object) null ? this.transform.parent.name : "";
  }

  public void SetGrounderIKEnable(bool enable)
  {
    if (!((UnityEngine.Object) this.GrounderFbbik != (UnityEngine.Object) null))
      return;
    this.GrounderFbbik.enabled = enable;
  }

  public virtual void SetAnimatorMonitorLayer(AnimatorMonitor.LayerState layerState)
  {
    if (!((UnityEngine.Object) this.AnimatorMonitor != (UnityEngine.Object) null))
      return;
    this.AnimatorMonitor.m_LayerState = layerState;
  }
}
