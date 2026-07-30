// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MultipleWaveSpawnerNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct MultipleWaveSpawnerNode : IWaveSpawnerNode
{
  public WaveSpawnerAsset[] WaveSpawnerAssets;

  public string WaveLabel => "并行波次" + this.WaveSpawnerAssets[0].WaveIndex.ToString();

  public int waveIndex => this.WaveSpawnerAssets[0].WaveIndex;

  public int waveCount
  {
    get
    {
      WaveSpawnerAsset[] waveSpawnerAssets = this.WaveSpawnerAssets;
      return waveSpawnerAssets == null ? 0 : waveSpawnerAssets.Length;
    }
  }
}
