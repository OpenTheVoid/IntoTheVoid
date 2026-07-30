// Decompiled with JetBrains decompiler
// Type: CommonInterface.XYZPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class XYZPoint : IPoint, IDynamicReference, IDynamicCopy<IPoint>, IReference
{
  public SharedPFloat X;
  public SharedPFloat Y;
  public SharedPFloat Z;

  public void SafeSetReferenceID(int uid)
  {
    this.X?.SafeSetReferenceID(uid);
    this.Y?.SafeSetReferenceID(uid);
    this.Z?.SafeSetReferenceID(uid);
  }

  public IPoint Copy()
  {
    XYZPoint xyzPoint = ReferencePool.Acquire<XYZPoint>();
    xyzPoint.X = this.X?.Copy();
    xyzPoint.Y = this.Y?.Copy();
    xyzPoint.Z = this.Z?.Copy();
    return (IPoint) xyzPoint;
  }

  public void Clear()
  {
    SharedPFloat x = this.X;
    if (x != null)
      ((IReference) x).Release();
    SharedPFloat y = this.Y;
    if (y != null)
      ((IReference) y).Release();
    SharedPFloat z = this.Z;
    if (z == null)
      return;
    ((IReference) z).Release();
  }

  public Vector3 GetValue()
  {
    SharedPFloat x1 = this.X;
    double x2 = x1 != null ? (double) x1.GetValue() : 0.0;
    SharedPFloat y1 = this.Y;
    float num1 = y1 != null ? y1.GetValue() : 0.0f;
    SharedPFloat z1 = this.Z;
    float num2 = z1 != null ? z1.GetValue() : 0.0f;
    double y2 = (double) num1;
    double z2 = (double) num2;
    return new Vector3((float) x2, (float) y2, (float) z2);
  }
}
