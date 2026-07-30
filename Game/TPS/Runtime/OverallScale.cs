// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OverallScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class OverallScale : EntityGetScaleFunc
{
  public SharedPFloat scale;

  public override IEntityGetStartScale Copy()
  {
    OverallScale overallScale = ReferencePool.Acquire<OverallScale>();
    overallScale.scale = this.scale?.Copy();
    return (IEntityGetStartScale) overallScale;
  }

  public override Vector3 GetScale()
  {
    return this.scale == null ? Vector3.one : new Vector3(this.scale.Value, this.scale.Value, this.scale.Value);
  }
}
