// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelEmyBuffDecorate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Spawner;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelEmyBuffDecorate
{
  public bool AddLevelBuffToEmy(EnemyUnit emy)
  {
    float[] mutationRate = Singleton<LevelManager>.instance.levelSht.MutationRate;
    int[] mutationPool = Singleton<LevelManager>.instance.levelSht.MutationPool;
    int mutationTimesMax = Singleton<LevelManager>.instance.levelSht.MutationTimesMax;
    if (mutationTimesMax <= 0 || emy == null || emy.Invalid() || LinqExtensions.IsNullOrEmpty<float>((IList<float>) mutationRate) || mutationPool.IntArrayIsEmpty())
      return false;
    int enmType = (int) emy.EnemyLevelSht.EnmType;
    int rateIndex = Util.ClamArrayIndex(enmType - 1, mutationRate.Length);
    int poolIndex = Util.ClamArrayIndex(enmType - 1, mutationPool.Length);
    if (rateIndex < 0 || poolIndex < 0)
    {
      LogManager.LogError($"LevelSht={Singleton<LevelManager>.instance.levelSht.ID}emyMutationRate 或者 emyMutationPool配置有问题");
      return false;
    }
    int spawnerCount = this.GetSpawnerCount(rateIndex, mutationRate, mutationTimesMax);
    if (spawnerCount <= 0)
      return false;
    Dictionary<int, int> finalItems = IDictionaryPool<int, int>.Get();
    this.GetBuffItems(poolIndex, spawnerCount, mutationPool, ref finalItems);
    if (finalItems.Count > 0)
    {
      foreach (KeyValuePair<int, int> keyValuePair in finalItems)
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) emy, keyValuePair.Key, keyValuePair.Value);
    }
    IDictionaryPool<int, int>.Release(finalItems);
    return true;
  }

  private int GetSpawnerCount(int rateIndex, float[] emyMutationRate, int mutationTimesMax)
  {
    int spawnerCount = 0;
    float num = emyMutationRate[rateIndex];
    if ((double) num <= 0.0)
      return 0;
    for (int index = 0; index < mutationTimesMax; ++index)
    {
      if (GameFramework.Utility.Random.GetRandomDouble() <= (double) num)
        ++spawnerCount;
    }
    return spawnerCount;
  }

  private void GetBuffItems(
    int poolIndex,
    int spawnerCount,
    int[] emyMutationPool,
    ref Dictionary<int, int> finalItems)
  {
    PoolSht poolData = Singleton<ExcelDataLoader>.instance.Get<PoolSht>(emyMutationPool[poolIndex]);
    if (poolData == null)
    {
      LogManager.LogError($"dont find PoolSht ID={emyMutationPool[poolIndex]}");
    }
    else
    {
      List<LoopItemData> loopItemDataList = LoopItemData.ConstructList<PoolSht>(poolData);
      if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) loopItemDataList))
        return;
      List<LoopItemData> spawnerItems = RandomPool.GetSpawnerItems<LoopItemData>(loopItemDataList, false);
      if (spawnerItems == null)
        return;
      int itemId = spawnerItems[0].itemId;
      loopItemDataList.ReleaseLoopItems();
      IPool<LoopItemData>.Release(spawnerItems);
      PoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<PoolSht>(itemId);
      if (poolSht == null)
        LogManager.LogError($"dont find PoolSht ID={spawnerItems[0].itemId}");
      else
        RandomPool.PoolToItems<PoolSht>(poolSht, ref finalItems, singleCount: spawnerCount);
    }
  }
}
