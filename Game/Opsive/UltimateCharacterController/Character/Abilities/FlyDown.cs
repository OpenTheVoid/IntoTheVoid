// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.FlyDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("FlyDown")]
[DefaultStartType(Ability.AbilityStartType.ButtonDownContinuous)]
[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(1)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.False)]
public class FlyDown : Ability
{
  [Tooltip("Prevents the jump ability from starting if there is an object above the character within the specified distance. Set to -1 to disable.")]
  [SerializeField]
  protected float m_MinCeilingJumpHeight = 0.05f;
  [Tooltip("The amount of time after the character is airborne that the character can still jump. Also known as coyote time. Set to -1 to allow for the character to jump at any time after being airborne.")]
  [SerializeField]
  protected float m_GroundedGracePeriod = 0.05f;
  [Tooltip("Should the jump be prevented when the character is on a slope greater than the slope limit?")]
  [FormerlySerializedAs("m_PrevntSlopeLimitJump")]
  [SerializeField]
  protected bool m_PreventSlopeLimitJump = true;
  [Tooltip("The amount of force that should be applied when the character jumps.")]
  [SerializeField]
  protected float m_Force = 0.22f;
  [Tooltip("A multiplier applied to the force while moving sideways.")]
  [SerializeField]
  protected float m_SidewaysForceMultiplier = 0.8f;
  [Tooltip("A multiplier applied to the force while moving backwards.")]
  [SerializeField]
  protected float m_BackwardsForceMultiplier = 0.7f;
  [Tooltip("The number of frames that the force is applied in.")]
  [SerializeField]
  protected int m_Frames = 1;
  [Tooltip("Determines how quickly the jump force wears off.")]
  [SerializeField]
  protected float m_ForceDamping = 0.08f;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorJump animation event or wait for the specified duration before applying the jump force.")]
  [SerializeField]
  protected AnimationEventTrigger m_JumpEvent = new AnimationEventTrigger(true, 0.0f);
  [Tooltip("The Surface Impact triggered when the character jumps.")]
  [SerializeField]
  protected SurfaceImpact m_JumpSurfaceImpact;
  [Tooltip("The amount of force to add per frame if the jump button is being held down continuously. This is a common feature for providing increased jump control in platform games.")]
  [SerializeField]
  protected float m_ForceHold = 3f / 1000f;
  [Tooltip("Determines how quickly the jump hold force wears off.")]
  [SerializeField]
  protected float m_ForceDampingHold = 0.5f;
  [Tooltip("Specifies the number of times the character can perform a airborne jump (double jump, triple jump, etc). Set to -1 to allow an infinite number of airborne jumps.")]
  [SerializeField]
  protected int m_MaxAirborneJumpCount;
  [Tooltip("The amount of force that applied when the character performs an airborne jump.")]
  [SerializeField]
  protected float m_AirborneJumpForce = 0.6f;
  [Tooltip("The number of frames that the repeated jump force is applied in.")]
  [SerializeField]
  protected int m_AirborneJumpFrames = 10;
  [Tooltip("Contains an array of AudioClips toat can be played when a repeated jump occurs.")]
  [SerializeField]
  protected AudioClipSet m_AirborneJumpAudioClipSet = new AudioClipSet();
  [Tooltip("A vertical velocity value below the specified amount will stop the ability.")]
  [SerializeField]
  protected float m_VerticalVelocityStopThreshold = -1f / 1000f;
  private CoroutineHandle airJumpDelayTimer;
  [Tooltip("固定输入跳跃模式")]
  private bool m_FixedInputJumpType;
  [Tooltip("二段跳cd")]
  private float m_AirJumpCD = 0.2f;
  public float m_CameraPosSmoothingInAir;
  public float m_CameraPosSmoothingDampingInAir;
  private UltimateCharacterLocomotionHandler m_Handler;
  private ActiveInputEvent m_FlyDown;
  private ActiveInputEvent m_FlyDownInput;
  private ActiveInputEvent m_AirborneJumpInput;
  private RaycastHit m_RaycastResult;
  private bool m_JumpApplied;
  private bool m_Jumping;
  private bool m_ApplyHoldForce;
  private float m_HoldForce;
  private int m_AirborneJumpCount;
  private int m_ChargeJumpCount = 1;
  private bool m_AirborneJumpApplied;
  private float m_JumpTime = -1f;
  private float m_LandTime = -1f;
  private float m_InAirTime = -1f;
  private bool m_AirborneJumpRegistered;
  private float _originPositionSmoothing;
  private PlayerInput m_PlayerInput;

  public float AirJumpCD
  {
    get => this.m_AirJumpCD;
    set => this.m_AirJumpCD = value / 1000f;
  }

  public bool FixedInputJumpType
  {
    get => this.m_FixedInputJumpType;
    set => this.m_FixedInputJumpType = value;
  }

  public float MinCeilingJumpHeight
  {
    get => this.m_MinCeilingJumpHeight;
    set => this.m_MinCeilingJumpHeight = value;
  }

