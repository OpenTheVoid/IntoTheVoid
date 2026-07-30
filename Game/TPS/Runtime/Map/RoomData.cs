// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class RoomData : IRoom
{
  public int m_uid;
  private int m_roomID;
  private RoomSht m_roomSht;
  private RoomEnterType m_roomUseType;
  private int trapIndex = -1;

  public RoomSht roomSht => this.m_roomSht;

  public bool IsValid => this.m_roomID > 0 && this.m_roomSht != null;

  public RoomEnterType roomUseType
  {
    get => this.m_roomUseType;
    set => this.m_roomUseType = value;
  }

  public RoomSht GetEnterRoomSht() => this.m_roomSht;

  public RoomData(int uid, int roomId, RoomSht sht, RoomEnterType useType)
  {
    this.m_uid = uid;
    this.m_roomID = roomId;
    this.m_roomSht = sht;
    this.m_roomUseType = useType;
    this.trapIndex = -1;
  }

  public int GetTrapIndex()
  {
    if (this.trapIndex < 0)
    {
      if (this.m_roomSht == null)
      {
        LogManager.LogError("Dont Find RoomSht");
        return -1;
      }
      if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.m_roomSht.TrapPool))
        return -1;
      this.trapIndex = Util.GetRandomArrayIndex(this.m_roomSht.TrapPool.Length);
    }
    return this.trapIndex;
  }
}
