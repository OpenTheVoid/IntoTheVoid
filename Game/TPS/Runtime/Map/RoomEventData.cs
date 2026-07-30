// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomEventData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Spawner;
using TPSData;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class RoomEventData : IRoomEvent
{
  private RoomEventSht eventSht;
  private RoomBase roomBase;
  private RoomEventRealizeBase eventRealize;

  public bool isStartEvent { get; private set; }

  public bool isEndEvent { get; private set; }

  public bool isEventReward { get; private set; }

  public RoomEventData(RoomBase room, RoomEventSht sht)
  {
    if (room == null || sht == null)
    {
      LogManager.SpawnerLogError("RoomEventData Bug数据传递有问题");
    }
    else
    {
      this.isStartEvent = false;
      this.isEndEvent = false;
      this.isEventReward = false;
      this.roomBase = room;
      this.eventSht = sht;
      this.SpawnerControllerEntity();
    }
  }

  private void SpawnerControllerEntity()
  {
    if (this.eventSht.ControllerEntity <= 0)
    {
      LogManager.SpawnerLogError($"@策划 在RoomEventSht id={this.eventSht.ID}中，ControllerEntity配置《=0 错误！！！！");
    }
    else
    {
      EntitySht entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(this.eventSht.ControllerEntity);
      if (entitySht == null)
      {
        LogManager.SpawnerLogError($"@策划 没有在RoomEventSht ID={this.eventSht.ID}中找到 entityID={this.eventSht.ControllerEntity}的 EntitySht");
      }
      else
      {
        Vector3 spawnerPos = this.roomBase.roomObj.transform.position;
        UltimateSpawner.Spawning.Spawner spawnerByAreaName = Singleton<RORSpawnManager>.instance.GetSpawnerByAreaName((AreaCtrlInter) this.roomBase.areaCtrl, this.eventSht.ControllerArea.ToString());
        Quaternion rotation = Quaternion.identity;
        if ((bool) (UnityEngine.Object) spawnerByAreaName)
        {
          SpawnLocation location = spawnerByAreaName.GetLocation();
          spawnerPos = location.SpawnPosition;
          location = spawnerByAreaName.GetLocation();
          rotation = location.SpawnRotation;
        }
        Vector3 pos = spawnerPos.AstarPosFixed(false);
        this.roomBase?.SpanwerEntityByPos(entitySht, pos, (Action<BeObject>) (beObject =>
        {
          if (!(bool) (UnityEngine.Object) beObject)
            LogManager.SpawnerLogError($"创建实体失败 ID={entitySht?.ID}");
          else if (beObject.beUnit is EntityUnit beUnit2)
          {
            beUnit2.SetRotation(rotation);
            this.SpawnerRewardEntity(spawnerPos);
          }
          else
            LogManager.SpawnerLogError($"创建实体类型失败 type={beObject.beUnit.GetType()}");
        }));
      }
    }
  }

  private void SpawnerRewardEntity(Vector3 spawnerPos)
  {
    EntitySht entitySht = (EntitySht) null;
    Util.RandomArrayT<int>(this.eventSht.EventReward);
    foreach (int key in this.eventSht.EventReward)
    {
      entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(key);
      if (entitySht != null)
        break;
    }
    if (entitySht == null)
      LogManager.SpawnerLogError($"@策划 没有在RoomEventSht ID={this.eventSht.ID}中找到 EventRewardID={this.eventSht.EventReward}的 EntitySht");
    else
      this.roomBase?.SpanwerEntityByPos(entitySht, spawnerPos, (Action<BeObject>) null);
  }

  public void StartEventLogic()
  {
    this.isStartEvent = true;
    this.eventRealize = RoomEventRealizeFactory.GetRoomEvent(this.eventSht, this.roomBase);
  }

  public void EndEventLogic()
  {
    this.isEndEvent = true;
    this.eventRealize?.CancleEventLogic();
  }

  public void RewardEventLogic() => this.isEventReward = true;

  public void Dispose()
  {
    this.eventRealize?.CancleEventLogic();
    this.eventRealize = (RoomEventRealizeBase) null;
  }
}
