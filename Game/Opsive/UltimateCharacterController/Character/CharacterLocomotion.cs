// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CharacterLocomotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

[RequireComponent(typeof (Rigidbody))]
public abstract class CharacterLocomotion : StateBehavior, IForceObject
{
  private const float c_SlopeLimitSpacing = 0.3f;
  private float c_ColliderSpacing_originValue = 0.1f;
  [Tooltip("Should root motion be used to move the character?")]
  [SerializeField]
  protected bool m_UseRootMotionPosition;
  [Tooltip("If using root motion, applies a multiplier to the root motion delta position while on the ground.")]
  [SerializeField]
  protected float m_RootMotionSpeedMultiplier = 1f;
  [Tooltip("If using root motion, applies a multiplier to the root motion delta position while in the air.")]
  [SerializeField]
  protected float m_RootMotionAirForceMultiplier = 1f;
  [Tooltip("Should root motion be used to rotate the character?")]
  [SerializeField]
  protected bool m_UseRootMotionRotation;
  [Tooltip("If using root motion, applies a multiplier to the root motion delta rotation.")]
  [SerializeField]
  protected float m_RootMotionRotationMultiplier = 1f;
  [Tooltip("The rate at which the character can rotate. Only used by non-root motion characters.")]
  [SerializeField]
  protected float m_MotorRotationSpeed = 10f;
  [Tooltip("Should forces be applied independent of the framerate? If false it will be applied independent of time. This is only necessary for the Update loop.")]
  [SerializeField]
  protected bool m_FramerateIndependentForce;
  [Tooltip("The mass of the character.")]
  [SerializeField]
  protected float m_Mass = 100f;
  [Tooltip("Specifies the width of the characters skin, use for ground detection.")]
  [SerializeField]
  protected float m_SkinWidth = 0.08f;
  [Tooltip("The maximum object slope angle that the character can traverse (in degrees).")]
  [SerializeField]
  protected float m_SlopeLimit = 40f;
  protected float m_JumpSlopeLimit = 90f;
  [Tooltip("The maximum height that the character can step on top of.")]
  [SerializeField]
  protected float m_MaxStepHeight = 0.35f;
  [Tooltip("The rate at which the character's motor force accelerates while on the ground. Only used by non-root motion characters.")]
  [SerializeField]
  protected Vector3 m_MotorAcceleration = new Vector3(0.18f, 0.0f, 0.18f);
  [Tooltip("The rate at which the character's motor force decelerates while on the ground. Only used by non-root motion characters.")]
  [SerializeField]
  protected float m_MotorDamping = 0.27f;
  [Tooltip("The rate at which the character's motor force accelerates while in the air. Only used by non-root motion characters.")]
  [SerializeField]
  protected Vector3 m_MotorAirborneAcceleration = new Vector3(0.12f, 0.0f, 0.12f);
  [Tooltip("The rate at which the character's motor force decelerates while in the air. Only used by non-root motion characters.")]
  [SerializeField]
  protected float m_MotorAirborneDamping = 0.3f;
  [Tooltip("A multiplier which is applied to the motor while moving backwards.")]
  [SerializeField]
  protected float m_MotorBackwardsMultiplier = 0.7f;
  [Tooltip("A (0-1) value specifying the amount of influence the previous acceleration direction has on the current velocity.")]
  [SerializeField]
  protected float m_PreviousAccelerationInfluence = 1f;
  [Tooltip("Should the motor force be adjusted while on a slope?")]
  [SerializeField]
  protected bool m_AdjustMotorForceOnSlope = true;
  [Tooltip("If adjusting the motor force on a slope, the force multiplier when on an upward slope.")]
  [SerializeField]
  protected float m_MotorSlopeForceUp = 1f;
  [Tooltip("If adjusting the motor force on a slope, the force multiplier when on a downward slope.")]
  [SerializeField]
  protected float m_MotorSlopeForceDown = 1.25f;
  [Tooltip("The rate at which the character's external force decelerates.")]
  [SerializeField]
  protected float m_ExternalForceDamping = 0.1f;
  [Tooltip("The rate at which the character's external force decelerates while in the air.")]
  [SerializeField]
  protected float m_ExternalForceAirDamping = 0.05f;
  [Tooltip("Should the character stick to the ground?")]
  [SerializeField]
  protected bool m_StickToGround = true;
  private bool m_SkipSmoothRotation;
  [Tooltip("If the character is sticking to the ground, specifies how sticky the ground is. A higher value means the ground is more sticky.")]
  [SerializeField]
  protected float m_Stickiness = 0.2f;
  [Tooltip("The local time scale of the character.")]
  [SerializeField]
  protected float m_TimeScale = 1f;
  [Tooltip("Should gravity be applied?")]
  [SerializeField]
  protected bool m_UseGravity = true;
  [Tooltip("The normalized direction of the gravity force.")]
  [SerializeField]
  protected Vector3 m_GravityDirection = new Vector3(0.0f, -1f, 0.0f);
  [Tooltip("A amount of gravity force to apply.")]
  [SerializeField]
  protected float m_GravityMagnitude = 5.22f;
  [Tooltip("Can the character detect horizontal collisions?")]
  [SerializeField]
  protected bool m_DetectHorizontalCollisions = true;
  [Tooltip("Can the character detect vertical collisions?")]
  [SerializeField]
  protected bool m_DetectVerticalCollisions = true;
  [Tooltip("The layers that can act as colliders for the character.")]
  [SerializeField]
  protected LayerMask m_ColliderLayerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("The maximum number of colliders that the character can detect.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 100;
  [Tooltip("The maximum number of frames that the soft force can be distributed by.")]
  [SerializeField]
  protected int m_MaxSoftForceFrames = 100;
  [Tooltip("The maximum number of collision checks that should be performed when rotating.")]
  [SerializeField]
  protected int m_RotationCollisionCheckCount = 10;
  [Tooltip("The maximum number of iterations to detect collision overlaps.")]
  [SerializeField]
  protected int m_MaxOverlapIterations = 6;
  [Tooltip("A curve specifying the amount to move when gliding along a wall. The x variable represents the dot product between the character look direction and wall normal. An x value of 0 means the character is looking directly at the wall. An x value of 1 indicates the character is looking parallel to the wall.")]
  [SerializeField]
  protected AnimationCurve m_WallGlideCurve = new AnimationCurve(new Keyframe[3]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(0.1f, 1.5f, 0.0f, 0.0f),
    new Keyframe(1f, 1.5f)
  });
  [Tooltip("A multiplier to apply when hitting a wall. Allows for the character to bounce off of a wall.")]
  [SerializeField]
  protected float m_WallBounceModifier = 1f;
  [Tooltip("Should the character stick to the moving platform? If false the character will inherit the moving platform's momentum when the platform stops quickly.")]
  [SerializeField]
  protected bool m_StickToMovingPlatform = true;
  [Tooltip("The velocity magnitude required for the character to separate from the moving platform due to a sudden moving platform stop.")]
  [SerializeField]
  protected float m_MovingPlatformSeperationVelocity = 5f;
  [Tooltip("The maximum speed of the platform that the character should stick when the platform collides with the character from a horizontal position.")]
  [SerializeField]
  protected float m_MinHorizontalMovingPlatformStickSpeed = 2f;
  [Tooltip("The rate at which the character's moving platform force decelerates when the character is no longer on the platform.")]
  [SerializeField]
  protected float m_MovingPlatformForceDamping;
  [Tooltip("An array of bones that should be smoothed by the Kinematic Object Manager.")]
  [SerializeField]
  protected Transform[] m_SmoothedBones;
  [SerializeField]
  protected bool m_LockX;
  [SerializeField]
  protected bool m_LockY;
  [SerializeField]
  protected bool m_LockZ;
  [SerializeField]
  protected bool m_LockXAxis;
  [SerializeField]
  protected bool m_LockYAxis;
  [SerializeField]
  protected bool m_LockZAxis;
  [SerializeField]
  private bool m_SynchronousMove;
  [SerializeField]
  private bool m_SynchronousRot;
  private bool leftRightSwitchMode;
  private PriorityDataStructure<PriorityFloat> m_GravityManager;
  private float m_GravityCorrectionFix = 1f;
  protected Transform m_Transform;
  private Rigidbody m_Rigidbody;
  protected AnimatorMonitor m_AnimatorMonitor;
  protected Collider[] m_Colliders;
  private Collider[] m_IgnoredColliders;
  protected int m_ColliderCount;
  private int m_IgnoredColliderCount;
  private GameObject[] m_ColliderGameObjects;
  private GameObject[] m_IgnoredColliderGameObjects;
  protected CharacterLayerManager m_CharacterLayerManager;
  private RaycastHit m_GroundRaycastHit;
  private Vector3 m_GroundRaycastOrigin;
  private Transform m_GroundHitTransform;
  private RaycastHit m_HorizontalRaycastHit;
  protected RaycastHit[] m_RaycastHits;
  private RaycastHit[] m_CombinedRaycastHits;
  private Collider[] m_OverlapColliderHit;
  private RaycastHit m_BlankRaycastHit;
  private Ray m_SlopeRay;
  private RaycastHit m_RaycastHit;
  private Vector3 m_Up;
  private float m_Height;
  private float m_Radius = float.MaxValue;
  private Vector3 m_MotorThrottle;
  private Quaternion m_MotorRotation;
  private Quaternion m_PrevMotorRotation;
  private Vector3 temp_MoveDirection;
  private bool m_IgnoreLocalMove;
  protected Quaternion m_Torque = Quaternion.identity;
  protected Quaternion m_ExtraTorque = Quaternion.identity;
  private Vector3 m_PrevPosition;
  private Vector3 m_Velocity;
  private bool m_CheckRotationCollision;
  private bool m_AllowUseGravity = true;
  private bool m_ForceUseGravity;
  private bool m_AllowRootMotionPosition = true;
  private bool m_AllowRootMotionRotation = true;
  private bool m_ForceRootMotionPosition;
  private bool m_ForceRootMotionRotation;
  private bool m_AllowHorizontalCollisionDetection = true;
  private bool m_ForceHorizontalCollisionDetection;
  private bool m_AllowVerticalCollisionDetection = true;
  private bool m_ForceVerticalCollisionDetection;
  protected Vector3 m_AnimatorDeltaPosition;
  protected Quaternion m_AnimatorDeltaRotation;
  private Vector3 m_LocalRootMotionForce;
  private Quaternion m_LocalRootMotionRotation = Quaternion.identity;
  private float m_SlopeFactor = 1f;
  private Vector3 _m_ExternalForce;
  private Vector3 m_sustainedForce;
  protected float m_GravityAmount;
  protected float m_MaxGravityAmount;
  private Vector3[] m_SoftForceFrames;
  protected UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();
  protected UnityEngineUtility.GroundPriorityRaycastHitComparer m_GroundPriorityComparer = new UnityEngineUtility.GroundPriorityRaycastHitComparer();
  private Dictionary<RaycastHit, int> m_ColliderIndexMap;
  private int[] m_ColliderLayers;
  private int[] m_IgnoredColliderLayers;
  protected Vector2 m_InputVector;
  protected Vector3 m_DeltaRotation;
  protected bool m_Grounded = true;
  private bool m_CollisionLayerEnabled = true;
  private bool m_AlignToGravity;
  private bool m_SmoothGravityYawDelta;
  private bool m_ManualMove;
  private bool m_IsDead;
  protected Transform m_Platform;
  private Vector3 m_PlatformRelativePosition;
  private Quaternion m_PlatformRotationOffset;
  protected Quaternion m_PlatformTorque = Quaternion.identity;
  private Vector3 m_PlatformMovement;
  private Vector3 m_PlatformVelocity;
  private bool m_GroundedMovingPlatform;
  private bool m_PlatformOverride;
  private bool m_checkSlopeMove;
  protected Vector3 m_PlatformDisconnectVelocity;
  protected Quaternion m_PlatformDisconnectTorque = Quaternion.identity;
  private bool m_ApplyPlatformDisconnectMovement;
  protected float m_PlatformDisconnectVelocityMaxMagnitude = 0.01f;
  protected float m_PlatformDisconnectTorqueMaxMagnitude = 0.01f;
  private Vector3 m_lastSlopeDirection = Vector3.zero;
  private float m_slopeAdjustmentStrength;

  private float c_ColliderSpacing => this.c_ColliderSpacing_originValue;

  private float c_ColliderSpacingCubed
  {
    get
    {
      return this.c_ColliderSpacing_originValue * this.c_ColliderSpacing_originValue * this.c_ColliderSpacing_originValue * this.c_ColliderSpacing_originValue;
    }
  }

  public bool LeftRightSwitchMode
  {
    get => this.leftRightSwitchMode;
    set => this.leftRightSwitchMode = value;
  }

  public float ColliderSpacing => this.c_ColliderSpacing;

  public float ColliderSpacingCubed => this.c_ColliderSpacingCubed;

  public float SlopeLimitSpacing => 0.3f;

  public bool UseRootMotionPosition
  {
    get => this.m_UseRootMotionPosition;
    set => this.m_UseRootMotionPosition = value;
  }

  public float RootMotionSpeedMultiplier
  {
    get => this.m_RootMotionSpeedMultiplier;
    set => this.m_RootMotionSpeedMultiplier = value;
  }

  public float RootMotionAirForceMultiplier
  {
    get => this.m_RootMotionAirForceMultiplier;
    set => this.m_RootMotionAirForceMultiplier = value;
  }

