// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class StalkerConfig
{
  public int[] Parameters { get; }

  public float[] WeightSet { get; }

  public float[] SpawnRate { get; }

  public StalkerConfig()
  {
    this.Parameters = GameConfigUtilities.StalkerParameter;
    this.WeightSet = GameConfigUtilities.StalkerWeightSet;
    this.SpawnRate = GameConfigUtilities.StalkerSpawnRate;
  }

  public bool IsValid
  {
    get
    {
      int[] parameters = this.Parameters;
      return (parameters != null ? (parameters.Length >= 4 ? 1 : 0) : 0) != 0 && !LinqExtensions.IsNullOrEmpty<float>((IList<float>) this.WeightSet) && !LinqExtensions.IsNullOrEmpty<float>((IList<float>) this.SpawnRate) && this.WeightSet.Length == this.SpawnRate.Length;
    }
  }
}
