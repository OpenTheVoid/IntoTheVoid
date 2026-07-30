// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynSharedPRangeVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynSharedPRangeVector3 : DynSharedPVector3
{
  [SerializeField]
  private RangeFloat X;
  [SerializeField]
  private RangeFloat Y;
  [SerializeField]
  private RangeFloat Z;

  public override void EditorInit()
  {
  }

  public override Vector3 Value
  {
    get => new Vector3(this.X.RandomValue, this.Y.RandomValue, this.Z.RandomValue);
  }

  public override void SafeSetReferenceID(int id)
  {
    this.X?.SafeSetReferenceID(id);
    this.Y?.SafeSetReferenceID(id);
    this.Z?.SafeSetReferenceID(id);
  }

  public override DynSharedPVector3 Copy()
  {
    DynSharedPRangeVector3 sharedPrangeVector3 = ReferencePool.Acquire<DynSharedPRangeVector3>();
    sharedPrangeVector3.X = (RangeFloat) this.X?.Copy();
    sharedPrangeVector3.Y = (RangeFloat) this.Y?.Copy();
    sharedPrangeVector3.Z = (RangeFloat) this.Z?.Copy();
    return (DynSharedPVector3) sharedPrangeVector3;
  }

  public override void Clear()
  {
    RangeFloat x = this.X;
    if (x != null)
      ((IReference) x).Release();
    RangeFloat y = this.Y;
    if (y != null)
      ((IReference) y).Release();
    RangeFloat z = this.Z;
    if (z == null)
      return;
    ((IReference) z).Release();
  }
}
