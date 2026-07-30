// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.MoveTowardsLocation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class MoveTowardsLocation : MonoBehaviour
{
  [Tooltip("The offset relative to the transform that the character should move towards.")]
  [SerializeField]
  protected Vector3 m_Offset = new Vector3(0.0f, 0.0f, 1f);
  [Tooltip("The yaw offset relative to the transform that the character should rotate towards.")]
  [SerializeField]
  protected float m_YawOffset = 180f;
  [Tooltip("The size of the area that the character can start the ability at. A zero value indicates that the character must land on the exact offset.")]
  [SerializeField]
  protected Vector3 m_Size;
  [Tooltip("The ability can start when the distance between the start location and character is less than the specified value.")]
  [Range(0.0001f, 100f)]
  [SerializeField]
  protected float m_Distance = 0.01f;
  [Tooltip("The ability can start when the angle threshold between the start location and character is less than the specified value.")]
  [Range(0.0f, 360f)]
  [SerializeField]
  protected float m_Angle = 0.5f;
  [Tooltip("Is the character required to be on the ground?")]
  [SerializeField]
  protected bool m_RequireGrounded = true;
  [Tooltip("Should the ability wait to start until all transitions are complete?")]
  [SerializeField]
  protected bool m_PrecisionStart = true;
  [Tooltip("The multiplier to apply to the character's speed when moving to the start location.")]
  [SerializeField]
  protected float m_MovementMultiplier = 1f;
  private Transform m_Transform;
  private float m_StartYawOffset;
  private Vector3 m_StartOffset;

  public Vector3 Offset
  {
    get => this.m_Offset;
    set => this.m_Offset = value;
  }

  public float YawOffset
  {
    get => this.m_YawOffset;
    set => this.m_YawOffset = value;
  }

  public Vector3 Size
  {
    get => this.m_Size;
    set => this.m_Size = value;
  }

  public float Distance
  {
    get => this.m_Distance;
    set => this.m_Distance = value;
  }

  public float Angle
  {
    get => this.m_Angle;
    set => this.m_Angle = value;
  }

  public bool RequireGrounded
  {
    get => this.m_RequireGrounded;
    set => this.m_RequireGrounded = value;
  }

  public bool PrecisionStart
  {
    get => this.m_PrecisionStart;
    set => this.m_PrecisionStart = value;
  }

  public float MovementMultiplier
  {
    get => this.m_MovementMultiplier;
    set => this.m_MovementMultiplier = value;
  }

  public Vector3 TargetPosition => this.m_Transform.TransformPoint(this.m_Offset);

  public Quaternion TargetRotation
  {
    get => this.m_Transform.rotation * Quaternion.Euler(0.0f, this.m_YawOffset, 0.0f);
  }

  public float StartYawOffset => this.m_StartYawOffset;

  public Vector3 StartOffset => this.m_StartOffset;

  private void Awake()
  {
    this.m_Transform = this.transform;
    this.m_StartYawOffset = this.m_YawOffset;
    this.m_StartOffset = this.m_Offset;
  }

  public Vector3 GetTargetDirection(Vector3 position, Quaternion rotation)
  {
    Vector3 direction = this.m_Transform.TransformPoint(this.m_Offset) - position;
    if ((double) this.m_Size.sqrMagnitude == 0.0)
      return MathUtility.InverseTransformDirection(direction, rotation);
    Vector3 vector3 = this.m_Transform.TransformDirection(this.m_Size);
    if ((double) Mathf.Abs(direction.x) < (double) Mathf.Abs(vector3.x / 2f))
      direction.x = 0.0f;
    if ((double) Mathf.Abs(direction.y) < (double) Mathf.Abs(vector3.y / 2f))
      direction.y = 0.0f;
    if ((double) Mathf.Abs(direction.z) < (double) Mathf.Abs(vector3.z / 2f))
      direction.z = 0.0f;
    return MathUtility.InverseTransformDirection(direction, rotation);
  }

  public bool IsPositionValid(Vector3 position, Quaternion rotation, bool grounded)
  {
    Vector3 targetDirection = this.GetTargetDirection(position, rotation);
    return (double) Mathf.Abs(targetDirection.x) <= (double) this.m_Distance && (this.m_RequireGrounded & grounded || !this.m_RequireGrounded && (double) Mathf.Abs(targetDirection.y) <= (double) this.m_Distance) && (double) Mathf.Abs(targetDirection.z) <= (double) this.m_Distance;
  }

  public bool IsRotationValid(Quaternion rotation)
  {
    Vector3 vector3 = !this.m_RequireGrounded ? this.m_Transform.forward : Vector3.ProjectOnPlane(this.m_Transform.forward, rotation * Vector3.up);
    return (double) Vector3.Angle(Quaternion.Euler(0.0f, this.m_YawOffset, 0.0f) * vector3, rotation * Vector3.forward) <= (double) this.m_Angle / 2.0 + 1.0 / 1000.0;
  }
}
