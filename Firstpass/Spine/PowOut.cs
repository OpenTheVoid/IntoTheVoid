// Decompiled with JetBrains decompiler
// Type: Spine.PowOut
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class PowOut(float power) : Pow(power)
{
  protected override float Apply(float a)
  {
    return (float) (Math.Pow((double) a - 1.0, (double) this.Power) * ((double) this.Power % 2.0 == 0.0 ? -1.0 : 1.0) + 1.0);
  }
}
