// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RangeFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RangeFloat : RangeType<SharedPFloat, float>
{
  public override void SafeSetReferenceID(int id)
  {
    this.min?.SafeSetReferenceID(id);
    this.max?.SafeSetReferenceID(id);
  }

  public override float RandomValue
  {
    get
    {
      SharedPFloat min = this.min;
      double minInclusive = min != null ? (double) min.Value : 0.0;
      SharedPFloat max = this.max;
      double maxInclusive = max != null ? (double) max.Value : 0.0;
      return Random.Range((float) minInclusive, (float) maxInclusive);
    }
  }

  public override RangeType<SharedPFloat, float> Copy()
  {
    RangeFloat rangeFloat = ReferencePool.Acquire<RangeFloat>();
    rangeFloat.min = this.min?.Copy();
    rangeFloat.max = this.max?.Copy();
    return (RangeType<SharedPFloat, float>) rangeFloat;
  }
}
