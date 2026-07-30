// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.EndlessRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class EndlessRoom(RoomSht sht, bool startRoom) : RoomBase(sht, startRoom), IBattlePreLoad, IRoomMultiWave
{
  private List<EnemySetSht> m_emySetShts;
  private List<SpawnerSht> m_enemySpawnerShts;
  public static MultiWaveRoomSpawnerData multiWaveRoomSpawnerData;

  public List<EnemySetSht> emySetShts => this.m_emySetShts;

  public List<SpawnerSht> enemySpawnerShts => this.m_enemySpawnerShts;

  protected override void RoomSpawner()
  {
    if (this.m_emySetShts == null)
      this.m_emySetShts = new List<EnemySetSht>();
    if (this.m_enemySpawnerShts == null)
      this.m_enemySpawnerShts = new List<SpawnerSht>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>("RoomEntitySpawnerEnd", new Action<RoomBase>(this.CutCameraFinish));
    if (!this.isStartRoom || EndlessRoom.multiWaveRoomSpawnerData != null)
    {
      EndlessRoom.multiWaveRoomSpawnerData.ResetRoom((IRoomMultiWave) this);
    }
    else
    {
      this.roomSht.GetRoomEmyWithCount(ref this.m_emySetShts, ref this.m_enemySpawnerShts);
      int num = this.roomSht.EnemyLevel[0];
      if (EndlessRoom.multiWaveRoomSpawnerData == null)
      {
        EndlessRoom.multiWaveRoomSpawnerData = new MultiWaveRoomSpawnerData((IRoomMultiWave) this, num);
        EndlessRoom.multiWaveRoomSpawnerData.RegisterEvent();
      }
      else
      {
        EndlessRoom.multiWaveRoomSpawnerData.ResetRoom((IRoomMultiWave) this);
        EndlessRoom.multiWaveRoomSpawnerData.ResetEmyLv(num);
      }
      base.RoomSpawner();
      if (!this.autoSpawner)
        return;
      this.StartNewWaveEmySpawner(-1, 0, true);
    }
  }

  private void CutCameraFinish(RoomBase room)
  {
    if (room != this)
      return;
    QuestEvent.EndlessContinue();
  }

  protected override void SetRootObj()
  {
    base.SetRootObj();
    if (!((UnityEngine.Object) this.gateGroup != (UnityEngine.Object) null))
      return;
    this.gateGroup.gameObject.CustomActive(false);
  }

  public override void CharacterExitRoom()
  {
    base.CharacterExitRoom();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>("RoomEntitySpawnerEnd", new Action<RoomBase>(this.CutCameraFinish));
  }

  public void ResetEnemySpawnerData(List<SpawnerSht> emySpawnerShts, List<EnemySetSht> emySetShts)
  {
    this.m_enemySpawnerShts = emySpawnerShts;
    this.m_emySetShts = emySetShts;
  }

  public void StartNewWaveEmySpawner(int amendLv, int index, bool stopOldSpawner)
  {
    if (stopOldSpawner)
      this.StopEmySpawner(false);
    for (int index1 = 0; index1 < this.enemySpawnerShts.Count; ++index1)
      this.EnemySpawner(this.enemySpawnerShts[index1], this.emySetShts[index1], 10000, index1, amendLv);
    this.EnemyGroupAssetSpawner(index, amendLv);
  }

  protected override void TriggerDoor(GateObject gateObject)
  {
  }

  public override List<int> GetRoomAllEnemyID() => (List<int>) null;

  public override void SetRoomState(RoomState state)
  {
    int num = (int) state;
    if (state == RoomState.FightEnd)
      state = RoomState.FightingPause;
    base.SetRoomState(state);
    if (num == 8)
      QuestEvent.SpawnerClear();
    this.passRoomState |= state;
  }

  public override Dictionary<int, int> GetRoomEmyIDNum() => (Dictionary<int, int>) null;

  public override int GetEnemySpawnCredit(SpawnerSht spawnerSht) => 10000;

  public int GetCurrentWave()
  {
    MultiWaveRoomSpawnerData waveRoomSpawnerData = EndlessRoom.multiWaveRoomSpawnerData;
    return waveRoomSpawnerData == null ? 1 : waveRoomSpawnerData.GetCurrentWave();
  }

  public override void CleanUpRoom()
  {
    base.CleanUpRoom();
    this.m_emySetShts?.Clear();
    this.m_emySetShts = (List<EnemySetSht>) null;
    this.m_enemySpawnerShts?.Clear();
    this.m_enemySpawnerShts = (List<SpawnerSht>) null;
    EndlessRoom.multiWaveRoomSpawnerData?.Dispose();
    EndlessRoom.multiWaveRoomSpawnerData = (MultiWaveRoomSpawnerData) null;
  }
}