  public bool UseRootMotionRotation
  {
    get => this.m_UseRootMotionRotation;
    set => this.m_UseRootMotionRotation = value;
  }

  public float RootMotionRotationMultiplier
  {
    get => this.m_RootMotionRotationMultiplier;
    set => this.m_RootMotionRotationMultiplier = value;
  }

  public float MotorRotationSpeed
  {
    get => this.m_MotorRotationSpeed;
    set => this.m_MotorRotationSpeed = value;
  }

  public bool FramerateIndependentForce
  {
    get => this.m_FramerateIndependentForce;
    set => this.m_FramerateIndependentForce = value;
  }

  public float Mass
  {
    get => this.m_Mass;
    set => this.m_Mass = value;
  }

  public float ColliderSpacing_originValue
  {
    get => this.c_ColliderSpacing_originValue;
    set => this.c_ColliderSpacing_originValue = value;
  }

  public float SkinWidth
  {
    get => this.m_SkinWidth;
    set => this.m_SkinWidth = value;
  }

  public float SlopeLimit
  {
    get => this.m_SlopeLimit;
    set => this.m_SlopeLimit = value;
  }

  public float JumpSlopeLimit
  {
    get => this.m_JumpSlopeLimit;
    set => this.m_JumpSlopeLimit = value;
  }

  public float MaxStepHeight
  {
    get => this.m_MaxStepHeight;
    set => this.m_MaxStepHeight = value;
  }

  public Vector3 MotorAcceleration
  {
    get => this.m_MotorAcceleration;
    set => this.m_MotorAcceleration = value;
  }

  public float MotorDamping
  {
    get => this.m_MotorDamping;
    set => this.m_MotorDamping = value;
  }

  public Vector3 MotorAirborneAcceleration
  {
    get => this.m_MotorAirborneAcceleration;
    set => this.m_MotorAirborneAcceleration = value;
  }

  public float MotorAirborneDamping
  {
    get => this.m_MotorAirborneDamping;
    set => this.m_MotorAirborneDamping = value;
  }

  public float MotorBackwardsMultiplier
  {
    get => this.m_MotorBackwardsMultiplier;
    set => this.m_MotorBackwardsMultiplier = value;
  }

  public float PreviousAccelerationInfluence
  {
    get => this.m_PreviousAccelerationInfluence;
    set => this.m_PreviousAccelerationInfluence = value;
  }

  public bool AdjustMotorForceOnSlope
  {
    get => this.m_AdjustMotorForceOnSlope;
    set => this.m_AdjustMotorForceOnSlope = value;
  }

  public float MotorSlopeForceUp
  {
    get => this.m_MotorSlopeForceUp;
    set => this.m_MotorSlopeForceUp = value;
  }

  public float MotorSlopeForceDown
  {
    get => this.m_MotorSlopeForceDown;
    set => this.m_MotorSlopeForceDown = value;
  }

  public float ExternalForceDamping
  {
    get => this.m_ExternalForceDamping;
    set => this.m_ExternalForceDamping = value;
  }

  public float ExternalForceAirDamping
  {
    get => this.m_ExternalForceAirDamping;
    set => this.m_ExternalForceAirDamping = value;
  }

  public bool StickToGround
  {
    get => this.m_StickToGround;
    set => this.m_StickToGround = value;
  }

  public float Stickiness
  {
    get => this.m_Stickiness;
    set => this.m_Stickiness = value;
  }

  public virtual float TimeScale
  {
    get => this.m_TimeScale;
    set => this.m_TimeScale = value;
  }

  public bool UseGravity
  {
    get => this.m_UseGravity;
    set => this.m_UseGravity = value;
  }

  public Vector3 GravityDirection
  {
    get => this.m_GravityDirection;
    set
    {
      this.m_GravityDirection = value;
      this.m_GravityDirection.Normalize();
    }
  }

  public void AddGravity(PriorityFloat data) => this.m_GravityManager.Add(data);

  public void RemoveGravity(PriorityFloat data) => this.m_GravityManager.Remove(data);

  public void SetGravityCorrectionFix(float value) => this.m_GravityCorrectionFix = value;

  public float GravityMagnitude
  {
    get
    {
      return (float) (this.m_GravityManager?.GetTopPriorityData()?.value ?? 9.8000001907348633) * this.m_GravityCorrectionFix;
    }
  }

  public bool DetectHorizontalCollisions
  {
    get => this.m_DetectHorizontalCollisions;
    set => this.m_DetectHorizontalCollisions = value;
  }

  public bool DetectVerticalCollisions
  {
    get => this.m_DetectVerticalCollisions;
    set => this.m_DetectVerticalCollisions = value;
  }

  public LayerMask ColliderLayerMask
  {
    get => this.m_ColliderLayerMask;
    set => this.m_ColliderLayerMask = value;
  }

  public int MaxCollisionCount => this.m_MaxCollisionCount;

  public int MaxSoftForceFrames => this.m_MaxSoftForceFrames;

  public int RotationCollisionCheckCount
  {
    get => this.m_RotationCollisionCheckCount;
    set => this.m_RotationCollisionCheckCount = value;
  }

  public int MaxOverlapIterations
  {
    get => this.m_MaxOverlapIterations;
    set => this.m_MaxOverlapIterations = value;
  }

  public AnimationCurve WallGlideCurve
  {
    get => this.m_WallGlideCurve;
    set => this.m_WallGlideCurve = value;
  }

  public float WallBounceModifier
  {
    get => this.m_WallBounceModifier;
    set => this.m_WallBounceModifier = value;
  }

  public bool StickToMovingPlatform
  {
    get => this.m_StickToMovingPlatform;
    set => this.m_StickToMovingPlatform = value;
  }

  public float MovingPlatformSeperationVelocity
  {
    get => this.m_MovingPlatformSeperationVelocity;
    set => this.m_MovingPlatformSeperationVelocity = value;
  }

  public float MinHorizontalMovingPlatformStickSpeed
  {
    get => this.m_MinHorizontalMovingPlatformStickSpeed;
    set => this.m_MinHorizontalMovingPlatformStickSpeed = value;
  }

  public float MovingPlatformForceDamping
  {
    get => this.m_MovingPlatformForceDamping;
    set => this.m_MovingPlatformForceDamping = value;
  }

  public bool LockX
  {
    get => this.m_LockX;
    set => this.m_LockX = value;
  }

  public bool LockY
  {
    get => this.m_LockY;
    set => this.m_LockY = value;
  }

  public bool LockZ
  {
    get => this.m_LockZ;
    set => this.m_LockZ = value;
  }

  public bool LockXAxis
  {
    get => this.m_LockXAxis;
    set => this.m_LockXAxis = value;
  }

  public bool LockYAxis
  {
    get => this.m_LockYAxis;
    set => this.m_LockYAxis = value;
  }

  public bool LockZAxis
  {
    get => this.m_LockZAxis;
    set => this.m_LockZAxis = value;
  }

  public Transform[] SmoothedBones
  {
    get => this.m_SmoothedBones;
    set => this.m_SmoothedBones = value;
  }

  public bool SynchronousMove
  {
    get => this.m_SynchronousMove;
    set => this.m_SynchronousMove = value;
  }

  public bool SynchronousRot
  {
    get => this.m_SynchronousRot;
    set => this.m_SynchronousRot = value;
  }

  private Vector3 m_MoveDirection
  {
    get => this.temp_MoveDirection;
    set => this.temp_MoveDirection = value;
  }

  private Vector3 m_ExternalForce
  {
    get => this._m_ExternalForce;
    set
    {
      if (value.IsNaN())
      {
        LogManager.LogError(" value.IsNaN()!");
        this._m_ExternalForce = Vector3.zero;
      }
      else
        this._m_ExternalForce = value;
    }
  }

  public Collider[] Colliders => this.m_Colliders;

  public Collider[] IgnoredColliders => this.m_IgnoredColliders;

  public int ColliderCount => this.m_ColliderCount;

  public bool AllowUseGravity
  {
    set => this.m_AllowUseGravity = value;
  }

  public bool ForceUseGravity
  {
    set => this.m_ForceUseGravity = value;
  }

  public bool UsingGravity
  {
    get => (this.m_UseGravity || this.m_ForceUseGravity) && this.m_AllowUseGravity;
  }

  public bool AllowRootMotionPosition
  {
    set => this.m_AllowRootMotionPosition = value;
  }

  public bool ForceRootMotionPosition
  {
    set => this.m_ForceRootMotionPosition = value;
  }

  public bool UsingRootMotionPosition
  {
    get
    {
      return (this.m_UseRootMotionPosition || this.m_ForceRootMotionPosition) && this.m_AllowRootMotionPosition;
    }
  }

  public bool AllowRootMotionRotation
  {
    set => this.m_AllowRootMotionRotation = value;
  }

  public bool ForceRootMotionRotation
  {
    set => this.m_ForceRootMotionRotation = value;
  }

  public bool UsingRootMotionRotation
  {
    get
    {
      return (this.m_UseRootMotionRotation || this.m_ForceRootMotionRotation) && this.m_AllowRootMotionRotation;
    }
  }

  public AnimatorMonitor GetMonitor => this.m_AnimatorMonitor;

  public Vector3 AnimatorDeltaPosition
  {
    get => this.m_AnimatorDeltaPosition;
    set => this.m_AnimatorDeltaPosition = value;
  }

  public Quaternion AnimatorDeltaRotation
  {
    get => this.m_AnimatorDeltaRotation;
    set => this.m_AnimatorDeltaRotation = value;
  }

  public bool AllowHorizontalCollisionDetection
  {
    set => this.m_AllowHorizontalCollisionDetection = value;
  }

  public bool ForceHorizontalCollisionDetection
  {
    set => this.m_ForceHorizontalCollisionDetection = value;
  }

  public bool UsingHorizontalCollisionDetection
  {
    get
    {
      return (this.m_DetectHorizontalCollisions || this.m_ForceHorizontalCollisionDetection) && this.m_AllowHorizontalCollisionDetection;
    }
  }

  public bool AllowVerticalCollisionDetection
  {
    set => this.m_AllowVerticalCollisionDetection = value;
  }

  public bool ForceVerticalCollisionDetection
  {
    set => this.m_ForceVerticalCollisionDetection = value;
  }

  public bool UsingVerticalCollisionDetection
  {
    get
    {
      return (this.m_DetectVerticalCollisions || this.m_ForceVerticalCollisionDetection) && this.m_AllowVerticalCollisionDetection;
    }
  }

  public bool CheckSlopeMove
  {
    get => this.m_checkSlopeMove;
    set => this.m_checkSlopeMove = value;
  }

  public CharacterLayerManager GetCharacterLayerManager() => this.m_CharacterLayerManager;

  [@NonSerialized]
  public Vector3 MoveDirection
  {
    get => this.m_MoveDirection;
    set => this.m_MoveDirection = value;
  }

  [@NonSerialized]
  public Quaternion Torque
  {
    get => this.m_Torque;
    set => this.m_Torque = value;
  }

  public Quaternion ExtraTorque
  {
    get => this.m_ExtraTorque;
    set
    {
      this.m_ExtraTorque = value;
      this.m_Torque *= value;
    }
  }

  public Vector3 LocomotionVelocity
  {
    get => this.m_Velocity - this.m_PlatformVelocity;
    protected set => this.m_Velocity = value;
  }

  public Vector3 LocalLocomotionVelocity
  {
    get => this.m_Transform.InverseTransformDirection(this.m_Velocity - this.m_PlatformVelocity);
  }

  [Snapshot]
  public Vector3 Up
  {
    get => this.m_Up;
    protected set => this.m_Up = value;
  }

  public float Height => this.m_Height;

  public float Radius => this.m_Radius;

  public Vector3 Center
  {
    get
    {
      return this.m_Transform.InverseTransformPoint(this.m_Transform.position + this.m_Up * this.m_Height / 2f);
    }
  }

  [Snapshot]
  public bool Grounded
  {
    get => this.m_Grounded;
    protected set => this.m_Grounded = value;
  }

  public Vector3 LocalExternalForce
  {
    get => this.m_Transform.InverseTransformDirection(this.m_ExternalForce);
  }

  public RaycastHit GroundRaycastHit => this.m_GroundRaycastHit;

  public RaycastHit HorizontalRaycastHit => this.m_HorizontalRaycastHit;

  public float TimeScaleSquared => this.m_TimeScale * this.m_TimeScale;

  public Transform Platform => this.m_Platform;

  public Vector3 PlatformMovement => this.m_PlatformMovement;

  public Quaternion PlatformTorque => this.m_PlatformTorque;

  public bool CollisionLayerEnabled => this.m_CollisionLayerEnabled;

  [@NonSerialized]
  public bool AlignToGravity
  {
    get => this.m_AlignToGravity;
    set => this.m_AlignToGravity = value;
  }

  [@NonSerialized]
  public bool SmoothGravityYawDelta
  {
    get => this.m_SmoothGravityYawDelta;
    set => this.m_SmoothGravityYawDelta = value;
  }

  [@NonSerialized]
  public bool ManualMove
  {
    get => this.m_ManualMove;
    set => this.m_ManualMove = value;
  }

  [@NonSerialized]
  public bool IsDead
  {
    get => this.m_IsDead;
    set => this.m_IsDead = value;
  }

