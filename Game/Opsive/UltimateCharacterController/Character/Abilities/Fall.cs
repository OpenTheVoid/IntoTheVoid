// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Fall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(2)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.False)]
public class Fall : Ability
{
  [Tooltip("The minimum height between the ground and character that the ability can start. Set to 0 to start at any height.")]
  [SerializeField]
  protected float m_MinFallHeight = 0.2f;
  [Tooltip("A reference to the Surface Impact triggered when the character hits the ground.")]
  [SerializeField]
  protected SurfaceImpact m_LandSurfaceImpact;
  [Tooltip("The minimum velocity required for the Surface Impact to play.")]
  [SerializeField]
  protected float m_MinSurfaceImpactVelocity = -4f;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorFallComplete animation event or wait for the specified duration before ending the fall.")]
  [SerializeField]
  protected AnimationEventTrigger m_LandEvent = new AnimationEventTrigger(true, 0.0f);
  [Tooltip("固定输入跳跃模式")]
  private bool m_FixedInputJumpType;
  private int m_StateIndex;
  private bool m_Landed;
  private bool m_LastGroundedInactive;
  private int m_LandFrame = -1;
  public const string OnCharacterGrounded = "OnCharacterGrounded";
  public const string OnAnimatorFallComplete = "OnAnimatorFallComplete";
  public const string OnCharacterImmediateTransformChange = "OnCharacterImmediateTransformChange";

  public float MinFallHeight
  {
    get => this.m_MinFallHeight;
    set => this.m_MinFallHeight = value;
  }

  public SurfaceImpact LandSurfaceImpact
  {
    get => this.m_LandSurfaceImpact;
    set => this.m_LandSurfaceImpact = value;
  }

  public float MinSurfaceImpactVelocity
  {
    get => this.m_MinSurfaceImpactVelocity;
    set => this.m_MinSurfaceImpactVelocity = value;
  }

  public AnimationEventTrigger LandEvent
  {
    get => this.m_LandEvent;
    set => this.m_LandEvent = value;
  }

  public override int AbilityIntData => this.m_StateIndex;

  public override float AbilityFloatData => this.m_CharacterLocomotion.LocalLocomotionVelocity.y;

  public bool FixedInputJumpType
  {
    get => this.m_FixedInputJumpType;
    set => this.m_FixedInputJumpType = value;
  }

  [Snapshot]
  protected bool Landed
  {
    get => this.m_Landed;
    set => this.m_Landed = value;
  }

  public override bool CanStartAbility()
  {
    if (this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly))
    {
      this.m_AnimatorMonitor.SetFall(false);
      return false;
    }
    return base.CanStartAbility() && !this.m_CharacterLocomotion.Grounded && FightDataManager.GameIsFight() && ((double) this.m_MinFallHeight == 0.0 || !Physics.Raycast(this.m_Transform.position, -this.m_CharacterLocomotion.Up, out RaycastHit _, this.m_MinFallHeight, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore));
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_StateIndex = 0;
    this.m_Landed = false;
    this.m_LastGroundedInactive = false;
    if (!TimelineManager.LandLock)
      this.m_AnimatorMonitor.SetFall(true);
    else
      this.m_AnimatorMonitor.SetFall(false);
    this.AllowPositionalInput = !this.m_FixedInputJumpType;
    this.AllowRotationalInput = !this.m_FixedInputJumpType;
    if (this.m_characterObject.beUnit != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnBeginFall");
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorFallComplete", new Action(this.Land));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    if (!(this.m_characterObject is SelfObject characterObject))
      return;
    characterObject.UpdateCameraRunFallOrWalkFall();
  }

