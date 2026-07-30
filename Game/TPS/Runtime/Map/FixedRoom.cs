// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.FixedRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class FixedRoom : RoomBase
{
  protected List<EnemySetSht> emySetShts;
  protected List<SpawnerSht> enemySpawnerShts;
  private Dictionary<int, int> emyIDNumDic;
  private int emyOriginalLv;
  private int currentEmyLv;

  public FixedRoom(RoomSht sht, bool startRoom)
    : base(sht, startRoom)
  {
    this.SetEnemySpawnerData();
    this.emyOriginalLv = this.roomSht.EnemyLevel[0];
    this.currentEmyLv = this.emyOriginalLv;
  }

  public int GetCurrentEmyLv() => this.currentEmyLv;

  private void StartNewWaveEmySpawner(bool stopOldSpawner)
  {
    if (stopOldSpawner)
      this.StopEmySpawner(false);
    for (int index = 0; index < this.enemySpawnerShts.Count; ++index)
      this.EnemySpawner(this.enemySpawnerShts[index], this.emySetShts[index], 10000, index);
  }

  public void StartNewWaveEmySpawner(int amendLv, int index, bool stopOldSpawner)
  {
    if (stopOldSpawner)
      this.StopEmySpawner(false);
    for (int index1 = 0; index1 < this.enemySpawnerShts.Count; ++index1)
      this.EnemySpawner(this.enemySpawnerShts[index1], this.emySetShts[index1], 10000, index1, amendLv);
    this.EnemyGroupAssetSpawner(index, amendLv);
  }

  protected void SetEnemySpawnerData()
  {
    this.emySetShts = new List<EnemySetSht>();
    this.enemySpawnerShts = new List<SpawnerSht>();
    this.emyIDNumDic = this.roomSht.GetRoomEmyWithCount(ref this.emySetShts, ref this.enemySpawnerShts);
  }

  protected override void SetRootObj()
  {
    base.SetRootObj();
    this.passGates = this.GetGateObject();
    if (LinqExtensions.IsNullOrEmpty<GateObject>((IList<GateObject>) this.passGates))
      return;
    this.passGates[0].SetGateType(this.roomSht.RoomType == RoomType.Battle ? GateType.BattleGate : GateType.PeaceGate);
  }

  protected override void RoomSpawner()
  {
    base.RoomSpawner();
    if (this.autoSpawner)
    {
      if (!LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) this.enemySpawnerShts))
      {
        for (int index = 0; index < this.enemySpawnerShts.Count; ++index)
          this.EnemySpawner(this.enemySpawnerShts[index], this.emySetShts[index], 10000, index);
      }
      this.EnemyGroupAssetSpawner(0, -1);
    }
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("UpdateEnemySpawn", (UpdateEnemySpawnerFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("EndlessEvent_EnemyLevelAdd", (EnemyLevelAddEventFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("ActivateEnemyGroup", (EndlessActivateEnemyGroup));
  }

  private void UpdateEnemySpawnerFun(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    this.emySetShts?.Clear();
    this.enemySpawnerShts?.Clear();
    if (val2 > 0 && val4 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val2);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val4);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.enemySpawnerShts?.Add(spawnerSht);
        this.emySetShts?.Add(enemySetSht);
      }
    }
    if (val3 > 0 && val5 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val3);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val5);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.enemySpawnerShts?.Add(spawnerSht);
        this.emySetShts?.Add(enemySetSht);
      }
    }
    if (LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) this.enemySpawnerShts))
      return;
    this.StartNewWaveEmySpawner(val6 == 0);
  }

  private void EnemyLevelAddEventFun(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    int amendLv = this.GetEndlessWaveEmyLv(val1) ? this.currentEmyLv : -1;
    if (LinqExtensions.IsNullOrEmpty<SpawnerSht>((IList<SpawnerSht>) this.enemySpawnerShts))
      return;
    this.StartNewWaveEmySpawner(amendLv, val2, val6 == 0);
  }

  private void EndlessActivateEnemyGroup(
    int val1,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6)
  {
    this.emySetShts?.Clear();
    this.enemySpawnerShts?.Clear();
    int amendLv = this.GetEndlessWaveEmyLv(val1) ? this.currentEmyLv : -1;
    if (val2 > 0 && val4 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val2);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val4);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.enemySpawnerShts?.Add(spawnerSht);
        this.emySetShts?.Add(enemySetSht);
      }
    }
    if (val3 > 0 && val5 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val3);
      EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(val5);
      if (spawnerSht != null && enemySetSht != null)
      {
        this.enemySpawnerShts?.Add(spawnerSht);
        this.emySetShts?.Add(enemySetSht);
      }
    }
    this.StartNewWaveEmySpawner(amendLv, val2, val6 == 0);
  }

  private bool GetEndlessWaveEmyLv(int val)
  {
    if (val < 0)
    {
      bool isGet;
      int enemyRoundLevel = FormulaCalculate.GetEnemyRoundLevel(val, 1, this.emyOriginalLv, out isGet);
      if (isGet)
        this.currentEmyLv = enemyRoundLevel;
      return isGet;
    }
    this.currentEmyLv += val;
    return true;
  }

  protected override void TriggerDoor(GateObject gateObject)
  {
  }

  public override List<int> GetRoomAllEnemyID()
  {
    Dictionary<int, int> emyIdNumDic = this.emyIDNumDic;
    return emyIdNumDic == null ? (List<int>) null : emyIdNumDic.Keys.ToList<int>();
  }

  public override Dictionary<int, int> GetRoomEmyIDNum() => this.emyIDNumDic;

  public override int GetEnemySpawnCredit(SpawnerSht spawnerSht) => 10000;

  public override void SetRoomState(RoomState state)
  {
    base.SetRoomState(state);
    if (this.curRoomState == RoomState.FightEnd)
    {
      this.DispatchFightEndEvent();
      if ((this.passRoomState & this.curRoomState) == RoomState.Null)
      {
        if (this.isEndRoom)
        {
          Timing.CallDelayed(2f, (Action) (() => Singleton<MapManager>.instance.CharacterExitBattle()));
          return;
        }
        this.ShowOrHideGates(true);
      }
    }
    this.passRoomState |= state;
  }

  public override void CleanUpRoom()
  {
    base.CleanUpRoom();
    this.emySetShts?.Clear();
    this.emySetShts = (List<EnemySetSht>) null;
    this.emyIDNumDic?.Clear();
    this.emyIDNumDic = (Dictionary<int, int>) null;
    this.enemySpawnerShts?.Clear();
    this.enemySpawnerShts = (List<SpawnerSht>) null;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("UpdateEnemySpawn", (UpdateEnemySpawnerFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("EndlessEvent_EnemyLevelAdd", (EnemyLevelAddEventFun));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("ActivateEnemyGroup", (EndlessActivateEnemyGroup));
  }
}
