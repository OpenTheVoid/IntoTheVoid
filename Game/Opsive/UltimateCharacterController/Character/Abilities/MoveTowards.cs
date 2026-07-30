// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.MoveTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character.Abilities.AI;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
public class MoveTowards : Ability
{
  [Tooltip("The multiplier to apply to the input vector. Allows the character to move towards the destination faster.")]
  [SerializeField]
  protected float m_InputMultiplier = 1f;
  [Tooltip("The amount of time it takes that the character has to be stuck before teleporting the character to the start location.")]
  [SerializeField]
  protected float m_InactiveTimeout = 1f;
  [Tooltip("Should the OnEnableGameplayInpt event be sent to disable the input when the ability is active?")]
  [SerializeField]
  protected bool m_DisableGameplayInput;
  [Tooltip("The location that the Move Towards ability should move towards if the ability is not started by another ability.")]
  [SerializeField]
  protected MoveTowardsLocation m_IndependentStartLocation;
  private MoveTowardsLocation m_MoveTowardsLocation;
  private Ability m_OnArriveAbility;
  private PathfindingMovement m_PathfindingMovement;
  private SpeedChange[] m_SpeedChangeAbilities;
  private float m_MovementMultiplier;
  private Vector3 m_TargetDirection;
  private bool m_Arrived;
  private bool m_PrecisionStartWait;
  private ScheduledEventBase m_ForceStartEvent;

  public float InputMultiplier
  {
    get => this.m_InputMultiplier;
    set => this.m_InputMultiplier = value;
  }

  public float InactiveTimeout
  {
    get => this.m_InactiveTimeout;
    set => this.m_InactiveTimeout = value;
  }

  public bool DisableGameplayInput
  {
    get => this.m_DisableGameplayInput;
    set => this.m_DisableGameplayInput = value;
  }

  [@NonSerialized]
  public MoveTowardsLocation IndependentStartLocation
  {
    get => this.m_IndependentStartLocation;
    set => this.m_IndependentStartLocation = value;
  }

  public override bool IsConcurrent => true;

  public override bool ImmediateStartItemVerifier => true;

  public MoveTowardsLocation StartLocation => this.m_MoveTowardsLocation;

  public Ability OnArriveAbility => this.m_OnArriveAbility;

  public override void Awake()
  {
    this.m_PathfindingMovement = this.m_CharacterLocomotion.GetAbility<PathfindingMovement>();
    this.m_SpeedChangeAbilities = this.m_CharacterLocomotion.GetAbilities<SpeedChange>();
  }

  public bool StartMoving(MoveTowardsLocation[] startLocations, Ability onArriveAbility)
  {
    if (startLocations == null || startLocations.Length == 0 || onArriveAbility == null || onArriveAbility == this.m_OnArriveAbility)
      return false;
    for (int index = 0; index < startLocations.Length; ++index)
    {
      if (startLocations[index].IsPositionValid(this.m_Transform.position, this.m_Transform.rotation, this.m_CharacterLocomotion.Grounded) && startLocations[index].IsRotationValid(this.m_Transform.rotation))
        return false;
    }
    this.m_OnArriveAbility = onArriveAbility;
    if (this.m_OnArriveAbility.Index < this.Index)
      Debug.LogWarning((object) $"Warning: {this.m_OnArriveAbility.GetType().Name} has a higher priority then the MoveTowards ability. This will cause unintended behavior.");
    this.m_MoveTowardsLocation = this.GetClosestStartLocation(startLocations);
    this.StartAbility();
    if (this.Index < onArriveAbility.Index)
      this.Update();
    return true;
  }

