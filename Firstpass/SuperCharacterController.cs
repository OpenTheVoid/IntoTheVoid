// Decompiled with JetBrains decompiler
// Type: SuperCharacterController
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SuperCharacterController : MonoBehaviour
{
  [SerializeField]
  private Vector3 debugMove = Vector3.zero;
  [SerializeField]
  private QueryTriggerInteraction triggerInteraction;
  [SerializeField]
  private bool fixedTimeStep;
  [SerializeField]
  private int fixedUpdatesPerSecond;
  [SerializeField]
  private bool clampToMovingGround;
  [SerializeField]
  private bool debugSpheres;
  [SerializeField]
  private bool debugGrounding;
  [SerializeField]
  private bool debugPushbackMesssages;
  [SerializeField]
  private CollisionSphere[] spheres = new CollisionSphere[3]
  {
    new CollisionSphere(0.5f, true, false),
    new CollisionSphere(1f, false, false),
    new CollisionSphere(1.5f, false, true)
  };
  public LayerMask Walkable;
  [SerializeField]
  private Collider ownCollider;
  [SerializeField]
  public float radius = 0.5f;
  private Vector3 initialPosition;
  private Vector3 groundOffset;
  private Vector3 lastGroundPosition;
  private bool clamping = true;
  private bool slopeLimiting = true;
  private List<Collider> ignoredColliders;
  private List<SuperCharacterController.IgnoredCollider> ignoredColliderStack;
  private const float Tolerance = 0.05f;
  private const float TinyTolerance = 0.01f;
  private const string TemporaryLayer = "TempCast";
  private const int MaxPushbackIterations = 2;
  private int TemporaryLayerIndex;
  private float fixedDeltaTime;
  private static SuperCollisionType defaultCollisionType;

  public float deltaTime { get; private set; }

  public SuperCharacterController.SuperGround currentGround { get; private set; }

  public CollisionSphere feet { get; private set; }

  public CollisionSphere head { get; private set; }

  public float height
  {
    get
    {
      return Vector3.Distance(this.SpherePosition(this.head), this.SpherePosition(this.feet)) + this.radius * 2f;
    }
  }

  public Vector3 up => this.transform.up;

  public Vector3 down => -this.transform.up;

  public List<SuperCollision> collisionData { get; private set; }

  public Transform currentlyClampedTo { get; set; }

  public float heightScale { get; set; }

  public float radiusScale { get; set; }

  public bool manualUpdateOnly { get; set; }

  public event SuperCharacterController.UpdateDelegate AfterSingleUpdate;

  private void Awake()
  {
    this.collisionData = new List<SuperCollision>();
    this.TemporaryLayerIndex = LayerMask.NameToLayer("TempCast");
    this.ignoredColliders = new List<Collider>();
    this.ignoredColliderStack = new List<SuperCharacterController.IgnoredCollider>();
    this.currentlyClampedTo = (Transform) null;
    this.fixedDeltaTime = 1f / (float) this.fixedUpdatesPerSecond;
    this.heightScale = 1f;
    if ((bool) (UnityEngine.Object) this.ownCollider)
      this.IgnoreCollider(this.ownCollider);
    foreach (CollisionSphere sphere in this.spheres)
    {
      if (sphere.isFeet)
        this.feet = sphere;
      if (sphere.isHead)
        this.head = sphere;
    }
    if (this.feet == null)
      Debug.LogError((object) "[SuperCharacterController] Feet not found on controller");
    if (this.head == null)
      Debug.LogError((object) "[SuperCharacterController] Head not found on controller");
    if ((UnityEngine.Object) SuperCharacterController.defaultCollisionType == (UnityEngine.Object) null)
      SuperCharacterController.defaultCollisionType = new GameObject("DefaultSuperCollisionType", new System.Type[1]
      {
        typeof (SuperCollisionType)
      }).GetComponent<SuperCollisionType>();
    this.currentGround = new SuperCharacterController.SuperGround(this.Walkable, this, this.triggerInteraction);
    this.manualUpdateOnly = false;
    this.gameObject.SendMessage("SuperStart", SendMessageOptions.DontRequireReceiver);
  }

  private void Update()
  {
    if (this.manualUpdateOnly)
      return;
    if (!this.fixedTimeStep)
    {
      this.deltaTime = Time.deltaTime;
      this.SingleUpdate();
    }
    else
    {
      float deltaTime;
      for (deltaTime = Time.deltaTime; (double) deltaTime > (double) this.fixedDeltaTime; deltaTime -= this.fixedDeltaTime)
      {
        this.deltaTime = this.fixedDeltaTime;
        this.SingleUpdate();
      }
      if ((double) deltaTime <= 0.0)
        return;
      this.deltaTime = deltaTime;
      this.SingleUpdate();
    }
  }

  public void ManualUpdate(float deltaTime)
  {
    this.deltaTime = deltaTime;
    this.SingleUpdate();
  }

  private void SingleUpdate()
  {
    bool flag1 = this.clamping || (UnityEngine.Object) this.currentlyClampedTo != (UnityEngine.Object) null;
    Transform transform1 = (UnityEngine.Object) this.currentlyClampedTo != (UnityEngine.Object) null ? this.currentlyClampedTo : this.currentGround.transform;
    if (this.clampToMovingGround & flag1 && (UnityEngine.Object) transform1 != (UnityEngine.Object) null && transform1.position - this.lastGroundPosition != Vector3.zero)
      this.transform.position += transform1.position - this.lastGroundPosition;
    this.initialPosition = this.transform.position;
    this.ProbeGround(1);
    this.transform.position += this.debugMove * this.deltaTime;
    this.gameObject.SendMessage("SuperUpdate", SendMessageOptions.DontRequireReceiver);
    this.collisionData.Clear();
    this.RecursivePushback(0, 2);
    this.ProbeGround(2);
    if (this.slopeLimiting)
      this.SlopeLimit();
    this.ProbeGround(3);
    if (this.clamping)
      this.ClampToGround();
    bool flag2 = this.clamping || (UnityEngine.Object) this.currentlyClampedTo != (UnityEngine.Object) null;
    Transform transform2 = (UnityEngine.Object) this.currentlyClampedTo != (UnityEngine.Object) null ? this.currentlyClampedTo : this.currentGround.transform;
    if (flag2)
      this.lastGroundPosition = transform2.position;
    if (this.debugGrounding)
      this.currentGround.DebugGround(true, true, true, true, true);
    if (this.AfterSingleUpdate == null)
      return;
    this.AfterSingleUpdate();
  }

  private void ProbeGround(int iter)
  {
    this.PushIgnoredColliders();
    this.currentGround.ProbeGround(this.SpherePosition(this.feet), iter);
    this.PopIgnoredColliders();
  }

  private bool SlopeLimit()
  {
    Vector3 vector3_1 = this.currentGround.PrimaryNormal();
    if ((double) Vector3.Angle(vector3_1, this.up) <= (double) this.currentGround.superCollisionType.SlopeLimit)
      return false;
    Vector3 from = Math3d.ProjectVectorOnPlane(vector3_1, this.transform.position - this.initialPosition);
    Vector3 vector3_2 = Vector3.Cross(vector3_1, this.down);
    Vector3 vector3_3 = Vector3.Cross(vector3_2, vector3_1);
    Vector3 to = vector3_3;
    if ((double) Vector3.Angle(from, to) <= 90.0)
      return false;
    Vector3 vector3_4 = Math3d.ProjectPointOnLine(this.initialPosition, vector3_2, this.transform.position);
    Vector3 vector3_5 = Math3d.ProjectVectorOnPlane(vector3_1, vector3_4 - this.transform.position);
    RaycastHit hitInfo;
    if (Physics.CapsuleCast(this.SpherePosition(this.feet), this.SpherePosition(this.head), this.radius, vector3_5.normalized, out hitInfo, vector3_5.magnitude, (int) this.Walkable, this.triggerInteraction))
      this.transform.position += vector3_3.normalized * hitInfo.distance;
    else
      this.transform.position += vector3_5;
    return true;
  }

  private void ClampToGround()
  {
    this.transform.position -= this.up * this.currentGround.Distance();
  }

  public void EnableClamping() => this.clamping = true;

  public void DisableClamping() => this.clamping = false;

  public void EnableSlopeLimit() => this.slopeLimiting = true;

  public void DisableSlopeLimit() => this.slopeLimiting = false;

  public bool IsClamping() => this.clamping;

  private void RecursivePushback(int depth, int maxDepth)
  {
    this.PushIgnoredColliders();
    bool flag = false;
    foreach (CollisionSphere sphere in this.spheres)
    {
      foreach (Collider collider in Physics.OverlapSphere(this.SpherePosition(sphere), this.radius, (int) this.Walkable, this.triggerInteraction))
      {
        Vector3 vector3_1 = this.SpherePosition(sphere);
        Vector3 closestPointOnSurface;
        if (!SuperCollider.ClosestPointOnSurface(collider, vector3_1, this.radius, out closestPointOnSurface))
          return;
        if (this.debugPushbackMesssages)
          DebugDraw.DrawMarker(closestPointOnSurface, 2f, Color.cyan, 0.0f, false);
        Vector3 vector3_2 = closestPointOnSurface - vector3_1;
        if (vector3_2 != Vector3.zero)
        {
          int layer = collider.gameObject.layer;
          collider.gameObject.layer = this.TemporaryLayerIndex;
          int num = Physics.SphereCast(new Ray(vector3_1, vector3_2.normalized), 0.01f, vector3_2.magnitude + 0.01f, 1 << this.TemporaryLayerIndex) ? 1 : 0;
          collider.gameObject.layer = layer;
          Vector3 vector3_3;
          if (num != 0)
          {
            if ((double) Vector3.Distance(vector3_1, closestPointOnSurface) < (double) this.radius)
              vector3_3 = vector3_2.normalized * (this.radius - vector3_2.magnitude) * -1f;
            else
              continue;
          }
          else
            vector3_3 = vector3_2.normalized * (this.radius + vector3_2.magnitude);
          flag = true;
          this.transform.position += vector3_3;
          collider.gameObject.layer = this.TemporaryLayerIndex;
          RaycastHit hitInfo;
          Physics.SphereCast(new Ray(vector3_1 + vector3_3, closestPointOnSurface - (vector3_1 + vector3_3)), 0.01f, out hitInfo, (float) (1 << this.TemporaryLayerIndex));
          collider.gameObject.layer = layer;
          SuperCollisionType superCollisionType = collider.gameObject.GetComponent<SuperCollisionType>();
          if ((UnityEngine.Object) superCollisionType == (UnityEngine.Object) null)
            superCollisionType = SuperCharacterController.defaultCollisionType;
          this.collisionData.Add(new SuperCollision()
          {
            collisionSphere = sphere,
            superCollisionType = superCollisionType,
            gameObject = collider.gameObject,
            point = closestPointOnSurface,
            normal = hitInfo.normal
          });
        }
      }
    }
    this.PopIgnoredColliders();
    if (!(depth < maxDepth & flag))
      return;
    this.RecursivePushback(depth + 1, maxDepth);
  }

  private void PushIgnoredColliders()
  {
    this.ignoredColliderStack.Clear();
    for (int index = 0; index < this.ignoredColliders.Count; ++index)
    {
      Collider ignoredCollider = this.ignoredColliders[index];
      this.ignoredColliderStack.Add(new SuperCharacterController.IgnoredCollider(ignoredCollider, ignoredCollider.gameObject.layer));
      ignoredCollider.gameObject.layer = this.TemporaryLayerIndex;
    }
  }

  private void PopIgnoredColliders()
  {
    for (int index = 0; index < this.ignoredColliderStack.Count; ++index)
    {
      SuperCharacterController.IgnoredCollider ignoredCollider = this.ignoredColliderStack[index];
      ignoredCollider.collider.gameObject.layer = ignoredCollider.layer;
    }
    this.ignoredColliderStack.Clear();
  }

  private void OnDrawGizmos()
  {
    Gizmos.color = Color.red;
    if (!this.debugSpheres || this.spheres == null)
      return;
    if ((double) this.heightScale == 0.0)
      this.heightScale = 1f;
    foreach (CollisionSphere sphere in this.spheres)
    {
      Gizmos.color = sphere.isFeet ? Color.green : (sphere.isHead ? Color.yellow : Color.cyan);
      Gizmos.DrawWireSphere(this.SpherePosition(sphere), this.radius);
    }
  }

  public Vector3 SpherePosition(CollisionSphere sphere)
  {
    return sphere.isFeet ? this.transform.position + sphere.offset * this.up : this.transform.position + sphere.offset * this.up * this.heightScale;
  }

  public bool PointBelowHead(Vector3 point)
  {
    return (double) Vector3.Angle(point - this.SpherePosition(this.head), this.up) > 89.0;
  }

  public bool PointAboveFeet(Vector3 point)
  {
    return (double) Vector3.Angle(point - this.SpherePosition(this.feet), this.down) > 89.0;
  }

  public void IgnoreCollider(Collider col) => this.ignoredColliders.Add(col);

  public void RemoveIgnoredCollider(Collider col) => this.ignoredColliders.Remove(col);

  public void ClearIgnoredColliders() => this.ignoredColliders.Clear();

  [SerializeField]
  public struct Ground(
    RaycastHit hit,
    RaycastHit nearHit,
    RaycastHit farHit,
    RaycastHit secondaryHit,
    SuperCollisionType superCollisionType,
    Transform hitTransform)
  {
    public RaycastHit hit { get; set; } = hit;

    public RaycastHit nearHit { get; set; } = nearHit;

    public RaycastHit farHit { get; set; } = farHit;

    public RaycastHit secondaryHit { get; set; } = secondaryHit;

    public SuperCollisionType collisionType { get; set; } = superCollisionType;

    public Transform transform { get; set; } = hitTransform;
  }

  public delegate void UpdateDelegate();

  protected struct IgnoredCollider(Collider collider, int layer)
  {
    public Collider collider = collider;
    public int layer = layer;
  }

  public class SuperGround
  {
    private LayerMask walkable;
    private SuperCharacterController controller;
    private QueryTriggerInteraction triggerInteraction;
    private SuperCharacterController.SuperGround.GroundHit primaryGround;
    private SuperCharacterController.SuperGround.GroundHit nearGround;
    private SuperCharacterController.SuperGround.GroundHit farGround;
    private SuperCharacterController.SuperGround.GroundHit stepGround;
    private SuperCharacterController.SuperGround.GroundHit flushGround;
    private const float groundingUpperBoundAngle = 60f;
    private const float groundingMaxPercentFromCenter = 0.85f;
    private const float groundingMinPercentFromcenter = 0.5f;

    public SuperGround(
      LayerMask walkable,
      SuperCharacterController controller,
      QueryTriggerInteraction triggerInteraction)
    {
      this.walkable = walkable;
      this.controller = controller;
      this.triggerInteraction = triggerInteraction;
    }

    public SuperCollisionType superCollisionType { get; private set; }

    public Transform transform { get; private set; }

    public void ProbeGround(Vector3 origin, int iter)
    {
      this.ResetGrounds();
      Vector3 up = this.controller.up;
      Vector3 vector3_1 = -up;
      Vector3 origin1 = origin + up * 0.05f;
      float radius = this.controller.radius - 0.00250000018f;
      RaycastHit raycastHit;
      if (Physics.SphereCast(origin1, radius, vector3_1, out raycastHit, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction))
      {
        SuperCollisionType superCollisionType1 = raycastHit.collider.gameObject.GetComponent<SuperCollisionType>();
        if ((UnityEngine.Object) superCollisionType1 == (UnityEngine.Object) null)
          superCollisionType1 = SuperCharacterController.defaultCollisionType;
        this.superCollisionType = superCollisionType1;
        this.transform = raycastHit.transform;
        this.SimulateSphereCast(raycastHit.normal, out raycastHit);
        this.primaryGround = new SuperCharacterController.SuperGround.GroundHit(raycastHit.point, raycastHit.normal, raycastHit.distance);
        if ((double) Vector3.Distance(Math3d.ProjectPointOnPlane(this.controller.up, this.controller.transform.position, raycastHit.point), this.controller.transform.position) < 0.0099999997764825821)
          return;
        Vector3 lhs = Math3d.ProjectVectorOnPlane(up, (this.controller.transform.position - raycastHit.point).normalized * 0.01f);
        Vector3 vector3_2 = Quaternion.AngleAxis(-80f, Vector3.Cross(lhs, up)) * -lhs;
        Vector3 origin2 = raycastHit.point + lhs + up * 0.01f;
        Vector3 origin3 = raycastHit.point + vector3_2 * 3f;
        RaycastHit hitInfo1;
        Physics.Raycast(origin2, vector3_1, out hitInfo1, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction);
        RaycastHit hitInfo2;
        Physics.Raycast(origin3, vector3_1, out hitInfo2, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction);
        this.nearGround = new SuperCharacterController.SuperGround.GroundHit(hitInfo1.point, hitInfo1.normal, hitInfo1.distance);
        this.farGround = new SuperCharacterController.SuperGround.GroundHit(hitInfo2.point, hitInfo2.normal, hitInfo2.distance);
        if ((double) Vector3.Angle(raycastHit.normal, up) > (double) superCollisionType1.StandAngle)
        {
          Vector3 direction = Vector3.Cross(Vector3.Cross(raycastHit.normal, vector3_1), raycastHit.normal);
          RaycastHit hitInfo3;
          RaycastHit hit;
          if (Physics.Raycast(raycastHit.point + raycastHit.normal * 0.01f, direction, out hitInfo3, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction) && this.SimulateSphereCast(hitInfo3.normal, out hit))
            this.flushGround = new SuperCharacterController.SuperGround.GroundHit(hit.point, hit.normal, hit.distance);
        }
        if ((double) Vector3.Angle(hitInfo1.normal, up) <= (double) superCollisionType1.StandAngle && (double) hitInfo1.distance <= 0.05000000074505806)
          return;
        SuperCollisionType superCollisionType2 = hitInfo1.collider.gameObject.GetComponent<SuperCollisionType>();
        if ((UnityEngine.Object) superCollisionType2 == (UnityEngine.Object) null)
          superCollisionType2 = SuperCharacterController.defaultCollisionType;
        if ((double) Vector3.Angle(hitInfo1.normal, up) > (double) superCollisionType2.StandAngle)
        {
          Vector3 direction = Vector3.Cross(Vector3.Cross(hitInfo1.normal, vector3_1), hitInfo1.normal);
          RaycastHit hitInfo4;
          if (!Physics.Raycast(origin2, direction, out hitInfo4, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction))
            return;
          this.stepGround = new SuperCharacterController.SuperGround.GroundHit(hitInfo4.point, hitInfo4.normal, hitInfo4.distance);
        }
        else
          this.stepGround = new SuperCharacterController.SuperGround.GroundHit(hitInfo1.point, hitInfo1.normal, hitInfo1.distance);
      }
      else if (Physics.Raycast(origin1, vector3_1, out raycastHit, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction))
      {
        SuperCollisionType superCollisionType = raycastHit.collider.gameObject.GetComponent<SuperCollisionType>();
        if ((UnityEngine.Object) superCollisionType == (UnityEngine.Object) null)
          superCollisionType = SuperCharacterController.defaultCollisionType;
        this.superCollisionType = superCollisionType;
        this.transform = raycastHit.transform;
        RaycastHit hit;
        if (this.SimulateSphereCast(raycastHit.normal, out hit))
          this.primaryGround = new SuperCharacterController.SuperGround.GroundHit(hit.point, hit.normal, hit.distance);
        else
          this.primaryGround = new SuperCharacterController.SuperGround.GroundHit(raycastHit.point, raycastHit.normal, raycastHit.distance);
      }
      else
        Debug.LogError((object) "[SuperCharacterComponent]: No ground was found below the player; player has escaped level");
    }

    private void ResetGrounds()
    {
      this.primaryGround = (SuperCharacterController.SuperGround.GroundHit) null;
      this.nearGround = (SuperCharacterController.SuperGround.GroundHit) null;
      this.farGround = (SuperCharacterController.SuperGround.GroundHit) null;
      this.flushGround = (SuperCharacterController.SuperGround.GroundHit) null;
      this.stepGround = (SuperCharacterController.SuperGround.GroundHit) null;
    }

    public bool IsGrounded(bool currentlyGrounded, float distance)
    {
      return this.IsGrounded(currentlyGrounded, distance, out Vector3 _);
    }

    public bool IsGrounded(bool currentlyGrounded, float distance, out Vector3 groundNormal)
    {
      groundNormal = Vector3.zero;
      if (this.primaryGround == null || (double) this.primaryGround.distance > (double) distance)
        return false;
      if (this.farGround != null && (double) Vector3.Angle(this.farGround.normal, this.controller.up) > (double) this.superCollisionType.StandAngle)
      {
        if (this.flushGround == null || (double) Vector3.Angle(this.flushGround.normal, this.controller.up) >= (double) this.superCollisionType.StandAngle || (double) this.flushGround.distance >= (double) distance)
          return false;
        groundNormal = this.flushGround.normal;
        return true;
      }
      if (this.farGround != null && !this.OnSteadyGround(this.farGround.normal, this.primaryGround.point))
      {
        if (this.nearGround != null && (double) this.nearGround.distance < (double) distance && (double) Vector3.Angle(this.nearGround.normal, this.controller.up) < (double) this.superCollisionType.StandAngle && !this.OnSteadyGround(this.nearGround.normal, this.nearGround.point))
        {
          groundNormal = this.nearGround.normal;
          return true;
        }
        if (this.stepGround == null || (double) this.stepGround.distance >= (double) distance || (double) Vector3.Angle(this.stepGround.normal, this.controller.up) >= (double) this.superCollisionType.StandAngle)
          return false;
        groundNormal = this.stepGround.normal;
        return true;
      }
      groundNormal = this.farGround == null ? this.primaryGround.normal : this.farGround.normal;
      return true;
    }

    private bool OnSteadyGround(Vector3 normal, Vector3 point)
    {
      float num = Mathf.Lerp(0.5f, 0.85f, Vector3.Angle(normal, this.controller.up) / 60f);
      return (double) Vector3.Distance(Math3d.ProjectPointOnPlane(this.controller.up, this.controller.transform.position, point), this.controller.transform.position) <= (double) num * (double) this.controller.radius;
    }

    public Vector3 PrimaryNormal() => this.primaryGround.normal;

    public float Distance() => this.primaryGround.distance;

    public void DebugGround(bool primary, bool near, bool far, bool flush, bool step)
    {
      if (primary && this.primaryGround != null)
        DebugDraw.DrawVector(this.primaryGround.point, this.primaryGround.normal, 2f, 1f, Color.yellow, 0.0f, false);
      if (near && this.nearGround != null)
        DebugDraw.DrawVector(this.nearGround.point, this.nearGround.normal, 2f, 1f, Color.blue, 0.0f, false);
      if (far && this.farGround != null)
        DebugDraw.DrawVector(this.farGround.point, this.farGround.normal, 2f, 1f, Color.red, 0.0f, false);
      if (flush && this.flushGround != null)
        DebugDraw.DrawVector(this.flushGround.point, this.flushGround.normal, 2f, 1f, Color.cyan, 0.0f, false);
      if (!step || this.stepGround == null)
        return;
      DebugDraw.DrawVector(this.stepGround.point, this.stepGround.normal, 2f, 1f, Color.green, 0.0f, false);
    }

    private bool SimulateSphereCast(Vector3 groundNormal, out RaycastHit hit)
    {
      float num1 = Vector3.Angle(groundNormal, this.controller.up) * ((float) Math.PI / 180f);
      Vector3 origin = this.controller.transform.position + this.controller.up * 0.05f;
      if (!Mathf.Approximately(num1, 0.0f))
      {
        float num2 = Mathf.Sin(num1) * this.controller.radius;
        float num3 = (1f - Mathf.Cos(num1)) * this.controller.radius;
        Vector3 vector = -Vector3.Cross(Vector3.Cross(groundNormal, this.controller.down), groundNormal);
        origin += Math3d.ProjectVectorOnPlane(this.controller.up, vector).normalized * num2 + this.controller.up * num3;
      }
      if (!Physics.Raycast(origin, this.controller.down, out hit, float.PositiveInfinity, (int) this.walkable, this.triggerInteraction))
        return false;
      hit.distance -= 0.0600000024f;
      return true;
    }

    private class GroundHit
    {
      public Vector3 point { get; private set; }

      public Vector3 normal { get; private set; }

      public float distance { get; private set; }

      public GroundHit(Vector3 point, Vector3 normal, float distance)
      {
        this.point = point;
        this.normal = normal;
        this.distance = distance;
      }
    }
  }
}
