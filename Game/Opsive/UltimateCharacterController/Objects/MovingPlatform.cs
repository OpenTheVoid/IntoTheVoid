// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.MovingPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

[RequireComponent(typeof (Rigidbody))]
public class MovingPlatform : StateBehavior, IKinematicObject, IInteractableTarget
{
  [Tooltip("Specifies the location that the object should be updated.")]
  [SerializeField]
  protected KinematicObjectManager.UpdateLocation m_UpdateLocation = KinematicObjectManager.UpdateLocation.FixedUpdate;
  [Tooltip("The waypoints to traverse.")]
  [SerializeField]
  protected MovingPlatform.Waypoint[] m_Waypoints;
  [Tooltip("Specifies the direction that the platform should traverse.")]
  [SerializeField]
  protected MovingPlatform.PathDirection m_Direction;
  [Tooltip("Specifies how the platform traverses through waypoints.")]
  [SerializeField]
  protected MovingPlatform.PathMovementType m_MovementType;
  [Tooltip("If using the Target PathMovementType, specifies the waypoint index to move towards.")]
  [SerializeField]
  protected int m_TargetWaypoint;
  [Tooltip("The speed at which the platform should move.")]
  [SerializeField]
  protected float m_MovementSpeed = 0.1f;
  [Tooltip("Specifies how the platform should interpolate the movement speed.")]
  [SerializeField]
  protected MovingPlatform.MovementInterpolationMode m_MovementInterpolation;
  [Tooltip("Specifies how the platform should interpolate the rotation speed.")]
  [SerializeField]
  protected MovingPlatform.RotateInterpolationMode m_RotationInterpolation;
  [Tooltip("If using the CustomEaseOut RotationInterpolationMode, specifies the amount to ease into the target rotation.")]
  [SerializeField]
  protected float m_RotationEaseAmount = 0.1f;
  [Tooltip("If using the CustomRotate RotationInterpolationMode, specifies the rotation speed.")]
  [SerializeField]
  protected Vector3 m_CustomRotationSpeed;
  [Tooltip("The maximum angle that the platform can rotation. Set to -1 to have no max angle.")]
  [SerializeField]
  protected float m_MaxRotationDeltaAngle = -1f;
  [Tooltip("The state name that should activate when the character enters the platform trigger.")]
  [SerializeField]
  protected string m_CharacterTriggerState;
  [Tooltip("Should the platform be enabled when interacted with?")]
  [SerializeField]
  protected bool m_EnableOnInteract;
  [Tooltip("Should the directions be changed if the character interacts with the platform while it is moving?")]
  [SerializeField]
  protected bool m_ChangeDirectionsOnInteract;
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  private Rigidbody m_Rigidbody;
  private int m_KinematicObjectIndex = -1;
  protected int m_NextWaypoint;
  protected int m_PreviousWaypoint;
  protected float m_NextWaypointDistance;
  protected Quaternion m_OriginalRotation;
  protected float m_MoveTime;
  protected Vector3 m_TargetPosition;
  protected Quaternion m_TargetRotation;
  private Vector3 m_MovePosition;
  private Quaternion m_MoveRotation;
  private AnimationCurve m_EaseInOutCurve = AnimationCurve.EaseInOut(0.0f, 0.0f, 1f, 1f);
  private AnimationCurve m_LinearCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  protected ScheduledEventBase m_NextWaypointEvent;
  protected int m_ActiveCharacterCount;

  public KinematicObjectManager.UpdateLocation UpdateLocation => this.m_UpdateLocation;

  [@NonSerialized]
  public MovingPlatform.Waypoint[] Waypoints
  {
    get => this.m_Waypoints;
    set => this.m_Waypoints = value;
  }

  [@NonSerialized]
  public MovingPlatform.PathDirection Direction
  {
    get => this.m_Direction;
    set => this.m_Direction = value;
  }

  public MovingPlatform.PathMovementType MovementType
  {
    get => this.m_MovementType;
    set => this.m_MovementType = value;
  }

  public int TargetWaypoint
  {
    get => this.m_TargetWaypoint;
    set => this.m_TargetWaypoint = value;
  }

  public float MovementSpeed
  {
    get => this.m_MovementSpeed;
    set => this.m_MovementSpeed = value;
  }

  public MovingPlatform.MovementInterpolationMode MovementInterpolation
  {
    get => this.m_MovementInterpolation;
    set => this.m_MovementInterpolation = value;
  }

