// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityRoomEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Map;
using TPS.Spawner;

#nullable disable
namespace TPS.RunTime;

public class EntityRoomEventHandler : EntityEventHandlerBase
{
  private RoomBase m_Room;

  public override void Setup(EntityUnit entity, EntitySubTriggerEventType eventType)
  {
    base.Setup(entity, eventType);
    this.m_Room = entity.RoomBase;
  }

  public override void Register()
  {
    string subEventName = EntityTools.GetSubEventName(this.m_EventType);
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.OnRoomEnemyClear:
      case EntitySubTriggerEventType.OnRoomEventEnd:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Room, subEventName, new Action(this.HandleNoArgs));
        break;
      case EntitySubTriggerEventType.OnRoomStateChange:
        Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>(subEventName, new Action<RoomBase>(this.HandleRoomStateChange));
        break;
      case EntitySubTriggerEventType.OnRoomEmyWaveChange:
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, WaveEvent>((object) this.m_Room, subEventName, new Action<int, int, WaveEvent>(this.HandleWaveChange));
        break;
    }
  }

  public override void Unregister()
  {
    string subEventName = EntityTools.GetSubEventName(this.m_EventType);
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.OnRoomEnemyClear:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Room, subEventName, new Action(this.HandleNoArgs));
        break;
      case EntitySubTriggerEventType.OnRoomStateChange:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>(subEventName, new Action<RoomBase>(this.HandleRoomStateChange));
        break;
      case EntitySubTriggerEventType.OnRoomEventEnd:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Room, subEventName, new Action(this.HandleNoArgs));
        break;
      case EntitySubTriggerEventType.OnRoomEmyWaveChange:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, WaveEvent>((object) this.m_Room, "SpawnerEmyWaveChange", new Action<int, int, WaveEvent>(this.HandleWaveChange));
        break;
    }
  }

  public void HandleNoArgs()
  {
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.OnRoomEnemyClear:
        this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnRoomEnemyClear);
        break;
      case EntitySubTriggerEventType.OnRoomEventEnd:
        this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnRoomEventEnd);
        break;
    }
  }

  public void HandleRoomStateChange(RoomBase roomBase)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.m_SubTriggerEventArgs.Add(3, (IEventTriggerCache) new EventParams.RoomBaseCache(roomBase));
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnRoomStateChange);
    this.m_Entity.m_SubTriggerEventArgs.Remove(3);
  }

  public void HandleWaveChange(int spawnerID, int wave, WaveEvent waveEvent)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.m_SubTriggerEventArgs.Add(9, (IEventTriggerCache) new EventParams.OnRoomWaveChange(spawnerID, wave, waveEvent));
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnRoomEmyWaveChange);
    this.m_Entity.m_SubTriggerEventArgs?.Remove(9);
  }

  public override void Clear()
  {
    base.Clear();
    this.m_Room = (RoomBase) null;
  }
}
