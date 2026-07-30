// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Rigidbody))]
[RequireComponent(typeof (CapsuleCollider))]
public abstract class CharacterBase : MonoBehaviour
{
  [Header("Base Parameters")]
  [Tooltip("If specified, will use the direction from the character to this Transform as the gravity vector instead of Physics.gravity. Physics.gravity.magnitude will be used as the magnitude of the gravity vector.")]
  public Transform gravityTarget;
  [Tooltip("Multiplies gravity applied to the character even if 'Individual Gravity' is unchecked.")]
  public float gravityMultiplier = 2f;
  public float airborneThreshold = 0.6f;
  public float slopeStartAngle = 50f;
  public float slopeEndAngle = 85f;
  public float spherecastRadius = 0.1f;
  public LayerMask groundLayers;
  private PhysicMaterial zeroFrictionMaterial;
  private PhysicMaterial highFrictionMaterial;
  protected Rigidbody r;
  protected const float half = 0.5f;
  protected float originalHeight;
  protected Vector3 originalCenter;
  protected CapsuleCollider capsule;

  public abstract void Move(Vector3 deltaPosition, Quaternion deltaRotation);

  protected Vector3 GetGravity()
  {
    if (!((Object) this.gravityTarget != (Object) null))
      return Physics.gravity;
    Vector3 vector3 = this.gravityTarget.position - this.transform.position;
    Vector3 normalized = vector3.normalized;
    vector3 = Physics.gravity;
    double magnitude = (double) vector3.magnitude;
    return normalized * (float) magnitude;
  }

  protected virtual void Start()
  {
    this.capsule = this.GetComponent<Collider>() as CapsuleCollider;
    this.r = this.GetComponent<Rigidbody>();
    this.originalHeight = this.capsule.height;
    this.originalCenter = this.capsule.center;
    this.zeroFrictionMaterial = new PhysicMaterial();
    this.zeroFrictionMaterial.dynamicFriction = 0.0f;
    this.zeroFrictionMaterial.staticFriction = 0.0f;
    this.zeroFrictionMaterial.frictionCombine = PhysicMaterialCombine.Minimum;
    this.zeroFrictionMaterial.bounciness = 0.0f;
    this.zeroFrictionMaterial.bounceCombine = PhysicMaterialCombine.Minimum;
    this.highFrictionMaterial = new PhysicMaterial();
    this.r.constraints = RigidbodyConstraints.FreezeRotation;
  }

  protected virtual RaycastHit GetSpherecastHit()
  {
    Vector3 up = this.transform.up;
    Ray ray = new Ray(this.r.position + up * this.airborneThreshold, -up);
    RaycastHit spherecastHit = new RaycastHit();
    spherecastHit.point = this.transform.position - this.transform.transform.up * this.airborneThreshold;
    spherecastHit.normal = this.transform.up;
    double spherecastRadius = (double) this.spherecastRadius;
    ref RaycastHit local = ref spherecastHit;
    double maxDistance = (double) this.airborneThreshold * 2.0;
    int groundLayers = (int) this.groundLayers;
    Physics.SphereCast(ray, (float) spherecastRadius, out local, (float) maxDistance, groundLayers);
    return spherecastHit;
  }

  public float GetAngleFromForward(Vector3 worldDirection)
  {
    Vector3 vector3 = this.transform.InverseTransformDirection(worldDirection);
    return Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
  }

  protected void RigidbodyRotateAround(Vector3 point, Vector3 axis, float angle)
  {
    Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
    Vector3 vector3 = this.transform.position - point;
    this.r.MovePosition(point + quaternion * vector3);
    this.r.MoveRotation(quaternion * this.transform.rotation);
  }

  protected void ScaleCapsule(float mlp)
  {
    if ((double) this.capsule.height == (double) this.originalHeight * (double) mlp)
      return;
    this.capsule.height = Mathf.MoveTowards(this.capsule.height, this.originalHeight * mlp, Time.deltaTime * 4f);
    this.capsule.center = Vector3.MoveTowards(this.capsule.center, this.originalCenter * mlp, Time.deltaTime * 2f);
  }

  protected void HighFriction() => this.capsule.material = this.highFrictionMaterial;

  protected void ZeroFriction() => this.capsule.material = this.zeroFrictionMaterial;

  protected float GetSlopeDamper(Vector3 velocity, Vector3 groundNormal)
  {
    return 1f - Mathf.Clamp((90f - Vector3.Angle(velocity, groundNormal) - this.slopeStartAngle) / (this.slopeEndAngle - this.slopeStartAngle), 0.0f, 1f);
  }
}
