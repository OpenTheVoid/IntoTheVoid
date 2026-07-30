// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Jump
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
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("Jump")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(1)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.False)]
public class Jump : Ability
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
  private ActiveInputEvent m_HoldInput;
  private ActiveInputEvent m_AirborneJumpInput;
  private RaycastHit m_RaycastResult;
  private bool m_ForceImmediateJump;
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
  private bool m_SlideJumpAvailable;
  private bool m_LastGroundedState;
  private bool m_LastSlideActive;
  [SerializeField]
  private bool m_DebugSlopeDoubleJump;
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

  private bool IsChargeJump => this.StartType == Ability.AbilityStartType.LongPress;

  public bool ForceImmediateJump
  {
    set => this.m_ForceImmediateJump = value;
  }

  public override float AbilityFloatData
  {
    get => this.m_Jumping ? this.m_CharacterLocomotion.LocalLocomotionVelocity.y : -1f;
  }

  public override int AbilityIntData => 0;

  public override void Awake()
  {
    this.m_DebugSlopeDoubleJump = false;
    this.m_SlideJumpAvailable = true;
    base.Awake();
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.m_GameObject);
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorJump", new Action(this.ApplyJumpForce));
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.OnRefreshBindBtn();
    this.m_VerticalVelocityStopThreshold = 1f / 1000f;
  }

  public void RegisterChargeInputEvent()
  {
    if (this.m_HoldInput != null)
      return;
    this.m_HoldInput = GenericObjectPool.Get<ActiveInputEvent>();
    this.m_HoldInput.Initialize(ActiveInputEvent.Type.LongPress, this.InputNames[0], nameof (Jump));
    this.m_Handler.RegisterInputEvent(this.m_HoldInput);
  }

  public void UnRegisterChargeInputEvent()
  {
    if (this.m_HoldInput == null)
      return;
    this.m_Handler.UnregisterInputEvent(this.m_HoldInput);
    GenericObjectPool.Return<ActiveInputEvent>(this.m_HoldInput);
    this.m_HoldInput = (ActiveInputEvent) null;
  }

  public override bool CanStartAbility()
  {
    if (this.BlockInputJump() || this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly))
      return false;
    if (this.IsChargeJump)
    {
      if (this.m_ChargeJumpCount <= 0)
      {
        this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
        return false;
      }
      --this.m_ChargeJumpCount;
      return true;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_Jump);
    if (!base.CanStartAbility())
      return false;
    Slide ability = this.m_CharacterLocomotion.GetAbility<Slide>();
    RaycastHit groundRaycastHit;
    if (this.m_DebugSlopeDoubleJump)
    {
      bool grounded = this.m_CharacterLocomotion.Grounded;
      bool flag = ability != null && ability.IsActive;
      double num1;
      if (grounded)
      {
        groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
        if ((UnityEngine.Object) groundRaycastHit.collider != (UnityEngine.Object) null)
        {
          Vector3 up = this.m_CharacterLocomotion.Up;
          groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
          Vector3 normal = groundRaycastHit.normal;
          num1 = (double) Vector3.Angle(up, normal);
          goto label_13;
        }
      }
      num1 = -1.0;
label_13:
      float num2 = (float) num1;
      Debug.LogFormat("[Jump.CanStart] grounded={0} slideActive={1} airborne={2} jumpApplied={3} slope={4:F1}", new object[5]
      {
        (object) grounded,
        (object) flag,
        (object) this.m_AirborneJumpCount,
        (object) this.m_JumpApplied,
        (object) num2
      });
    }
    if ((double) this.m_MinCeilingJumpHeight != -1.0 && this.m_CharacterLocomotion.SingleCast(this.m_CharacterLocomotion.Up * (this.m_MinCeilingJumpHeight + this.m_CharacterLocomotion.SkinWidth + this.m_CharacterLocomotion.ColliderSpacing), Vector3.zero, (int) this.m_CharacterLayerManager.SolidObjectLayers, ref this.m_RaycastResult))
      return false;
    if (this.m_CharacterLocomotion.Grounded)
    {
      bool flag = ability != null && ability.IsActive;
      if (flag && !this.m_LastSlideActive)
      {
        this.m_AirborneJumpCount = 0;
        this.m_JumpApplied = false;
        this.m_SlideJumpAvailable = true;
        if (this.m_DebugSlopeDoubleJump)
          Debug.Log((object) "[Jump.CanStart] slide toggled on while grounded: enable slide jump once");
      }
      this.m_LastSlideActive = flag;
      if (ability != null && ability.IsActive)
      {
        if (!this.m_SlideJumpAvailable)
        {
          if (this.m_DebugSlopeDoubleJump)
            Debug.Log((object) "[Jump.CanStart] reject: Slide active but no slide jump available");
          return false;
        }
        if (this.m_DebugSlopeDoubleJump)
          Debug.Log((object) "[Jump.CanStart] allow: Slide repeated jump path");
        this.m_JumpApplied = true;
        return true;
      }
      if (this.m_PreventSlopeLimitJump)
      {
        Vector3 up = this.m_CharacterLocomotion.Up;
        groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
        Vector3 normal = groundRaycastHit.normal;
        float num = Vector3.Angle(up, normal);
        groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
        int layer = groundRaycastHit.collider.gameObject.layer;
        if (layer == LayerManager.Wall || layer == LayerManager.MovingPlatform || layer == LayerManager.AirWall)
        {
          if ((double) num > (double) this.m_CharacterLocomotion.SlopeLimit)
          {
            if (this.m_DebugSlopeDoubleJump)
              Debug.LogFormat("[Jump.CanStart] reject: slope>{0} layer={1} slope={2:F1}", new object[3]
              {
                (object) this.m_CharacterLocomotion.SlopeLimit,
                (object) layer,
                (object) num
              });
            return false;
          }
        }
        else if ((double) num > (double) this.m_CharacterLocomotion.JumpSlopeLimit)
        {
          if (this.m_DebugSlopeDoubleJump)
            Debug.LogFormat("[Jump.CanStart] reject: jumpSlopeLimit>{0} layer={1} slope={2:F1}", new object[3]
            {
              (object) this.m_CharacterLocomotion.JumpSlopeLimit,
              (object) layer,
              (object) num
            });
          return false;
        }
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

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    if (this.IsChargeJump)
    {
      if (!this.m_CharacterLocomotion.Grounded && this.m_ButtonUp[0])
      {
        this.UnRegisterChargeInputEvent();
        this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
        return false;
      }
      if (this.m_HoldInput == null)
        this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
    }
    return base.CanInputStartAbility(playerInput);
  }

  protected override void AbilityStarted()
  {
    if (this.IsChargeJump)
    {
      if (this.m_CharacterLocomotion.Grounded)
        return;
      this.StopAbility();
      this.m_characterObject.beUnit.TryStartSkillAbility(SkillIndex.Skill_ChargeJump);
      this.UnRegisterChargeInputEvent();
    }
    else
    {
      QuestEvent.Jump();
      this.SetCameraPositionSmoothing();
      if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnBeginJump");
      this.m_ApplyHoldForce = false;
      this.m_HoldForce = 0.0f;
      this.m_ForceDamping = 0.0f;
      if (this.m_JumpApplied)
      {
        if ((double) Time.time - (double) this.m_JumpTime > (double) this.m_AirJumpCD)
        {
          Timing.KillCoroutines(this.airJumpDelayTimer);
          this.OnAirborneJump();
        }
        else
        {
          float delay = this.m_JumpTime + this.m_AirJumpCD - Time.time;
          Timing.KillCoroutines(this.airJumpDelayTimer);
          this.airJumpDelayTimer = Timing.CallDelayed(delay, new Action(this.OnAirborneJump));
        }
      }
      else if (this.m_CharacterLocomotion.Grounded)
      {
        if (!this.m_JumpEvent.WaitForAnimationEvent || this.m_ForceImmediateJump)
          SchedulerBase.ScheduleFixed(this.m_ForceImmediateJump ? 0.0f : this.m_JumpEvent.Duration, new Action(this.ApplyJumpForce));
      }
      else if (this.m_characterObject.beUnit.DoubleJumpSkill)
      {
        ++this.m_AirborneJumpCount;
        this.m_JumpTime = Time.time;
        this.m_characterObject.beUnit.TryStartSkillAbility(SkillIndex.Skill_DoubleJump);
        this.m_AnimatorMonitor.SetFall(false);
        this.m_AnimatorMonitor.SetJump(true, this.m_AirborneJumpCount);
        if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnBeginRepeatedJump");
      }
      else
      {
        ++this.m_AirborneJumpCount;
        this.ApplyJumpForce(1);
      }
      if ((double) this.m_ForceHold > 0.0)
      {
        if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null && this.InputIndex != -1)
        {
          this.m_HoldInput = GenericObjectPool.Get<ActiveInputEvent>();
          this.m_HoldInput.Initialize(ActiveInputEvent.Type.ButtonUp, this.InputNames[this.InputIndex], "OnJumpAbilityReleaseHold");
          this.m_Handler.RegisterInputEvent(this.m_HoldInput);
        }
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnJumpAbilityReleaseHold", new Action(this.OnReleaseHold));
      }
      if (!this.m_AirborneJumpRegistered)
      {
        if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null && this.InputIndex != -1)
        {
          this.m_AirborneJumpInput = GenericObjectPool.Get<ActiveInputEvent>();
          this.m_AirborneJumpInput.Initialize(ActiveInputEvent.Type.ButtonDown, this.InputNames[this.InputIndex], "OnJumpAbilityAirborneJump");
          this.m_Handler.RegisterInputEvent(this.m_AirborneJumpInput);
        }
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnJumpAbilityAirborneJump", new Action(this.OnPerformAirborneJump));
        this.m_AirborneJumpRegistered = true;
      }
      this.m_ForceImmediateJump = false;
      base.AbilityStarted();
      if (!(this.m_characterObject is SelfObject characterObject))
        return;
      characterObject.UpdateCameraRunJumpOrWalkJump();
    }
  }

  private void OnGrounded(bool grounded)
  {
    if (this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly))
      return;
    Slide ability = this.m_CharacterLocomotion.GetAbility<Slide>();
    bool flag = ability != null && ability.IsActive;
    if (this.m_DebugSlopeDoubleJump)
      Debug.LogFormat("[Jump.OnGrounded] grounded={0} slideActive={1} lastGrounded={2}", new object[3]
      {
        (object) grounded,
        (object) flag,
        (object) this.m_LastGroundedState
      });
    if (grounded && !this.m_LastGroundedState)
    {
      this.m_AirborneJumpCount = 0;
      this.m_InAirTime = -1f;
      this.m_JumpApplied = false;
      this.m_SlideJumpAvailable = true;
      if (this.m_DebugSlopeDoubleJump)
        Debug.Log((object) "[Jump.OnGrounded] reset counters and enable slide jump once");
    }
    if (grounded & flag && !this.m_LastSlideActive)
    {
      this.m_AirborneJumpCount = 0;
      this.m_JumpApplied = false;
      this.m_SlideJumpAvailable = true;
      if (this.m_DebugSlopeDoubleJump)
        Debug.Log((object) "[Jump.OnGrounded] slide toggled on while grounded: enable slide jump once");
    }
    if (grounded)
    {
      if (!flag)
      {
        if (this.IsActive)
          this.StopAbility(true);
        if (this.IsChargeJump)
        {
          this.RegisterChargeInputEvent();
          this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
          this.m_ChargeJumpCount = 1;
        }
        this.m_LandTime = Time.time + Time.deltaTime;
        if (this.m_AirborneJumpInput != null)
        {
          this.m_Handler.UnregisterInputEvent(this.m_AirborneJumpInput);
          GenericObjectPool.Return<ActiveInputEvent>(this.m_AirborneJumpInput);
          this.m_AirborneJumpInput = (ActiveInputEvent) null;
        }
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnJumpAbilityAirborneJump", new Action(this.OnPerformAirborneJump));
        this.m_AirborneJumpRegistered = false;
        this.m_AnimatorMonitor.SetFly(false);
        this.m_AnimatorMonitor.SetJump(false);
        this.ResetCameraPositionSmoothing();
      }
    }
    else if (!this.IsActive)
      this.m_InAirTime = Time.time;
    this.m_LastGroundedState = grounded;
    this.m_LastSlideActive = flag;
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

  private void ApplyJumpForce() => this.ApplyJumpForce(0);

  private void ApplyJumpForce(int index = 0)
  {
    if (!this.IsActive || this.m_JumpApplied || this.m_characterObject.beUnit == null)
      return;
    if ((UnityEngine.Object) this.m_JumpSurfaceImpact != (UnityEngine.Object) null)
      Opsive.UltimateCharacterController.SurfaceSystem.SurfaceManager.SpawnEffect(this.m_CharacterLocomotion.GroundRaycastHit, this.m_JumpSurfaceImpact, this.m_CharacterLocomotion.GravityDirection, this.m_CharacterLocomotion.TimeScale, this.m_GameObject);
    this.m_JumpApplied = true;
    this.m_JumpTime = Time.time;
    float force1 = this.m_Force;
    float num = (double) this.m_CharacterLocomotion.InputVector.y >= 0.0 ? force1 * Mathf.Lerp(1f, this.m_SidewaysForceMultiplier, Mathf.Abs(this.m_CharacterLocomotion.InputVector.x) - Mathf.Abs(this.m_CharacterLocomotion.InputVector.y)) : force1 * Mathf.Lerp(1f, this.m_BackwardsForceMultiplier, Mathf.Abs(this.m_CharacterLocomotion.InputVector.y));
    this.m_CharacterLocomotion.TryStopAbility((Ability) this.m_CharacterLocomotion.GetAbility<Fall>());
    this.m_AnimatorMonitor.SetJump(true, this.m_AirborneJumpCount);
    if (index == 0)
    {
      this.JumpVFX();
    }
    else
    {
      this.m_CharacterLocomotion.GravityAmount = 0.0f;
      this.AirJumpVFX();
    }
    Vector3 force2 = this.m_CharacterLocomotion.Up * num;
    this.AllowPositionalInput = !this.m_FixedInputJumpType;
    this.AllowRotationalInput = !this.m_FixedInputJumpType;
    if (this.m_FixedInputJumpType)
      force2 = num * MathUtility.TransformDirection(new Vector3(this.m_CharacterLocomotion.InputVector.x, 1f, this.m_CharacterLocomotion.InputVector.y), this.m_Transform.rotation);
    this.AddForce(force2, this.m_Frames, false, false);
  }

  private void OnAirborneJump()
  {
    if (this.m_characterObject.beUnit == null)
      return;
    if (this.m_characterObject.beUnit.HasState(StateFlag.BlockInputJumpApplied))
    {
      if (!this.m_DebugSlopeDoubleJump)
        return;
      Debug.Log((object) "[Jump.OnAirborneJump] reject: BlockInputJumpApplied");
    }
    else if (this.m_MaxAirborneJumpCount != -1 && this.m_AirborneJumpCount >= this.m_MaxAirborneJumpCount)
    {
      if (!this.m_DebugSlopeDoubleJump)
        return;
      Debug.LogFormat("[Jump.OnAirborneJump] reject: max count reached {0}", new object[1]
      {
        (object) this.m_MaxAirborneJumpCount
      });
    }
    else
    {
      Slide ability = this.m_CharacterLocomotion.GetAbility<Slide>();
      if (ability != null && ability.IsActive && !this.m_SlideJumpAvailable)
      {
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnAirborneJump] reject: Slide active but no slide jump available");
      }
      else if (this.m_characterObject.beUnit.DoubleJumpSkill)
      {
        ++this.m_AirborneJumpCount;
        this.m_JumpTime = Time.time;
        this.m_characterObject.beUnit.TryStartSkillAbility(SkillIndex.Skill_DoubleJump);
        this.m_AnimatorMonitor.SetFall(false);
        this.m_AnimatorMonitor.SetJump(true, this.m_AirborneJumpCount);
        if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnBeginRepeatedJump");
        this.m_SlideJumpAvailable = false;
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.LogFormat("[Jump.OnAirborneJump] perform double jump skill, airborneCount={0}", new object[1]
        {
          (object) this.m_AirborneJumpCount
        });
      }
      else
      {
        this.m_CharacterLocomotion.GravityAmount = 0.0f;
        this.AddForce(this.m_CharacterLocomotion.Up * this.m_AirborneJumpForce - this.m_CharacterLocomotion.ExternalForce, this.m_AirborneJumpFrames, false, false);
        if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnBeginRepeatedJump");
        ++this.m_AirborneJumpCount;
        this.m_JumpTime = Time.time;
        this.m_AirborneJumpApplied = true;
        this.m_AnimatorMonitor.SetFall(false);
        this.m_AnimatorMonitor.SetJump(true, this.m_AirborneJumpCount);
        this.AirJumpVFX();
        if (ability != null && ability.IsActive)
          this.m_SlideJumpAvailable = false;
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.LogFormat("[Jump.OnAirborneJump] perform airborne jump, airborneCount={0}", new object[1]
        {
          (object) this.m_AirborneJumpCount
        });
      }
    }
  }

  private void EnsureAirborne()
  {
    if (!this.m_CharacterLocomotion.Grounded)
      return;
    this.StopAbility(true);
  }

  private void OnReleaseHold() => this.m_ApplyHoldForce = false;

  private void OnPerformAirborneJump()
  {
    if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnRepeatedJump");
    if (this.IsActive)
    {
      Slide ability = this.m_CharacterLocomotion.GetAbility<Slide>();
      if (ability != null && ability.IsActive && !this.m_SlideJumpAvailable)
      {
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnPerformAirborneJump] reject: Slide active but no slide jump available");
      }
      else if ((double) Time.time - (double) this.m_JumpTime > (double) this.m_AirJumpCD)
      {
        Timing.KillCoroutines(this.airJumpDelayTimer);
        this.OnAirborneJump();
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnPerformAirborneJump] trigger OnAirborneJump immediately");
      }
      else
      {
        float delay = this.m_JumpTime + this.m_AirJumpCD - Time.time;
        Timing.KillCoroutines(this.airJumpDelayTimer);
        this.airJumpDelayTimer = Timing.CallDelayed(delay, new Action(this.OnAirborneJump));
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.LogFormat("[Jump.OnPerformAirborneJump] schedule OnAirborneJump delay={0:F3}", new object[1]
        {
          (object) delay
        });
      }
    }
    else
    {
      Slide ability = this.m_CharacterLocomotion.GetAbility<Slide>();
      if (ability != null && ability.IsActive && !this.m_SlideJumpAvailable)
      {
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnPerformAirborneJump] reject: Slide active but no slide jump available (inactive)");
      }
      else if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null && this.m_characterObject.beUnit != null)
      {
        if (this.m_characterObject.beUnit.DoubleJumpSkill)
          return;
        this.StartAbility();
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnPerformAirborneJump] start ability from inactive");
      }
      else
      {
        this.StartAbility();
        if (!this.m_DebugSlopeDoubleJump)
          return;
        Debug.Log((object) "[Jump.OnPerformAirborneJump] start ability from inactive (no beUnit)");
      }
    }
  }

  public override void UpdatePosition()
  {
    if (!this.m_Jumping)
    {
      if (!this.m_JumpApplied)
        return;
      this.m_Jumping = true;
    }
    else
    {
      if (this.m_AirborneJumpApplied)
        this.m_AirborneJumpApplied = false;
      float num1 = 0.0f;
      float num2 = this.m_CharacterLocomotion.TimeScaleSquared * Time.timeScale * TimeUtility.FramerateDeltaTime;
      if ((double) this.m_ForceDamping > 0.0)
      {
        Vector3 localExternalForce = this.m_CharacterLocomotion.LocalExternalForce;
        num1 = localExternalForce.y / (float) (1.0 + (double) this.m_ForceDamping * (double) num2) - localExternalForce.y;
      }
      if ((double) this.m_ForceHold > 0.0 && this.m_ApplyHoldForce)
      {
        this.m_HoldForce += this.m_ForceHold * num2;
        this.m_HoldForce /= (float) (1.0 + (double) this.m_ForceDampingHold * (double) num2);
        num1 += this.m_HoldForce;
      }
      if ((double) num1 == 0.0)
        return;
      this.AddForce(this.m_CharacterLocomotion.Up * num1, 1, false, true);
    }
  }

  public override bool CanStopAbility()
  {
    return this.IsChargeJump || this.m_Jumping && (double) this.m_CharacterLocomotion.LocalLocomotionVelocity.y <= (double) this.m_VerticalVelocityStopThreshold && !this.m_AirborneJumpApplied;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_JumpApplied = this.m_Jumping = false;
    this.m_ChargeJumpCount = 1;
    this.m_PlayerInput.ClearButtonDownTime(this.InputNames[0]);
    if (this.m_HoldInput != null)
    {
      this.m_Handler.UnregisterInputEvent(this.m_HoldInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_HoldInput);
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnJumpAbilityReleaseHold", new Action(this.OnReleaseHold));
    if (this.m_AirborneJumpInput != null)
    {
      this.m_Handler.UnregisterInputEvent(this.m_AirborneJumpInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_AirborneJumpInput);
      this.m_AirborneJumpInput = (ActiveInputEvent) null;
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnJumpAbilityAirborneJump", new Action(this.OnPerformAirborneJump));
    this.m_AirborneJumpRegistered = false;
    this.m_AnimatorMonitor.SetFly(false);
    this.m_AnimatorMonitor.SetJump(false);
    this.ResetCameraPositionSmoothing();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is HeightChange;
  }

  public override void Update()
  {
    this.UpdateCameraPositionSmoothing();
    base.Update();
  }

  private void SetCameraPositionSmoothing()
  {
    ThirdPerson activeViewType = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    if (activeViewType == null)
      return;
    this._originPositionSmoothing = activeViewType.PositionSmoothing;
    activeViewType.PositionSmoothing = this.CameraPosSmoothingInAir;
  }

  private void UpdateCameraPositionSmoothing()
  {
    ThirdPerson activeViewType = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    if (activeViewType == null)
      return;
    activeViewType.PositionSmoothing = math.max(0.0f, activeViewType.PositionSmoothing - this.CameraPosSmoothingDampingInAir);
  }

  private void ResetCameraPositionSmoothing()
  {
    ThirdPerson activeViewType = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    if (activeViewType == null)
      return;
    activeViewType.PositionSmoothing = this._originPositionSmoothing;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorJump", new Action(this.ApplyJumpForce));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  private void JumpVFX()
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || this.m_characterObject.beUnit == null)
      return;
    CharacterAsset objectAsset = (CharacterAsset) this.m_characterObject.objectAsset;
    int num = 61250006;
    Singleton<TPS.RunTime.AudioManager>.instance.PlayBeUnitVoice(!LevelManager.InCity ? num : (objectAsset.playCitySE ? 61250442 : num), this.m_characterObject.beUnit.ExcelID, this.m_characterObject.gameObject);
    int jumpEffectId = ((CharacterAsset) this.m_characterObject.objectAsset).jumpEffectID;
    int jumpEffectTimer = ((CharacterAsset) this.m_characterObject.objectAsset).jumpEffectTimer;
    TPSData.PointType jumpEffectPoint = ((CharacterAsset) this.m_characterObject.objectAsset).jumpEffectPoint;
    bool jumpEffectFollow = ((CharacterAsset) this.m_characterObject.objectAsset).jumpEffectFollow;
    Vector3 pointPos = this.m_characterObject.GetPointPos(jumpEffectPoint);
    GameObject pointObj = this.m_characterObject.GetPointObj(jumpEffectPoint);
    if (jumpEffectId == 0)
      return;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = jumpEffectId,
      Position = pointPos,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = jumpEffectFollow,
      FollowRotation = jumpEffectFollow,
      Parent = (GameObject) null,
      ForceFollowObject = pointObj,
      DurationTime = (float) jumpEffectTimer / 1000f,
      OriginalCreator = (BeUnit) this.m_characterObject.beUnit,
      Scale = Vector3.one
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private void AirJumpVFX()
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || this.m_characterObject.beUnit == null)
      return;
    Singleton<TPS.RunTime.AudioManager>.instance.PlayBeUnitVoice(LevelManager.InCity ? 61250107 : 61250107, this.m_characterObject.beUnit.ExcelID, this.m_characterObject.gameObject);
    int airJumpEffectId = ((CharacterAsset) this.m_characterObject.objectAsset).airJumpEffectID;
    int airJumpEffectTimer = ((CharacterAsset) this.m_characterObject.objectAsset).airJumpEffectTimer;
    TPSData.PointType airJumpEffectPoint = ((CharacterAsset) this.m_characterObject.objectAsset).airJumpEffectPoint;
    bool jumpEffectFollow = ((CharacterAsset) this.m_characterObject.objectAsset).airJumpEffectFollow;
    if (airJumpEffectId == 0)
      return;
    Vector3 pointPos = this.m_characterObject.GetPointPos(airJumpEffectPoint);
    GameObject pointObj = this.m_characterObject.GetPointObj(airJumpEffectPoint);
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = airJumpEffectId,
      Position = pointPos,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = jumpEffectFollow,
      Parent = (GameObject) null,
      ForceFollowObject = pointObj,
      DurationTime = (float) airJumpEffectTimer / 1000f,
      OriginalCreator = (BeUnit) this.m_characterObject.beUnit,
      Scale = Vector3.one
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private void OnRefreshBindBtn() => this.RefreshBindBtn(SkillConfig.CustomKeyboardType.Jump);
}
