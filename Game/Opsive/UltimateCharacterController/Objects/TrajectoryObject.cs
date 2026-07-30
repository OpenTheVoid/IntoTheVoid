// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.TrajectoryObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class TrajectoryObject : MonoBehaviour, IForceObject
{
  private const float c_ColliderSpacing = 0.01f;
  protected int index;
  [Tooltip("Should the component initialize when enabled?")]
  [SerializeField]
  protected bool m_InitializeOnEnable;
  [Tooltip("The mass of the object.")]
  [SerializeField]
  protected float m_Mass = 1f;
  [Tooltip("Multiplies the starting velocity by the specified value.")]
  [SerializeField]
  protected float m_StartVelocityMultiplier = 1f;
  [Tooltip("The amount of gravity to apply to the object.")]
  [Range(0.0f, 40f)]
  [SerializeField]
  protected float m_GravityMagnitude = 9.8f;
  [Tooltip("The movement speed.")]
  [SerializeField]
  protected float m_Speed;
  [Tooltip("Acceleration")]
  [SerializeField]
  protected float m_AcceleSpeed;
  [Tooltip("The rotation speed.")]
  [SerializeField]
  protected float m_RotationSpeed = 5f;
  [Tooltip("The amount of damping to apply to the movement.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_Damping = 0.1f;
  [Tooltip("Amount of damping to apply to the torque.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_RotationDamping = 0.1f;
  [Tooltip("Should the object rotate in the direction that it is moving?")]
  [SerializeField]
  protected bool m_RotateInMoveDirection;
  [Tooltip("When the velocity and torque have a square magnitude value less than the specified value the object will be considered settled.")]
  [SerializeField]
  protected float m_SettleThreshold;
  [Tooltip("Specifies if the collider should settle on its side or upright. The higher the value the more likely the collider will settle on its side. This is only used for CapsuleColliders and BoxColliders.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_SidewaysSettleThreshold = 0.75f;
  [Tooltip("Starts to rotate to the settle rotation when the velocity magnitude is less than the specified values.")]
  [SerializeField]
  protected float m_StartSidewaysVelocityMagnitude = 3f;
  [Tooltip("The layers that the object can collide with.")]
  [SerializeField]
  protected LayerMask m_ImpactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Water | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("The identifier that is used when the object collides with another object.")]
  [SerializeField]
  protected SurfaceImpact m_SurfaceImpact;
  [Tooltip("When a force is applied the multiplier will modify the magnitude of the force.")]
  [SerializeField]
  protected float m_ForceMultiplier;
  [Tooltip("Specifies how the object should behave after hitting another collider.")]
  [FormerlySerializedAs("m_BounceMode")]
  [SerializeField]
  protected TrajectoryObject.CollisionMode m_CollisionMode = TrajectoryObject.CollisionMode.Reflect;
  [Tooltip("If the object can reflect, specifies the multiplier to apply to the reflect velocity.")]
  [FormerlySerializedAs("m_BounceMultiplier")]
  [Range(0.0f, 4f)]
  [SerializeField]
  protected float m_ReflectMultiplier = 1f;
  [Tooltip("The maximum number of objects the projectile can collide with at a time.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 5;
  [Tooltip("The maximum number of positions any single curve amplitude can contain.")]
  [SerializeField]
  protected int m_MaxPositionCount = 200;
  [Tooltip("The audio that should be looped while the object is active.")]
  [SerializeField]
  protected AudioClipSet m_ActiveAudioClipSet = new AudioClipSet();
  [SerializeField]
  protected bool m_LookTarget;
  [SerializeField]
  protected Quaternion m_Rotation;
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  protected Collider m_Collider;
  protected GameObject m_Originator;
  protected Transform m_OriginatorTransform;
  protected UltimateCharacterLocomotion m_OriginatorCharacterLocomotion;
  private LineRenderer m_LineRenderer;
  protected RaycastHit m_RaycastHit;
  protected Collider[] m_ColliderHit;
  protected bool m_Destroyed;
  private List<Vector3> m_Positions;
  private Vector3 m_Gravity;
  protected Vector3 m_NormalizedGravity;
  protected Vector3 m_Velocity;
  protected Vector3 m_Torque;
  private bool m_DeterminedRotation;
  private bool m_SettleSideways;
  private bool m_OriginatorCollisionCheck;
  private float m_TimeScale;
  private bool m_AutoDisable;
  private bool m_MovementSettled;
  private bool m_RotationSettled;
  private bool m_InCollision;
  private bool m_Collided;
  private Vector3 startPos;
  private float maxDistance;
  private bool checkMaxDistance;
  private Transform m_Platform;
  private Vector3 m_PlatformRelativePosition;
  private Quaternion m_PrevPlatformRotation;

  public int EntityIndex
  {
    get => this.index;
    set => this.index = value;
  }

  public float Mass
  {
    get => this.m_Mass;
    set => this.m_Mass = value;
  }

  public float StartVelocityMultiplier
  {
    get => this.m_StartVelocityMultiplier;
    set => this.m_StartVelocityMultiplier = value;
  }

  public float GravityMagnitude
  {
    get => this.m_GravityMagnitude;
    set => this.m_GravityMagnitude = value;
  }

  public float Speed
  {
    get => this.m_Speed;
    set => this.m_Speed = value;
  }

  public float AcceleSpeed
  {
    get => this.m_AcceleSpeed;
    set => this.m_AcceleSpeed = value;
  }

  public float RotationSpeed
  {
    get => this.m_RotationSpeed;
    set => this.m_RotationSpeed = value;
  }

  public float Damping
  {
    get => this.m_Damping;
    set => this.m_Damping = value;
  }

  public float RotationDamping
  {
    get => this.m_RotationDamping;
    set => this.m_RotationDamping = value;
  }

  public bool RotateInMoveDirection
  {
    get => this.m_RotateInMoveDirection;
    set => this.m_RotateInMoveDirection = value;
  }

  public float SettleThreshold
  {
    get => this.m_SettleThreshold;
    set => this.m_SettleThreshold = value;
  }

  public float SidewaysSettleThreshold
  {
    get => this.m_SidewaysSettleThreshold;
    set => this.m_SidewaysSettleThreshold = value;
  }

  public float StartSidewaysVelocityMagnitude
  {
    get => this.m_StartSidewaysVelocityMagnitude;
    set => this.m_StartSidewaysVelocityMagnitude = value;
  }

  public LayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public SurfaceImpact SurfaceImpact
  {
    get => this.m_SurfaceImpact;
    set => this.m_SurfaceImpact = value;
  }

  public float ForceMultiplier
  {
    get => this.m_ForceMultiplier;
    set => this.m_ForceMultiplier = value;
  }

  public TrajectoryObject.CollisionMode Collision
  {
    get => this.m_CollisionMode;
    set => this.m_CollisionMode = value;
  }

  public float ReflectMultiplier
  {
    get => this.m_ReflectMultiplier;
    set => this.m_ReflectMultiplier = value;
  }

  public AudioClipSet ActiveAudioClipSet
  {
    get => this.m_ActiveAudioClipSet;
    set => this.m_ActiveAudioClipSet = value;
  }

  public Quaternion Rotation
  {
    get => this.m_Rotation;
    set => this.m_Rotation = value;
  }

  public bool LookTarget
  {
    get => this.m_LookTarget;
    set => this.m_LookTarget = value;
  }

  public Vector3 DeltaPosition
  {
    get => this.m_Velocity * this.m_Speed * this.m_TimeScale * Time.fixedDeltaTime * Time.timeScale;
  }

  public GameObject Originator => this.m_Originator;

  public Vector3 Velocity => this.m_Velocity;

  public Vector3 Torque => this.m_Torque;

  public LineRenderer LineRenderer => this.m_LineRenderer;

  protected bool AutoDisable
  {
    set => this.m_AutoDisable = value;
  }

  public float MaxDistance
  {
    get => this.maxDistance;
    set => this.maxDistance = value;
  }

  public bool CheckMaxDistance
  {
    get => this.checkMaxDistance;
    set => this.checkMaxDistance = value;
  }

  protected virtual void Awake()
  {
    Rigidbody component = this.GetComponent<Rigidbody>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
    {
      component.useGravity = false;
      component.isKinematic = true;
    }
    bool flag;
    if ((flag = this.m_ActiveAudioClipSet.AudioClips != null && this.m_ActiveAudioClipSet.AudioClips.Length != 0 && (UnityEngine.Object) this.m_ActiveAudioClipSet.AudioClips[0] != (UnityEngine.Object) null) || (UnityEngine.Object) this.m_SurfaceImpact != (UnityEngine.Object) null)
    {
      AudioManager.Register(this.gameObject);
      if (flag)
        AudioManager.SetReserveCount(this.gameObject, 1);
    }
    this.enabled = this.m_InitializeOnEnable;
  }

  protected virtual void OnEnable()
  {
    if (!this.m_InitializeOnEnable)
      return;
    this.InitializeComponentReferences();
    this.Initialize(Vector3.zero, Vector3.zero, (GameObject) null, false, -this.m_Transform.up);
  }

  public void SimulateTrajectory(GameObject originator, Vector3 startPosition, Vector3 endPosition)
  {
    this.Initialize(this.CalculateVelocity(startPosition, endPosition), Vector3.zero, originator);
    if ((UnityEngine.Object) this.m_LineRenderer == (UnityEngine.Object) null)
      this.m_LineRenderer = this.gameObject.AddComponent<LineRenderer>();
    if (this.m_Positions == null)
      this.m_Positions = new List<Vector3>();
    else
      this.m_Positions.Clear();
    this.m_Positions.Add(startPosition);
    this.SimulateTrajectory(startPosition, this.m_Transform.rotation, this.m_Positions, 0);
    this.m_Positions[this.m_Positions.Count - 1] = endPosition;
    this.m_LineRenderer.positionCount = this.m_Positions.Count;
    this.m_LineRenderer.SetPositions(this.m_Positions.ToArray());
    this.m_MovementSettled = this.m_RotationSettled = false;
    this.m_Collided = false;
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = false;
    this.enabled = false;
  }

  public void SimulateTrajectory(
    GameObject originator,
    Vector3 position,
    Quaternion rotation,
    Vector3 velocity,
    Vector3 torque)
  {
    this.Initialize(velocity, torque, originator, false);
    if ((UnityEngine.Object) this.m_LineRenderer == (UnityEngine.Object) null)
      this.m_LineRenderer = this.gameObject.AddComponent<LineRenderer>();
    if (this.m_Positions == null)
      this.m_Positions = new List<Vector3>();
    else
      this.m_Positions.Clear();
    this.m_Positions.Add(position);
    this.SimulateTrajectory(position, rotation, this.m_Positions, 0);
    this.m_LineRenderer.positionCount = this.m_Positions.Count;
    this.m_LineRenderer.SetPositions(this.m_Positions.ToArray());
    this.m_MovementSettled = this.m_RotationSettled = false;
    this.m_InCollision = false;
    this.m_Collided = false;
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = false;
    this.enabled = false;
  }

  public void ClearTrajectory()
  {
    if ((UnityEngine.Object) this.m_LineRenderer == (UnityEngine.Object) null)
      return;
    this.m_LineRenderer.positionCount = 0;
    if (!((UnityEngine.Object) this.m_Originator != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_Originator, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
    this.m_Originator = (GameObject) null;
    this.m_OriginatorCharacterLocomotion = (UltimateCharacterLocomotion) null;
  }

  public Vector3 CalculateVelocity(Vector3 startPosition, Vector3 endPosition)
  {
    Vector3 vector3 = endPosition - startPosition;
    return vector3 - this.m_Gravity * 0.5f + vector3 * 0.02f;
  }

  public void SimulateTrajectory(
    GameObject originator,
    Vector3 velocity,
    Vector3 torque,
    List<Vector3> positions,
    int positionsSkip)
  {
    this.Initialize(velocity, torque, originator, false);
    this.SimulateTrajectory(this.m_Transform.position, this.m_Transform.rotation, positions, positionsSkip);
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = false;
    this.enabled = false;
  }

  public void SimulateTrajectory(
    Vector3 position,
    Quaternion rotation,
    List<Vector3> positions,
    int positionsSkip)
  {
    for (int index1 = 0; index1 < this.m_MaxPositionCount; ++index1)
    {
      for (int index2 = 0; index2 < positionsSkip + 1; ++index2)
      {
        if (!this.Move(ref position, rotation))
        {
          this.SimulateTrajectory(position, rotation, positions, positionsSkip);
          return;
        }
        this.Rotate(position, ref rotation);
      }
      positions.Add(position);
      if (this.m_MovementSettled && this.m_RotationSettled)
        break;
    }
  }

  public virtual void Initialize(Vector3 velocity, Vector3 torque, GameObject originator)
  {
    this.Initialize(velocity, torque, originator, true);
  }

  public virtual void Initialize(
    Vector3 velocity,
    Vector3 torque,
    GameObject originator,
    bool originatorCollisionCheck)
  {
    this.Initialize(velocity, torque, originator, originatorCollisionCheck, Vector3.down);
  }

  public virtual void Initialize(
    Vector3 velocity,
    Vector3 torque,
    GameObject originator,
    bool originatorCollisionCheck,
    Vector3 defaultNormalizedGravity)
  {
    this.InitializeComponentReferences();
    this.m_Velocity = velocity / this.m_Mass * this.m_StartVelocityMultiplier;
    this.m_Torque = torque;
    this.SetOriginator(originator, defaultNormalizedGravity);
    this.m_Gravity = this.m_NormalizedGravity * this.m_GravityMagnitude;
    this.m_OriginatorCollisionCheck = (UnityEngine.Object) this.m_Originator != (UnityEngine.Object) null;
    this.m_Platform = (Transform) null;
    this.m_MovementSettled = this.m_RotationSettled = false;
    this.m_InCollision = false;
    this.m_Collided = false;
    this.startPos = this.m_Transform.position;
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = true;
    this.m_ActiveAudioClipSet.PlayAudioClip(this.m_GameObject, 0, true);
    this.enabled = true;
    int layer = this.m_GameObject.layer;
    if (originatorCollisionCheck)
    {
      UltimateCharacterLocomotion cachedComponent = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(originator.gameObject);
      if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
        cachedComponent.AddIgnoredCollider(this.m_Collider);
    }
    if (originatorCollisionCheck && this.OverlapCast(this.m_Transform.position, this.m_Transform.rotation))
    {
      this.OnCollision(new RaycastHit?());
      if (this.m_CollisionMode == TrajectoryObject.CollisionMode.Collide)
        this.m_MovementSettled = this.m_RotationSettled = true;
      else if (this.m_CollisionMode != TrajectoryObject.CollisionMode.Ignore)
        this.m_Velocity = Vector3.Reflect(this.m_Velocity, -this.m_OriginatorTransform.forward) * this.m_ReflectMultiplier;
    }
    this.m_GameObject.layer = layer;
  }

  protected void SetOriginator(GameObject originator, Vector3 defaultNormalizedGravity)
  {
    if ((UnityEngine.Object) this.m_Originator == (UnityEngine.Object) originator)
      return;
    if ((UnityEngine.Object) originator != (UnityEngine.Object) null)
    {
      this.m_Originator = originator;
      this.m_OriginatorTransform = this.m_Originator.transform;
      this.m_OriginatorCharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Originator);
      if ((UnityEngine.Object) this.m_OriginatorCharacterLocomotion != (UnityEngine.Object) null)
      {
        this.m_NormalizedGravity = this.m_OriginatorCharacterLocomotion.GravityDirection;
        this.m_TimeScale = this.m_OriginatorCharacterLocomotion.TimeScale;
        Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_Originator, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
      }
      else
      {
        this.m_NormalizedGravity = defaultNormalizedGravity;
        this.m_TimeScale = 1f;
      }
    }
    else
    {
      this.m_NormalizedGravity = defaultNormalizedGravity;
      this.m_TimeScale = 1f;
      this.m_OriginatorTransform = (Transform) null;
    }
  }

  private bool OverlapCast(Vector3 position, Quaternion rotation)
  {
    if ((UnityEngine.Object) this.m_OriginatorTransform == (UnityEngine.Object) null || (UnityEngine.Object) this.m_Collider == (UnityEngine.Object) null)
      return false;
    int num = 0;
    if (this.m_Collider is SphereCollider)
    {
      SphereCollider collider = this.m_Collider as SphereCollider;
      num = Physics.OverlapSphereNonAlloc(MathUtility.TransformPoint(position, this.m_Transform.rotation, collider.center), collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_ColliderHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is CapsuleCollider)
    {
      CapsuleCollider collider = this.m_Collider as CapsuleCollider;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider, position, rotation, out firstEndCap, out secondEndCap);
      num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_ColliderHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is BoxCollider)
    {
      BoxCollider collider = this.m_Collider as BoxCollider;
      num = Physics.OverlapBoxNonAlloc(MathUtility.TransformPoint(position, this.m_Transform.rotation, collider.center), Vector3.Scale(collider.size, collider.transform.lossyScale) / 2f, this.m_ColliderHit, this.m_Transform.rotation, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    if (num > 0)
    {
      for (int index = 0; index < num; ++index)
      {
        if (!this.m_ColliderHit[index].transform.IsChildOf(this.m_OriginatorTransform) && (UnityEngine.Object) this.m_ColliderHit[index].gameObject != (UnityEngine.Object) this.gameObject)
          return true;
      }
    }
    return false;
  }

  protected void InitializeComponentReferences()
  {
    this.m_Destroyed = false;
    if ((UnityEngine.Object) this.m_GameObject != (UnityEngine.Object) null)
      return;
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    Collider[] components = this.GetComponents<Collider>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (!components[index].isTrigger && components[index].enabled && (components[index] is SphereCollider || components[index] is CapsuleCollider || components[index] is BoxCollider))
      {
        this.m_Collider = components[index];
        break;
      }
    }
    this.m_LineRenderer = this.GetComponent<LineRenderer>();
    this.m_ColliderHit = new Collider[this.m_MaxCollisionCount];
  }

  public void ResetCollider()
  {
    Collider[] components = this.GetComponents<Collider>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (!components[index].isTrigger && components[index].enabled && (components[index] is SphereCollider || components[index] is CapsuleCollider || components[index] is BoxCollider))
      {
        this.m_Collider = components[index];
        break;
      }
    }
  }

  protected virtual void FixedUpdate()
  {
    if (this.m_Destroyed)
      return;
    Vector3 position = this.m_Transform.position;
    Quaternion rotation1 = this.m_Transform.rotation;
    int layer = this.m_GameObject.layer;
    this.m_GameObject.layer = LayerManager.IgnoreRaycast;
    if (!this.Move(ref position, rotation1))
      this.Move(ref position, rotation1);
    if (this.checkMaxDistance && (double) Vector3.Distance(position, this.startPos) >= (double) this.maxDistance)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.gameObject, "OnEntityDestroySelf");
    }
    else
    {
      if (this.enabled)
      {
        if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null)
        {
          position += this.m_Platform.TransformPoint(this.m_PlatformRelativePosition) - position;
          this.m_PlatformRelativePosition = this.m_Platform.InverseTransformPoint(position);
        }
        this.m_Transform.position = position;
        this.Rotate(position, ref rotation1);
        if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null)
        {
          rotation1 *= this.m_Platform.rotation * Quaternion.Inverse(this.m_PrevPlatformRotation);
          this.m_PrevPlatformRotation = this.m_Platform.rotation;
        }
        if (this.m_LookTarget)
        {
          Quaternion rotation2 = this.m_Rotation;
          float num = this.m_TimeScale * Time.fixedDeltaTime * Time.timeScale;
          rotation1 = Quaternion.Slerp(rotation1, this.m_Rotation, this.m_RotationSpeed * num);
        }
        this.m_Transform.rotation = rotation1;
      }
      this.m_GameObject.layer = layer;
      if (!this.m_AutoDisable || !this.m_MovementSettled || !this.m_RotationSettled)
        return;
      this.enabled = false;
    }
  }

  private bool Move(ref Vector3 position, Quaternion rotation)
  {
    if (this.m_MovementSettled && this.m_RotationSettled && (double) this.m_SettleThreshold > 0.0)
      return true;
    if ((double) this.m_Velocity.sqrMagnitude < (double) this.m_SettleThreshold && this.m_RotationSettled && this.SingleCast(position, rotation, this.m_NormalizedGravity * 0.01f))
    {
      this.m_MovementSettled = true;
      return true;
    }
    float num1 = Time.fixedDeltaTime * Time.timeScale;
    this.m_Velocity += this.m_Gravity * num1;
    this.m_Velocity *= Mathf.Clamp01((float) (1.0 - (double) this.m_Damping * (double) num1));
    this.m_Speed += this.m_AcceleSpeed * num1;
    this.m_Speed = Mathf.Max(this.m_Speed, 0.0f);
    Vector3 vector3 = position + this.m_Velocity * this.m_Speed * num1;
    Vector3 direction = vector3 - position;
    if (this.SingleCast(position, rotation, direction))
    {
      if (this.m_RaycastHit.transform.gameObject.layer == LayerManager.MovingPlatform)
      {
        if ((UnityEngine.Object) this.m_RaycastHit.transform != (UnityEngine.Object) this.m_Platform)
        {
          this.m_Platform = this.m_RaycastHit.transform;
          this.m_PlatformRelativePosition = this.m_Platform.InverseTransformPoint(position);
          this.m_PrevPlatformRotation = this.m_Platform.rotation;
        }
      }
      else
        this.m_Platform = (Transform) null;
      if (!this.m_InCollision)
      {
        this.m_InCollision = true;
        this.OnCollision(new RaycastHit?(this.m_RaycastHit));
      }
      if (this.m_CollisionMode == TrajectoryObject.CollisionMode.Collide)
      {
        this.m_Velocity = Vector3.zero;
        this.m_Torque = Vector3.zero;
        this.m_MovementSettled = true;
        this.enabled = false;
        return true;
      }
      if (this.m_CollisionMode != TrajectoryObject.CollisionMode.Ignore)
      {
        Vector3 inDirection = this.m_CollisionMode != TrajectoryObject.CollisionMode.RandomReflect ? this.m_Velocity : Quaternion.AngleAxis((float) UnityEngine.Random.Range(-70, 70), this.m_RaycastHit.normal) * this.m_Velocity;
        float num2 = (UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null ? Mathf.Clamp01(1f - MathUtility.FrictionValue(this.m_Collider.material, this.m_RaycastHit.collider.material, true)) : 0.0f;
        this.m_Velocity = Vector3.Reflect(inDirection, this.m_RaycastHit.normal) * num2 * this.m_ReflectMultiplier;
        if ((double) this.m_Velocity.magnitude < (double) this.m_StartSidewaysVelocityMagnitude)
          this.m_MovementSettled = true;
        this.m_Collided = true;
        return false;
      }
    }
    else
    {
      this.m_Platform = (Transform) null;
      this.m_InCollision = false;
    }
    position = vector3;
    return true;
  }

  protected virtual void OnCollision(RaycastHit? hit)
  {
    if (!hit.HasValue || !hit.HasValue)
      return;
    this.m_ActiveAudioClipSet.Stop(this.m_GameObject, 0);
    if ((UnityEngine.Object) hit.Value.rigidbody != (UnityEngine.Object) null)
      hit.Value.rigidbody.AddForceAtPosition(this.m_Velocity, hit.Value.point);
    if (!((UnityEngine.Object) this.m_SurfaceImpact != (UnityEngine.Object) null))
      return;
    SurfaceManager.SpawnEffect(hit.Value, this.m_SurfaceImpact, this.m_NormalizedGravity, this.m_TimeScale, this.m_GameObject);
  }

  protected virtual bool SingleCast(Vector3 position, Quaternion rotation, Vector3 direction)
  {
    bool flag;
    if (this.m_Collider is SphereCollider)
    {
      SphereCollider collider = this.m_Collider as SphereCollider;
      if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
        return false;
      flag = Physics.SphereCast(position, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), direction.normalized, out this.m_RaycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is CapsuleCollider)
    {
      CapsuleCollider collider = this.m_Collider as CapsuleCollider;
      if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
        return false;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider, position, rotation, out firstEndCap, out secondEndCap);
      float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider);
      flag = Physics.CapsuleCast(firstEndCap, secondEndCap, radius, direction.normalized, out this.m_RaycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is BoxCollider)
    {
      BoxCollider collider = this.m_Collider as BoxCollider;
      if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
        return false;
      flag = Physics.BoxCast(this.m_Transform.TransformPoint(collider.center), collider.size / 4f, direction.normalized, out this.m_RaycastHit, this.m_Transform.rotation, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else
      flag = Physics.Raycast(position, direction.normalized, out this.m_RaycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    if (this.m_OriginatorCollisionCheck && (UnityEngine.Object) this.m_OriginatorTransform != (UnityEngine.Object) null)
    {
      if (flag && this.m_RaycastHit.transform.IsChildOf(this.m_OriginatorTransform))
        flag = false;
      else
        this.m_OriginatorCollisionCheck = false;
    }
    return flag;
  }

  private void Rotate(Vector3 position, ref Quaternion rotation)
  {
    if ((this.m_CollisionMode == TrajectoryObject.CollisionMode.Collide || this.m_Collided) && ((double) this.m_Torque.sqrMagnitude < (double) this.m_SettleThreshold || this.m_MovementSettled))
    {
      if (this.m_Collider is CapsuleCollider || this.m_Collider is BoxCollider)
      {
        if (!this.m_RotationSettled)
        {
          Vector3 upwards = -this.m_NormalizedGravity;
          Vector3 lhs = upwards;
          if (this.SingleCast(position, rotation, this.m_NormalizedGravity * 0.01f))
            lhs = this.m_RaycastHit.normal;
          float num1 = Mathf.Abs(Vector3.Dot(lhs, rotation * Vector3.up));
          if ((double) num1 > 0.0001 && (double) num1 < 0.9999)
          {
            Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(Quaternion.LookRotation(Vector3.forward, upwards), rotation).eulerAngles;
            if (!this.m_DeterminedRotation)
            {
              this.m_SettleSideways = (double) num1 < (double) this.m_SidewaysSettleThreshold;
              this.m_DeterminedRotation = true;
            }
            eulerAngles.x = 0.0f;
            eulerAngles.z = !this.m_SettleSideways ? ((double) MathUtility.ClampInnerAngle(eulerAngles.z) < 0.0 ? 270f : 90f) : ((double) Mathf.Abs(MathUtility.ClampInnerAngle(eulerAngles.z)) < 90.0 ? 0.0f : 180f);
            Quaternion b = MathUtility.TransformQuaternion(Quaternion.LookRotation(Vector3.forward, upwards), Quaternion.Euler(eulerAngles));
            float num2 = this.m_TimeScale * Time.fixedDeltaTime * Time.timeScale;
            rotation = Quaternion.Slerp(rotation, b, this.m_RotationSpeed * num2);
          }
          else
          {
            this.m_Torque = Vector3.zero;
            this.m_RotationSettled = true;
          }
        }
      }
      else
      {
        this.m_Torque = Vector3.zero;
        this.m_RotationSettled = true;
      }
    }
    if (this.m_RotateInMoveDirection && (double) this.m_Velocity.sqrMagnitude > 0.0)
      rotation = Quaternion.LookRotation(this.m_Velocity.normalized, -this.m_Gravity);
    this.m_Torque *= Mathf.Clamp01(1f - this.m_RotationDamping);
    Quaternion rotation1 = rotation * Quaternion.Euler(this.m_Torque);
    int num = 0;
    if (this.m_Collider is CapsuleCollider)
    {
      CapsuleCollider collider = this.m_Collider as CapsuleCollider;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider, position, rotation1, out firstEndCap, out secondEndCap);
      num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, collider.radius * MathUtility.CapsuleColliderHeightMultiplier(collider), this.m_ColliderHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is BoxCollider)
    {
      BoxCollider collider = this.m_Collider as BoxCollider;
      if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
        return;
      num = Physics.OverlapBoxNonAlloc(MathUtility.TransformPoint(position, this.m_Transform.rotation, collider.center), Vector3.Scale(collider.size, collider.transform.lossyScale) / 2f, this.m_ColliderHit, this.m_Transform.rotation, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else if (this.m_Collider is SphereCollider)
    {
      SphereCollider collider = this.m_Collider as SphereCollider;
      num = Physics.OverlapSphereNonAlloc(position, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_ColliderHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    if (num != 0)
      return;
    rotation = rotation1;
  }

  protected void Stop()
  {
    this.m_Velocity = this.m_Torque = Vector3.zero;
    this.m_MovementSettled = this.m_RotationSettled = true;
  }

  public void AddTorque(Vector3 torque) => this.m_Torque += torque;

  public void AddForce(Vector3 force, int frames) => this.AddForce(force);

  public void AddForce(Vector3 force)
  {
    this.m_Velocity += force / this.m_Mass * this.m_ForceMultiplier;
    if (!this.m_MovementSettled)
      return;
    this.m_MovementSettled = false;
  }

  private void OnChangeTimeScale(float timeScale) => this.m_TimeScale = timeScale;

  public virtual void OnDisable()
  {
    if ((UnityEngine.Object) this.m_Originator != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_Originator, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
      this.m_Originator = (GameObject) null;
    }
    this.m_Destroyed = true;
  }

  public enum CollisionMode
  {
    Collide,
    Reflect,
    RandomReflect,
    Ignore,
  }
}