  public MovingPlatform.RotateInterpolationMode RotationInterpolation
  {
    get => this.m_RotationInterpolation;
    set => this.m_RotationInterpolation = value;
  }

  public float RotationEaseAmount
  {
    get => this.m_RotationEaseAmount;
    set => this.m_RotationEaseAmount = value;
  }

  public Vector3 CustomRotationSpeed
  {
    get => this.m_CustomRotationSpeed;
    set => this.m_CustomRotationSpeed = value;
  }

  public string CharacterTriggerState
  {
    get => this.m_CharacterTriggerState;
    set => this.m_CharacterTriggerState = value;
  }

  public bool EnableOnInteract
  {
    get => this.m_EnableOnInteract;
    set => this.m_EnableOnInteract = value;
  }

  public bool ChangeDirectionsOnInteract
  {
    get => this.m_ChangeDirectionsOnInteract;
    set => this.m_ChangeDirectionsOnInteract = value;
  }

  public int NextWaypoint => this.m_NextWaypoint;

  public int KinematicObjectIndex
  {
    get => this.m_KinematicObjectIndex;
    set => this.m_KinematicObjectIndex = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_MovePosition = this.m_Transform.position;
    this.m_MoveRotation = this.m_Transform.rotation;
    this.m_Rigidbody = this.GetComponent<Rigidbody>();
    this.m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
    this.m_Rigidbody.isKinematic = true;
    this.m_Rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    if (this.m_GameObject.layer != LayerManager.MovingPlatform)
    {
      Debug.LogWarning((object) $"Warning: {this.m_GameObject.name} is a moving platform not using the MovingPlatform layer. Please change this layer.");
      this.m_GameObject.layer = LayerManager.MovingPlatform;
    }
    if (this.m_Waypoints.Length != 0)
    {
      for (int index = 0; index < this.m_Waypoints.Length; ++index)
        this.m_Waypoints[index].Initialize();
      this.m_TargetRotation = this.m_OriginalRotation = this.m_Waypoints[this.m_NextWaypoint].Transform.rotation;
      this.m_TargetPosition = this.m_Waypoints[this.m_NextWaypoint].Transform.position;
      if (!string.IsNullOrEmpty(this.m_Waypoints[this.m_NextWaypoint].State))
        StateManager.SetState(this.m_GameObject, this.m_Waypoints[this.m_NextWaypoint].State, true);
      this.m_PreviousWaypoint = this.m_NextWaypoint;
    }
    if (!this.m_EnableOnInteract)
      return;
    this.enabled = false;
  }

  protected virtual void OnEnable()
  {
    this.m_KinematicObjectIndex = KinematicObjectManager.RegisterKinematicObject((IKinematicObject) this);
  }

  public void Move()
  {
    this.UpdatePath();
    this.UpdateRotation();
    this.ApplyRotation();
    if (this.m_NextWaypointEvent != null || this.m_Waypoints.Length == 0)
      return;
    this.UpdatePosition();
    this.ApplyPosition();
  }

  private void UpdatePath()
  {
    if ((double) this.GetRemainingDistance() >= 0.0099999997764825821 || this.m_NextWaypointEvent != null || this.m_MovementType == MovingPlatform.PathMovementType.Target && this.m_NextWaypoint == this.m_TargetWaypoint)
      return;
    this.m_NextWaypointEvent = SchedulerBase.ScheduleFixed(this.m_Waypoints[this.m_NextWaypoint].Delay, new Action(this.UpdateWaypoint));
  }

  protected void UpdateWaypoint()
  {
    if (this.m_Direction == MovingPlatform.PathDirection.Backwards)
      this.UpdateState();
    this.m_PreviousWaypoint = this.m_NextWaypoint;
    switch (this.m_MovementType)
    {
      case MovingPlatform.PathMovementType.PingPong:
        if (this.m_Direction == MovingPlatform.PathDirection.Backwards)
        {
          if (this.m_NextWaypoint == 0)
            this.m_Direction = MovingPlatform.PathDirection.Forward;
        }
        else if (this.m_NextWaypoint == this.m_Waypoints.Length - 1)
          this.m_Direction = MovingPlatform.PathDirection.Backwards;
        this.GoToNextWaypoint();
        break;
      case MovingPlatform.PathMovementType.Loop:
        this.GoToNextWaypoint();
        break;
      case MovingPlatform.PathMovementType.Target:
        if (this.m_NextWaypoint != this.m_TargetWaypoint)
        {
          this.GoToNextWaypoint();
          break;
        }
        break;
    }
    if (this.m_Direction == MovingPlatform.PathDirection.Forward)
      this.UpdateState();
    this.m_NextWaypointEvent = (ScheduledEventBase) null;
  }

