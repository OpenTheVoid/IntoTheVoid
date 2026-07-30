// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcWithMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[RequireComponent(typeof (BGCcMath))]
public abstract class BGCcWithMath : BGCc
{
  private BGCcMath math;

  public BGCcMath Math
  {
    get
    {
      if ((Object) this.math == (Object) null)
        this.math = this.GetComponent<BGCcMath>();
      return this.math;
    }
    set
    {
      if ((Object) value == (Object) null)
        return;
      this.math = value;
      this.SetParent((BGCc) value);
    }
  }

  public override string Error
  {
    get => !((Object) this.Math == (Object) null) ? (string) null : "Math is null";
  }
}
