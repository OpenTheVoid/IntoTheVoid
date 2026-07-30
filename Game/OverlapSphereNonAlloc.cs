// Decompiled with JetBrains decompiler
// Type: OverlapSphereNonAlloc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class OverlapSphereNonAlloc : 
  IColliderCheckOverlapCast,
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  public SharedPVector3 Position;
  public SharedPVector3 Rotation;
  public SharedPFloat Radius;
  public SharedPVector3 Center;
  public MyLayerMask ImpactLayers;

  public float RealRadius
  {
    get
    {
      SharedPFloat radius = this.Radius;
      return radius == null ? 0.0f : radius.Value / 2f;
    }
  }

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
    if (center == null)
      return;
    ((IReference) center).Release();
  }

  public IColliderCheckOverlapCast Copy()
  {
    OverlapSphereNonAlloc overlapSphereNonAlloc = ReferencePool.Acquire<OverlapSphereNonAlloc>();
    overlapSphereNonAlloc.Position = this.Position?.Copy();
    overlapSphereNonAlloc.Rotation = this.Rotation?.Copy();
    overlapSphereNonAlloc.Radius = this.Radius?.Copy();
    overlapSphereNonAlloc.Center = this.Center?.Copy();
    overlapSphereNonAlloc.ImpactLayers = this.ImpactLayers;
    return (IColliderCheckOverlapCast) overlapSphereNonAlloc;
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
    SharedPVector3 center = this.Center;
    Vector3 vector3 = center != null ? center.Value : Vector3.zero;
    Quaternion rotation2 = quaternion;
    Vector3 localPosition = vector3;
    Vector3 position2 = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    float realRadius = this.RealRadius;
    hitCount = Physics.OverlapSphereNonAlloc(position2, realRadius, m_ColliderHit, (int) this.ImpactLayers, QueryTriggerInteraction.Ignore);
  }

  public void Draw()
  {
    SharedPVector3 rotation1 = this.Rotation;
    Quaternion rotation2 = Quaternion.Euler(rotation1 != null ? rotation1.Value : Vector3.zero);
    SharedPVector3 position1 = this.Position;
    Vector3 worldPosition = position1 != null ? position1.Value : Vector3.zero;
    SharedPVector3 center = this.Center;
    Vector3 vector3 = center != null ? center.Value : Vector3.zero;
    Quaternion rotation3 = rotation2;
    Vector3 localPosition = vector3;
    Vector3 position2 = MathUtility.TransformPoint(worldPosition, rotation3, localPosition);
    float realRadius = this.RealRadius;
    DrawInGame.DrawSphereAndHideDelayed(3f, position2, rotation2, Vector3.one, realRadius, DrawType.Outline, Color.gray, "SphereCollider");
  }

  public Vector3 GetStartPos()
  {
    SharedPVector3 position = this.Position;
    return position == null ? Vector3.zero : position.Value;
  }
}
