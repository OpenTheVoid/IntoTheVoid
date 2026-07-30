// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MultiWaveRoomSpawnerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.PreLoad;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class MultiWaveRoomSpawnerData
{
  private static int m_originalEmyLv;
  private static int m_currentWaveEmyLv;
  private static List<EndlessBattlePreLoad> preloadList = new List<EndlessBattlePreLoad>();
  private static int m_currentWave;
  private IRoomMultiWave m_room;

  public MultiWaveRoomSpawnerData(IRoomMultiWave room, int initialEmyLv)
  {
    MultiWaveRoomSpawnerData.m_originalEmyLv = initialEmyLv;
    MultiWaveRoomSpawnerData.m_currentWaveEmyLv = MultiWaveRoomSpawnerData.m_originalEmyLv;
    MultiWaveRoomSpawnerData.m_currentWave = 0;
    this.m_room = room;
  }

  public int GetCurrentWave() => MultiWaveRoomSpawnerData.m_currentWave;

  public int GetCurrentWaveEmyLv() => MultiWaveRoomSpawnerData.m_currentWaveEmyLv;

  public void ResetRoom(IRoomMultiWave room) => this.m_room = room;

  public void ResetEmyLv(int emyLv) => MultiWaveRoomSpawnerData.m_originalEmyLv = emyLv;

  public void RegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("UpdateEnemySpawn", (UpdateEnemySpawnerFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("EndlessEvent_EnemyLevelAdd", (EnemyLevelAddEventFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("ActivateEnemyGroup", (EndlessActivateEnemyGroup));
    Opsive.Shared.Events.EventHandler.RegisterEvent("AddEndlessWave", new Action(this.EndlessWaveContinueEvent));
  }

  public void UnRegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("UpdateEnemySpawn", (UpdateEnemySpawnerFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("EndlessEvent_EnemyLevelAdd", (EnemyLevelAddEventFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("EndlessEvent_ReadySpawn", (EndlessReadySpawn));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("ActivateEnemyGroup", (EndlessActivateEnemyGroup));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("AddEndlessWave", new Action(this.EndlessWaveContinueEvent));
  }

  private void EnemyLevelAddEventFun(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    int amendLv = this.GetEndlessWaveEmyLv(val1) ? MultiWaveRoomSpawnerData.m_currentWaveEmyLv : -1;
    if (LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) this.m_room.enemySpawnerShts) && Singleton<MapManager>.instance.lastRoom is IRoomMultiWave lastRoom)
      this.m_room.ResetEnemySpawnerData(lastRoom.enemySpawnerShts, lastRoom.emySetShts);
    if (LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) this.m_room.enemySpawnerShts))
      return;
    this.m_room.StartNewWaveEmySpawner(amendLv, val2, val6 == 0);
  }

  private void UpdateEnemySpawnerFun(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    this.m_room.emySetShts?.Clear();
    this.m_room.enemySpawnerShts?.Clear();
    int amendLv = this.GetEndlessWaveEmyLv(val1) ? MultiWaveRoomSpawnerData.m_currentWaveEmyLv : -1;
    if (val2 > 0 && val4 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val2);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val4);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.m_room.enemySpawnerShts?.Add(spawnerSht);
        this.m_room.emySetShts?.Add(enemySetSht);
      }
    }
    if (val3 > 0 && val5 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val3);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val5);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.m_room.enemySpawnerShts?.Add(spawnerSht);
        this.m_room.emySetShts?.Add(enemySetSht);
      }
    }
    this.m_room.StartNewWaveEmySpawner(amendLv, val2, val6 == 0);
  }

  private void EndlessReadySpawn(int val1, int val2, int val3, int val4, int val5)
  {
    if (!LinqExtensions.IsNullOrEmpty<EndlessBattlePreLoad>((IList<EndlessBattlePreLoad>) MultiWaveRoomSpawnerData.preloadList))
      MultiWaveRoomSpawnerData.preloadList.Last<EndlessBattlePreLoad>()?.BreakLoad();
    FightDataManager.SetGameState(GameState.GameFight);
  }

  private void EndlessActivateEnemyGroup(
    int val1,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6)
  {
    this.UpdateEnemySpawnerFun(val1, val2, val3, val4, val5, val6);
  }

  private void EndlessWaveContinueEvent()
  {
    ++MultiWaveRoomSpawnerData.m_currentWave;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("EndlessWaveChangeEvent");
    GlobalEvent.DispatchEvent("EndlessWaveChangeEvent", (object) MultiWaveRoomSpawnerData.m_currentWave);
  }

  private bool GetEndlessWaveEmyLv(int val)
  {
    if (val < 0)
    {
      int endlessRd = MultiWaveRoomSpawnerData.m_currentWave > 0 ? MultiWaveRoomSpawnerData.m_currentWave : 1;
      bool isGet;
      int enemyRoundLevel = FormulaCalculate.GetEnemyRoundLevel(val, endlessRd, MultiWaveRoomSpawnerData.m_originalEmyLv, out isGet);
      if (isGet)
        MultiWaveRoomSpawnerData.m_currentWaveEmyLv = enemyRoundLevel;
      return isGet;
    }
    MultiWaveRoomSpawnerData.m_currentWaveEmyLv += val;
    return true;
  }

  public void Dispose()
  {
    MultiWaveRoomSpawnerData.m_currentWave = 1;
    MultiWaveRoomSpawnerData.m_originalEmyLv = 1;
    MultiWaveRoomSpawnerData.m_currentWaveEmyLv = 1;
    if (!LinqExtensions.IsNullOrEmpty<EndlessBattlePreLoad>((IList<EndlessBattlePreLoad>) MultiWaveRoomSpawnerData.preloadList))
    {
      MultiWaveRoomSpawnerData.preloadList.ForEach((Action<EndlessBattlePreLoad>) (x => x?.BreakLoad()));
      MultiWaveRoomSpawnerData.preloadList?.Clear();
    }
    this.UnRegisterEvent();
  }
}
