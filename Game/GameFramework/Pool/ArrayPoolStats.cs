// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.ArrayPoolStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace GameFramework.Pool;

[Serializable]
public class ArrayPoolStats
{
  public string typeName;
  public int totalRented;
  public int totalReturned;
  public int currentRented;
  public int totalAllocated;
  public Dictionary<int, BucketStats> bucketStats = new Dictionary<int, BucketStats>();
  public List<ArrayAllocationInfo> activeAllocations = new List<ArrayAllocationInfo>();

  public int LeakedArrays => this.totalRented - this.totalReturned;
}
