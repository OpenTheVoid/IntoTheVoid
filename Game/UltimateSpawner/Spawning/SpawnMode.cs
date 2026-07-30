// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UltimateSpawner.Spawning;

public enum SpawnMode
{
  Random,
  WeightPro,
  Sequential,
  ReverseSequential,
  AtIndex,
  NearestTarget,
  NearestTargetWithTag,
  FarthestTarget,
  FarthestTargetWithTag,
  WeightWithCharaDistance,
  InverseWeightWithCharaDistance,
}
