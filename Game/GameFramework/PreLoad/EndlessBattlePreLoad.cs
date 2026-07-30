// Decompiled with JetBrains decompiler
// Type: GameFramework.PreLoad.EndlessBattlePreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityGameFramework.Runtime;

#nullable disable
namespace GameFramework.PreLoad;

public class EndlessBattlePreLoad : OnPreLoadBase
{
  private Dictionary<int, int> emySpawnerDic;
  private bool isBreak;
  private int groupIndex;
  private int roomID;

  public EndlessBattlePreLoad(int room, int index)
  {
    this.groupIndex = index;
    this.roomID = room;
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
    PreloadCoordinator.Instance.BeginScope($"Endless_{this.roomID}_{this.groupIndex}");
    if (this.emySpawnerDic == null)
      this.emySpawnerDic = new Dictionary<int, int>();
    this.emySpawnerDic.Clear();
    this.AsyncCollectEmy();
  }

  protected async void AsyncCollectEmy()
  {
    EndlessBattlePreLoad endlessBattlePreLoad = this;
    int num = await UniTask.DelayFrame(0);
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    Dictionary<int, int> emySetDic = IDictionaryPool<int, int>.Get();
    if (activeRoom is IBattlePreLoad battlePreLoad && !LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) battlePreLoad.enemySpawnerShts) && !LinqExtensions.IsNullOrEmpty<EnemySetSht>((IList<EnemySetSht>) battlePreLoad.emySetShts))
    {
      foreach (EnemySetSht emySetSht in battlePreLoad.emySetShts)
        emySetSht.GetEmySetShtAllEmyAndNum(ref emySetDic);
      // ISSUE: explicit non-virtual call
      if (emySetDic != null && (emySetDic.Count) > 0)
      {
        foreach (KeyValuePair<int, int> keyValuePair in emySetDic)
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
              endlessBattlePreLoad.preloadEntity.Add(beUnit.UID, (UnityGameFramework.Runtime.Entity) null);
              endlessBattlePreLoad.AddTotalCount();
            }
            endlessBattlePreLoad.LoadEnemyScript(beUnit);
          }
        }
      }
    }
    IDictionaryPool<int, int>.Release(emySetDic);
  }

  protected override void OnCollectEnemyAsset(EnemyAsset asset)
  {
    this.CollectCommonEntity(asset);
    this.CollectEffects(asset);
    this.CollectEntities(asset);
    this.CollectCommonEntity(asset.bornEffect);
    this.CollectCommonEntity(asset.showEffect);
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
        this.CollectCommonEntity(key, count);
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