  private MoveTowardsLocation GetClosestStartLocation(MoveTowardsLocation[] startLocations)
  {
    if (startLocations.Length == 1)
      return startLocations[0];
    MoveTowardsLocation closestStartLocation = (MoveTowardsLocation) null;
    float num = float.MaxValue;
    for (int index = 0; index < startLocations.Length; ++index)
    {
      Vector3 targetDirection = startLocations[index].GetTargetDirection(this.m_Transform.position, this.m_Transform.rotation);
      float sqrMagnitude;
      if ((double) (sqrMagnitude = targetDirection.sqrMagnitude) < (double) num)
      {
        num = sqrMagnitude;
        closestStartLocation = startLocations[index];
      }
    }
    return closestStartLocation;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    return (UnityEngine.Object) this.m_MoveTowardsLocation != (UnityEngine.Object) null || (UnityEngine.Object) this.m_IndependentStartLocation != (UnityEngine.Object) null;
  }

  protected override void AbilityStarted()
  {
    if (this.m_OnArriveAbility != null)
    {
      this.m_AllowEquippedSlotsMask = this.m_OnArriveAbility.AllowEquippedSlotsMask;
      this.m_OnArriveAbility.AbilityMessageCanStart = false;
    }
    base.AbilityStarted();
    this.m_Arrived = false;
    if (this.m_DisableGameplayInput)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", false);
    if ((UnityEngine.Object) this.m_MoveTowardsLocation == (UnityEngine.Object) null)
      this.m_MoveTowardsLocation = this.m_IndependentStartLocation;
    this.m_MovementMultiplier = this.m_MoveTowardsLocation.MovementMultiplier;
    if (this.m_SpeedChangeAbilities != null)
    {
      for (int index = 0; index < this.m_SpeedChangeAbilities.Length; ++index)
      {
        if (this.m_SpeedChangeAbilities[index].IsActive)
        {
          this.m_MovementMultiplier = this.m_SpeedChangeAbilities[index].SpeedChangeMultiplier;
          break;
        }
      }
    }
    if (this.m_PathfindingMovement != null && this.m_PathfindingMovement.Index < this.Index)
      this.m_PathfindingMovement.SetDestination(this.m_MoveTowardsLocation.TargetPosition);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", true);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (startingAbility is ItemEquipVerifier || startingAbility is EquipUnequip)
      return false;
    if (startingAbility.Index > this.Index || startingAbility is StoredInputAbilityBase)
      return true;
    return this.m_OnArriveAbility != null && this.m_OnArriveAbility.ShouldBlockAbilityStart(startingAbility);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    if (activeAbility is StoredInputAbilityBase)
      return true;
    return this.m_OnArriveAbility != null && this.m_OnArriveAbility.ShouldStopActiveAbility(activeAbility);
  }

  public override void Update()
  {
    base.Update();
    bool flag = this.m_MoveTowardsLocation.IsRotationValid(this.m_Transform.rotation);
    this.m_TargetDirection = this.m_MoveTowardsLocation.GetTargetDirection(this.m_Transform.position, this.m_Transform.rotation);
    if (!this.m_MoveTowardsLocation.IsPositionValid(this.m_Transform.position, this.m_Transform.rotation, this.m_CharacterLocomotion.Grounded))
    {
      if (this.m_PathfindingMovement == null || !this.m_PathfindingMovement.IsActive)
        this.m_CharacterLocomotion.InputVector = this.GetInputVector(this.m_TargetDirection);
      flag = false;
    }
    else if (!this.m_MoveTowardsLocation.PrecisionStart && (this.m_PathfindingMovement == null || !this.m_PathfindingMovement.IsActive) && (this.m_OnArriveAbility == null || this.m_OnArriveAbility.AllowPositionalInput))
      this.m_CharacterLocomotion.InputVector = this.m_CharacterLocomotion.RawInputVector;
    if (flag && !this.m_Arrived)
    {
      this.m_Arrived = true;
      if (this.m_MoveTowardsLocation.PrecisionStart)
      {
        this.m_CharacterLocomotion.ResetRotationPosition();
        this.m_PrecisionStartWait = true;
        return;
      }
    }
    if (!this.m_Arrived)
    {
      if ((double) this.m_CharacterLocomotion.Velocity.sqrMagnitude == 0.0 && (double) this.m_CharacterLocomotion.Torque.eulerAngles.sqrMagnitude == 0.0)
      {
        if (this.m_ForceStartEvent == null)
          this.m_ForceStartEvent = SchedulerBase.Schedule(this.m_InactiveTimeout, new Action(this.ImmediateMove));
      }
      else if (this.m_ForceStartEvent != null)
      {
        SchedulerBase.Cancel(this.m_ForceStartEvent);
        this.m_ForceStartEvent = (ScheduledEventBase) null;
      }
    }
    if (!flag || this.m_CharacterLocomotion.ItemEquipVerifierAbility != null && this.m_CharacterLocomotion.ItemEquipVerifierAbility.IsActive)
      return;
    if (!this.m_MoveTowardsLocation.PrecisionStart || !this.m_PrecisionStartWait)
    {
      this.StopAbility();
    }
    else
    {
      if (!this.m_MoveTowardsLocation.PrecisionStart || this.m_AnimatorMonitor.IsInTransition(0))
        return;
      this.m_PrecisionStartWait = false;
    }
  }

