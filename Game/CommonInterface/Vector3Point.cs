// Decompiled with JetBrains decompiler
// Type: CommonInterface.Vector3Point
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class Vector3Point : IPoint, IDynamicReference, IDynamicCopy<IPoint>, IReference
{
  public SharedPVector3 Point;

  public void SafeSetReferenceID(int uid) => this.Point?.SafeSetReferenceID(uid);

  public IPoint Copy()
  {
    Vector3Point vector3Point = ReferencePool.Acquire<Vector3Point>();
    vector3Point.Point = this.Point?.Copy();
    return (IPoint) vector3Point;
  }

  public void Clear()
  {
    SharedPVector3 point = this.Point;
    if (point == null)
      return;
    ((IReference) point).Release();
  }

  public Vector3 GetValue()
  {
    SharedPVector3 point = this.Point;
    return point == null ? Vector3.zero : point.GetValue();
  }
}
