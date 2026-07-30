// Decompiled with JetBrains decompiler
// Type: CylinderCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CylinderCollider : 
  IColliderCheckOverlapCast,
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  public SharedPFloat Angle;
  public SharedPFloat Radius;
  public SharedPFloat Height;
  public SharedPVector3 Center;
  public SharedPVector3 Position;
  public SharedPVector3 Rotation;
  public MyLayerMask ImpactLayers;
  public SharedPVector3 Scale;
  public QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;

  public void Clear()
  {
    SharedPFloat angle = this.Angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPFloat height = this.Height;
    if (height != null)
      ((IReference) height).Release();
    SharedPVector3 center = this.Center;
    if (center != null)
      ((IReference) center).Release();
    SharedPVector3 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPVector3 rotation = this.Rotation;
    if (rotation != null)
      ((IReference) rotation).Release();
    SharedPVector3 scale = this.Scale;
    if (scale == null)
      return;
    ((IReference) scale).Release();
  }

  public IColliderCheckOverlapCast Copy()
  {
    CylinderCollider cylinderCollider = ReferencePool.Acquire<CylinderCollider>();
    cylinderCollider.Angle = this.Angle?.Copy();
    cylinderCollider.Radius = this.Radius?.Copy();
    cylinderCollider.Height = this.Height?.Copy();
    cylinderCollider.Center = this.Center?.Copy();
    cylinderCollider.Position = this.Position?.Copy();
    cylinderCollider.Rotation = this.Rotation?.Copy();
    cylinderCollider.ImpactLayers = this.ImpactLayers;
    cylinderCollider.Scale = this.Scale?.Copy();
    cylinderCollider.queryTriggerInteraction = this.queryTriggerInteraction;
    return (IColliderCheckOverlapCast) cylinderCollider;
  }

  public void SafeSetReferenceID(int uid)
  {
    this.Angle?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.Height?.SafeSetReferenceID(uid);
    this.Center?.SafeSetReferenceID(uid);
    this.Position?.SafeSetReferenceID(uid);
    this.Rotation?.SafeSetReferenceID(uid);
    this.Scale?.SafeSetReferenceID(uid);
  }

  public Vector3 GetStartPos()
  {
    SharedPVector3 position = this.Position;
    return position == null ? Vector3.zero : position.Value;
  }

  public void Check(ref Collider[] m_ColliderHit, ref int hit)
  {
    float b = this.Angle.GetValue();
    float num1 = this.Height.GetValue();
    float num2 = this.Radius.GetValue();
    SharedPVector3 rotation1 = this.Rotation;
    Quaternion rotation2 = Quaternion.Euler(rotation1 != null ? rotation1.Value : Vector3.zero);
    SharedPVector3 position1 = this.Position;
    Vector3 vector3_1 = position1 != null ? position1.Value : Vector3.zero;
    SharedPVector3 center = this.Center;
    Vector3 vector3_2 = center != null ? center.Value : Vector3.zero;
    Vector3 position2 = MathUtility.TransformPoint(vector3_1, rotation2, vector3_2);
    Vector3 vector3_3 = rotation2 * Vector3.forward;
    Vector3 axis = rotation2 * Vector3.up;
    if ((double) Math.Abs(b - 360f) < 0.01)
    {
      SharedPVector3 scale = this.Scale;
      Vector3 firstEndCap;
      Vector3 secondEndCap;
      MathUtility.Cylinder2CapsuleColliderEndCaps(scale != null ? scale.Value : Vector3.one, vector3_2, num1, num2, position2, rotation2, out firstEndCap, out secondEndCap);
      hit = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, num2, m_ColliderHit, (int) this.ImpactLayers, QueryTriggerInteraction.Ignore);
      for (int index = 0; index < hit; ++index)
      {
        if (IsInHalfSphereRange(m_ColliderHit[index].transform.position, vector3_1, num1))
        {
          m_ColliderHit[index] = (Collider) null;
          --hit;
        }
      }
    }
    else
    {
      RaycastHit[] raycastHitArray = GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Rent(100);
      Vector3 vector3_4 = axis * num1 / 2f;
      float num3 = (float) Mathf.Max((int) (20.0 / (double) num2), 2);
      float num4 = 0.5f;
      float num5;
      for (float a1 = 0.0f; (double) a1 < (double) b; a1 = num5 + num3)
      {
        num5 = Mathf.Min(a1, b);
        float num6;
        for (float a2 = 0.0f; (double) a2 < (double) num1; a2 = num6 + num4)
        {
          float angle = num5 - b / 2f;
          if ((double) a2 % (2.0 * (double) num4) != 0.0)
            angle = Mathf.Min(num5 + num3 / 2f, b) - b / 2f;
          num6 = Mathf.Min(a2, num1);
          Vector3 vector3_5 = vector3_1 - vector3_4 + axis * num6;
          Vector3 direction = Quaternion.AngleAxis(angle, axis) * vector3_3;
          Vector3 end = vector3_5 + direction.normalized * num2;
          int num7 = Physics.RaycastNonAlloc(vector3_5, direction, raycastHitArray, num2, (int) this.ImpactLayers, this.queryTriggerInteraction);
          if (GlobalConfig.instance.drawGizmos)
            DrawInGame.DrawLineAndHideDelayed(3f, vector3_5, end, Color.red);
          if (num7 > 0)
          {
            bool flag = false;
            for (int index = 0; index < num7; ++index)
            {
              foreach (Collider collider in m_ColliderHit)
              {
                if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
                {
                  if ((UnityEngine.Object) collider == (UnityEngine.Object) raycastHitArray[index].collider)
                  {
                    flag = true;
                    break;
                  }
                }
                else
                  break;
              }
              if (hit < m_ColliderHit.Length)
              {
                if (!flag)
                {
                  m_ColliderHit[hit] = (UnityEngine.Object) GameObjectExtensions.GetCachedComponent<HurtBox>(raycastHitArray[index].collider.gameObject) == (UnityEngine.Object) null ? raycastHitArray[index].transform.parent.GetComponentInChildren<HurtBox>()?.hurtCollider : raycastHitArray[index].collider;
                  ++hit;
                }
              }
              else
                break;
            }
          }
        }
      }
      GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Return(raycastHitArray, true);
    }

    static bool IsInHalfSphereRange(Vector3 point, Vector3 center, float h)
    {
      return (double) Vector3.Distance(point, center) < (double) h / 2.0;
    }
  }

  public void Draw()
  {
  }
}
