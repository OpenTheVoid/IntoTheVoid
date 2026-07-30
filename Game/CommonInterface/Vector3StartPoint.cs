// Decompiled with JetBrains decompiler
// Type: CommonInterface.Vector3StartPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class Vector3StartPoint : 
  IStartPoint,
  IDynamicReference,
  IDynamicCopy<IStartPoint>,
  IReference
{
  public SharedPVector3 point;

  public void SafeSetReferenceID(int uid) => this.point?.SafeSetReferenceID(uid);

  public IStartPoint Copy()
  {
    Vector3StartPoint vector3StartPoint = ReferencePool.Acquire<Vector3StartPoint>();
    vector3StartPoint.point = this.point?.Copy();
    return (IStartPoint) vector3StartPoint;
  }

  public void Clear()
  {
    SharedPVector3 point = this.point;
    if (point == null)
      return;
    ((IReference) point).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    SharedPVector3 point = this.point;
    return point == null ? Vector3.zero : point.GetValue();
  }
}
