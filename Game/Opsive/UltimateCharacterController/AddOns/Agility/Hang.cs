// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Hang
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonToggle)]
[DefaultInputName("Action")]
[DefaultAbilityIndex(104)]
[DefaultAllowRotationalInput(false)]
[DefaultUseGravity(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultDetectHorizontalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultDetectVerticalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultCastOffset(0.0f, 0.0f, -0.4f)]
[DefaultEquippedSlots(0)]
[DefaultObjectDetection(DetectObjectAbilityBase.ObjectDetectionMode.Customcast)]
[DefaultUseLookDirection(false)]
[AddState("Airborne", "f3f2b8f35d3c59341b22755edb46ea3f")]
[AddState("Hang", "bc370e4702c161f43948d7bc20b7fa94")]
public class Hang : DetectObjectAbilityBase
{
  [Tooltip("Specifies which hang movements the character can perform.")]
  [HideInInspector]
  [SerializeField]
  protected Hang.AllowedMovement m_AllowedMovements = Hang.AllowedMovement.DropDown | Hang.AllowedMovement.TransferVertically | Hang.AllowedMovement.TransferHorizontal | Hang.AllowedMovement.PullUp | Hang.AllowedMovement.DropToStop;
  [Tooltip("The minimum offset from the character's pivot that the ability can perform a movement.")]
  [SerializeField]
  protected Vector3 m_MinimumStartOffset = new Vector3(0.6f, 2f, -0.4f);
  [Tooltip("The maximum offset from the character's pivot that the ability can perform a movement.")]
  [SerializeField]
  protected Vector3 m_MaximumStartOffset = new Vector3(2f, 3.5f, -0.4f);
  [Tooltip("The offset from the top of the character to the hang object.")]
  [SerializeField]
  protected Vector3 m_RelativeHangOffset = new Vector3(0.0f, -0.17f, -0.2f);
  [Tooltip("The speed that the character moves towards the starting position.")]
  [SerializeField]
  protected float m_StartMoveTowardsSpeed = 1f;
  [Tooltip("The character can shimmy when the vertical distance between the character and hang object is less than the specified amount.")]
  [SerializeField]
  protected float m_InPositionShimmyDistance = 0.1f;
  [Tooltip("The name of the state when the character is in hang position.")]
  [SerializeField]
  protected string m_InPositionStateName = "HangInPosition";
  [Tooltip("The name of the button that will transfer or pull the character up to the next hang state.")]
  [SerializeField]
  protected string m_MoveUpButtonName;
  [Tooltip("Specifies how sensitive the ability is when determining the next state. A value is 0 is the most sensitive while a value of 1 is the least.")]
  [SerializeField]
  [Range(0.0f, 1f)]
  protected float m_ChangeStateSensitivity = 0.01f;
  [Tooltip("Offset to detect hang objects when shimmying.")]
  [SerializeField]
  protected float m_ShimmyOffset = 0.5f;
  [Tooltip("Offset to apply to the hand position relative to the object hit at the hands position.")]
  [SerializeField]
  protected Vector3 m_HandIKOffset = new Vector3(0.0f, 0.0f, -0.02f);
  [Tooltip("The distance that should be checked to determine if the character can pull up without any obstructing objects.")]
  [SerializeField]
  protected float m_PullUpCastDistance = 0.5f;
  [Tooltip("Should the ability stop if the jump button is pressed?")]
  [SerializeField]
  protected bool m_StopHangOnJump = true;
  private UltimateCharacterLocomotionHandler m_Handler;
  private Jump m_Jump;
  private CharacterIKBase m_CharacterIK;
  private ActiveInputEvent m_JumpInput;
  private ActiveInputEvent m_MoveUpInput;
  private Hang.HangState m_HangState = Hang.HangState.None;
  private RaycastHit m_RaycastHit;
  private GameObject m_LastHangObject;
  private bool m_CanChangeVertically;
  private bool m_GroundedStart;
  private bool m_LedgeStrafeDropStart;
  private bool m_TryMoveUp;
  private Dictionary<CharacterIKBase.IKGoal, Vector3> m_IKPositionMap;
  private Dictionary<CharacterIKBase.IKGoal, Quaternion> m_IkRotationMap;

  public Hang.AllowedMovement AllowedMovements
  {
    get => this.m_AllowedMovements;
    set => this.m_AllowedMovements = value;
  }

  public Vector3 MinimumStartOffset
  {
    get => this.m_MinimumStartOffset;
    set => this.m_MinimumStartOffset = value;
  }

  public Vector3 MaximumStartOffset
  {
    get => this.m_MaximumStartOffset;
    set => this.m_MaximumStartOffset = value;
  }

  public float StartMoveTowardsSpeed
  {
    get => this.m_StartMoveTowardsSpeed;
    set => this.m_StartMoveTowardsSpeed = value;
  }

  public Vector3 RelativeHangOffset
  {
    get => this.m_RelativeHangOffset;
    set => this.m_RelativeHangOffset = value;
  }

  public float InPositionShimmyDistance
  {
    get => this.m_InPositionShimmyDistance;
    set => this.m_InPositionShimmyDistance = value;
  }

  public string InPositionStateName
  {
    get => this.m_InPositionStateName;
    set => this.m_InPositionStateName = value;
  }

  public string MoveUpButtonName
  {
    get => this.m_MoveUpButtonName;
    set => this.m_MoveUpButtonName = value;
  }

  public float ShimmyOffset
  {
    get => this.m_ShimmyOffset;
    set => this.m_ShimmyOffset = value;
  }

  public float ChangeStateSensitivity
  {
    get => this.m_ChangeStateSensitivity;
    set => this.m_ChangeStateSensitivity = value;
  }

  public Vector3 HandIKOffset
  {
    get => this.m_HandIKOffset;
    set => this.m_HandIKOffset = value;
  }

  public float PullUpCastDistance
  {
    get => this.m_PullUpCastDistance;
    set => this.m_PullUpCastDistance = value;
  }

  public bool StopHangOnJump
  {
    get => this.m_StopHangOnJump;
    set => this.m_StopHangOnJump = value;
  }

  public override bool IsConcurrent => this.m_HangState == Hang.HangState.MoveToStart;

  public override int AbilityIntData
  {
    get
    {
      return !this.m_GroundedStart && this.m_HangState == Hang.HangState.MoveToStart ? 2 : (int) this.m_HangState;
    }
  }

  public override float AbilityFloatData
  {
    get
    {
      return this.m_HangState == Hang.HangState.DropToStart ? (this.m_LedgeStrafeDropStart ? 1f : 0.0f) : this.m_CharacterLocomotion.LocalLocomotionVelocity.y;
    }
  }

  public override string AbilityMessageText
  {
    get => !this.m_LedgeStrafeDropStart ? base.AbilityMessageText : string.Empty;
  }

  public override void Awake()
  {
    base.Awake();
    if (this.m_ObjectDetection != DetectObjectAbilityBase.ObjectDetectionMode.Customcast)
    {
      Debug.LogError((object) "Error: The Hang ObjectDetectionMode should be set to Customcast.");
      this.Enabled = false;
    }
    else
    {
      this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
      this.m_CharacterIK = GameObjectExtensions.GetCachedComponent<CharacterIKBase>(this.m_GameObject);
      this.m_Jump = this.m_CharacterLocomotion.GetAbility<Jump>();
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorHangStartInPosition", new Action(this.OnHangStartInPosition));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorHangComplete", new Action(this.OnHangComplete));
    }
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    if ((UnityEngine.Object) (this.m_DetectedObject = this.DetermineNextHangObject(Hang.HangState.TransferUp, this.m_UseLookDirection ? this.m_LookSource.LookDirection(true) : this.m_Transform.forward, out this.m_RaycastResult)) != (UnityEngine.Object) null)
    {
      this.m_HangState = Hang.HangState.MoveToStart;
      return true;
    }
    if (!this.m_CharacterLocomotion.Grounded || (this.m_AllowedMovements & Hang.AllowedMovement.DropDown) == (Hang.AllowedMovement) 0 || !Physics.Raycast(this.m_Transform.TransformPoint(0.0f, -0.01f, this.m_CastDistance), -this.m_Transform.forward, out this.m_RaycastResult, this.m_CastDistance, (int) this.m_DetectLayers, QueryTriggerInteraction.Ignore))
      return false;
    GameObject gameObject = this.m_RaycastResult.collider.gameObject;
    if (!this.ValidateObject(gameObject, new RaycastHit?(this.m_RaycastResult)))
      return false;
    Vector3 normalized = Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized;
    if ((double) normalized.sqrMagnitude == 0.0)
      return false;
    Quaternion rotation = Quaternion.LookRotation(-normalized, this.m_CharacterLocomotion.Up);
    Vector3 vector3 = normalized * Mathf.Abs(this.m_CastOffset.z);
    if (!Physics.Raycast(this.m_RaycastResult.point + MathUtility.TransformDirection(Vector3.right * -this.m_ShimmyOffset, rotation) + vector3, -normalized, this.m_CastDistance, 1 << gameObject.layer, QueryTriggerInteraction.Ignore) || !Physics.Raycast(this.m_RaycastResult.point + MathUtility.TransformDirection(Vector3.right * this.m_ShimmyOffset, rotation) + vector3, -normalized, this.m_CastDistance, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
      return false;
    this.m_DetectedObject = this.m_RaycastResult.collider.gameObject;
    this.m_HangState = Hang.HangState.DropToStart;
    this.m_LedgeStrafeDropStart = this.m_CharacterLocomotion.IsAbilityTypeActive<LedgeStrafe>();
    return true;
  }

  private GameObject DetermineNextHangObject(
    Hang.HangState goalState,
    Vector3 castDirection,
    out RaycastHit raycastHit)
  {
    bool collisionLayerEnabled = this.m_CharacterLocomotion.CollisionLayerEnabled;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    Vector3 minimumStartOffset = this.m_MinimumStartOffset;
    Vector3 maximumStartOffset = this.m_MaximumStartOffset;
    Vector3 point1;
    Vector3 point2;
    if (goalState == Hang.HangState.TransferUp || goalState == Hang.HangState.TransferDown)
    {
      minimumStartOffset.x = maximumStartOffset.x = 0.0f;
      if (goalState == Hang.HangState.TransferDown)
      {
        minimumStartOffset.y = 0.0f;
        maximumStartOffset.y = this.m_CharacterLocomotion.Height;
      }
      point1 = this.m_Transform.TransformPoint(minimumStartOffset);
      point2 = this.m_Transform.TransformPoint(maximumStartOffset);
    }
    else
    {
      minimumStartOffset.y = maximumStartOffset.y = 0.0f;
      if (goalState == Hang.HangState.TransferLeft)
      {
        minimumStartOffset.x *= -1f;
        maximumStartOffset.x *= -1f;
      }
      Quaternion rotation = Quaternion.LookRotation(-Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized, this.m_CharacterLocomotion.Up);
      point1 = MathUtility.TransformPoint(this.m_RaycastResult.point, rotation, minimumStartOffset);
      point2 = MathUtility.TransformPoint(this.m_RaycastResult.point, rotation, maximumStartOffset);
    }
    int num = Physics.CapsuleCast(point1, point2, 0.01f, castDirection, out raycastHit, this.m_CastDistance, (int) this.m_DetectLayers, QueryTriggerInteraction.Ignore) ? 1 : 0;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(collisionLayerEnabled);
    if (num == 0)
      return (GameObject) null;
    GameObject gameObject = raycastHit.collider.gameObject;
    if (!this.ValidateObject(gameObject, new RaycastHit?(raycastHit)))
      return (GameObject) null;
    if ((UnityEngine.Object) this.m_LastHangObject == (UnityEngine.Object) gameObject)
      return (GameObject) null;
    Vector3 normalized = Vector3.ProjectOnPlane(raycastHit.normal, this.m_CharacterLocomotion.Up).normalized;
    Quaternion rotation1 = Quaternion.LookRotation(-normalized, this.m_CharacterLocomotion.Up);
    if (!Physics.Raycast(MathUtility.TransformPoint(raycastHit.point, rotation1, Vector3.up * 0.1f) - normalized * 0.1f, -this.m_Transform.up, out raycastHit, 0.11f, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
      return (GameObject) null;
    if ((UnityEngine.Object) raycastHit.collider.gameObject != (UnityEngine.Object) gameObject)
      return (GameObject) null;
    Vector3 point = raycastHit.point;
    Vector3 vector3 = normalized * Mathf.Abs(this.m_CastOffset.z);
    if (goalState == Hang.HangState.TransferUp || goalState == Hang.HangState.TransferDown)
    {
      if (!Physics.Raycast(point + MathUtility.TransformDirection(Vector3.right * -this.m_ShimmyOffset, rotation1) + vector3, -normalized, out raycastHit, this.m_CastDistance, 1 << gameObject.layer, QueryTriggerInteraction.Ignore) || (UnityEngine.Object) raycastHit.collider.gameObject != (UnityEngine.Object) gameObject)
        return (GameObject) null;
      if (!Physics.Raycast(point + MathUtility.TransformDirection(Vector3.right * this.m_ShimmyOffset, rotation1) + vector3, -normalized, out raycastHit, this.m_CastDistance, 1 << gameObject.layer, QueryTriggerInteraction.Ignore) || (UnityEngine.Object) raycastHit.collider.gameObject != (UnityEngine.Object) gameObject)
        return (GameObject) null;
    }
    raycastHit.point = point + normalized * 0.1f;
    raycastHit.normal = normalized;
    return gameObject;
  }

  public override MoveTowardsLocation[] GetMoveTowardsLocations()
  {
    if (this.m_HangState != Hang.HangState.DropToStart || this.m_LedgeStrafeDropStart)
      return base.GetMoveTowardsLocations();
    MoveTowardsLocation[] cachedComponents = GameObjectExtensions.GetCachedComponents<MoveTowardsLocation>(this.m_DetectedObject);
    if (cachedComponents != null)
    {
      for (int index = 0; index < cachedComponents.Length; ++index)
      {
        Quaternion rotation = Quaternion.LookRotation(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up);
        Vector3 vector3 = MathUtility.TransformPoint(this.m_RaycastResult.point, rotation, cachedComponents[index].StartOffset);
        cachedComponents[index].Offset = cachedComponents[index].transform.position - vector3;
        float y = MathUtility.InverseTransformQuaternion(cachedComponents[index].transform.rotation, rotation).eulerAngles.y;
        cachedComponents[index].YawOffset = MathUtility.ClampAngle(y + cachedComponents[index].StartYawOffset);
      }
    }
    return cachedComponents;
  }

  protected override void AbilityStarted()
  {
    this.m_LastHangObject = this.m_DetectedObject;
    this.m_GroundedStart = this.m_CharacterLocomotion.Grounded;
    this.m_CanChangeVertically = false;
    this.m_CharacterLocomotion.GravityAmount = 0.0f;
    if (this.m_HangState == Hang.HangState.MoveToStart)
    {
      if (this.m_CharacterLocomotion.Grounded)
      {
        if (this.m_Jump == null)
        {
          Debug.LogError((object) "Error: The jump ability must be added in order for the character to be able to start hanging while on the ground.");
          this.m_HangState = Hang.HangState.None;
          this.StopAbility();
          return;
        }
        this.m_CharacterLocomotion.TryStartAbility((Ability) this.m_Jump);
      }
      if (!string.IsNullOrEmpty(this.m_InPositionStateName))
        StateManager.SetState(this.m_GameObject, this.m_InPositionStateName, true);
    }
    else if (this.m_HangState == Hang.HangState.DropToStart)
      this.m_CharacterLocomotion.ForceRootMotionRotation = true;
    if (this.m_StopHangOnJump && (UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null && this.m_Jump != null && this.m_Jump.InputNames.Length != 0 && this.m_Jump.StartType == Ability.AbilityStartType.ButtonDown)
    {
      if (!string.IsNullOrEmpty(this.m_MoveUpButtonName) && this.m_Jump.InputNames[0] == this.m_MoveUpButtonName)
      {
        Debug.LogWarning((object) "Warning: The Move Up Button Name is the same as the Jump Input Name with the Hang ability stopping when the character jumps. Stop Hang On Jump will be disabled to prevent conflicts.");
        this.m_StopHangOnJump = false;
      }
      else
      {
        this.m_JumpInput = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_JumpInput.Initialize(ActiveInputEvent.Type.ButtonDown, this.m_Jump.InputNames[0], "OnAnimatorHangComplete");
        this.m_Handler.RegisterInputEvent(this.m_JumpInput);
      }
    }
    if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.m_MoveUpButtonName))
    {
      this.m_MoveUpInput = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_MoveUpInput.Initialize(ActiveInputEvent.Type.ButtonDown, this.m_MoveUpButtonName, "OnHangMoveUp");
      this.m_Handler.RegisterInputEvent(this.m_MoveUpInput);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnHangMoveUp", new Action(this.OnTryMoveUp));
    }
    if ((UnityEngine.Object) this.m_CharacterIK != (UnityEngine.Object) null)
    {
      this.m_CharacterIK.OnUpdateIKPosition += new Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3>(this.OnUpdateIKPosition);
      this.m_CharacterIK.OnUpdateIKRotation += new Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion>(this.OnUpdateIKRotation);
      this.m_IKPositionMap = new Dictionary<CharacterIKBase.IKGoal, Vector3>();
      this.m_IkRotationMap = new Dictionary<CharacterIKBase.IKGoal, Quaternion>();
    }
    base.AbilityStarted();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", true);
    if (this.m_HangState != Hang.HangState.MoveToStart || this.m_Jump == null || !this.m_Jump.IsActive)
      return;
    this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = true;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility) => startingAbility is Fall;

  public override bool ShouldStopActiveAbility(Ability activeAbility) => activeAbility is Fall;

  public override void Update()
  {
    base.Update();
    if ((UnityEngine.Object) this.m_CharacterIK != (UnityEngine.Object) null)
    {
      this.m_IKPositionMap.Clear();
      this.m_IkRotationMap.Clear();
    }
    Vector3 normalized = Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized;
    Quaternion rotation = Quaternion.LookRotation(-normalized, this.m_CharacterLocomotion.Up);
    if (this.m_HangState == Hang.HangState.Shimmy)
    {
      if (!Physics.Raycast(this.m_Transform.TransformPoint(this.m_Transform.InverseTransformPoint(this.m_RaycastResult.point) with
      {
        x = 0.0f
      }) + normalized * Mathf.Abs(this.m_CastOffset.z), -normalized, out this.m_RaycastHit, this.m_CastDistance, 1 << this.m_DetectedObject.layer, QueryTriggerInteraction.Ignore))
      {
        this.StopAbility();
      }
      else
      {
        if (this.m_RaycastHit.normal != this.m_CharacterLocomotion.Up)
          this.m_RaycastResult = this.m_RaycastHit;
        GameObject gameObject = this.m_RaycastResult.collider.gameObject;
        if ((UnityEngine.Object) gameObject != (UnityEngine.Object) this.m_DetectedObject && !this.ValidateObject(gameObject, new RaycastHit?(this.m_RaycastResult)))
        {
          this.StopAbility();
        }
        else
        {
          this.m_LastHangObject = this.m_DetectedObject = gameObject;
          if (!this.m_CanChangeVertically && !this.m_GroundedStart)
            this.m_CanChangeVertically = (double) Mathf.Abs(this.m_CharacterLocomotion.RawInputVector.y) <= (double) this.m_ChangeStateSensitivity;
          if ((double) Mathf.Abs(this.m_CharacterLocomotion.RawInputVector.x) > (double) this.m_ChangeStateSensitivity && !Physics.Raycast(this.m_RaycastResult.point + MathUtility.TransformDirection(Vector3.right * this.m_ShimmyOffset * ((double) this.m_CharacterLocomotion.RawInputVector.x < 0.0 ? -1f : 1f), rotation) + normalized * Mathf.Abs(this.m_CastOffset.z), -normalized, this.m_RaycastResult.distance + 0.01f, 1 << this.m_DetectedObject.layer, QueryTriggerInteraction.Ignore))
          {
            if ((this.m_AllowedMovements & Hang.AllowedMovement.TransferHorizontal) != (Hang.AllowedMovement) 0 && (UnityEngine.Object) this.DetermineNextHangObject((double) this.m_CharacterLocomotion.RawInputVector.x > 0.0 ? Hang.HangState.TransferRight : Hang.HangState.TransferLeft, this.m_Transform.forward, out this.m_RaycastHit) != (UnityEngine.Object) null)
            {
              this.m_RaycastResult = this.m_RaycastHit;
              this.m_DetectedObject = this.m_RaycastResult.collider.gameObject;
              this.m_HangState = (double) this.m_CharacterLocomotion.RawInputVector.x > 0.0 ? Hang.HangState.TransferRight : Hang.HangState.TransferLeft;
              this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
            }
            else
              this.m_CharacterLocomotion.RawInputVector = this.m_CharacterLocomotion.RawInputVector with
              {
                x = 0.0f
              };
          }
          else
          {
            if ((!this.m_CanChangeVertically || (double) Mathf.Abs(this.m_CharacterLocomotion.RawInputVector.y) <= (double) this.m_ChangeStateSensitivity) && !this.m_TryMoveUp)
              return;
            if ((this.m_AllowedMovements & Hang.AllowedMovement.TransferVertically) != (Hang.AllowedMovement) 0 && (UnityEngine.Object) this.DetermineNextHangObject((double) this.m_CharacterLocomotion.RawInputVector.y > 0.0 || this.m_TryMoveUp ? Hang.HangState.TransferUp : Hang.HangState.TransferDown, this.m_Transform.forward, out this.m_RaycastHit) != (UnityEngine.Object) null)
            {
              this.m_RaycastResult = this.m_RaycastHit;
              this.m_DetectedObject = this.m_RaycastResult.collider.gameObject;
              this.m_HangState = (double) this.m_CharacterLocomotion.RawInputVector.y > 0.0 || this.m_TryMoveUp ? Hang.HangState.TransferUp : Hang.HangState.TransferDown;
              this.m_CanChangeVertically = false;
              this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
            }
            else
            {
              if (((double) this.m_CharacterLocomotion.RawInputVector.y > 0.0 || this.m_TryMoveUp) && (this.m_AllowedMovements & Hang.AllowedMovement.PullUp) != (Hang.AllowedMovement) 0)
              {
                Vector3 point1 = this.m_RaycastResult.point + this.m_Transform.up * (this.m_ShimmyOffset + 0.01f);
                if (Physics.CapsuleCast(point1, point1 + this.m_Transform.up * Mathf.Max(this.m_CharacterLocomotion.Height - this.m_ShimmyOffset, 0.01f), 0.1f, this.m_Transform.forward, this.m_PullUpCastDistance, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, QueryTriggerInteraction.Ignore))
                  return;
                this.m_HangState = Hang.HangState.PullUp;
                this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
              }
              else if ((this.m_AllowedMovements & Hang.AllowedMovement.DropToStop) != (Hang.AllowedMovement) 0 && (double) this.m_CharacterLocomotion.RawInputVector.y < 0.0)
                this.StopAbility();
              this.m_TryMoveUp = false;
            }
          }
        }
      }
    }
    else if ((this.m_HangState == Hang.HangState.MoveToStart || this.m_HangState == Hang.HangState.TransferUp || this.m_HangState == Hang.HangState.TransferDown || this.m_HangState == Hang.HangState.DropToStart) && !this.m_CharacterLocomotion.Grounded)
    {
      if (this.m_Jump.IsActive)
      {
        this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = false;
        this.m_CharacterLocomotion.TryStopAbility((Ability) this.m_Jump, true);
      }
      if ((double) Mathf.Abs(this.m_Transform.InverseTransformPoint(MathUtility.TransformPoint(this.m_RaycastResult.point, rotation, this.m_RelativeHangOffset) - this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Height).y) >= (this.m_HangState == Hang.HangState.TransferUp ? (double) this.m_CharacterLocomotion.ColliderSpacing * 2.0 : (double) this.m_InPositionShimmyDistance))
        return;
      if (this.m_HangState == Hang.HangState.DropToStart)
      {
        this.m_CharacterLocomotion.ForceRootMotionRotation = false;
        if (!string.IsNullOrEmpty(this.m_InPositionStateName))
          StateManager.SetState(this.m_GameObject, this.m_InPositionStateName, true);
      }
      this.m_HangState = Hang.HangState.Shimmy;
      this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    }
    else
    {
      if (this.m_HangState != Hang.HangState.TransferLeft && this.m_HangState != Hang.HangState.TransferRight || (double) Mathf.Abs(this.m_Transform.InverseTransformPoint(MathUtility.TransformPoint(this.m_RaycastResult.point, rotation, this.m_RelativeHangOffset)).x) >= (double) this.m_InPositionShimmyDistance)
        return;
      this.m_HangState = Hang.HangState.Shimmy;
      this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    }
  }

  public override void UpdateAnimator()
  {
    if (this.m_HangState == Hang.HangState.DropToStart || this.m_HangState == Hang.HangState.MoveToStart)
      this.SetAbilityFloatDataParameter(this.AbilityFloatData);
    this.m_CharacterLocomotion.InputVector = this.m_CharacterLocomotion.RawInputVector;
  }

  public override void UpdateRotation()
  {
    base.UpdateRotation();
    if (this.m_HangState == Hang.HangState.DropToStart)
      return;
    Vector3 vector3 = this.m_Transform.InverseTransformDirection(-Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized) with
    {
      y = 0.0f
    };
    this.m_CharacterLocomotion.DeltaRotation = this.m_CharacterLocomotion.DeltaRotation with
    {
      y = MathUtility.ClampInnerAngle(Quaternion.LookRotation(vector3.normalized, this.m_CharacterLocomotion.Up).eulerAngles.y)
    };
  }

  public void OnTryMoveUp()
  {
    if (!this.m_CanChangeVertically || this.m_HangState != Hang.HangState.Shimmy)
      return;
    this.m_TryMoveUp = true;
  }

  public override void ApplyPosition()
  {
    base.ApplyPosition();
    Vector3 position = this.m_Transform.InverseTransformPoint(MathUtility.TransformPoint(this.m_RaycastResult.point, Quaternion.LookRotation(-Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized, this.m_CharacterLocomotion.Up), this.m_RelativeHangOffset) - this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Height);
    Vector3 vector3 = this.m_Transform.InverseTransformPoint(this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection);
    position.x = vector3.x;
    if (this.m_HangState == Hang.HangState.MoveToStart)
      position.y = this.m_CharacterLocomotion.Grounded || (double) this.m_CharacterLocomotion.LocalLocomotionVelocity.y >= 0.10000000149011612 && (double) position.y >= 0.10000000149011612 ? vector3.y : Mathf.MoveTowards(0.0f, position.y, (float) ((double) Time.deltaTime * (double) this.m_CharacterLocomotion.TimeScale * 2.0));
    else if (this.m_HangState == Hang.HangState.TransferUp || this.m_HangState == Hang.HangState.TransferDown || this.m_HangState == Hang.HangState.DropToStart || this.m_HangState == Hang.HangState.PullUp)
    {
      position.y = vector3.y;
      position.z = vector3.z;
    }
    position.z = !this.m_CharacterLocomotion.Grounded ? Mathf.MoveTowards(vector3.z, position.z, this.m_StartMoveTowardsSpeed * this.m_CharacterLocomotion.TimeScale) : vector3.z;
    this.m_CharacterLocomotion.MoveDirection = this.m_Transform.TransformPoint(position) - this.m_Transform.position;
  }

  public Quaternion OnUpdateIKRotation(
    CharacterIKBase.IKGoal ikGoal,
    Quaternion ikRotation,
    Vector3 ikPosition)
  {
    this.UpdateIKRotationPosition(ikGoal, ref ikRotation, ref ikPosition);
    return ikRotation;
  }

  public Vector3 OnUpdateIKPosition(
    CharacterIKBase.IKGoal ikGoal,
    Vector3 ikPosition,
    Quaternion ikRotation)
  {
    this.UpdateIKRotationPosition(ikGoal, ref ikRotation, ref ikPosition);
    return ikPosition;
  }

  private void UpdateIKRotationPosition(
    CharacterIKBase.IKGoal ikGoal,
    ref Quaternion ikRotation,
    ref Vector3 ikPosition)
  {
    if (this.m_HangState == Hang.HangState.MoveToStart || this.m_HangState == Hang.HangState.DropToStart || this.m_HangState == Hang.HangState.PullUp || ikGoal != CharacterIKBase.IKGoal.LeftHand && ikGoal != CharacterIKBase.IKGoal.RightHand)
      return;
    bool flag = false;
    if (this.m_IkRotationMap.ContainsKey(ikGoal))
      ikRotation = this.m_IkRotationMap[ikGoal];
    else
      flag = true;
    if (this.m_IkRotationMap.ContainsKey(ikGoal))
      ikPosition = this.m_IKPositionMap[ikGoal];
    else
      flag = true;
    if (!flag)
      return;
    Vector3 normalized = Vector3.ProjectOnPlane(this.m_RaycastResult.normal, this.m_CharacterLocomotion.Up).normalized;
    if (!Physics.Raycast(ikPosition + normalized * Mathf.Abs(this.m_CastOffset.z / 2f), -normalized, out this.m_RaycastHit, Mathf.Abs(this.m_CastOffset.z) + 0.01f, 1 << this.m_DetectedObject.layer, QueryTriggerInteraction.Ignore))
      this.m_RaycastHit = this.m_RaycastResult;
    ikRotation *= Quaternion.LookRotation(-this.m_RaycastHit.normal, this.m_CharacterLocomotion.Up) * Quaternion.Inverse(this.m_Transform.rotation);
    Vector3 localPosition = MathUtility.InverseTransformPoint(ikPosition, this.m_Transform.rotation, this.m_RaycastHit.point);
    localPosition.x = localPosition.y = 0.0f;
    localPosition += this.m_HandIKOffset;
    ikPosition = MathUtility.TransformPoint(ikPosition, this.m_Transform.rotation, localPosition);
    this.m_IkRotationMap.Add(ikGoal, ikRotation);
    this.m_IKPositionMap.Add(ikGoal, ikPosition);
  }

  public override bool CanCameraZoom() => false;

  public override bool CanStopAbility()
  {
    return this.m_HangState == Hang.HangState.Shimmy || this.m_HangState == Hang.HangState.None;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_JumpInput != null)
    {
      this.m_Handler.UnregisterInputEvent(this.m_JumpInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_JumpInput);
    }
    if (this.m_MoveUpInput != null)
    {
      this.m_Handler.UnregisterInputEvent(this.m_MoveUpInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_MoveUpInput);
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnHangMoveUp", new Action(this.OnTryMoveUp));
    }
    if (!string.IsNullOrEmpty(this.m_InPositionStateName))
      StateManager.SetState(this.m_GameObject, this.m_InPositionStateName, false);
    if ((UnityEngine.Object) this.m_CharacterIK != (UnityEngine.Object) null)
    {
      this.m_CharacterIK.OnUpdateIKPosition -= new Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3>(this.OnUpdateIKPosition);
      this.m_CharacterIK.OnUpdateIKRotation -= new Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion>(this.OnUpdateIKRotation);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
  }

  private void OnGrounded(bool grounded)
  {
    if (!grounded)
      return;
    this.m_LastHangObject = (GameObject) null;
    if (!this.IsActive || this.m_HangState != Hang.HangState.MoveToStart)
      return;
    this.StopAbility();
  }

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    this.m_LastHangObject = (GameObject) null;
  }

  private void OnHangStartInPosition()
  {
    this.m_GroundedStart = false;
    this.m_CharacterLocomotion.ResetRotationPosition();
  }

  private void OnHangComplete()
  {
    this.m_HangState = Hang.HangState.None;
    this.StopAbility();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorHangStartInPosition", new Action(this.OnHangStartInPosition));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorHangComplete", new Action(this.OnHangComplete));
  }

  private enum HangState
  {
    MoveToStart,
    DropToStart,
    Shimmy,
    TransferUp,
    TransferRight,
    TransferLeft,
    TransferDown,
    PullUp,
    None,
  }

  public enum AllowedMovement
  {
    DropDown = 1,
    TransferVertically = 2,
    TransferHorizontal = 4,
    PullUp = 8,
    DropToStop = 16, // 0x00000010
  }
}
