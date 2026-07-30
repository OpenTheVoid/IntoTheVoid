// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RangeInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RangeInt : RangeType<SharedPInt, int>
{
  public override void SafeSetReferenceID(int uid)
  {
    this.min?.SafeSetReferenceID(uid);
    this.max?.SafeSetReferenceID(uid);
  }

  public override int RandomValue
  {
    get
    {
      SharedPInt min = this.min;
      int minInclusive = min != null ? min.Value : 0;
      SharedPInt max = this.max;
      int maxExclusive = max != null ? max.Value : 0;
      return Random.Range(minInclusive, maxExclusive);
    }
  }

  public override RangeType<SharedPInt, int> Copy()
  {
    RangeInt rangeInt = ReferencePool.Acquire<RangeInt>();
    rangeInt.min = this.min?.Copy();
    rangeInt.max = this.max?.Copy();
    return (RangeType<SharedPInt, int>) rangeInt;
  }
}
