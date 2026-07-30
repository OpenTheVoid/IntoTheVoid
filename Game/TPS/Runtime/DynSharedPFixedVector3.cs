// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynSharedPFixedVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynSharedPFixedVector3 : DynSharedPVector3
{
  public SharedPFloat X;
  public SharedPFloat Y;
  public SharedPFloat Z;

  public override void EditorInit()
  {
    this.X = new SharedPFloat();
    this.Y = new SharedPFloat();
    this.Z = new SharedPFloat();
  }

  public static DynSharedPFixedVector3 Acquire(bool fromEditor = false)
  {
    return fromEditor ? new DynSharedPFixedVector3() : ReferencePool.Acquire<DynSharedPFixedVector3>();
  }

  public static DynSharedPFixedVector3 EditorAcquireOne()
  {
    DynSharedPFixedVector3 sharedPfixedVector3 = new DynSharedPFixedVector3();
    sharedPfixedVector3.EditorInit();
    sharedPfixedVector3.SetVector(1f, 1f, 1f);
    return sharedPfixedVector3;
  }

  public override Vector3 Value => new Vector3(this.X.Value, this.Y.Value, this.Z.Value);

  public override void SafeSetReferenceID(int id)
  {
    this.X?.SafeSetReferenceID(id);
    this.Y?.SafeSetReferenceID(id);
    this.Z?.SafeSetReferenceID(id);
  }

  public override DynSharedPVector3 Copy()
  {
    DynSharedPFixedVector3 sharedPfixedVector3 = DynSharedPFixedVector3.Acquire();
    sharedPfixedVector3.X = this.X?.Copy();
    sharedPfixedVector3.Y = this.Y?.Copy();
    sharedPfixedVector3.Z = this.Z?.Copy();
    return (DynSharedPVector3) sharedPfixedVector3;
  }

  public override void Clear()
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

  public Vector3 GetValue(int uid)
  {
    return new Vector3(this.X.GetValue(uid), this.Y.GetValue(uid), this.Z.GetValue(uid));
  }

  public void SetVector(int uid, float x, float y, float z)
  {
    this.X?.SetValue(uid, x);
    this.Y?.SetValue(uid, y);
    this.Z?.SetValue(uid, z);
  }

  public void SetVector(float x, float y, float z)
  {
    this.X?.SetValue(x);
    this.Y?.SetValue(y);
    this.Z?.SetValue(z);
  }
}
