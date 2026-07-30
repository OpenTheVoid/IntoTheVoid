// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ReflectProjectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.SurfaceSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class ReflectProjectile : Destructible
{
  public Action EventComplete;
  private Vector3 m_FirstStartPos;
  private Transform m_CurTarget;
  private ReflectProjectile.DelegateGetTargetList m_EventGetNextTarget;
  private bool m_CanRepeatReflect;
  private bool m_ChooseTargetInNewRange;
  private int m_MaxReflectCount;
  private float m_TargetRange;
  private float m_ColliderSize;
  private float m_SqrTargetRange;
  private HashSet<Transform> m_ReflectedTargets;
  private int m_ReflectedCollisionCount;
  private bool _reflectNextFrame;

  public void InitReflectProjectile(
    Transform firstTarget,
    ReflectProjectile.DelegateGetTargetList func,
    bool canRepeatReflect,
    bool chooseTargetInNewRange,
    int maxReflectCount,
    float targetRange,
    GameObject originator)
  {
    this.m_CollisionMode = TrajectoryObject.CollisionMode.Ignore;
    this.Mass = 1f;
    this.Damping = 0.0f;
    this.GravityMagnitude = 0.0f;
    this.m_DestroyOnCollision = false;
    this.m_FirstStartPos = this.transform.position;
    this.m_CurTarget = firstTarget;
    this.m_EventGetNextTarget = func;
    this.m_CanRepeatReflect = canRepeatReflect;
    this.m_ChooseTargetInNewRange = chooseTargetInNewRange;
    this.m_MaxReflectCount = maxReflectCount;
    this.m_TargetRange = targetRange;
    this.m_SqrTargetRange = Mathf.Pow(this.m_TargetRange, 2f);
    this.m_ReflectedCollisionCount = 0;
    this.m_ReflectedTargets = new HashSet<Transform>();
    this.Initialize(Vector3.zero, Vector3.zero, 0.0f, 0.0f, 0, (LayerMask) 0, "", 0.0f, (SurfaceImpact) null, originator);
    this.StopParticleSystemFlag = false;
    this.m_ColliderSize = this.SimpleGetColliderSize();
  }

  protected override void FixedUpdate()
  {
    if ((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null)
      return;
    Vector3 vector3 = this.m_CurTarget.position - this.transform.position;
    float sqrMagnitude = vector3.sqrMagnitude;
    if (this._reflectNextFrame || (double) sqrMagnitude <= (double) this.m_ColliderSize)
    {
      this._reflectNextFrame = false;
      this.ReflectToNext();
      if ((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null)
        return;
      vector3 = this.m_CurTarget.position - this.transform.position;
    }
    else if ((double) sqrMagnitude <= (double) this.Speed * (double) Time.fixedDeltaTime && (double) sqrMagnitude > (double) this.m_ColliderSize)
      this._reflectNextFrame = true;
    this.m_Velocity = vector3.normalized;
    base.FixedUpdate();
  }

  private void ReflectToNext()
  {
    this.m_ReflectedTargets.Add(this.m_CurTarget);
    ++this.m_ReflectedCollisionCount;
    this.m_CurTarget = this.ReflectFindNextTarget();
    if (!((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null))
      return;
    this.ReflectComplete();
  }

  private Transform ReflectFindNextTarget()
  {
    if (this.m_ReflectedCollisionCount > this.m_MaxReflectCount)
      return (Transform) null;
    Vector3 vector3 = this.m_ChooseTargetInNewRange ? this.transform.position : this.m_FirstStartPos;
    float num = float.MaxValue;
    if (this.m_EventGetNextTarget == null)
      return (Transform) null;
    Transform transform1 = (Transform) null;
    Transform transform2 = (Transform) null;
    foreach (Transform transform3 in this.m_EventGetNextTarget())
    {
      if (!((UnityEngine.Object) transform3 == (UnityEngine.Object) this.m_CurTarget) && (this.m_CanRepeatReflect || !this.m_ReflectedTargets.Contains(transform3)))
      {
        float sqrMagnitude = (transform3.position - vector3).sqrMagnitude;
        if ((double) sqrMagnitude < (double) this.m_SqrTargetRange && (double) sqrMagnitude < (double) num)
        {
          num = sqrMagnitude;
          transform1 = transform3;
          if (!this.m_ReflectedTargets.Contains(transform3))
            transform2 = transform3;
        }
      }
    }
    return (UnityEngine.Object) transform2 != (UnityEngine.Object) null ? transform2 : transform1;
  }

  private void ReflectComplete()
  {
    this.m_ReflectedTargets.Clear();
    this.enabled = false;
    Action eventComplete = this.EventComplete;
    if (eventComplete != null)
      eventComplete();
    this.EventComplete = (Action) null;
  }

  private float SimpleGetColliderSize()
  {
    if (this.m_Collider is SphereCollider collider1)
      return collider1.radius;
    if (this.m_Collider is CapsuleCollider collider2)
      return collider2.height;
    return this.m_Collider is BoxCollider collider3 ? collider3.size.x / 2f : 0.01f;
  }

  public delegate IEnumerable<Transform> DelegateGetTargetList();
}
