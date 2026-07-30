// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SingleWaveSpawnerNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct SingleWaveSpawnerNode : IWaveSpawnerNode
{
  public WaveSpawnerAsset WaveSpawnerAsset;

  public string WaveLabel => "波次" + this.WaveSpawnerAsset.WaveIndex.ToString();

  public int waveIndex => this.WaveSpawnerAsset.WaveIndex;

  public int waveCount => 1;
}
