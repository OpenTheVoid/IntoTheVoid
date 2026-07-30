// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPAnimationCurve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPAnimationCurve : SharedParams<AnimationCurve>
{
  public SharedPAnimationCurve Copy()
  {
    return this.CopyToParam<SharedPAnimationCurve>(ReferencePool.Acquire<SharedPAnimationCurve>());
  }

  public override SharedParams<AnimationCurve> CopySelf()
  {
    return (SharedParams<AnimationCurve>) this.CopyToParam<SharedPAnimationCurve>(ReferencePool.Acquire<SharedPAnimationCurve>());
  }
}
