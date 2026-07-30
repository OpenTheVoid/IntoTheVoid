// Decompiled with JetBrains decompiler
// Type: GameFramework.PreLoad.RogueBattlePreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityGameFramework.Runtime;

#nullable disable
namespace GameFramework.PreLoad;

public class RogueBattlePreLoad : OnPreLoadBase
{
  private bool isBreak;
  private RoomSht roomSht;

  public RogueBattlePreLoad(RoomSht room)
  {
    this.roomSht = room;
    this.isBreak = false;
    // ISSUE: method pointer
    this.EndLoadEvent = (GameFrameworkAction<float>) Delegate.Combine((Delegate) this.EndLoadEvent, (Delegate) new GameFrameworkAction<float>(this.EndLoad));
  }

  public void EndLoad(float num)
  {
    this.isBreak = true;
    this.EndLoadEvent = (GameFrameworkAction<float>) null;
    PreloadCoordinator.Instance.EndScopeAndApplyTransition();
  }

  protected override void StartLoad()
  {
    PreloadCoordinator.Instance.BeginScope($"Rogue_{this.roomSht.ID}");
    this.AsyncCollectEmy();
  }

  protected async UniTask AsyncCollectEmy()
  {
    RogueBattlePreLoad rogueBattlePreLoad = this;
    int num = await UniTask.DelayFrame(0);
    Dictionary<int, int> emySpawnerDic = IDictionaryPool<int, int>.Get();
    int[] enemySet = rogueBattlePreLoad.roomSht.EnemySet;
    if (!enemySet.IntArrayIsEmpty())
    {
      for (int index = 0; index < enemySet.Length; ++index)
      {
        EnemySetSht emySet = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(enemySet[index]);
        if (enemySet != null)
          emySet.GetEmySetShtAllEmyAndNum(ref emySpawnerDic);
      }
      if (!rogueBattlePreLoad.roomSht.EnemyGroup.IntArrayIsEmpty())
      {
        for (int i = 0; i < rogueBattlePreLoad.roomSht.EnemyGroup.Length; ++i)
        {
          int resID = rogueBattlePreLoad.roomSht.EnemyGroup[i];
          if (resID > 0)
          {
            string assetFullPath = AssetPathUtility.GetAssetFullPath(resID);
            if (!string.IsNullOrEmpty(assetFullPath))
            {
              EnemyGroupAsset groupAsset = await ResourceManager.LoadAssetsAsync<EnemyGroupAsset>(assetFullPath);
              if ((UnityEngine.Object) groupAsset != (UnityEngine.Object) null)
                groupAsset.GetAllEmy(ref emySpawnerDic);
            }
          }
        }
      }
      Dictionary<int, int> dictionary = emySpawnerDic;
      // ISSUE: explicit non-virtual call
      if ((dictionary != null ? ((dictionary.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        foreach (KeyValuePair<int, int> keyValuePair in emySpawnerDic)
        {
          EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(keyValuePair.Key);
          if (enemyLevelSht == null)
            LogManager.LogError($"@策划 获取不到怪物 EnemyLevelSht iD={keyValuePair.Key}");
          else if (Singleton<EnemyManager>.instance.GetUnitByExcelID(enemyLevelSht.EnemyID) == null)
          {
            EnemyUnit beUnit = Singleton<EnemyManager>.GetInstance().PreLoadUnit(enemyLevelSht.EnemyID);
            beUnit.EnemyLevelID = enemyLevelSht.ID;
            if (EntityExtension.PreloadEnemy(beUnit))
            {
              rogueBattlePreLoad.preloadEntity.Add(beUnit.UID, null);
              rogueBattlePreLoad.AddTotalCount();
            }
            rogueBattlePreLoad.LoadEnemyScript(beUnit);
          }
        }
      }
    }
    IDictionaryPool<int, int>.Release(emySpawnerDic);
    emySpawnerDic = (Dictionary<int, int>) null;
  }

  protected override void OnCollectEnemyAsset(EnemyAsset asset)
  {
    this.CollectCommonEntity(asset);
    this.CollectEffects(asset);
    this.CollectEntities(asset);
    this.CollectCommonEntity(asset.bornEffect, 1, "CommonEntity");
    this.CollectCommonEntity(asset.showEffect, 1, "CommonEntity");
  }

  protected override void CollectEffect(int id, int count) => base.CollectEffect(id, count);

  protected override void CollectEntity(int id, int count) => base.CollectEntity(id, count);

  protected override void CollectCommonEntity(int id, int count = 1, string groupName = "CommonEntity")
  {
    base.CollectCommonEntity(id, count, groupName);
  }

  private void CollectCommonEntity(EnemyAsset asset)
  {
    if (asset.commonEntityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.commonEntityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectCommonEntity(key, count, "CommonEntity");
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadCommonEntity] EnemyAsset {asset.id} asset.commonEntityDic error:{ex}");
        throw;
      }
    }
  }

  private void CollectEffects(EnemyAsset asset)
  {
    if (asset.resDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.resDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEffect(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadEffect] EnemyAsset {asset.id} asset.resDic error:{ex}");
        throw;
      }
    }
  }

  private void CollectEntities(EnemyAsset asset)
  {
    if (asset.entityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.entityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEntity(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadEntity] EnemyAsset {asset.id} asset.entityDic error:{ex}");
      }
    }
  }

  public void BreakLoad()
  {
    if (this.isBreak)
      return;
    this.LoadEnd();
  }
}
