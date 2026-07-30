// Decompiled with JetBrains decompiler
// Type: LineCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class LineCast : 
  IColliderCheckOverlapCast,
  IReference,
  IDynamicCopy<IColliderCheckOverlapCast>,
  IDynamicReference
{
  public SharedPVector3 StartPos;
  public SharedPVector3 EndPos;
  public MyLayerMask ImpactLayers;
  public SharedPVector3 R_HitPoint;
  public SharedPVector3 R_HitNormal;
  public SharedPGameObject R_Collider;

  public void Check(ref Collider[] m_ColliderHit, ref int hitCount)
  {
    RaycastHit hitInfo;
    if (Physics.Linecast(this.StartPos.Value, this.EndPos.Value, out hitInfo, (int) this.ImpactLayers))
    {
      this.R_HitNormal?.SetValue(hitInfo.normal);
      this.R_Collider?.SetValue(hitInfo.collider.gameObject);
      this.R_HitPoint?.SetValue(hitInfo.point);
    }
    else
    {
      this.R_HitNormal?.SetValue(Vector3.zero);
      this.R_Collider?.SetValue((GameObject) null);
      this.R_HitPoint?.SetValue(Vector3.zero);
    }
  }

  public void Draw()
  {
    Debug.DrawLine(this.StartPos.Value, this.EndPos.Value, Color.red, 5f, false);
  }

  public Vector3 GetStartPos()
  {
    SharedPVector3 startPos = this.StartPos;
    return startPos == null ? Vector3.zero : startPos.Value;
  }

  public void Clear()
  {
    SharedPVector3 startPos = this.StartPos;
    if (startPos != null)
      ((IReference) startPos).Release();
    SharedPVector3 endPos = this.EndPos;
    if (endPos != null)
      ((IReference) endPos).Release();
    SharedPVector3 rHitPoint = this.R_HitPoint;
    if (rHitPoint != null)
      ((IReference) rHitPoint).Release();
    SharedPVector3 rHitNormal = this.R_HitNormal;
    if (rHitNormal != null)
      ((IReference) rHitNormal).Release();
    SharedPGameObject rCollider = this.R_Collider;
    if (rCollider == null)
      return;
    ((IReference) rCollider).Release();
  }

  public IColliderCheckOverlapCast Copy()
  {
    LineCast lineCast = ReferencePool.Acquire<LineCast>();
    lineCast.StartPos = this.StartPos?.Copy();
    lineCast.EndPos = this.EndPos?.Copy();
    lineCast.ImpactLayers = this.ImpactLayers;
    lineCast.R_HitNormal = this.R_HitNormal?.Copy();
    lineCast.R_HitPoint = this.R_HitPoint?.Copy();
    lineCast.R_Collider = this.R_Collider?.Copy();
    return (IColliderCheckOverlapCast) lineCast;
  }

  public void SafeSetReferenceID(int uid)
  {
    this.StartPos?.SafeSetReferenceID(uid);
    this.EndPos?.SafeSetReferenceID(uid);
    this.R_HitNormal?.SafeSetReferenceID(uid);
    this.R_HitPoint?.SafeSetReferenceID(uid);
    this.R_Collider?.SafeSetReferenceID(uid);
  }
}