  [Snapshot]
  public Vector3 PlatformVelocity
  {
    get => this.m_PlatformVelocity;
    set => this.m_PlatformVelocity = value;
  }

  [Snapshot]
  protected float SlopeFactor
  {
    get => this.m_SlopeFactor;
    set => this.m_SlopeFactor = value;
  }

  [@NonSerialized]
  public Vector3 Velocity
  {
    get => this.m_Velocity;
    set => this.m_Velocity = value;
  }

  public Vector3 LocalVelocity => this.m_Transform.InverseTransformDirection(this.m_Velocity);

  [Snapshot]
  public Vector3 MotorThrottle
  {
    get => this.m_MotorThrottle;
    set => this.m_MotorThrottle = value;
  }

  [Snapshot]
  public Quaternion MotorRotation
  {
    get => this.m_MotorRotation;
    set => this.m_MotorRotation = value;
  }

  [Snapshot]
  public Quaternion PrevMotorRotation
  {
    get => this.m_PrevMotorRotation;
    set => this.m_PrevMotorRotation = value;
  }

  [Snapshot]
  public Vector3 ExternalForce
  {
    get => this.m_ExternalForce;
    protected set
    {
      if (value.IsNaN())
        LogManager.LogError($" m_ExternalForce.IsNaN()!!  m_TimeScale{this.m_TimeScale} " + $"当前 FramerateDeltaTime{TimeUtility.FramerateDeltaTime} " + $" 当前力：{this.m_ExternalForce} m_MotorThrottle {this.m_MotorThrottle} m_GravityAmount {this.m_GravityAmount} m_GravityDirection{this.m_GravityDirection}");
      this.m_ExternalForce = value;
    }
  }

  [Snapshot]
  public float GravityAmount
  {
    get => this.m_GravityAmount;
    set => this.m_GravityAmount = math.max(this.MaxGravityAmount, value);
  }

  public float MaxGravityAmount
  {
    get => this.m_MaxGravityAmount;
    set => this.m_MaxGravityAmount = value;
  }

  [Snapshot]
  protected Vector3 PrevPosition
  {
    get => this.m_PrevPosition;
    set => this.m_PrevPosition = value;
  }

  [Snapshot]
  protected Vector3 PlatformRelativePosition
  {
    get => this.m_PlatformRelativePosition;
    set => this.m_PlatformRelativePosition = value;
  }

  public bool IgnoreLocalMove
  {
    get => this.m_IgnoreLocalMove;
    set => this.m_IgnoreLocalMove = value;
  }