  public float GroundedGracePeriod
  {
    get => this.m_GroundedGracePeriod;
    set => this.m_GroundedGracePeriod = value;
  }

  public bool PrevntSlopeLimitJump
  {
    get => this.m_PreventSlopeLimitJump;
    set => this.m_PreventSlopeLimitJump = value;
  }

  public float Force
  {
    get => this.m_Force;
    set => this.m_Force = value;
  }

  public float SidewaysForceMultiplier
  {
    get => this.m_SidewaysForceMultiplier;
    set => this.m_SidewaysForceMultiplier = value;
  }

  public float BackwardsForceMultiplier
  {
    get => this.m_BackwardsForceMultiplier;
    set => this.m_BackwardsForceMultiplier = value;
  }

  public int Frames
  {
    get => this.m_Frames;
    set => this.m_Frames = value;
  }

  public float ForceDamping
  {
    get => this.m_ForceDamping;
    set => this.m_ForceDamping = value;
  }

  public AnimationEventTrigger JumpEvent
  {
    get => this.m_JumpEvent;
    set => this.m_JumpEvent = value;
  }

  public SurfaceImpact JumpSurfaceImpact
  {
    get => this.m_JumpSurfaceImpact;
    set => this.m_JumpSurfaceImpact = value;
  }

  public float ForceHold
  {
    get => this.m_ForceHold;
    set => this.m_ForceHold = value;
  }

  public float ForceDampingHold
  {
    get => this.m_ForceDampingHold;
    set => this.m_ForceDampingHold = value;
  }

  public int MaxAirborneJumpCount
  {
    get => this.m_MaxAirborneJumpCount;
    set => this.m_MaxAirborneJumpCount = value;
  }

  public float AirborneJumpForce
  {
    get => this.m_AirborneJumpForce;
    set => this.m_AirborneJumpForce = value;
  }

  public float CameraPosSmoothingInAir
  {
    get => this.m_CameraPosSmoothingInAir;
    set => this.m_CameraPosSmoothingInAir = value;
  }

  public float CameraPosSmoothingDampingInAir
  {
    get => this.m_CameraPosSmoothingDampingInAir;
    set => this.m_CameraPosSmoothingDampingInAir = value;
  }

  public int AirborneJumpFrames
  {
    get => this.m_AirborneJumpFrames;
    set => this.m_AirborneJumpFrames = value;
  }

  public AudioClipSet AirborneJumpAudioClipSet
  {
    get => this.m_AirborneJumpAudioClipSet;
    set => this.m_AirborneJumpAudioClipSet = value;
  }

  public float VerticalVelocityStopThreshold
  {
    get => this.m_VerticalVelocityStopThreshold;
    set => this.m_VerticalVelocityStopThreshold = value;
  }

  public override bool IsConcurrent => true;

  public override float AbilityFloatData
  {
    get => this.m_Jumping ? this.m_CharacterLocomotion.LocalLocomotionVelocity.y : -1f;
  }

  public override int AbilityIntData => 0;

  public override void Initialize(GameObject gameObject) => base.Initialize(gameObject);