  public override void Start()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGroundedWhileInactive));
  }

  public override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGroundedWhileInactive));
  }

  private void OnGroundedWhileInactive(bool grounded)
  {
    if (!Singleton<LevelManager>.GetInstance().isInMainCity)
      return;
    if (this.IsActive)
      this.m_LastGroundedInactive = grounded;
    else if (!grounded)
    {
      this.m_LastGroundedInactive = false;
    }
    else
    {
      if (this.m_LastGroundedInactive)
        return;
      this.m_LastGroundedInactive = true;
      if ((double) this.m_CharacterLocomotion.LocalVelocity.y >= -0.0099999997764825821)
        return;
      this.Land();
    }
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is HeightChange;
  }

  private void OnGrounded(bool grounded)
  {
    if (grounded)
    {
      if ((UnityEngine.Object) this.m_LandSurfaceImpact != (UnityEngine.Object) null && (double) this.m_CharacterLocomotion.LocalVelocity.y < (double) this.m_MinSurfaceImpactVelocity)
        Opsive.UltimateCharacterController.SurfaceSystem.SurfaceManager.SpawnEffect(this.m_CharacterLocomotion.GroundRaycastHit, this.m_LandSurfaceImpact, this.m_CharacterLocomotion.GravityDirection, this.m_CharacterLocomotion.TimeScale, this.m_GameObject, this.m_Transform.forward, false);
      this.m_StateIndex = 0;
      if (this.m_LandEvent.WaitForAnimationEvent)
        return;
      SchedulerBase.ScheduleFixed(this.m_LandEvent.Duration, new Action(this.Land));
    }
    else
      this.m_StateIndex = 0;
  }

  private void PlayerAudio()
  {
    if (this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly) || this.m_characterObject.beUnit.HasState(StateFlag.InPreparation) || this.m_characterObject.beUnit.HasSkillFlag(StateFlag.BlockFootStepAudio))
      return;
    RaycastHit groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    if (!((UnityEngine.Object) groundRaycastHit.collider != (UnityEngine.Object) null))
      return;
    groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    GameObject collider = groundRaycastHit.collider.gameObject;
    int charaID = this.m_characterObject.beUnit.ExcelID;
    string path = this.GetAssetPath(charaID);
    CharacterAsset data1 = Singleton<CharacterManager>.GetInstance().GetData(path);
    if ((UnityEngine.Object) data1 != (UnityEngine.Object) null)
      Fall._PlayAudio(data1, collider, charaID, this.m_GameObject);
    else
      ResourceManager.LoadAsset<CharacterAsset>(path, (CallBack<CharacterAsset>) (data =>
      {
        Singleton<CharacterManager>.GetInstance().AddData(path, data);
        Fall._PlayAudio(data, collider, charaID, this.m_GameObject);
      }));
  }

  private static void _PlayAudio(
    CharacterAsset data,
    GameObject collider,
    int charaID,
    GameObject gameObject)
  {
    int num = data.playLandSE ? 61250028 : 61250120;
    Singleton<AudioManager>.instance.PlayStepVoiceSwitchSurface(!LevelManager.InCity ? num : (data.playCitySE ? 61250444 : num), collider, charaID, gameObject);
  }

  private string GetAssetPath(int charaID) => AssetPathUtility.GetFallEffectFullPath(charaID);

  public override void UpdateAnimator()
  {
  }

  private void Land()
  {
    if (this.m_LandFrame == Time.frameCount)
      return;
    this.m_LandFrame = Time.frameCount;
    this.m_AnimatorMonitor.SetFall(false);
    if (!TimelineManager.LandLock)
    {
      this.LandEffect();
      this.m_AnimatorMonitor.SetFallLand(true);
    }
    else
      this.m_AnimatorMonitor.SetFallLand(false);
    this.m_Landed = true;
    this.PlayerAudio();
    if (!this.m_CharacterLocomotion.Grounded)
      return;
    this.StopAbility();
  }

  public override void Update() => base.Update();

  public override bool CanStopAbility() => this.m_Landed;

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    if (!this.m_CharacterLocomotion.Grounded && !snapAnimator)
      return;
    this.m_Landed = true;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (!TimelineManager.LandLock)
      this.m_AnimatorMonitor.SetFall(false);
    if (LevelManager.InCity)
      this.m_AnimatorMonitor.SetFall(false);
    if (this.m_characterObject is SelfObject characterObject)
      characterObject.UpdateCameraRunOrWalk();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorFallComplete", new Action(this.Land));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
  }

  private void LandEffect()
  {
    if (!(bool) (UnityEngine.Object) this.m_characterObject || !(bool) (UnityEngine.Object) this.m_characterObject.objectAsset)
      return;
    int fallEffectId = ((CharacterAsset) this.m_characterObject.objectAsset).fallEffectID;
    int fallEffectTimer = ((CharacterAsset) this.m_characterObject.objectAsset).fallEffectTimer;
    TPSData.PointType fallEffectPoint = ((CharacterAsset) this.m_characterObject.objectAsset).fallEffectPoint;
    bool fallEffectFollow = ((CharacterAsset) this.m_characterObject.objectAsset).fallEffectFollow;
    if (fallEffectId == 0)
      return;
    Vector3 pointPos = this.m_characterObject.GetPointPos(fallEffectPoint);
    GameObject pointObj = this.m_characterObject.GetPointObj(fallEffectPoint);
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = fallEffectId,
      Position = pointPos,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = fallEffectFollow,
      Parent = (GameObject) null,
      ForceFollowObject = pointObj,
      DurationTime = (float) fallEffectTimer / 1000f,
      OriginalCreator = (BeUnit) this.m_characterObject.beUnit,
      Scale = Vector3.one
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }
}
