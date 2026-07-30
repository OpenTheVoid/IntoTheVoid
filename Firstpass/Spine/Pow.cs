// Decompiled with JetBrains decompiler
// Type: Spine.Pow
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Pow : IInterpolation
{
  public float Power { get; set; }

  public Pow(float power) => this.Power = power;

  protected override float Apply(float a)
  {
    return (double) a <= 0.5 ? (float) Math.Pow((double) a * 2.0, (double) this.Power) / 2f : (float) (Math.Pow(((double) a - 1.0) * 2.0, (double) this.Power) / ((double) this.Power % 2.0 == 0.0 ? -2.0 : 2.0) + 1.0);
  }
}
