// Decompiled with JetBrains decompiler
// Type: OverlapBoxNonAlloc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class OverlapBoxNonAlloc : 
  IColliderCheckOverlapCast,
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  public SharedPVector3 Position;
  public SharedPVector3 Rotation;
  public SharedPVector3 Center;
  public SharedPVector3 Scale;
  public SharedPVector3 Size;
  public MyLayerMask ImpactLayers;

  public void Clear()
  {
    SharedPVector3 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPVector3 rotation = this.Rotation;
    if (rotation != null)
      ((IReference) rotation).Release();
    SharedPVector3 center = this.Center;
    if (center != null)
      ((IReference) center).Release();
    SharedPVector3 scale = this.Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPVector3 size = this.Size;
    if (size == null)
      return;
    ((IReference) size).Release();
  }

  public IColliderCheckOverlapCast Copy()
  {
    OverlapBoxNonAlloc overlapBoxNonAlloc = ReferencePool.Acquire<OverlapBoxNonAlloc>();
    overlapBoxNonAlloc.Position = this.Position?.Copy();
    overlapBoxNonAlloc.Rotation = this.Rotation?.Copy();
    overlapBoxNonAlloc.Center = this.Center?.Copy();
    overlapBoxNonAlloc.Scale = this.Scale?.Copy();
    overlapBoxNonAlloc.Size = this.Size?.Copy();
    overlapBoxNonAlloc.ImpactLayers = this.ImpactLayers;
    return (IColliderCheckOverlapCast) overlapBoxNonAlloc;
  }

  public void SafeSetReferenceID(int uid)
  {
    this.Position?.SafeSetReferenceID(uid);
    this.Rotation?.SafeSetReferenceID(uid);
    this.Center?.SafeSetReferenceID(uid);
    this.Scale?.SafeSetReferenceID(uid);
    this.Size?.SafeSetReferenceID(uid);
  }

  public void Check(ref Collider[] m_ColliderHit, ref int hitCount)
  {
    SharedPVector3 rotation1 = this.Rotation;
    Quaternion orientation = Quaternion.Euler(rotation1 != null ? rotation1.Value : Vector3.zero);
    SharedPVector3 position = this.Position;
    Vector3 worldPosition = position != null ? position.Value : Vector3.zero;
    SharedPVector3 center1 = this.Center;
    Vector3 vector3 = center1 != null ? center1.Value : Vector3.zero;
    SharedPVector3 size = this.Size;
    Vector3 halfExtents = size != null ? size.Value : Vector3.one / 2f;
    Quaternion rotation2 = orientation;
    Vector3 localPosition = vector3;
    Vector3 center2 = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    hitCount = Physics.OverlapBoxNonAlloc(center2, halfExtents, m_ColliderHit, orientation, (int) this.ImpactLayers, QueryTriggerInteraction.Ignore);
  }

  public void Draw()
  {
    SharedPVector3 rotation1 = this.Rotation;
    Quaternion rotation2 = Quaternion.Euler(rotation1 != null ? rotation1.Value : Vector3.zero);
    SharedPVector3 position1 = this.Position;
    Vector3 worldPosition = position1 != null ? position1.Value : Vector3.zero;
    SharedPVector3 center = this.Center;
    Vector3 vector3 = center != null ? center.Value : Vector3.zero;
    SharedPVector3 scale = this.Scale;
    Vector3 b = scale != null ? scale.Value : Vector3.one;
    Quaternion rotation3 = rotation2;
    Vector3 localPosition = vector3;
    Vector3 position2 = MathUtility.TransformPoint(worldPosition, rotation3, localPosition);
    SharedPVector3 size = this.Size;
    Vector3 a = size != null ? size.Value : Vector3.one;
    DrawInGame.DrawCubeAndHideDelayed(3f, position2, rotation2, Vector3.Scale(a, b), DrawType.Wire, Color.green, "[Box]");
  }

  public Vector3 GetStartPos()
  {
    SharedPVector3 position = this.Position;
    return position == null ? Vector3.zero : position.Value;
  }
}
