// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WaveSpawnerNodeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class WaveSpawnerNodeExtensions
{
  public static bool IsSingle(this IWaveSpawnerNode node) => node is SingleWaveSpawnerNode;

  public static bool IsMultiple(this IWaveSpawnerNode node) => node is MultipleWaveSpawnerNode;

  public static void Walk(this IWaveSpawnerNode node, Action<WaveSpawnerAsset> action)
  {
    switch (node)
    {
      case SingleWaveSpawnerNode singleWaveSpawnerNode:
        action(singleWaveSpawnerNode.WaveSpawnerAsset);
        break;
      case MultipleWaveSpawnerNode multipleWaveSpawnerNode:
        foreach (WaveSpawnerAsset waveSpawnerAsset in multipleWaveSpawnerNode.WaveSpawnerAssets)
          action(waveSpawnerAsset);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static void GetAllEmy(this EnemyGroupAsset groupAsset, ref Dictionary<int, int> emys)
  {
    if (emys == null)
      emys = new Dictionary<int, int>(20);
    if (LinqExtensions.IsNullOrEmpty<IWaveSpawnerNode>((IList<IWaveSpawnerNode>) groupAsset.WaveSpawners))
      return;
    foreach (IWaveSpawnerNode waveSpawner in groupAsset.WaveSpawners)
    {
      Dictionary<int, int> ints = emys;
      Action<WaveSpawnerAsset> action = (Action<WaveSpawnerAsset>) (x =>
      {
        EnemySpawnAsset[] enemySpawnAssets = x.EnemySpawnAssets;
        if (LinqExtensions.IsNullOrEmpty<EnemySpawnAsset>((IList<EnemySpawnAsset>) enemySpawnAssets))
          return;
        for (int index = 0; index < enemySpawnAssets.Length; ++index)
        {
          if (enemySpawnAssets[index].EnemyLevelId > 0)
            ints[enemySpawnAssets[index].EnemyLevelId] = 1;
        }
      });
      waveSpawner.Walk(action);
    }
  }
}