  protected override void Awake()
  {
    this.m_Transform = this.transform;
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.gameObject);
    this.m_AnimatorMonitor = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this.gameObject);
    base.Awake();
    this.m_Up = this.m_Transform.up;
    this.m_PrevPosition = this.m_Transform.position;
    this.m_MotorRotation = this.m_PrevMotorRotation = this.m_Transform.rotation;
    this.m_GravityDirection = -this.m_Up;
    this.m_Rigidbody = this.GetComponent<Rigidbody>();
    this.m_Rigidbody.mass = this.m_Mass;
    this.m_Rigidbody.isKinematic = true;
    this.m_Rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    Collider[] componentsInChildren = this.GetComponentsInChildren<Collider>();
    List<Collider> colliderList = new List<Collider>();
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (componentsInChildren[index].gameObject.name != "DroppingAbsorb")
        colliderList.Add(componentsInChildren[index]);
    }
    Collider[] array = colliderList.ToArray();
    this.m_Colliders = new Collider[array.Length];
    this.m_IgnoredColliders = new Collider[array.Length];
    this.m_CheckRotationCollision = (UnityEngine.Object) this.GetComponentInChildren<CapsuleColliderPositioner>(true) != (UnityEngine.Object) null;
    for (int index = 0; index < array.Length; ++index)
    {
      if (array[index].enabled && !array[index].isTrigger)
      {
        if (!MathUtility.InLayerMask(array[index].gameObject.layer, (int) this.m_ColliderLayerMask) || !(array[index] is CapsuleCollider) && !(array[index] is SphereCollider))
        {
          this.m_IgnoredColliders[this.m_IgnoredColliderCount] = array[index];
          ++this.m_IgnoredColliderCount;
        }
        else
        {
          this.m_Colliders[this.m_ColliderCount] = array[index];
          ++this.m_ColliderCount;
          float num1 = MathUtility.LocalColliderHeight(this.m_Transform, array[index]);
          if ((double) num1 > (double) this.m_Height)
            this.m_Height = num1;
          float num2 = !(array[index] is CapsuleCollider) ? (array[index] as SphereCollider).radius : (array[index] as CapsuleCollider).radius;
          if ((double) num2 < (double) this.m_Radius)
            this.m_Radius = num2;
          if (!this.m_CheckRotationCollision)
            this.m_CheckRotationCollision = this.CanCauseRotationCollision(array[index]);
        }
      }
    }
    if (this.m_Colliders.Length != this.m_ColliderCount)
      Array.Resize<Collider>(ref this.m_Colliders, this.m_ColliderCount);
    if (this.m_Colliders.Length == 0)
      Debug.LogWarning((object) $"Warning: The character {this.name} doesn't contain any colliders. Only capsule and sphere colliders are supported.", (UnityEngine.Object) this);
    if (this.m_IgnoredColliders.Length != this.m_IgnoredColliderCount)
      Array.Resize<Collider>(ref this.m_IgnoredColliders, this.m_IgnoredColliderCount);
    this.m_ColliderGameObjects = new GameObject[this.m_Colliders.Length];
    for (int index = 0; index < this.m_ColliderGameObjects.Length; ++index)
      this.m_ColliderGameObjects[index] = this.m_Colliders[index].gameObject;
    this.m_IgnoredColliderGameObjects = new GameObject[this.m_IgnoredColliders.Length];
    for (int index = 0; index < this.m_IgnoredColliderGameObjects.Length; ++index)
      this.m_IgnoredColliderGameObjects[index] = this.m_IgnoredColliders[index].gameObject;
    this.m_RaycastHits = new RaycastHit[this.m_MaxCollisionCount];
    if (this.m_Colliders.Length > 1)
    {
      this.m_ColliderIndexMap = new Dictionary<RaycastHit, int>((IEqualityComparer<RaycastHit>) new UnityEngineUtility.RaycastHitEqualityComparer());
      this.m_CombinedRaycastHits = new RaycastHit[this.m_RaycastHits.Length * this.m_Colliders.Length];
    }
    this.m_ColliderLayers = new int[this.m_Colliders.Length];
    this.m_IgnoredColliderLayers = new int[this.m_IgnoredColliders.Length];
    this.m_OverlapColliderHit = new Collider[this.m_MaxCollisionCount];
    this.m_SoftForceFrames = new Vector3[this.m_MaxSoftForceFrames];
    this.m_GravityManager = new PriorityDataStructure<PriorityFloat>();
  }

  protected virtual void OnEnable() => this.ResetRotationPosition();

  private bool CanCauseRotationCollision(Collider rotationCollider)
  {
    Vector3 vector3_1;
    if (rotationCollider is CapsuleCollider)
    {
      CapsuleCollider capsuleCollider = rotationCollider as CapsuleCollider;
      Transform transform = rotationCollider.transform;
      Vector3 vector3_2 = this.m_Transform.InverseTransformDirection(transform.TransformPoint(capsuleCollider.center) - this.m_Transform.position);
      if ((double) Mathf.Abs(vector3_2.x) > 9.9999997473787516E-05 || (double) Mathf.Abs(vector3_2.z) > 9.9999997473787516E-05)
        return true;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(capsuleCollider, transform.position, transform.rotation, out firstEndCap, out secondEndCap);
      vector3_1 = this.m_Transform.InverseTransformDirection(firstEndCap - secondEndCap);
    }
    else
      vector3_1 = this.m_Transform.InverseTransformDirection(rotationCollider.transform.TransformPoint((rotationCollider as SphereCollider).center) - this.m_Transform.position);
    return (double) Mathf.Abs(vector3_1.x) > 9.9999997473787516E-05 || (double) Mathf.Abs(vector3_1.z) > 9.9999997473787516E-05;
  }

  public virtual void Start()
  {
    this.EnableColliderCollisionLayer(false);
    this.UpdateGroundState(this.CheckGround(), false);
    this.m_MoveDirection = Vector3.zero;
    this.EnableColliderCollisionLayer(true);
  }

  public virtual void Move(float horizontalMovement, float forwardMovement, float deltaYawRotation)
  {
    if ((double) this.m_TimeScale == 0.0 || (double) Time.deltaTime == 0.0)
      return;
    this.m_InputVector.x = horizontalMovement;
    this.m_InputVector.y = forwardMovement;
    this.m_DeltaRotation.Set(0.0f, deltaYawRotation, 0.0f);
    this.EnableColliderCollisionLayer(false);
    this.UpdateUltimateLocomotion();
    this.UpdateAnimator();
    this.UpdatePositionAndRotation(false);
    this.UpdateExternalForces();
    this.EnableColliderCollisionLayer(true);
  }

  protected virtual void UpdateUltimateLocomotion()
  {
  }

  protected virtual void UpdateAnimator()
  {
  }

  private void UpdatePositionAndRotation(bool fromAnimatorMove)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null && this.m_AnimatorMonitor.AnimatorEnabled && !fromAnimatorMove == this.m_ManualMove)
      return;
    this.UpdatePositionAndRotation();
  }

  protected virtual void UpdatePositionAndRotation()
  {
    if (this.IsDead)
      return;
    bool collisionLayerEnabled = this.m_CollisionLayerEnabled;
    this.EnableColliderCollisionLayer(false);
    if (this.m_SynchronousMove || this.m_SynchronousRot)
      this.UpdatePlatformMovement();
    this.UpdateRotation();
    this.ApplyRotation();
    this.UpdateSlopeMovement();
    this.UpdatePosition();
    this.ApplyPosition();
    this.EnableColliderCollisionLayer(collisionLayerEnabled);
  }

  protected virtual void UpdateSlopeMovement()
  {
    if (!this.m_checkSlopeMove)
      return;
    bool flag1 = false;
    Vector3 vector3_1 = Vector3.up;
    if (this.m_Grounded && (UnityEngine.Object) this.m_GroundRaycastHit.transform != (UnityEngine.Object) null)
    {
      vector3_1 = this.m_GroundRaycastHit.normal;
      flag1 = true;
    }
    if (flag1)
    {
      float num1 = Vector3.Angle(vector3_1, this.m_Up);
      float magnitude1 = this.m_ExternalForce.magnitude;
      if (this.m_Grounded)
      {
        if ((double) num1 < 5.0)
          this.ExternalForce = this.m_Transform.forward * Vector3.ProjectOnPlane(this.m_ExternalForce, this.m_Up).magnitude + Vector3.Project(this.m_ExternalForce, this.m_Up);
        else
          this.ExternalForce = this.m_Transform.forward * magnitude1;
      }
      else if ((double) num1 > 5.0 && (double) num1 < (double) this.m_JumpSlopeLimit)
      {
        Vector3 normalized1 = Vector3.ProjectOnPlane(this.m_Transform.forward, vector3_1).normalized;
        if ((double) magnitude1 > 1.0)
          return;
        Vector3 vector3_2;
        int num2;
        if ((double) this.m_ExternalForce.y < -0.5)
        {
          vector3_2 = this.m_ExternalForce;
          num2 = (double) Vector3.Dot(vector3_2.normalized, Vector3.down) > 0.30000001192092896 ? 1 : 0;
        }
        else
          num2 = 0;
        bool flag2 = num2 != 0;
        if ((double) magnitude1 > 0.0099999997764825821 && !flag2)
        {
          Vector3 mExternalForce = this.m_ExternalForce;
          Vector3 normalized2 = mExternalForce.normalized;
          float b1 = Mathf.Clamp01(num1 / 30f);
          if ((double) Vector3.Dot(vector3_1, Vector3.up) < 0.800000011920929 && (double) Vector3.Dot(vector3_1, this.m_Transform.forward) < -0.30000001192092896)
            b1 = Mathf.Clamp01(b1 + 0.2f);
          this.m_slopeAdjustmentStrength = Mathf.Lerp(this.m_slopeAdjustmentStrength, b1, Time.deltaTime * 5f);
          float num3 = 0.5f + this.m_slopeAdjustmentStrength;
          if ((double) num1 > 10.0)
            ++num3;
          Vector3 vector3_3 = this.m_Up * num3;
          vector3_2 = normalized1 + vector3_3;
          Vector3 normalized3 = vector3_2.normalized;
          double adjustmentStrength = (double) this.m_slopeAdjustmentStrength;
          Vector3 vector3_4 = Vector3.Lerp(normalized2, normalized3, (float) adjustmentStrength);
          if ((double) vector3_4.y < 0.0)
          {
            vector3_4.y = 0.05f;
            vector3_4 = vector3_4.normalized;
          }
          float t = 0.3f;
          if ((double) num1 > 10.0)
            t = 0.5f;
          if (this.m_lastSlopeDirection != Vector3.zero)
            vector3_4 = Vector3.Lerp(this.m_lastSlopeDirection, vector3_4, t);
          this.m_lastSlopeDirection = vector3_4;
          float magnitude2 = Vector3.ProjectOnPlane(mExternalForce, this.m_Up).magnitude;
          float magnitude3 = Vector3.ProjectOnPlane(vector3_4, this.m_Up).magnitude;
          float b2;
          if ((double) magnitude3 > 0.0099999997764825821)
          {
            b2 = magnitude2 / magnitude3;
            if ((double) magnitude2 < 0.10000000149011612)
              b2 = Mathf.Max(0.8f, b2);
          }
          else
            b2 = 1f;
          float b3 = magnitude1 * b2;
          float num4 = Mathf.Max(magnitude1 * 0.5f, b3);
          if ((double) num1 > 10.0)
            num4 *= 1.5f;
          float num5 = 1.8f;
          if ((double) b2 > (double) num5)
            num4 = magnitude1 * num5;
          this.ExternalForce = vector3_4 * num4;
        }
        else
        {
          this.m_slopeAdjustmentStrength = Mathf.Lerp(this.m_slopeAdjustmentStrength, 0.0f, Time.deltaTime * 3f);
          this.m_lastSlopeDirection = Vector3.Lerp(this.m_lastSlopeDirection, Vector3.zero, Time.deltaTime * 3f);
        }
      }
      else
      {
        this.m_slopeAdjustmentStrength = Mathf.Lerp(this.m_slopeAdjustmentStrength, 0.0f, Time.deltaTime * 3f);
        this.m_lastSlopeDirection = Vector3.Lerp(this.m_lastSlopeDirection, Vector3.zero, Time.deltaTime * 3f);
      }
    }
    else
    {
      this.m_slopeAdjustmentStrength = Mathf.Lerp(this.m_slopeAdjustmentStrength, 0.0f, Time.deltaTime * 3f);
      this.m_lastSlopeDirection = Vector3.Lerp(this.m_lastSlopeDirection, Vector3.zero, Time.deltaTime * 3f);
    }
  }

  public void ResetPlatformMovement() => this.m_PlatformMovement = Vector3.zero;

  public void ForceUpdatePlatformMovement()
  {
    this.UpdatePlatformMovement();
    this.SyncPlatformMovement();
    this.SyncPlatfromRotation();
  }

  private void UpdatePlatformMovement()
  {
    if ((UnityEngine.Object) this.m_Platform == (UnityEngine.Object) null)
    {
      if (this.m_Grounded || !this.m_ApplyPlatformDisconnectMovement)
        return;
      this.m_ApplyPlatformDisconnectMovement = !this.m_Grounded && this.UpdatePlaformDisconnectMovement();
    }
    else
    {
      if (!this.m_GroundedMovingPlatform && !this.m_PlatformOverride)
      {
        int arrayCount = this.NonAllocCast(this.m_Transform.position - this.m_Platform.TransformPoint(this.m_PlatformRelativePosition), Vector3.zero);
        bool flag = false;
        for (int k = 0; k < arrayCount; ++k)
        {
          if ((UnityEngine.Object) QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_GroundPriorityComparer).transform == (UnityEngine.Object) this.m_Platform)
          {
            flag = true;
            break;
          }
        }
        if (!flag)
        {
          this.UpdateMovingPlatformTransform((Transform) null, false);
          return;
        }
      }
      if (this.m_SynchronousMove)
        this.SyncPlatformMovement();
      if (!this.m_SynchronousRot)
        return;
      this.SyncPlatfromRotation();
    }
  }

  public void SyncPlatfromRotation()
  {
    if ((UnityEngine.Object) this.m_Platform == (UnityEngine.Object) null)
      return;
    Quaternion rotation1 = this.m_Platform.rotation;
    this.m_PlatformTorque = MathUtility.InverseTransformQuaternion(rotation1, this.m_PlatformRotationOffset) * Quaternion.Inverse(MathUtility.InverseTransformQuaternion(rotation1, this.m_Transform.rotation * Quaternion.Inverse(rotation1)));
    if (!this.m_AlignToGravity)
    {
      Quaternion rotation2 = this.m_Transform.rotation;
      Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(rotation2, this.m_PlatformTorque).eulerAngles;
      eulerAngles.x = eulerAngles.z = 0.0f;
      this.m_PlatformTorque = MathUtility.TransformQuaternion(rotation2, Quaternion.Euler(eulerAngles));
    }
    this.m_Torque *= this.m_PlatformTorque;
  }

  public void SyncPlatformMovement()
  {
    if ((UnityEngine.Object) this.m_Platform == (UnityEngine.Object) null)
      return;
    this.m_PlatformMovement = this.m_Platform.TransformPoint(this.m_PlatformRelativePosition) - this.m_Transform.position;
    this.m_MoveDirection += this.m_PlatformMovement;
    Vector3 vector3 = this.m_PlatformMovement / (this.m_TimeScale * Time.deltaTime);
    if (!this.m_StickToMovingPlatform && (double) vector3.sqrMagnitude < (double) this.m_PlatformVelocity.sqrMagnitude && (double) (vector3 - this.m_PlatformVelocity).magnitude > (double) this.m_MovingPlatformSeperationVelocity)
      this.AddForce(this.m_PlatformMovement, 1, false, true);
    this.m_PlatformVelocity = vector3;
  }

  protected virtual bool UpdatePlaformDisconnectMovement()
  {
    float maxDegreesDelta = this.m_MovingPlatformForceDamping * (this.m_TimeScale * TimeUtility.FramerateDeltaTime);
    this.m_PlatformDisconnectVelocity /= 1f + maxDegreesDelta;
    this.m_MoveDirection += this.m_PlatformDisconnectVelocity * Time.deltaTime;
    this.m_PlatformDisconnectTorque = Quaternion.RotateTowards(this.m_PlatformDisconnectTorque, Quaternion.identity, maxDegreesDelta);
    this.m_Torque *= this.m_PlatformDisconnectTorque;
    return (double) this.m_PlatformDisconnectVelocity.magnitude > (double) this.m_PlatformDisconnectVelocityMaxMagnitude || (double) Quaternion.Angle(this.m_PlatformDisconnectTorque, Quaternion.identity) > (double) this.m_PlatformDisconnectTorqueMaxMagnitude;
  }

  public void SkipSmoothRotationImmediate() => this.m_SkipSmoothRotation = true;

  protected virtual void UpdateRotation()
  {
    Quaternion quaternion1 = this.m_Transform.rotation * this.m_Torque;
    Quaternion quaternion2;
    if (this.UsingRootMotionRotation)
    {
      quaternion2 = quaternion1 * this.m_LocalRootMotionRotation;
      if (this.m_AlignToGravity)
        quaternion2 *= Quaternion.Euler(this.m_DeltaRotation);
    }
    else if (this.m_AlignToGravity)
    {
      if (this.m_SmoothGravityYawDelta && !this.m_SkipSmoothRotation)
        this.m_DeltaRotation.y = !this.leftRightSwitchMode ? Mathf.LerpAngle(0.0f, MathUtility.ClampInnerAngle(this.m_DeltaRotation.y), this.m_MotorRotationSpeed * this.m_TimeScale * TimeUtility.DeltaTimeScaled) : Mathf.Lerp(0.0f, this.m_DeltaRotation.y, this.m_MotorRotationSpeed * this.m_TimeScale * TimeUtility.DeltaTimeScaled);
      quaternion2 = quaternion1 * Quaternion.Euler(this.m_DeltaRotation);
    }
    else
      quaternion2 = Quaternion.Slerp(quaternion1, quaternion1 * Quaternion.Euler(this.m_DeltaRotation), this.m_MotorRotationSpeed * this.m_TimeScale * TimeUtility.DeltaTimeScaled);
    this.m_SkipSmoothRotation = false;
    Quaternion rotationDelta = Quaternion.Inverse(quaternion1) * quaternion2;
    this.m_LocalRootMotionRotation = Quaternion.identity;
    Quaternion quaternion3 = this.CheckRotation(rotationDelta, false);
    if (this.m_LockXAxis)
      quaternion3.x = 0.0f;
    if (this.m_LockYAxis)
      quaternion3.y = 0.0f;
    if (this.m_LockZAxis)
      quaternion3.z = 0.0f;
    this.m_Torque *= quaternion3;
  }

  public Quaternion CheckRotation(Quaternion rotationDelta, bool forceCheck)
  {
    if (!this.UsingHorizontalCollisionDetection || !this.m_CheckRotationCollision || !(rotationDelta != Quaternion.identity))
      return rotationDelta;
    if (this.m_ColliderCount > 1)
      this.m_ColliderIndexMap.Clear();
    for (int index1 = 0; index1 < this.m_ColliderCount; ++index1)
    {
      if (forceCheck || this.CanCauseRotationCollision(this.m_Colliders[index1]))
      {
        Quaternion a = rotationDelta;
        for (int index2 = 0; index2 < this.m_RotationCollisionCheckCount; ++index2)
        {
          rotationDelta = Quaternion.Slerp(a, Quaternion.identity, (float) index2 / (float) (this.m_RotationCollisionCheckCount - 1));
          Matrix4x4 childMatrices = MathUtility.ApplyRotationToChildMatrices(this.m_Colliders[index1].transform, this.m_Transform, rotationDelta);
          Vector3 vector3 = MathUtility.PositionFromMatrix(childMatrices);
          Quaternion quaternion = MathUtility.QuaternionFromMatrix(childMatrices);
          int num;
          if (this.m_Colliders[index1] is CapsuleCollider)
          {
            CapsuleCollider collider = this.m_Colliders[index1] as CapsuleCollider;
            collider.radius += this.c_ColliderSpacing;
            Vector3 firstEndCap;
            Vector3 secondEndCap;
            MathUtility.CapsuleColliderEndCaps(collider, vector3, quaternion, out firstEndCap, out secondEndCap);
            num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_OverlapColliderHit, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
          }
          else
          {
            SphereCollider collider = this.m_Colliders[index1] as SphereCollider;
            collider.radius += this.c_ColliderSpacing;
            num = Physics.OverlapSphereNonAlloc(vector3, collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider), this.m_OverlapColliderHit, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
          }
          bool flag = false;
          if (num > 0)
          {
            for (int index3 = 0; index3 < num; ++index3)
            {
              Vector3 direction;
              if (Physics.ComputePenetration(this.m_Colliders[index1], vector3, quaternion, this.m_OverlapColliderHit[index3], this.m_OverlapColliderHit[index3].transform.position, this.m_OverlapColliderHit[index3].transform.rotation, out direction, out float _) && (double) Vector3.Angle(this.m_Transform.rotation * rotationDelta * Vector3.up, direction) > (double) this.m_SlopeLimit + 0.30000001192092896)
              {
                flag = true;
                break;
              }
            }
          }
          if (this.m_Colliders[index1] is CapsuleCollider)
            (this.m_Colliders[index1] as CapsuleCollider).radius -= this.c_ColliderSpacing;
          else
            (this.m_Colliders[index1] as SphereCollider).radius -= this.c_ColliderSpacing;
          if (!flag)
            break;
        }
      }
    }
    return rotationDelta;
  }

  protected virtual void ApplyRotation()
  {
    this.m_Transform.rotation = MathUtility.Round(this.m_Transform.rotation * this.m_Torque, 1000000);
    this.m_Up = this.m_Transform.up;
    this.m_MotorRotation = this.m_Transform.rotation;
    this.m_Torque = Quaternion.identity;
    if (!((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null))
      return;
    this.m_PlatformRotationOffset = this.m_MotorRotation * Quaternion.Inverse(this.m_Platform.rotation);
  }

  protected virtual void UpdatePosition()
  {
    this.UpdateMotorThrottle();
    float num = (float) ((double) this.m_TimeScale * (double) Time.timeScale * (this.m_FramerateIndependentForce ? 1.0 : (double) TimeUtility.FramerateDeltaTime));
    Vector3 vector3 = this.m_ExternalForce * num + (this.UsingRootMotionPosition ? 1f : num) * this.m_MotorThrottle - this.m_GravityAmount * num * this.m_GravityDirection + this.m_sustainedForce;
    this.m_sustainedForce = Vector3.zero;
    if (this.m_LockX)
      vector3 = vector3.WithX(0.0f);
    if (this.m_LockY && this.m_AnimatorMonitor.GetRotationType() != AnimatorMonitor.MonitorRotationType.Fly)
      vector3 = vector3.WithY(0.0f);
    if (this.m_LockZ)
      vector3 = vector3.WithZ(0.0f);
    if (vector3.IsNaN())
      LogManager.LogError($" deltaMove.IsNaN()!!  当前deltaTime{Time.deltaTime} 当前deltaTime: {num}," + $"当前 FramerateDeltaTime{TimeUtility.FramerateDeltaTime} " + $" 当前力：{this.m_ExternalForce} 位移值 {vector3} m_MotorThrottle {this.m_MotorThrottle} m_GravityAmount {this.m_GravityAmount} m_GravityDirection{this.m_GravityDirection}");
    this.m_MoveDirection += vector3;
    this.DeflectHorizontalCollisions();
    this.DeflectVerticalCollisions();
  }

  private void PreventGroundPenetration(float originalVerticalPosition, Vector3 localOriginalMove)
  {
    Vector3 vector3_1 = this.m_Transform.InverseTransformDirection(this.m_MoveDirection);
    bool flag1 = (double) vector3_1.y < -0.0099999997764825821;
    bool flag2 = !this.m_Grounded && ((double) Mathf.Abs(vector3_1.x) > (double) Mathf.Abs(localOriginalMove.x) * 2.0 || (double) Mathf.Abs(vector3_1.z) > (double) Mathf.Abs(localOriginalMove.z) * 2.0);
    if (this.m_Grounded && !flag2 || !flag1 && !flag2)
      return;
    Vector3 vector3_2 = this.m_Transform.position + this.m_MoveDirection;
    float maxDistance = this.m_Height * 0.8f;
    Vector3 vector3_3 = this.m_Up * (this.m_Height * 0.4f);
    RaycastHit hitInfo;
    if (!Physics.Raycast(vector3_2 + vector3_3, -this.m_Up, out hitInfo, maxDistance, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore))
      return;
    float num1 = hitInfo.distance - this.m_Height * 0.4f;
    float num2 = this.c_ColliderSpacing * 1.5f;
    if ((double) num1 >= (double) num2 || (double) Vector3.Dot(hitInfo.normal, this.m_Up) <= 0.699999988079071)
      return;
    float num3 = num2 - num1;
    Vector3 direction = vector3_1;
    if ((double) direction.y >= 0.0)
      return;
    float y = this.m_Transform.InverseTransformDirection(this.m_Up * num3).y;
    direction.y = Mathf.Max(direction.y, y);
    if (flag2)
    {
      float num4 = 1.8f;
      direction.x = Mathf.Sign(direction.x) * Mathf.Min(Mathf.Abs(direction.x), Mathf.Abs(localOriginalMove.x) * num4);
      direction.z = Mathf.Sign(direction.z) * Mathf.Min(Mathf.Abs(direction.z), Mathf.Abs(localOriginalMove.z) * num4);
    }
    this.m_MoveDirection = this.m_Transform.TransformDirection(direction);
  }

  protected virtual void UpdateMotorThrottle()
  {
    if (this.UsingRootMotionPosition || (double) this.m_LocalRootMotionForce.sqrMagnitude > 0.0)
    {
      this.m_MotorThrottle = (this.m_Grounded ? 1f : this.m_RootMotionAirForceMultiplier) * this.m_SlopeFactor * MathUtility.TransformDirection(this.m_LocalRootMotionForce, this.m_MotorRotation);
    }
    else
    {
      float num = 1f;
      if ((double) this.m_InputVector.y < 0.0)
        num *= Mathf.Lerp(1f, this.m_MotorBackwardsMultiplier, Mathf.Abs(this.m_InputVector.y));
      Vector3 vector3_1 = MathUtility.InverseTransformDirection(this.m_MotorThrottle, this.m_PrevMotorRotation) * this.m_PreviousAccelerationInfluence;
      Quaternion rotation = Quaternion.Slerp(this.m_PrevMotorRotation, this.m_MotorRotation, this.m_PreviousAccelerationInfluence);
      Vector3 vector3_2 = (float) ((double) this.m_SlopeFactor * (double) num * 0.10000000149011612) * (this.m_Grounded ? this.m_MotorAcceleration : this.m_MotorAirborneAcceleration);
      Vector2 vector2 = this.m_InputVector.normalized * Mathf.Max(Mathf.Abs(this.m_InputVector.x), Mathf.Abs(this.m_InputVector.y));
      this.m_MotorThrottle = MathUtility.TransformDirection(new Vector3(vector3_1.x + vector2.x * vector3_2.x, vector3_1.y, vector3_1.z + vector2.y * vector3_2.z), rotation);
      this.m_MotorThrottle /= (float) (1.0 + (this.m_Grounded ? (double) this.m_MotorDamping : (double) this.m_MotorAirborneDamping) * (double) this.m_TimeScale * (double) Time.timeScale);
    }
    this.m_PrevMotorRotation = this.m_MotorRotation;
    this.m_LocalRootMotionForce = Vector3.zero;
  }

  private void DeflectHorizontalCollisions()
  {
    this.m_HorizontalRaycastHit = this.m_BlankRaycastHit;
    if (!this.UsingHorizontalCollisionDetection)
      return;
    Vector3 vector3_1 = this.m_MoveDirection - this.m_PlatformMovement;
    Vector3 vector3_2 = Vector3.ProjectOnPlane(vector3_1, this.m_Up);
    Vector3 vector3_3;
    if ((double) vector3_2.sqrMagnitude < (double) this.c_ColliderSpacingCubed)
    {
      vector3_3 = Vector3.ProjectOnPlane(this.m_PlatformMovement, this.m_Up);
      if ((double) vector3_3.sqrMagnitude < (double) this.c_ColliderSpacingCubed)
      {
        Vector3 direction = this.m_Transform.InverseTransformDirection(vector3_1);
        direction.x = direction.z = 0.0f;
        this.m_MoveDirection = this.m_Transform.TransformDirection(direction) + this.m_PlatformMovement;
        return;
      }
    }
    int arrayCount1 = this.NonAllocCast(vector3_2, this.m_PlatformMovement);
    if (arrayCount1 == 0)
      return;
    Vector3 vector3_4 = this.m_Transform.InverseTransformDirection(vector3_1);
    float num1 = 0.0f;
    float time = 0.0f;
    Vector3 direction1 = Vector3.zero;
    float num2 = (double) vector3_2.magnitude < (double) this.c_ColliderSpacing ? this.c_ColliderSpacing * 3f : this.c_ColliderSpacing;
    for (int k = 0; k < arrayCount1; ++k)
    {
      RaycastHit key = QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount1, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
      Collider collider = this.m_ColliderCount > 1 ? this.m_Colliders[this.m_ColliderIndexMap[key]] : this.m_Colliders[0];
      if ((double) key.distance == 0.0)
      {
        Vector3 offset = Vector3.zero;
        this.ComputePenetration(collider, key.collider, vector3_2, false, out offset);
        if ((double) offset.sqrMagnitude >= (double) this.c_ColliderSpacingCubed)
        {
          num1 = Mathf.Max(0.0f, vector3_2.magnitude - offset.magnitude - this.c_ColliderSpacing);
          vector3_1 = Vector3.ProjectOnPlane(vector3_2.normalized * num1, this.m_Up) + this.m_Up * vector3_4.y + offset;
          break;
        }
        vector3_1 = Vector3.zero;
        break;
      }
      GameObject gameObject = key.transform.gameObject;
      Rigidbody cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Rigidbody>(gameObject);
      bool flag = true;
      if ((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null)
      {
        float radius = collider is CapsuleCollider ? (collider as CapsuleCollider).radius * MathUtility.ColliderRadiusMultiplier((Collider) (collider as CapsuleCollider)) : (collider as SphereCollider).radius * MathUtility.ColliderRadiusMultiplier(collider);
        flag = !this.PushRigidbody(cachedParentComponent, vector3_2, key.point, radius);
      }
      if (this.m_Grounded & flag)
      {
        Vector3 position = this.m_Transform.InverseTransformPoint(key.point - this.m_PlatformMovement);
        if ((double) position.y <= (double) this.m_MaxStepHeight + (double) this.c_ColliderSpacing)
        {
          this.m_SlopeRay.direction = vector3_2.normalized;
          this.m_SlopeRay.origin = key.point - this.m_SlopeRay.direction * (this.c_ColliderSpacing + 0.1f);
          if (!Physics.Raycast(this.m_SlopeRay, out this.m_RaycastHit, this.c_ColliderSpacing + 0.11f, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
            this.m_RaycastHit = key;
          if ((double) Vector3.Angle(this.m_Up, this.m_RaycastHit.normal) > (double) this.m_SlopeLimit + 0.30000001192092896)
          {
            if (this.SingleCast(collider, vector3_2, this.m_PlatformMovement + this.m_Up * (this.m_MaxStepHeight - this.c_ColliderSpacing)))
            {
              if ((double) this.m_RaycastHit.distance - (double) num2 < (double) vector3_2.magnitude)
              {
                this.m_SlopeRay.direction = vector3_2.normalized;
                this.m_SlopeRay.origin = key.point - this.m_SlopeRay.direction * (this.c_ColliderSpacing + 0.1f);
                Vector3 normal = this.m_RaycastHit.normal;
                if (Physics.Raycast(this.m_SlopeRay, out this.m_RaycastHit, this.c_ColliderSpacing + 0.11f, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
                  normal = this.m_RaycastHit.normal;
                if ((double) Vector3.Angle(this.m_Up, normal) <= (double) this.m_SlopeLimit + 0.30000001192092896)
                  continue;
              }
            }
            else
            {
              position.y = 0.0f;
              Vector3 vector3_5 = this.m_Transform.TransformPoint(position) - this.m_Transform.position;
              if (this.OverlapCount(collider, vector3_5.normalized * (vector3_5.magnitude + this.m_Radius * 0.5f) + this.m_PlatformMovement + this.m_Up * (this.m_MaxStepHeight - this.c_ColliderSpacing)) == 0)
                continue;
            }
          }
          else
            continue;
        }
      }
      vector3_3 = Vector3.ProjectOnPlane(key.normal, this.m_Up);
      Vector3 normalized = vector3_3.normalized;
      vector3_3 = Vector3.Cross(normalized, this.m_Up);
      Vector3 vector3_6 = vector3_3.normalized;
      vector3_3 = Vector3.ProjectOnPlane(this.m_Transform.position + this.m_PlatformMovement - MathUtility.ClosestPointOnCollider(this.m_Transform, collider, key.point, this.m_PlatformMovement, true, false), this.m_Up);
      vector3_3 = Vector3.Cross(vector3_3.normalized, vector3_2);
      if ((double) Vector3.Dot(vector3_3.normalized, this.m_Up) > 0.0)
        vector3_6 = -vector3_6;
      num1 = Mathf.Min(key.distance - num2, vector3_2.magnitude);
      if ((double) num1 < 1.0 / 1000.0 || (double) Vector3.Angle(this.m_Up, this.m_GroundRaycastHit.normal) > (double) this.m_SlopeLimit + 0.30000001192092896)
        num1 = 0.0f;
      float num3 = Mathf.Clamp01(1f - MathUtility.FrictionValue(collider.material, key.collider.material, true));
      time = 1f - Vector3.Dot(vector3_2.normalized, -normalized);
      direction1 = (vector3_2.magnitude - num1) * this.m_WallGlideCurve.Evaluate(time) * num3 * vector3_6;
      if ((double) direction1.magnitude <= (double) this.c_ColliderSpacing)
      {
        direction1 = Vector3.zero;
        time = 0.0f;
        this.m_HorizontalRaycastHit = key;
      }
      vector3_1 = vector3_2.normalized * num1 + direction1 + this.m_Up * vector3_4.y;
      float num4 = MathUtility.BouncinessValue(collider.material, key.collider.material);
      if ((double) num4 > 0.0)
      {
        vector3_3 = this.m_ExternalForce;
        float num5 = Mathf.Max(vector3_3.magnitude, num4 * this.m_WallBounceModifier);
        vector3_3 = Vector3.Reflect(vector3_2, normalized);
        this.AddForce(vector3_3.normalized * num5, 1, false, true);
        break;
      }
      break;
    }
    this.ResetCombinedRaycastHits();
    if ((double) time > 9.9999997473787516E-05)
    {
      int arrayCount2 = this.NonAllocCast(direction1, this.m_PlatformMovement);
      for (int k = 0; k < arrayCount2; ++k)
      {
        RaycastHit key = QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount2, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
        Collider collider = this.m_ColliderCount > 1 ? this.m_Colliders[this.m_ColliderIndexMap[key]] : this.m_Colliders[0];
        if (this.m_Grounded)
        {
          Vector3 position = this.m_Transform.InverseTransformPoint(key.point - this.m_PlatformMovement);
          if ((double) position.y > (double) this.c_ColliderSpacing && (double) position.y <= (double) this.m_MaxStepHeight + (double) this.c_ColliderSpacing)
          {
            GameObject gameObject = key.transform.gameObject;
            this.m_SlopeRay.direction = direction1.normalized;
            this.m_SlopeRay.origin = key.point - this.m_SlopeRay.direction * (this.c_ColliderSpacing + 0.1f);
            if (!Physics.Raycast(this.m_SlopeRay, out this.m_RaycastHit, this.c_ColliderSpacing + 0.11f, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
              this.m_RaycastHit = key;
            if ((double) Vector3.Angle(this.m_Up, this.m_RaycastHit.normal) > (double) this.m_SlopeLimit + 0.30000001192092896)
            {
              if (this.SingleCast(collider, direction1, this.m_PlatformMovement + this.m_Up * (this.m_MaxStepHeight - this.c_ColliderSpacing)))
              {
                if ((double) this.m_RaycastHit.distance - (double) num2 < (double) direction1.magnitude)
                {
                  this.m_SlopeRay.direction = direction1.normalized;
                  this.m_SlopeRay.origin = key.point - this.m_SlopeRay.direction * (this.c_ColliderSpacing + 0.1f);
                  Vector3 normal = this.m_RaycastHit.normal;
                  if (Physics.Raycast(this.m_SlopeRay, out this.m_RaycastHit, this.c_ColliderSpacing + 0.11f, 1 << gameObject.layer, QueryTriggerInteraction.Ignore))
                    normal = this.m_RaycastHit.normal;
                  if ((double) Vector3.Angle(this.m_Up, normal) <= (double) this.m_SlopeLimit + 0.30000001192092896)
                    continue;
                }
              }
              else
              {
                position.y = 0.0f;
                Vector3 vector3_7 = this.m_Transform.TransformPoint(position) - this.m_Transform.position;
                if (this.OverlapCount(collider, vector3_7.normalized * (vector3_7.magnitude + this.m_Radius * 0.5f) + this.m_PlatformMovement + this.m_Up * (this.m_MaxStepHeight - this.c_ColliderSpacing)) == 0)
                  continue;
              }
            }
            else
              continue;
          }
        }
        float num6 = num1 * Mathf.Cos(Vector3.Angle(vector3_2.normalized, direction1.normalized) * ((float) Math.PI / 180f));
        float num7 = Mathf.Min(key.distance - num6 - direction1.magnitude - num2, direction1.magnitude);
        if ((double) num7 < 1.0 / 1000.0 || (double) Vector3.Angle(this.m_Up, this.m_GroundRaycastHit.normal) > (double) this.m_SlopeLimit + 0.30000001192092896)
        {
          num7 = 0.0f;
          this.m_HorizontalRaycastHit = key;
        }
        vector3_1 = vector3_2.normalized * num1 + direction1.normalized * num7 + this.m_Up * vector3_4.y;
        break;
      }
      this.ResetCombinedRaycastHits();
    }
    this.m_MoveDirection = vector3_1 + this.m_PlatformMovement;
  }

  private void DeflectVerticalCollisions()
  {
    Vector3 direction = this.m_Transform.InverseTransformDirection(this.m_MoveDirection);
    Vector3 localExternalForce = this.LocalExternalForce;
    if (this.UsingVerticalCollisionDetection && (double) direction.y > 0.0)
    {
      Vector3 horizontalDirection = Vector3.ProjectOnPlane(this.m_MoveDirection - this.m_PlatformMovement, this.m_Up);
      int arrayCount = this.NonAllocCast(this.m_Up * (direction.y + this.c_ColliderSpacing), this.m_PlatformMovement + horizontalDirection);
      if (arrayCount > 0)
      {
        RaycastHit key = QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount, 0, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
        if ((double) key.distance == 0.0)
        {
          Collider activeCollider = this.m_ColliderCount > 1 ? this.m_Colliders[this.m_ColliderIndexMap[key]] : this.m_Colliders[0];
          Vector3 offset;
          bool penetration = this.ComputePenetration(activeCollider, key.collider, horizontalDirection, true, out offset);
          if (penetration)
            penetration = this.ComputePenetration(activeCollider, key.collider, horizontalDirection, false, out offset);
          direction.y = penetration ? 0.0f : this.m_Transform.InverseTransformDirection(offset).y;
        }
        else
          direction.y = Mathf.Max(0.0f, key.distance - this.c_ColliderSpacing);
        if ((double) direction.y == 0.0)
          this.m_ExternalForce = this.m_Transform.TransformDirection(this.LocalExternalForce with
          {
            y = 0.0f
          });
        this.m_MoveDirection = this.m_Transform.TransformDirection(direction);
      }
    }
    bool grounded = this.CheckGround();
    direction = this.m_Transform.InverseTransformDirection(this.m_MoveDirection);
    bool flag = this.UsingGravity;
    if (this.UsingVerticalCollisionDetection && (double) this.m_GroundRaycastHit.distance != 0.0)
    {
      float f = this.m_Transform.InverseTransformDirection(this.m_GroundRaycastHit.point - this.m_GroundRaycastOrigin).y + this.c_ColliderSpacing;
      if ((double) Mathf.Abs(f) < 9.9999997473787516E-05)
        f = 0.0f;
      float num = (UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null ? this.m_Transform.InverseTransformDirection(this.m_PlatformMovement).y : 0.0f;
      if (this.m_Grounded | grounded && (double) direction.y - (double) num < (double) this.m_SkinWidth && (double) f > -(double) this.c_ColliderSpacing - (!this.m_Grounded || !this.m_StickToGround ? 0.0 : (double) this.m_Stickiness))
      {
        direction.y += f;
        if ((double) direction.y < -(double) this.m_GroundRaycastHit.distance + (double) num)
          direction.y = -this.m_GroundRaycastHit.distance + num + this.c_ColliderSpacing;
        flag = false;
        grounded = true;
      }
    }
    if (!this.m_IgnoreLocalMove)
      this.m_MoveDirection = this.m_Transform.TransformDirection(direction);
    if (flag)
      this.m_GravityAmount += this.GravityMagnitude * (-1f / 1000f) * Time.timeScale * this.m_TimeScale;
    else if (grounded)
    {
      if ((UnityEngine.Object) this.m_GroundRaycastHit.rigidbody != (UnityEngine.Object) null)
        this.m_GroundRaycastHit.rigidbody.AddForceAtPosition(-this.m_Up * (this.m_Mass / this.m_GroundRaycastHit.rigidbody.mass + this.m_GravityAmount) / Time.deltaTime, this.m_Transform.position + this.m_MoveDirection, ForceMode.Force);
      this.m_GravityAmount = 0.0f;
    }
    this.UpdateGroundState(grounded, true);
  }

  private bool CheckGround()
  {
    this.m_GroundRaycastHit = this.m_BlankRaycastHit;
    float y = this.m_Transform.InverseTransformDirection(this.m_MoveDirection).y;
    Vector3 direction1 = Vector3.ProjectOnPlane(this.m_MoveDirection, -this.m_GravityDirection);
    float num1 = (UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null ? this.m_Transform.InverseTransformDirection(this.m_PlatformMovement).y : 0.0f;
    Vector3 vector3_1 = direction1 + -this.m_GravityDirection * num1;
    int arrayCount = this.NonAllocCast(this.m_GravityDirection * ((float) ((double) Mathf.Abs(y) + (double) this.m_MaxStepHeight + (!this.m_Grounded || !this.m_StickToGround ? 0.0 : (double) this.m_Stickiness)) + this.c_ColliderSpacing), vector3_1);
    bool flag1 = false;
    for (int k = 0; k < arrayCount; ++k)
    {
      RaycastHit key = QuickSelect.SmallestK<RaycastHit>(this.m_CombinedRaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
      Collider collider = this.m_ColliderCount > 1 ? this.m_Colliders[this.m_ColliderIndexMap[key]] : this.m_Colliders[0];
      if ((double) key.distance == 0.0)
      {
        bool flag2 = false;
        if (this.UsingHorizontalCollisionDetection && (double) direction1.sqrMagnitude >= 9.9999999747524271E-07)
        {
          Vector3 offset = Vector3.ProjectOnPlane(this.m_PlatformMovement, this.m_Up);
          if (this.SingleCast(collider, direction1, offset) && (double) this.m_Transform.InverseTransformPoint(this.m_RaycastHit.point).y <= (double) this.m_MaxStepHeight + (double) this.c_ColliderSpacing && this.OverlapCount(collider, direction1 + offset + this.m_Up * (this.m_MaxStepHeight - this.c_ColliderSpacing)) == 0)
            flag2 = true;
        }
        Vector3 offset1 = Vector3.zero;
        bool flag3 = !flag2 && this.UsingHorizontalCollisionDetection && this.ComputePenetration(collider, key.collider, vector3_1, true, out offset1);
        if (flag3)
          flag3 = this.ComputePenetration(collider, key.collider, vector3_1, false, out offset1);
        if (!flag3)
        {
          Vector3 direction2 = this.m_Transform.InverseTransformDirection(offset1);
          if (this.UsingHorizontalCollisionDetection || (double) Mathf.Abs(direction2.y) > 1.0 / 1000.0 || this.SingleCast(collider, this.m_GravityDirection * (this.m_MaxStepHeight + this.c_ColliderSpacing), this.m_PlatformMovement + Vector3.ProjectOnPlane(this.m_MoveDirection, -this.m_GravityDirection) + this.m_Transform.up * (this.m_MaxStepHeight + this.c_ColliderSpacing)))
          {
            float num2 = 0.0f;
            if ((double) direction2.y > 0.0)
            {
              num2 = direction2.y;
              direction2.y = 0.0f;
              this.m_MoveDirection += this.m_Transform.TransformDirection(direction2);
            }
            if ((double) direction2.y < 0.0)
            {
              Vector3 vector3_2 = Vector3.ProjectOnPlane(this.m_MoveDirection, offset1.normalized);
              if ((double) vector3_2.y > 0.0)
              {
                this.m_MoveDirection += 1.1f * (vector3_2 - this.m_MoveDirection);
                float num3 = (float) ((double) this.m_TimeScale * (double) Time.timeScale * (this.m_FramerateIndependentForce ? 1.0 : (double) TimeUtility.FramerateDeltaTime));
                this.AddForce((vector3_2 - this.m_MoveDirection) * this.m_Mass / num3);
              }
              else
              {
                this.m_ExternalForce = new Vector3(this.m_ExternalForce.x, 0.0f, this.m_ExternalForce.z);
                this.m_MoveDirection += this.m_Transform.TransformDirection(direction2);
              }
            }
            Vector3 vector3_3 = this.m_Transform.InverseTransformDirection(this.m_PlatformMovement);
            if (this.SingleCast(collider, this.m_GravityDirection * (this.m_MaxStepHeight + num2 + this.c_ColliderSpacing), Vector3.ProjectOnPlane(this.m_MoveDirection, -this.m_GravityDirection) + this.m_Transform.up * (this.m_MaxStepHeight + num2 + this.c_ColliderSpacing) + new Vector3(0.0f, vector3_3.y, 0.0f)))
              key = this.m_RaycastHit;
            else
              break;
          }
          else
            continue;
        }
        else
        {
          this.m_MoveDirection = Vector3.zero;
          break;
        }
      }
      this.m_GroundRaycastHit = key;
      this.m_GroundRaycastOrigin = MathUtility.ClosestPointOnCollider(this.m_Transform, collider, this.m_GroundRaycastHit.point, this.m_MoveDirection, false, true);
      flag1 = (double) this.m_Transform.InverseTransformDirection(this.m_GroundRaycastHit.point - this.m_GroundRaycastOrigin).y - (double) this.LocalExternalForce.y * (double) (this.m_TimeScale * Time.timeScale * TimeUtility.FramerateDeltaTime) >= -(double) this.m_SkinWidth;
      break;
    }
    this.ResetCombinedRaycastHits();
    if (flag1 != this.m_Grounded || (UnityEngine.Object) this.m_GroundRaycastHit.transform != (UnityEngine.Object) this.m_GroundHitTransform)
    {
      Transform transform = flag1 ? this.m_GroundRaycastHit.transform : (Transform) null;
      if ((UnityEngine.Object) transform != (UnityEngine.Object) this.m_GroundHitTransform)
      {
        this.m_GroundHitTransform = transform;
        if (!this.m_PlatformOverride)
          this.UpdateMovingPlatformTransform(this.m_GroundHitTransform, true);
      }
    }
    this.UpdateSlopeFactor();
    return flag1;
  }

  private bool ComputePenetration(
    Collider activeCollider,
    Collider hitCollider,
    Vector3 horizontalDirection,
    bool constantVelocity,
    out Vector3 offset)
  {
    int num1 = this.m_MaxOverlapIterations * 2;
    offset = Vector3.zero;
    bool penetration = true;
    this.m_OverlapColliderHit[0] = hitCollider;
    Vector3 vector3_1 = Vector3.zero;
    int num2 = 0;
    for (; num1 > 0; --num1)
    {
      Vector3 direction;
      float distance;
      if (Physics.ComputePenetration(activeCollider, activeCollider.transform.position + horizontalDirection + offset, activeCollider.transform.rotation, this.m_OverlapColliderHit[0], this.m_OverlapColliderHit[0].transform.position, this.m_OverlapColliderHit[0].transform.rotation, out direction, out distance))
      {
        float num3 = 1.2f;
        Vector3 size = hitCollider.bounds.size;
        if ((double) size.x > 2.0 || (double) size.y > 2.0 || (double) size.z > 2.0)
          num3 = 1.5f;
        Vector3 vector3_2 = direction.normalized * (distance + this.c_ColliderSpacing) * num3;
        offset += vector3_2;
        if ((double) (offset - vector3_1).sqrMagnitude < 9.9999997473787516E-05)
        {
          ++num2;
          if (num2 > 3)
          {
            offset += direction.normalized * 0.1f;
            num2 = 0;
          }
        }
        else
          num2 = 0;
        vector3_1 = offset;
        if (constantVelocity)
        {
          Vector3 vector3_3 = horizontalDirection + offset;
          if ((double) vector3_3.magnitude > 1.0 / 1000.0)
            offset = vector3_3.normalized * Mathf.Max(horizontalDirection.magnitude, vector3_3.magnitude * 0.8f) - horizontalDirection;
        }
        if (this.OverlapCount(activeCollider, horizontalDirection + offset) == 0)
        {
          penetration = false;
          break;
        }
        if ((double) offset.magnitude > 1.0 && num1 < this.m_MaxOverlapIterations)
          offset += this.m_Up * 0.05f;
      }
      else
      {
        penetration = false;
        break;
      }
    }
    if (penetration && (double) offset.magnitude > 0.0099999997764825821)
      penetration = false;
    return penetration;
  }

  private bool UpdateMovingPlatformTransform(Transform hitTransform, bool groundUpdate)
  {
    if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null && this.m_GroundedMovingPlatform != groundUpdate)
      return false;
    if ((UnityEngine.Object) hitTransform != (UnityEngine.Object) null)
    {
      if (hitTransform.gameObject.layer == LayerManager.MovingPlatform || hitTransform.gameObject.CompareTag("MovingPlatform"))
      {
        if ((UnityEngine.Object) hitTransform != (UnityEngine.Object) this.m_Platform)
          this.SetPlatform(hitTransform, false);
        this.m_GroundedMovingPlatform = groundUpdate;
        return true;
      }
      if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null)
      {
        this.SetPlatform((Transform) null, false);
        return true;
      }
    }
    else if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null && (UnityEngine.Object) hitTransform == (UnityEngine.Object) null)
    {
      if (this.m_Platform.CompareTag("MovingPlatform"))
        this.m_PlatformVelocity = Vector3.zero;
      this.SetPlatform((Transform) null, true);
      return true;
    }
    return false;
  }

  public void SetPlatform(Transform platform) => this.SetPlatform(platform, true);

  public virtual bool SetPlatform(Transform platform, bool platformOverride)
  {
    if ((UnityEngine.Object) this.m_Platform == (UnityEngine.Object) platform)
      return false;
    this.m_Platform = platform;
    this.m_PlatformOverride = (UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null & platformOverride;
    if ((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null)
    {
      Vector3 vector3 = this.m_Grounded ? this.m_Transform.InverseTransformDirection(this.m_GroundRaycastHit.point - this.m_GroundRaycastOrigin + this.m_Up * this.c_ColliderSpacing) : Vector3.zero;
      this.m_PlatformRelativePosition = this.m_Platform.InverseTransformPoint(this.m_Transform.position) + vector3;
      this.m_PlatformRotationOffset = this.m_Transform.rotation * Quaternion.Inverse(this.m_Platform.rotation);
    }
    else
    {
      this.m_PlatformDisconnectVelocity = this.GetPlatformDisconnectVelocity();
      this.m_PlatformDisconnectTorque = this.GetPlatformDisconnectTorque();
      this.m_PlatformVelocity = Vector3.zero;
      this.m_PlatformTorque = Quaternion.identity;
      this.m_ApplyPlatformDisconnectMovement = true;
    }
    return true;
  }

  protected virtual void UpdateSlopeFactor()
  {
    if (!this.m_AdjustMotorForceOnSlope || !this.m_Grounded || !this.UsingVerticalCollisionDetection)
    {
      this.m_SlopeFactor = 1f;
    }
    else
    {
      this.m_SlopeFactor = (float) (1.0 + (1.0 - (double) Vector3.Angle(this.m_GroundRaycastHit.normal, this.m_MotorThrottle) / 90.0));
      if ((double) Mathf.Abs(1f - this.m_SlopeFactor) < 0.0099999997764825821)
        this.m_SlopeFactor = 1f;
      else if ((double) this.m_SlopeFactor > 1.0)
        this.m_SlopeFactor = this.m_MotorSlopeForceDown / this.m_SlopeFactor;
      else
        this.m_SlopeFactor *= this.m_MotorSlopeForceUp;
    }
  }

  protected virtual bool UpdateGroundState(bool grounded, bool sendEvents)
  {
    if (this.m_Grounded == grounded)
      return false;
    this.m_Grounded = grounded;
    if (this.m_Grounded)
    {
      this.m_ApplyPlatformDisconnectMovement = false;
      this.m_PlatformMovement = this.m_PlatformDisconnectVelocity = Vector3.zero;
      this.m_PlatformTorque = this.m_PlatformDisconnectTorque = Quaternion.identity;
    }
    return true;
  }

  protected virtual Vector3 GetPlatformDisconnectVelocity() => this.m_PlatformVelocity;

  protected virtual Quaternion GetPlatformDisconnectTorque() => this.m_PlatformTorque;

  protected virtual void ApplyPosition()
  {
    Vector3 currentPos = this.m_Transform.position + this.m_MoveDirection;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      currentPos = PlayerUnitPosFixer.Move(this, currentPos);
    this.m_Velocity = (double) this.m_TimeScale != 0.0 ? (currentPos - this.m_PrevPosition) / (this.m_TimeScale * Time.deltaTime) : Vector3.zero;
    this.m_Transform.position = this.m_PrevPosition = currentPos;
    this.m_MoveDirection = Vector3.zero;
    if (!((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null))
      return;
    this.m_PlatformRelativePosition = this.m_Platform.InverseTransformPoint(this.m_PrevPosition);
  }

  private void UpdateExternalForces()
  {
    if (this.m_SoftForceFrames[0] != Vector3.zero)
    {
      this.AddExternalForce(this.m_SoftForceFrames[0], false);
      for (int index = 0; index < this.m_MaxSoftForceFrames; ++index)
      {
        this.m_SoftForceFrames[index] = index < this.m_MaxSoftForceFrames - 1 ? this.m_SoftForceFrames[index + 1] : Vector3.zero;
        if (this.m_SoftForceFrames[index] == Vector3.zero)
          break;
      }
    }
    if (this.m_ExternalForce == Vector3.zero || (this.m_Grounded ? (double) this.m_ExternalForceDamping : (double) this.m_ExternalForceAirDamping) == 0.0)
      return;
    float num = this.m_TimeScale * (this.m_FramerateIndependentForce ? 1f : TimeUtility.FramerateDeltaTime);
    this.m_ExternalForce /= (float) (1.0 + (this.m_Grounded ? (double) this.m_ExternalForceDamping : (double) this.m_ExternalForceAirDamping) * (double) num);
    if (this.m_ExternalForce.IsNaN())
      LogManager.LogError($" m_ExternalForce.IsNaN()!!  m_TimeScale{this.m_TimeScale} 当前deltaTime: {num}," + $"当前 FramerateDeltaTime{TimeUtility.FramerateDeltaTime} " + $" 当前力：{this.m_ExternalForce} m_MotorThrottle {this.m_MotorThrottle} m_GravityAmount {this.m_GravityAmount} m_GravityDirection{this.m_GravityDirection}");
    if ((double) this.m_ExternalForce.sqrMagnitude >= 9.9999997473787516E-05)
      return;
    this.m_ExternalForce = Vector3.zero;
  }

  public void ResetExternalForce()
  {
    this.m_ExternalForce = Vector3.zero;
    this.m_MotorThrottle = Vector3.zero;
  }

  protected virtual void OnAnimatorMove()
  {
  }

  private int NonAllocCast(Vector3 direction, Vector3 offset)
  {
    if (this.m_ColliderCount > 1)
      this.m_ColliderIndexMap.Clear();
    int num1 = 0;
    for (int index1 = 0; index1 < this.m_ColliderCount; ++index1)
    {
      int num2;
      if (this.m_Colliders[index1] is CapsuleCollider)
      {
        CapsuleCollider collider = this.m_Colliders[index1] as CapsuleCollider;
        Transform transform = collider.transform;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(collider, transform.position + offset, transform.rotation, out firstEndCap, out secondEndCap);
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.c_ColliderSpacing;
        num2 = Physics.CapsuleCastNonAlloc(firstEndCap, secondEndCap, radius, direction.normalized, this.m_RaycastHits, Mathf.Max(direction.magnitude, this.c_ColliderSpacing * 2f) + this.c_ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
      }
      else
      {
        SphereCollider collider = this.m_Colliders[index1] as SphereCollider;
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.c_ColliderSpacing;
        num2 = Physics.SphereCastNonAlloc(collider.transform.TransformPoint(collider.center) + offset, radius, direction.normalized, this.m_RaycastHits, Mathf.Max(direction.magnitude, this.c_ColliderSpacing * 2f) + this.c_ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
      }
      if (num2 > 0)
      {
        if (this.m_ColliderCount > 1)
        {
          int num3 = 0;
          for (int index2 = 0; index2 < num2; ++index2)
          {
            if (!this.m_ColliderIndexMap.ContainsKey(this.m_RaycastHits[index2]))
            {
              if (num1 + num3 >= this.m_CombinedRaycastHits.Length)
              {
                Debug.LogWarning((object) "Warning: The maximum number of collisions has been reached. Consider increasing the CharacterLocomotion MaxCollisionCount value.");
              }
              else
              {
                this.m_ColliderIndexMap.Add(this.m_RaycastHits[index2], index1);
                this.m_CombinedRaycastHits[num1 + num3] = this.m_RaycastHits[index2];
                ++num3;
              }
            }
          }
          num1 += num3;
        }
        else
        {
          this.m_CombinedRaycastHits = this.m_RaycastHits;
          num1 += num2;
        }
      }
    }
    return num1;
  }

  private bool SingleCast(Collider castCollider, Vector3 direction, Vector3 offset)
  {
    if (castCollider is CapsuleCollider)
    {
      CapsuleCollider capsuleCollider = castCollider as CapsuleCollider;
      Transform transform = capsuleCollider.transform;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(capsuleCollider, transform.position + offset, transform.rotation, out firstEndCap, out secondEndCap);
      float radius = capsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider) - this.c_ColliderSpacing;
      return Physics.CapsuleCast(firstEndCap, secondEndCap, radius, direction.normalized, out this.m_RaycastHit, direction.magnitude + this.c_ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
    }
    SphereCollider sphereCollider = castCollider as SphereCollider;
    float radius1 = sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider) - this.c_ColliderSpacing;
    return Physics.SphereCast(sphereCollider.transform.TransformPoint(sphereCollider.center) + offset, radius1, direction.normalized, out this.m_RaycastHit, direction.magnitude + this.c_ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
  }

  protected int OverlapCount(Collider overlapCollider, Vector3 offset)
  {
    if (overlapCollider is CapsuleCollider)
    {
      CapsuleCollider capsuleCollider = overlapCollider as CapsuleCollider;
      Transform transform = overlapCollider.transform;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(capsuleCollider, transform.position + offset, transform.rotation, out firstEndCap, out secondEndCap);
      return Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, capsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider) - this.c_ColliderSpacing, this.m_OverlapColliderHit, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
    }
    SphereCollider sphereCollider = overlapCollider as SphereCollider;
    return Physics.OverlapSphereNonAlloc(sphereCollider.transform.TransformPoint(sphereCollider.center) + offset, sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider) - this.c_ColliderSpacing, this.m_OverlapColliderHit, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
  }

  private void ResetCombinedRaycastHits()
  {
    if (this.m_CombinedRaycastHits == null)
      return;
    for (int index = 0; index < this.m_CombinedRaycastHits.Length && !((UnityEngine.Object) this.m_CombinedRaycastHits[index].collider == (UnityEngine.Object) null); ++index)
      this.m_CombinedRaycastHits[index] = this.m_BlankRaycastHit;
  }

  public void EnableColliderCollisionLayer(bool enable)
  {
    if (this.m_CollisionLayerEnabled == enable)
      return;
    this.m_CollisionLayerEnabled = enable;
    if (enable)
    {
      for (int index = 0; index < this.m_ColliderCount; ++index)
        this.m_ColliderGameObjects[index].layer = this.m_ColliderLayers[index];
      for (int index = 0; index < this.m_IgnoredColliderCount; ++index)
      {
        if (!((UnityEngine.Object) this.m_IgnoredColliderGameObjects[index] == (UnityEngine.Object) null) && !((UnityEngine.Object) this.m_IgnoredColliderGameObjects[index].transform == (UnityEngine.Object) null))
          this.m_IgnoredColliderGameObjects[index].layer = this.m_IgnoredColliderLayers[index];
      }
    }
    else
    {
      for (int index = 0; index < this.m_ColliderCount; ++index)
      {
        this.m_ColliderLayers[index] = this.m_ColliderGameObjects[index].layer;
        this.m_ColliderGameObjects[index].layer = LayerManager.IgnoreRaycast;
      }
      for (int index = 0; index < this.m_IgnoredColliderCount; ++index)
      {
        if (!((UnityEngine.Object) this.m_IgnoredColliderGameObjects[index] == (UnityEngine.Object) null) && !((UnityEngine.Object) this.m_IgnoredColliderGameObjects[index].transform == (UnityEngine.Object) null))
        {
          this.m_IgnoredColliderLayers[index] = this.m_IgnoredColliderGameObjects[index].layer;
          this.m_IgnoredColliderGameObjects[index].layer = LayerManager.IgnoreRaycast;
        }
      }
    }
  }

  public void SetCollisionLayer(int layer)
  {
    for (int index = 0; index < this.m_ColliderCount; ++index)
      this.m_ColliderLayers[index] = this.m_ColliderGameObjects[index].layer = layer;
  }

  public void AddCollider(Collider addCollider)
  {
    this.m_ColliderCount = this.AddCollider(addCollider, ref this.m_Colliders, ref this.m_ColliderLayers, ref this.m_ColliderGameObjects, this.m_ColliderCount);
    if (this.m_ColliderCount <= 0 || this.m_ColliderIndexMap != null || this.m_Colliders.Length <= 1)
      return;
    this.m_ColliderIndexMap = new Dictionary<RaycastHit, int>((IEqualityComparer<RaycastHit>) new UnityEngineUtility.RaycastHitEqualityComparer());
  }

  private int AddCollider(
    Collider addCollider,
    ref Collider[] existingColliders,
    ref int[] existingColliderLayers,
    ref GameObject[] existingColliderGameObjects,
    int existingColliderCount)
  {
    for (int index = 0; index < existingColliderCount; ++index)
    {
      if ((UnityEngine.Object) existingColliders[index] == (UnityEngine.Object) addCollider)
        return existingColliderCount;
    }
    if (existingColliderCount == existingColliders.Length)
    {
      Array.Resize<Collider>(ref existingColliders, existingColliders.Length + 1);
      Array.Resize<int>(ref existingColliderLayers, existingColliderLayers.Length + 1);
      Array.Resize<GameObject>(ref existingColliderGameObjects, existingColliderGameObjects.Length + 1);
    }
    existingColliders[existingColliderCount] = addCollider;
    existingColliderGameObjects[existingColliderCount] = addCollider.gameObject;
    if (!this.m_CollisionLayerEnabled)
    {
      existingColliderLayers[existingColliderCount] = existingColliderGameObjects[existingColliderCount].layer;
      existingColliderGameObjects[existingColliderCount].layer = LayerManager.IgnoreRaycast;
    }
    return existingColliderCount + 1;
  }

  public void RemoveCollider(Collider removeCollider)
  {
    this.m_ColliderCount = this.RemoveCollider(removeCollider, ref this.m_Colliders, ref this.m_ColliderLayers, ref this.m_ColliderGameObjects, this.m_ColliderCount);
  }

  public int RemoveCollider(
    Collider removeCollider,
    ref Collider[] existingColliders,
    ref int[] existingColliderLayers,
    ref GameObject[] existingColliderGameObjects,
    int existingColliderCount)
  {
    for (int index1 = existingColliders.Length - 1; index1 > -1; --index1)
    {
      if (!((UnityEngine.Object) existingColliders[index1] != (UnityEngine.Object) removeCollider))
      {
        if (!this.m_CollisionLayerEnabled)
          existingColliderGameObjects[index1].layer = existingColliderLayers[index1];
        for (int index2 = index1; index2 < existingColliderCount - 1; ++index2)
        {
          existingColliders[index2] = existingColliders[index2 + 1];
          existingColliderLayers[index2] = existingColliderLayers[index2 + 1];
          existingColliderGameObjects[index2] = existingColliderGameObjects[index2 + 1];
        }
        --existingColliderCount;
        existingColliders[index1] = (Collider) null;
        existingColliderGameObjects[index1] = (GameObject) null;
      }
    }
    return existingColliderCount;
  }

  public void AddColliders(Collider[] colliders)
  {
    this.m_ColliderCount = this.AddColliders(colliders, ref this.m_Colliders, ref this.m_ColliderLayers, ref this.m_ColliderGameObjects, this.m_ColliderCount);
    if (this.m_ColliderIndexMap != null || this.m_Colliders.Length <= 1)
      return;
    this.m_ColliderIndexMap = new Dictionary<RaycastHit, int>((IEqualityComparer<RaycastHit>) new UnityEngineUtility.RaycastHitEqualityComparer());
  }

  private int AddColliders(
    Collider[] colliders,
    ref Collider[] existingColliders,
    ref int[] existingColliderLayers,
    ref GameObject[] existingColliderGameObjects,
    int existingColliderCount)
  {
    if (existingColliders.Length < existingColliderCount + colliders.Length)
    {
      int num = existingColliderCount + colliders.Length - existingColliders.Length;
      Array.Resize<Collider>(ref existingColliders, existingColliders.Length + num);
      Array.Resize<int>(ref existingColliderLayers, existingColliderLayers.Length + num);
      Array.Resize<GameObject>(ref existingColliderGameObjects, existingColliderGameObjects.Length + num);
    }
    int num1 = existingColliderCount;
    for (int index1 = 0; index1 < colliders.Length; ++index1)
    {
      if (!((UnityEngine.Object) colliders[index1] == (UnityEngine.Object) null))
      {
        bool flag = true;
        for (int index2 = 0; index2 < num1; ++index2)
        {
          if ((UnityEngine.Object) colliders[index1] == (UnityEngine.Object) existingColliders[index2])
          {
            flag = false;
            break;
          }
        }
        if (flag)
        {
          existingColliders[existingColliderCount] = colliders[index1];
          existingColliderGameObjects[existingColliderCount] = colliders[index1].gameObject;
          if (!this.m_CollisionLayerEnabled)
          {
            existingColliderLayers[existingColliderCount] = existingColliderGameObjects[existingColliderCount].layer;
            existingColliderGameObjects[existingColliderCount].layer = LayerManager.IgnoreRaycast;
          }
          ++existingColliderCount;
        }
      }
    }
    return existingColliderCount;
  }

  public void RemoveColliders(Collider[] colliders)
  {
    this.m_ColliderCount = this.RemoveColliders(colliders, ref this.m_Colliders, ref this.m_ColliderLayers, ref this.m_ColliderGameObjects, this.m_ColliderCount);
  }

  private int RemoveColliders(
    Collider[] colliders,
    ref Collider[] existingColliders,
    ref int[] existingColliderLayers,
    ref GameObject[] existingColliderGameObjects,
    int existingColliderCount)
  {
    for (int index1 = existingColliderCount - 1; index1 > -1; --index1)
    {
      for (int index2 = colliders.Length - 1; index2 > -1; --index2)
      {
        if (!((UnityEngine.Object) existingColliders[index1] != (UnityEngine.Object) colliders[index2]))
        {
          if (!this.m_CollisionLayerEnabled)
            existingColliderGameObjects[index1].layer = existingColliderLayers[index1];
          for (int index3 = index1; index3 < existingColliderCount - 1; ++index3)
          {
            existingColliders[index3] = existingColliders[index3 + 1];
            existingColliderLayers[index3] = existingColliderLayers[index3 + 1];
            existingColliderGameObjects[index3] = existingColliderGameObjects[index3 + 1];
          }
          --existingColliderCount;
          existingColliders[existingColliderCount] = (Collider) null;
          existingColliderGameObjects[existingColliderCount] = (GameObject) null;
          break;
        }
      }
    }
    return existingColliderCount;
  }

  public void AddIgnoredCollider(Collider addCollider)
  {
    this.m_IgnoredColliderCount = this.AddCollider(addCollider, ref this.m_IgnoredColliders, ref this.m_IgnoredColliderLayers, ref this.m_IgnoredColliderGameObjects, this.m_IgnoredColliderCount);
  }

  public void RemoveIgnoredCollider(Collider removeCollider)
  {
    this.m_IgnoredColliderCount = this.RemoveCollider(removeCollider, ref this.m_IgnoredColliders, ref this.m_IgnoredColliderLayers, ref this.m_IgnoredColliderGameObjects, this.m_IgnoredColliderCount);
  }

  public void AddIgnoredColliders(Collider[] colliders)
  {
    this.m_IgnoredColliderCount = this.AddColliders(colliders, ref this.m_IgnoredColliders, ref this.m_IgnoredColliderLayers, ref this.m_IgnoredColliderGameObjects, this.m_IgnoredColliderCount);
  }

  public void RemoveIgnoredColliders(Collider[] colliders)
  {
    this.m_IgnoredColliderCount = this.RemoveColliders(colliders, ref this.m_IgnoredColliders, ref this.m_IgnoredColliderLayers, ref this.m_IgnoredColliderGameObjects, this.m_IgnoredColliderCount);
  }

  public void AddForce(Vector3 force) => this.AddForce(force, 1, true, true);

  public void AddForce(Vector3 force, int frames) => this.AddForce(force, frames, true, true);

  public void AddForce(Vector3 force, int frames, bool scaleByMass, bool scaleByTime)
  {
    if (scaleByMass)
      force /= this.m_Mass;
    if (frames > 1)
      this.AddSoftForce(force, (float) frames, scaleByTime);
    else
      this.AddExternalForce(force, scaleByTime);
  }

  public void AddSustainedForce(Vector3 force) => this.m_sustainedForce += force;

  private void AddExternalForce(Vector3 force, bool scaleByTime)
  {
    if (scaleByTime)
    {
      float num = this.m_TimeScale * Time.timeScale;
      if ((double) num == 0.0)
        return;
      if ((double) num < 1.0)
        force /= num;
    }
    this.m_ExternalForce += force;
  }

  private void AddSoftForce(Vector3 force, float frames, bool scaleByTime)
  {
    frames = Mathf.Clamp(frames, 1f, (float) this.m_MaxSoftForceFrames);
    this.AddExternalForce(force / frames, scaleByTime);
    float num = scaleByTime ? this.m_TimeScale * Time.timeScale : 1f;
    if ((double) num == 0.0)
    {
      LogManager.LogError("AddSoftForce  timeScale == 0!!!");
    }
    else
    {
      for (int index = 0; index < Mathf.RoundToInt(frames) - 1; ++index)
        this.m_SoftForceFrames[index] += force / (frames * num);
    }
  }

  public void AddRelativeForce(Vector3 force) => this.AddRelativeForce(force, 1);

  public void AddRelativeForce(Vector3 force, int frames)
  {
    this.AddRelativeForce(force, frames, true, true);
  }

  public void AddRelativeForce(Vector3 force, int frames, bool scaleByMass, bool scaleByTime)
  {
    force = this.m_Transform.InverseTransformVector(force);
    this.AddForce(force, frames, scaleByMass, scaleByTime);
  }

  protected virtual bool PushRigidbody(
    Rigidbody targetRigidbody,
    Vector3 moveDirection,
    Vector3 point,
    float radius)
  {
    if (targetRigidbody.isKinematic || !MathUtility.InLayerMask(targetRigidbody.gameObject.layer, (int) this.m_CharacterLayerManager.SolidObjectLayers))
      return false;
    targetRigidbody.AddForceAtPosition((float) ((double) this.m_Mass / (double) targetRigidbody.mass * 0.0099999997764825821) * (moveDirection / Time.deltaTime), point, ForceMode.VelocityChange);
    return (double) targetRigidbody.velocity.sqrMagnitude > 0.10000000149011612;
  }

  public Collider BoundsCountains(Vector3 point)
  {
    for (int index = 0; index < this.m_ColliderCount; ++index)
    {
      if (this.m_Colliders[index].bounds.Contains(point))
        return this.m_Colliders[index];
    }
    return (Collider) null;
  }

  public virtual void SetRotation(Quaternion rotation)
  {
    this.m_Transform.rotation = this.m_MotorRotation = this.m_PrevMotorRotation = rotation;
    this.m_LocalRootMotionRotation = this.m_Torque = this.m_PlatformDisconnectTorque = Quaternion.identity;
    this.m_Up = this.m_Transform.up;
    this.m_ApplyPlatformDisconnectMovement = false;
    if (!this.m_AlignToGravity)
      return;
    this.m_GravityDirection = -this.m_Up;
  }

  public virtual void SetPosition(Vector3 position)
  {
    this.m_Transform.position = this.m_PrevPosition = position;
    this.m_MotorThrottle = this.m_LocalRootMotionForce = this.m_MoveDirection = this.m_Velocity = this.m_ExternalForce = this.m_PlatformDisconnectVelocity = Vector3.zero;
    this.m_GravityAmount = 0.0f;
    this.m_GroundHitTransform = (Transform) null;
    this.m_ApplyPlatformDisconnectMovement = false;
    if (!((UnityEngine.Object) this.m_Platform != (UnityEngine.Object) null))
      return;
    if (this.m_PlatformOverride)
      this.m_PlatformRelativePosition = this.m_Platform.InverseTransformPoint(this.m_Transform.position);
    else
      this.UpdateMovingPlatformTransform((Transform) null, true);
  }

  public virtual void ResetRotationPosition()
  {
    this.m_MotorRotation = this.m_PrevMotorRotation = this.m_Transform.rotation;
    this.m_Up = this.m_Transform.up;
    this.m_LocalRootMotionRotation = this.m_Torque = this.m_PlatformDisconnectTorque = Quaternion.identity;
    if (this.m_AlignToGravity)
      this.m_GravityDirection = -this.m_Up;
    this.m_PrevPosition = this.m_Transform.position;
    this.m_MotorThrottle = this.m_LocalRootMotionForce = this.m_MoveDirection = this.m_Velocity = this.m_ExternalForce = this.m_PlatformDisconnectVelocity = Vector3.zero;
    this.m_ApplyPlatformDisconnectMovement = false;
  }

  private void Reset() => this.AddDefaultSmoothedBones();

  public void AddDefaultSmoothedBones()
  {
    Animator component = this.gameObject.GetComponent<Animator>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null || !component.isHuman)
      return;
    List<Transform> bones = new List<Transform>();
    this.AddBone(bones, component, HumanBodyBones.Spine);
    this.AddBone(bones, component, HumanBodyBones.Chest);
    this.AddBone(bones, component, HumanBodyBones.Neck);
    this.AddBone(bones, component, HumanBodyBones.Head);
    this.AddBone(bones, component, HumanBodyBones.LeftShoulder);
    this.AddBone(bones, component, HumanBodyBones.LeftUpperArm);
    this.AddBone(bones, component, HumanBodyBones.LeftLowerArm);
    this.AddBone(bones, component, HumanBodyBones.LeftHand);
    this.AddBone(bones, component, HumanBodyBones.RightShoulder);
    this.AddBone(bones, component, HumanBodyBones.RightUpperArm);
    this.AddBone(bones, component, HumanBodyBones.RightLowerArm);
    this.AddBone(bones, component, HumanBodyBones.RightHand);
    if (bones.Count <= 0)
      return;
    this.m_SmoothedBones = bones.ToArray();
  }

  private void AddBone(List<Transform> bones, Animator animator, HumanBodyBones bone)
  {
    Transform boneTransform = animator.GetBoneTransform(bone);
    if (!((UnityEngine.Object) boneTransform != (UnityEngine.Object) null))
      return;
    bones.Add(boneTransform);
  }
}
