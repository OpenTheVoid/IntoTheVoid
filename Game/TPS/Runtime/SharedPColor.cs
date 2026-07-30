// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPColor : SharedParams<Color>
{
  public static SharedPColor Acquire() => ReferencePool.Acquire<SharedPColor>();

  public static SharedPColor Acquire(Color value)
  {
    SharedPColor sharedPcolor = ReferencePool.Acquire<SharedPColor>();
    sharedPcolor.SetValue(value);
    return sharedPcolor;
  }

  public SharedPColor Copy()
  {
    return this.CopyToParam<SharedPColor>(ReferencePool.Acquire<SharedPColor>());
  }

  public override SharedParams<Color> CopySelf()
  {
    return (SharedParams<Color>) this.CopyToParam<SharedPColor>(ReferencePool.Acquire<SharedPColor>());
  }
}