  public override void Awake()
  {
    base.Awake();
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.m_GameObject);
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.m_VerticalVelocityStopThreshold = 1f / 1000f;
    this.OnRefreshBindBtn();
  }

  public void RegisterChargeInputEvent()
  {
    if (this.m_FlyDown != null)
      return;
    this.m_FlyDown = GenericObjectPool.Get<ActiveInputEvent>();
    this.m_FlyDown.Initialize(ActiveInputEvent.Type.LongPress, nameof (FlyDown), nameof (FlyDown));
    this.m_Handler.RegisterInputEvent(this.m_FlyDown);
  }

  public void UnRegisterChargeInputEvent()
  {
    if (this.m_FlyDown == null)
      return;
    this.m_Handler.UnregisterInputEvent(this.m_FlyDown);
    GenericObjectPool.Return<ActiveInputEvent>(this.m_FlyDown);
    this.m_FlyDown = (ActiveInputEvent) null;
  }

  public override bool CanStartAbility()
  {
    if (LevelManager.InCity || this.BlockInputJump())
      return false;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_Jump);
    if (!base.CanStartAbility() || (double) this.m_MinCeilingJumpHeight != -1.0 && this.m_CharacterLocomotion.SingleCast(-this.m_CharacterLocomotion.Up * (this.m_MinCeilingJumpHeight + this.m_CharacterLocomotion.SkinWidth * 0.01f + this.m_CharacterLocomotion.ColliderSpacing), Vector3.zero, (int) this.m_CharacterLayerManager.SolidObjectLayers, ref this.m_RaycastResult))
      return false;
    if (this.m_CharacterLocomotion.Grounded)
    {
      if (this.m_PreventSlopeLimitJump)
      {
        float num = Vector3.Angle(this.m_CharacterLocomotion.Up, this.m_CharacterLocomotion.GroundRaycastHit.normal);
        int layer = this.m_CharacterLocomotion.GroundRaycastHit.collider.gameObject.layer;
        if (layer == LayerManager.Wall || layer == LayerManager.MovingPlatform || layer == LayerManager.AirWall)
        {
          if ((double) num > (double) this.m_CharacterLocomotion.SlopeLimit)
            return false;
        }
        else if ((double) num > (double) this.m_CharacterLocomotion.JumpSlopeLimit)
          return false;
      }
    }
    else if (this.m_AirborneJumpCount != 0)
    {
      if (this.m_AirborneJumpCount < this.m_MaxAirborneJumpCount)
      {
        this.m_JumpApplied = true;
        return true;
      }
      if (!this.m_JumpApplied && (double) this.m_GroundedGracePeriod != -1.0 && (double) this.m_InAirTime + (double) this.m_GroundedGracePeriod <= (double) Time.time || this.m_AirborneJumpCount != -1 && this.m_AirborneJumpCount > this.m_MaxAirborneJumpCount)
        return false;
    }
    return true;
  }

  private bool BlockInputJump()
  {
    if (this.m_characterObject.beUnit == null)
      return false;
    return this.m_characterObject.beUnit.HasState(StateFlag.BlockInputJump) || this.m_characterObject.CharacterLocomotion.LockX;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is Fall || base.ShouldStopActiveAbility(activeAbility);
  }

  protected override void AbilityStarted()
  {
    this.m_ApplyHoldForce = false;
    this.m_HoldForce = 0.0f;
    this.m_ForceDamping = 0.0f;
    if ((double) this.m_ForceHold > 0.0)
    {
      if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null && this.InputIndex != -1)
      {
        this.m_FlyDown = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_FlyDown.Initialize(ActiveInputEvent.Type.ButtonUp, nameof (FlyDown), "OnJumpAbilityReleaseHold");
        this.m_Handler.RegisterInputEvent(this.m_FlyDown);
      }
      this.m_AnimatorMonitor.AddAnimatorStateExtended(AnimatorMonitor.AnimatorStateExtended.FlyDown);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnJumpAbilityReleaseHold", new Action(this.OnReleaseHold));
    }
    base.AbilityStarted();
  }

  public override void UpdateAnimator()
  {
    if (!this.m_Jumping)
      return;
    this.SetAbilityFloatDataParameter(this.m_CharacterLocomotion.LocalLocomotionVelocity.y);
  }

  public override void SetMovementParameter()
  {
    if (!this.m_Jumping)
      return;
    this.m_AnimatorMonitor.SetHorizontalMovementParameter(this.m_CharacterLocomotion.InputVector.x, this.m_CharacterLocomotion.TimeScale);
    this.m_AnimatorMonitor.SetForwardMovementParameter(this.m_CharacterLocomotion.InputVector.y, this.m_CharacterLocomotion.TimeScale);
  }

  private void OnReleaseHold() => this.m_ApplyHoldForce = false;

  public override void UpdatePosition()
  {
    if (this.m_CharacterLocomotion.Grounded)
      return;
    this.m_CharacterLocomotion.GravityAmount = 0.0f;
    this.m_CharacterLocomotion.AbilityMotor = new Vector3(this.m_CharacterLocomotion.AbilityMotor.x, -0.1f * this.GetMoveSpd(), this.m_CharacterLocomotion.AbilityMotor.z);
    base.UpdatePosition();
  }

  private float GetMoveSpd()
  {
    float attrValue = this.m_characterObject.beUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
    float moveSpd;
    if (LevelManager.InCity)
    {
      moveSpd = this.m_characterObject.beUnit.GetAttrValue(AttributeType.OutsideMoveSpd, AttributeStateType.Final, false);
    }
    else
    {
      if (this.m_AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
        attrValue *= 1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.FocusSpdChange, AttributeStateType.Final, false);
      moveSpd = !this.m_AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat) ? attrValue * (1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.RunSpdChange, AttributeStateType.Final, false)) : attrValue * (1f + this.m_characterObject.beUnit.GetAttrValue(AttributeType.MoveSpdChange, AttributeStateType.Final, false));
    }
    return moveSpd;
  }

  protected override void AbilityStopped(bool force)
  {
    this.m_CharacterLocomotion.AbilityMotor = Vector3.zero;
    base.AbilityStopped(force);
    this.m_JumpApplied = this.m_Jumping = false;
    this.m_ChargeJumpCount = 1;
    this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
    if (this.m_FlyDown != null)
    {
      this.m_Handler.UnregisterInputEvent(this.m_FlyDown);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_FlyDown);
    }
    this.m_AnimatorMonitor.RemoveAnimatorStateExtended(AnimatorMonitor.AnimatorStateExtended.FlyDown);
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnJumpAbilityReleaseHold", new Action(this.OnReleaseHold));
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is HeightChange || startingAbility is Jump;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    this.UnRegisterChargeInputEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  private void OnRefreshBindBtn() => this.RefreshBindBtn(SkillConfig.CustomKeyboardType.Slider);
}
