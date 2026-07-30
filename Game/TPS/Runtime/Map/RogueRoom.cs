// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RogueRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class RogueRoom(RoomSht sht, bool startRoom) : RoomBase(sht, startRoom), IBattlePreLoad, IRoomMultiWave
{
  private List<EnemySetSht> m_emySetShts;
  private List<SpawnerSht> m_enemySpawnerShts;
  private Dictionary<int, (int, int)> entity2loopItemDict;
  private static MultiWaveRoomSpawnerData multiWaveRoomSpawnerData;

  public List<EnemySetSht> emySetShts => this.m_emySetShts;

  public List<SpawnerSht> enemySpawnerShts => this.m_enemySpawnerShts;

  protected override void RoomSpawner()
  {
    if (this.m_emySetShts == null)
      this.m_emySetShts = new List<EnemySetSht>();
    if (this.m_enemySpawnerShts == null)
      this.m_enemySpawnerShts = new List<SpawnerSht>();
    this.roomSht.GetRoomEmyWithCount(ref this.m_emySetShts, ref this.m_enemySpawnerShts);
    int num = 1;
    if (!LinqExtensions.IsNullOrEmpty<EnemySetSht>((IList<EnemySetSht>) this.emySetShts) && !LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.emySetShts[0].Level1))
      num = this.emySetShts[0].Level1[0];
    if (RogueRoom.multiWaveRoomSpawnerData == null)
    {
      RogueRoom.multiWaveRoomSpawnerData = new MultiWaveRoomSpawnerData((IRoomMultiWave) this, num);
    }
    else
    {
      RogueRoom.multiWaveRoomSpawnerData.ResetRoom((IRoomMultiWave) this);
      RogueRoom.multiWaveRoomSpawnerData.ResetEmyLv(num);
    }
    base.RoomSpawner();
    if (!this.autoSpawner)
      return;
    this.StartNewWaveEmySpawner(-1, 0, true);
  }

  protected override void SetCharacterPosAddEvent(Vector3 targetPos, Quaternion qua)
  {
    base.SetCharacterPosAddEvent(targetPos, qua);
    RogueRoom.multiWaveRoomSpawnerData?.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent("QuestStopRogueSpawner", new Action(this.QuestStopRogueSpawnerFun));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("SpawnRougePortal ", new Action<int, int>(this.SpawnRougePortalEvent));
    QuestEvent.QuestEnterRogueRoom((int) this.roomSht.RogueRoomType);
  }

  private void QuestStopRogueSpawnerFun() => this.StopEmySpawner(false);

  private void SpawnRougePortalEvent(int poolID, int count)
  {
    if (!(bool) (UnityEngine.Object) this.passGroup)
    {
      LogManager.LogError($"cant find DoorGroup roomObj={this.roomObj.name}, roomID={this.roomSht.ID}");
    }
    else
    {
      if (Singleton<ExcelDataLoader>.instance.Get<PoolSht>(poolID) == null)
        return;
      int childCount = this.passGroup.childCount;
      if (childCount <= 0)
      {
        LogManager.LogError($"房间门子节点为0 roomObj={this.roomObj.name}, roomID={this.roomSht.ID}");
      }
      else
      {
        List<LoopItemData> rogueDoorLoopItems = Singleton<MapManager>.instance.GetRogueDoorLoopItems(poolID, count);
        if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) rogueDoorLoopItems))
          return;
        if (this.entity2loopItemDict == null)
          this.entity2loopItemDict = new Dictionary<int, (int, int)>(count);
        int index1 = 0;
        foreach (LoopItemData loopItemData in rogueDoorLoopItems)
        {
          LoopItemData t = loopItemData;
          for (int index2 = 0; index2 < t.spawnerCount; ++index2)
          {
            if (index1 >= childCount)
            {
              LogManager.LogError($"房间:{this.roomObj.name} 的passGroup 只有{childCount}个门的配置，无法获取到第{index1}个，将生成到第一个上面");
              index1 = 0;
            }
            Transform child = this.passGroup.GetChild(index1);
            Singleton<EntityManager>.instance.CreateEntityAsync(t.itemId, child.position, child.rotation, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (entity =>
            {
              this.entity2loopItemDict[entity.beUnit.UID] = (poolID, t.UID);
              this.RegisterEntity((EntityUnit) entity.beUnit);
            }));
            ++index1;
          }
        }
      }
    }
  }

  public override void CharacterExitRoom()
  {
    base.CharacterExitRoom();
    RogueRoom.multiWaveRoomSpawnerData?.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("QuestStopRogueSpawner", new Action(this.QuestStopRogueSpawnerFun));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("SpawnRougePortal ", new Action<int, int>(this.SpawnRougePortalEvent));
  }

  public void PutDoorLoopItem2Pool(int entityUid)
  {
    (int, int) tuple;
    if (!this.entity2loopItemDict.TryGetValue(entityUid, out tuple))
      return;
    Singleton<MapManager>.instance.PutLoopItemToPool(tuple.Item1, tuple.Item2);
  }

  public void ResetEnemySpawnerData(List<SpawnerSht> emySpawnerShts, List<EnemySetSht> emySetShts)
  {
    this.m_emySetShts = emySetShts;
    this.m_enemySpawnerShts = emySpawnerShts;
  }

  public void StartNewWaveEmySpawner(int fixedLv, int index, bool stopAllSpawner)
  {
    if (stopAllSpawner)
      this.StopEmySpawner(false);
    for (int index1 = 0; index1 < this.enemySpawnerShts.Count; ++index1)
      this.EnemySpawner(this.enemySpawnerShts[index1], this.emySetShts[index1], 10000, index1, fixedLv);
    this.EnemyGroupAssetSpawner(index, fixedLv);
    EntityExtension.SetEffectGroupExpire(60f, 180f);
  }

  public int GetCurrentWave()
  {
    MultiWaveRoomSpawnerData waveRoomSpawnerData = RogueRoom.multiWaveRoomSpawnerData;
    return waveRoomSpawnerData == null ? 1 : waveRoomSpawnerData.GetCurrentWave();
  }

  protected override void SetRootObj()
  {
    base.SetRootObj();
    if (!((UnityEngine.Object) this.gateGroup != (UnityEngine.Object) null))
      return;
    this.gateGroup.gameObject.CustomActive(false);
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

  public override void CleanUpRoom()
  {
    base.CleanUpRoom();
    this.m_emySetShts?.Clear();
    this.m_emySetShts = (List<EnemySetSht>) null;
    this.m_enemySpawnerShts?.Clear();
    this.m_enemySpawnerShts = (List<SpawnerSht>) null;
    RogueRoom.multiWaveRoomSpawnerData?.Dispose();
    RogueRoom.multiWaveRoomSpawnerData = (MultiWaveRoomSpawnerData) null;
    this.entity2loopItemDict?.Clear();
    this.entity2loopItemDict = (Dictionary<int, (int, int)>) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent("QuestStopRogueSpawner", new Action(this.QuestStopRogueSpawnerFun));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("SpawnRougePortal ", new Action<int, int>(this.SpawnRougePortalEvent));
  }
}