  protected virtual Quaternion GetTargetRotation()
  {
    return Quaternion.LookRotation(this.m_MoveTowardsLocation.TargetRotation * Vector3.forward, this.m_CharacterLocomotion.Up);
  }

  protected virtual Vector2 GetInputVector(Vector3 direction)
  {
    return (Vector2.zero with
    {
      x = direction.x,
      y = direction.z
    }).normalized * this.m_InputMultiplier * this.m_MovementMultiplier;
  }

  public override void UpdateRotation()
  {
    if (this.m_PathfindingMovement != null && this.m_PathfindingMovement.IsActive)
      return;
    Quaternion quaternion = this.GetTargetRotation() * Quaternion.Inverse(this.m_Transform.rotation);
    this.m_CharacterLocomotion.DeltaRotation = this.m_CharacterLocomotion.DeltaRotation with
    {
      y = Mathf.MoveTowards(0.0f, MathUtility.ClampInnerAngle(quaternion.eulerAngles.y), this.m_CharacterLocomotion.MotorRotationSpeed * this.m_CharacterLocomotion.TimeScale * Time.timeScale * Time.deltaTime)
    };
  }

  public override void ApplyPosition()
  {
    if (this.m_PathfindingMovement != null && this.m_PathfindingMovement.IsActive)
      return;
    Vector3 direction = this.m_Transform.InverseTransformDirection(this.m_CharacterLocomotion.MoveDirection);
    if ((double) Mathf.Abs(direction.x) > (double) Mathf.Abs(this.m_TargetDirection.x))
      direction.x = this.m_TargetDirection.x;
    if ((double) Mathf.Abs(direction.z) > (double) Mathf.Abs(this.m_TargetDirection.z))
      direction.z = this.m_TargetDirection.z;
    this.m_CharacterLocomotion.MoveDirection = this.m_Transform.TransformDirection(direction);
  }

  private void ImmediateMove()
  {
    this.m_CharacterLocomotion.SetPositionAndRotation(this.m_MoveTowardsLocation.TargetPosition, this.m_MoveTowardsLocation.TargetRotation, true, false);
    this.m_ForceStartEvent = (ScheduledEventBase) null;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_MoveTowardsLocation = (MoveTowardsLocation) null;
    if (force)
      this.m_OnArriveAbility = (Ability) null;
    if (this.m_ForceStartEvent != null)
    {
      SchedulerBase.Cancel(this.m_ForceStartEvent);
      this.m_ForceStartEvent = (ScheduledEventBase) null;
    }
    if (this.m_DisableGameplayInput)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
    if (this.m_OnArriveAbility == null)
      return;
    this.m_CharacterLocomotion.TryStartAbility(this.m_OnArriveAbility, true, true);
    this.m_OnArriveAbility = (Ability) null;
  }
}
