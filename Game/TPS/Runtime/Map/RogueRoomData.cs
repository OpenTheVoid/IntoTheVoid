// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RogueRoomData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Spawner;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class RogueRoomData : IRoom
{
  public int m_uid;
  public int m_roomPoolID;
  public RoomPoolSht m_roomPoolSht;
  private RoomEnterType m_roomUseType;
  private List<LoopItemData> loopItems;
  private int trapIndex = -1;

  public RoomSht currentRoomSht { get; private set; }

  public RoomEnterType roomUseType
  {
    get => this.m_roomUseType;
    set => this.m_roomUseType = value;
  }

  public RoomSht GetEnterRoomSht() => this.GetRoomShtFromPool();

  public int GetTrapIndex()
  {
    if (this.currentRoomSht == null)
    {
      LogManager.LogError("Current Room Sht ==null;");
      return -1;
    }
    if (this.trapIndex < 0)
    {
      if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.currentRoomSht.TrapPool))
        return -1;
      this.trapIndex = Util.GetRandomArrayIndex(this.currentRoomSht.TrapPool.Length);
    }
    return this.trapIndex;
  }

  public RogueRoomData(int uid, int roomPoolID, RoomPoolSht sht, RoomEnterType useType)
  {
    this.m_uid = uid;
    this.m_roomPoolID = roomPoolID;
    this.m_roomPoolSht = sht;
    this.m_roomUseType = useType;
    this.loopItems = LoopItemData.ConstructList<RoomPoolSht>(sht);
    this.trapIndex = -1;
    if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) this.loopItems))
      return;
    LogManager.LogError($"RoomPoolSht ID={roomPoolID}不能随机出任何RoomSht");
  }

  private RoomSht GetRoomShtFromPool()
  {
    if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) this.loopItems))
      return (RoomSht) null;
    List<LoopItemData> spawnerItems = RandomPool.GetSpawnerItems<LoopItemData>(this.loopItems);
    if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) spawnerItems))
    {
      LogManager.LogError($"Rogue房间 uid{this.m_uid} RoomPoolSht ID={this.m_roomPoolID}不能随机出任何RoomSht");
      return (RoomSht) null;
    }
    int itemId = spawnerItems[0].itemId;
    spawnerItems.ReleaseLoopItems();
    IPool<LoopItemData>.Release(spawnerItems);
    RoomSht roomShtFromPool = Singleton<ExcelDataLoader>.instance.Get<RoomSht>(itemId);
    if (roomShtFromPool == null)
    {
      LogManager.LogError($"Cant Find RoomSht ID={itemId},poolID={this.m_roomPoolID}");
      return (RoomSht) null;
    }
    this.currentRoomSht = roomShtFromPool;
    return roomShtFromPool;
  }

  public void Dispose()
  {
    List<LoopItemData> loopItems = this.loopItems;
    if (loopItems != null)
      loopItems.ReleaseLoopItems();
    this.m_roomPoolSht = (RoomPoolSht) null;
  }
}