  private void UpdateState()
  {
    if (this.m_Waypoints[this.m_PreviousWaypoint].StateHash == this.m_Waypoints[this.m_NextWaypoint].StateHash)
      return;
    if (this.m_Waypoints[this.m_PreviousWaypoint].StateHash != 0)
      StateManager.SetState(this.m_GameObject, this.m_Waypoints[this.m_PreviousWaypoint].State, false);
    if (this.m_Waypoints[this.m_NextWaypoint].StateHash == 0)
      return;
    StateManager.SetState(this.m_GameObject, this.m_Waypoints[this.m_NextWaypoint].State, true);
  }

  protected float GetRemainingDistance()
  {
    return this.m_Waypoints.Length == 0 ? float.MaxValue : Vector3.Distance(this.m_Transform.position, this.m_Waypoints[this.m_NextWaypoint].Transform.position);
  }

  private void GoToNextWaypoint()
  {
    switch (this.m_Direction)
    {
      case MovingPlatform.PathDirection.Forward:
        this.m_NextWaypoint = this.GetNextWaypoint(true);
        break;
      case MovingPlatform.PathDirection.Backwards:
        this.m_NextWaypoint = this.GetNextWaypoint(false);
        break;
    }
    this.m_MoveTime = 0.0f;
    this.m_OriginalRotation = this.m_TargetRotation;
    this.m_TargetPosition = this.m_Waypoints[this.m_NextWaypoint].Transform.position;
    this.m_TargetRotation = this.m_Waypoints[this.m_NextWaypoint].Transform.rotation;
    this.m_NextWaypointDistance = this.GetRemainingDistance();
  }

  private int GetNextWaypoint(bool increase)
  {
    this.m_NextWaypoint = (this.m_NextWaypoint + (increase ? 1 : -1)) % this.m_Waypoints.Length;
    if (this.m_NextWaypoint < 0)
      this.m_NextWaypoint = 0;
    return this.m_NextWaypoint;
  }

  private void UpdateRotation()
  {
    switch (this.m_RotationInterpolation)
    {
      case MovingPlatform.RotateInterpolationMode.SyncToMovement:
        if (this.m_NextWaypointEvent == null)
        {
          this.m_MoveRotation = Quaternion.Lerp(this.m_OriginalRotation, this.m_TargetRotation, (float) (1.0 - (double) this.GetRemainingDistance() / (double) this.m_NextWaypointDistance));
          break;
        }
        break;
      case MovingPlatform.RotateInterpolationMode.EaseOut:
        this.m_MoveRotation = Quaternion.Lerp(this.m_Transform.rotation, this.m_TargetRotation, this.m_LinearCurve.Evaluate(this.m_MoveTime));
        break;
      case MovingPlatform.RotateInterpolationMode.CustomEaseOut:
        this.m_MoveRotation = Quaternion.Lerp(this.m_Transform.rotation, this.m_TargetRotation, this.m_RotationEaseAmount);
        break;
      case MovingPlatform.RotateInterpolationMode.CustomRotate:
        this.m_MoveRotation = this.m_Transform.rotation * Quaternion.Euler(this.m_CustomRotationSpeed);
        break;
    }
    if ((double) this.m_MaxRotationDeltaAngle == -1.0)
      return;
    this.m_MoveRotation = Quaternion.RotateTowards(this.m_Transform.rotation, this.m_MoveRotation, this.m_MaxRotationDeltaAngle);
  }

  private void ApplyRotation() => this.m_Transform.rotation = this.m_MoveRotation;

