// Decompiled with JetBrains decompiler
// Type: OverlapCapsuleColliderNonAlloc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class OverlapCapsuleColliderNonAlloc : 
  IColliderCheckOverlapCast,
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  public SharedPVector3 Position;
  public SharedPVector3 Rotation;
  public SharedPFloat Radius;
  public SharedPVector3 Center;
  public SharedPVector3 Scale;
  public SharedPFloat Height;
  public MyLayerMask ImpactLayers;

  public void Clear()
  {
    SharedPVector3 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPVector3 rotation = this.Rotation;
    if (rotation != null)
      ((IReference) rotation).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPVector3 center = this.Center;
    if (center != null)
      ((IReference) center).Release();
    SharedPVector3 scale = this.Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPFloat height = this.Height;
    if (height == null)
      return;
    ((IReference) height).Release();
  }

  public IColliderCheckOverlapCast Copy()
  {
    OverlapCapsuleColliderNonAlloc colliderNonAlloc = ReferencePool.Acquire<OverlapCapsuleColliderNonAlloc>();
    colliderNonAlloc.Position = this.Position?.Copy();
    colliderNonAlloc.Rotation = this.Rotation?.Copy();
    colliderNonAlloc.Radius = this.Radius?.Copy();
    colliderNonAlloc.Center = this.Center?.Copy();
    colliderNonAlloc.Scale = this.Scale?.Copy();
    colliderNonAlloc.Height = this.Height?.Copy();
    colliderNonAlloc.ImpactLayers = this.ImpactLayers;
    return (IColliderCheckOverlapCast) colliderNonAlloc;
  }

  public void SafeSetReferenceID(int uid)
  {
    this.Position?.SafeSetReferenceID(uid);
    this.Rotation?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.Center?.SafeSetReferenceID(uid);
  }

  public void Check(ref Collider[] m_ColliderHit, ref int hitCount)
  {
    SharedPVector3 rotation1 = this.Rotation;
    Quaternion quaternion = Quaternion.Euler(rotation1 != null ? rotation1.Value : Vector3.zero);
    SharedPVector3 position1 = this.Position;
    Vector3 worldPosition = position1 != null ? position1.Value : Vector3.zero;
    SharedPVector3 center1 = this.Center;
    Vector3 vector3_1 = center1 != null ? center1.Value : Vector3.zero;
    Quaternion rotation2 = quaternion;
    Vector3 localPosition = vector3_1;
    Vector3 vector3_2 = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    SharedPVector3 scale = this.Scale;
    Vector3 lossyScale = scale != null ? scale.Value : Vector3.one;
    SharedPFloat radius1 = this.Radius;
    float radius2 = radius1 != null ? radius1.Value : 0.0f;
    SharedPFloat height1 = this.Height;
    float num = height1 != null ? height1.Value : 1f;
    Vector3 center2 = vector3_1;
    double height2 = (double) num;
    double radius3 = (double) radius2;
    Vector3 position2 = vector3_2;
    Quaternion rotation3 = quaternion;
    Vector3 point0 = default;
    ref Vector3 local1 = ref point0;
    Vector3 point1 = default;
    ref Vector3 local2 = ref point1;
    MathUtility.Cylinder2CapsuleColliderEndCaps(lossyScale, center2, (float) height2, (float) radius3, position2, rotation3, out local1, out local2);
    hitCount = Physics.OverlapCapsuleNonAlloc(point0, point1, radius2, m_ColliderHit, (int) this.ImpactLayers, QueryTriggerInteraction.Ignore);
  }

  public Vector3 GetStartPos()
  {
    SharedPVector3 position = this.Position;
    return position == null ? Vector3.zero : position.Value;
  }

  public void Draw()
  {
  }
}
