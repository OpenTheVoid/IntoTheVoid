// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ParabolaMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ParabolaMover : MonoBehaviour
{
  private Vector3 m_Velocity;
  private bool m_Started;
  private bool m_HasCollided;
  public bool LookAtMoveDir;
  private Collider m_Collider;
  private LayerMask m_ImpactLayers;
  private const float c_ColliderSpacing = 0.01f;
  private Transform m_Transform;
  private float m_SpeedMult = 1f;
  private float m_Gravity;

  public Vector3 GetInitVelocity(Vector3 start, Vector3 end, float angle)
  {
    if ((double) Math.Abs(this.m_Gravity) < 9.9999997473787516E-05)
      return end - start;
    float num1 = (end - start).magnitude / 2f * Mathf.Tan((float) Math.PI / 180f * angle);
    double num2 = (double) Mathf.Max(start.y, end.y) + (double) num1;
    float num3 = (float) num2 - start.y;
    float num4 = (float) num2 - end.y;
    double num5 = 2.0 / -(double) this.m_Gravity;
    float num6 = Mathf.Sqrt((float) num5 * num3);
    float num7 = Mathf.Sqrt((float) num5 * num4);
    float num8 = num6 + num7;
    float x = (end.x - start.x) / num8;
    float z = (end.z - start.z) / num8;
    float y = -this.m_Gravity * num6;
    return new Vector3(x, y, z);
  }

  public void StartMove(
    Vector3 startPos,
    Vector3 endPos,
    float angle,
    float gravity,
    LayerMask impactLayer)
  {
    this.InitializeComponentReferences();
    this.m_Gravity = gravity;
    this.m_SpeedMult = 1f;
    this.m_ImpactLayers = impactLayer;
    this.m_Started = true;
    this.m_HasCollided = false;
    this.m_Velocity = this.GetInitVelocity(startPos, endPos, angle);
  }

  private void InitializeComponentReferences()
  {
    foreach (Collider component in this.GetComponents<Collider>())
    {
      if (!component.isTrigger && component.enabled)
      {
        switch (component)
        {
          case SphereCollider _:
          case CapsuleCollider _:
          case BoxCollider _:
            this.m_Collider = component;
            goto label_6;
          default:
            continue;
        }
      }
    }
label_6:
    this.m_Transform = this.transform;
  }

  private void FixedUpdate()
  {
    if (!this.m_Started || this.m_HasCollided)
      return;
    Vector3 position = this.m_Transform.position;
    this.m_Velocity += Vector3.up * this.m_Gravity * Time.fixedDeltaTime * this.m_SpeedMult;
    Vector3 vector3 = position + this.m_Velocity * Time.fixedDeltaTime * this.m_SpeedMult;
    if (this.LookAtMoveDir)
      this.transform.forward = this.m_Velocity;
    RaycastHit raycastHit;
    if (this.SingleCast(position, this.m_Transform.rotation, this.m_Velocity, out raycastHit))
    {
      this.m_HasCollided = true;
      this.CollisionImplement(raycastHit);
    }
    else
      this.m_Transform.position = vector3;
  }

  private void CollisionImplement(RaycastHit hit)
  {
    if ((UnityEngine.Object) hit.rigidbody != (UnityEngine.Object) null)
      hit.rigidbody.AddForceAtPosition(this.m_Velocity, hit.point);
    Collider collider = hit.collider;
    Vector3 point = hit.point;
    if ((UnityEngine.Object) this.m_Collider == (UnityEngine.Object) null || this.m_Collider.isTrigger)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.gameObject, "OnEntityTriggerEnter", collider);
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.gameObject, "OnEntityCollision", collider, point, this.m_Velocity);
  }

  private bool SingleCast(
    Vector3 position,
    Quaternion rotation,
    Vector3 direction,
    out RaycastHit raycastHit)
  {
    bool flag;
    if (this.m_Collider is SphereCollider collider3)
      flag = Physics.SphereCast(position, collider3.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider3), direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    else if (this.m_Collider is CapsuleCollider collider2)
    {
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.CapsuleColliderEndCaps(collider2, position, rotation, out firstEndCap, out secondEndCap);
      float radius = collider2.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider2);
      flag = Physics.CapsuleCast(firstEndCap, secondEndCap, radius, direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    }
    else
      flag = !(this.m_Collider is BoxCollider collider1) ? Physics.Raycast(position, direction.normalized, out raycastHit, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore) : Physics.BoxCast(this.m_Transform.TransformPoint(collider1.center), collider1.size / 4f, direction.normalized, out raycastHit, this.m_Transform.rotation, direction.magnitude + 0.01f, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    return flag;
  }
}