  private void UpdatePosition()
  {
    switch (this.m_MovementInterpolation)
    {
      case MovingPlatform.MovementInterpolationMode.EaseInOut:
        this.m_MovePosition = Vector3.Lerp(this.m_Transform.position, this.m_TargetPosition, this.m_EaseInOutCurve.Evaluate(this.m_MoveTime));
        break;
      case MovingPlatform.MovementInterpolationMode.EaseIn:
        this.m_MovePosition = Vector3.MoveTowards(this.m_Transform.position, this.m_TargetPosition, this.m_MoveTime);
        break;
      case MovingPlatform.MovementInterpolationMode.EaseOut:
        this.m_MovePosition = Vector3.Lerp(this.m_Transform.position, this.m_TargetPosition, this.m_LinearCurve.Evaluate(this.m_MoveTime));
        break;
      case MovingPlatform.MovementInterpolationMode.EaseOut2:
        this.m_MovePosition = Vector3.Lerp(this.m_Transform.position, this.m_TargetPosition, this.m_MovementSpeed * 0.25f);
        break;
      case MovingPlatform.MovementInterpolationMode.Slerp:
        this.m_MovePosition = Vector3.Slerp(this.m_Transform.position, this.m_TargetPosition, this.m_LinearCurve.Evaluate(this.m_MoveTime));
        break;
      case MovingPlatform.MovementInterpolationMode.Lerp:
        this.m_MovePosition = Vector3.MoveTowards(this.m_Transform.position, this.m_TargetPosition, this.m_MovementSpeed);
        break;
    }
  }

  private void ApplyPosition()
  {
    this.m_Transform.position = this.m_MovePosition;
    this.m_MoveTime += this.m_MovementSpeed * 0.01f * Time.deltaTime;
  }

  public bool CanInteract(GameObject character) => true;

  public void Interact(GameObject character, int selectIndex)
  {
    if (this.m_EnableOnInteract)
    {
      this.enabled = true;
    }
    else
    {
      if (!this.m_ChangeDirectionsOnInteract)
        return;
      this.m_Direction = this.m_Direction == MovingPlatform.PathDirection.Forward ? MovingPlatform.PathDirection.Backwards : MovingPlatform.PathDirection.Forward;
    }
  }

  private void OnTriggerEnter(Collider other)
  {
    CharacterLayerManager cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<CharacterLayerManager>(other.gameObject);
    if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null || !MathUtility.InLayerMask(other.gameObject.layer, (int) cachedParentComponent.CharacterLayer))
      return;
    ++this.m_ActiveCharacterCount;
    if (this.m_ActiveCharacterCount != 1 || string.IsNullOrEmpty(this.m_CharacterTriggerState))
      return;
    StateManager.SetState(this.m_GameObject, this.m_CharacterTriggerState, true);
  }

  private void OnTriggerExit(Collider other)
  {
    if (this.m_ActiveCharacterCount == 0)
      return;
    CharacterLayerManager cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<CharacterLayerManager>(other.gameObject);
    if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null || !MathUtility.InLayerMask(other.gameObject.layer, (int) cachedParentComponent.CharacterLayer))
      return;
    --this.m_ActiveCharacterCount;
    if (this.m_ActiveCharacterCount != 0 || string.IsNullOrEmpty(this.m_CharacterTriggerState))
      return;
    StateManager.SetState(this.m_GameObject, this.m_CharacterTriggerState, false);
  }

  protected virtual void OnDisable()
  {
    KinematicObjectManager.UnregisterKinematicObject(this.m_KinematicObjectIndex);
  }

  Transform IKinematicObject.transform => this.transform;

  [Serializable]
  public struct Waypoint
  {
    [Tooltip("The transform the waypoint that the platform should traverse.")]
    [SerializeField]
    private Transform m_Transform;
    [Tooltip("The amount of time that the platform should stay at the current waypoint before moving to the next waypoint")]
    [SerializeField]
    private float m_Delay;
    [Tooltip("The state that should be triggered when the platform is moving towards it.")]
    [SerializeField]
    private string m_State;
    private int m_StateHash;

    public Transform Transform
    {
      get => this.m_Transform;
      set => this.m_Transform = value;
    }

    public float Delay
    {
      get => this.m_Delay;
      set => this.m_Delay = value;
    }

    public string State
    {
      get => this.m_State;
      set => this.m_State = value;
    }

    public int StateHash => this.m_StateHash;

    public void Initialize() => this.m_StateHash = Serialization.StringHash(this.m_State);
  }

  public enum PathDirection
  {
    Forward,
    Backwards,
  }

  public enum PathMovementType
  {
    PingPong,
    Loop,
    Target,
  }

  public enum MovementInterpolationMode
  {
    EaseInOut,
    EaseIn,
    EaseOut,
    EaseOut2,
    Slerp,
    Lerp,
  }

  public enum RotateInterpolationMode
  {
    SyncToMovement,
    EaseOut,
    CustomEaseOut,
    CustomRotate,
  }
}
