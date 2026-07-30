// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[LuaCallCSharp(GenFlag.No)]
public class ItemData
{
  public int SeqID;
  public int ItemID;
  public int PreinstallID;
  public int LevelLv;
  public int Exp;
  public int Rank;
  public IList<int> ModBuffID;
  public int ActiveGroupID;
  public Dictionary<int, ModGroupData> LoadModInfoGroup;
  public Dictionary<int, int> Accessory;
  public List<RivenAttribute> CurrentAttributes;
  public Dictionary<int, int> SlotByAttachment;
  public int Amount;
  public int Lock;
  public int Electricity;
  public int ModSlot;
  public int GainTimeStamp;
  public int WeaponSeqID;
  public int RivenPolarity;
  public int CurrentSkin;
  public int WellIndex;
  public bool IsNetworkedPlayer;
  public int NetworkedId;
  public int NetworkedPlayerWeaponId;
  public Dictionary<int, string> NetworkedColors;
  public Dictionary<int, int> NetworkedServantColors;
  public Dictionary<CommonAccessoryType, NetworkAccessoryData> NetworkedAccessory;
  public string PlayerName;
  public string GuildName;
  public string Icon;
  public string IconFrame;
  public int RRLevel;
  public int MRLevel;
  public int TitleID;

  public virtual void CopyData(ItemData newData)
  {
    newData.SeqID = this.SeqID;
    newData.ItemID = this.ItemID;
    newData.PreinstallID = this.PreinstallID;
    newData.LevelLv = this.LevelLv;
    newData.Exp = this.Exp;
    newData.Rank = this.Rank;
    newData.ModBuffID = this.ModBuffID;
    newData.LoadModInfoGroup = this.LoadModInfoGroup;
    newData.CurrentAttributes = this.CurrentAttributes;
    newData.Amount = this.Amount;
    newData.Lock = this.Lock;
    newData.Electricity = this.Electricity;
    newData.ModSlot = this.ModSlot;
    newData.GainTimeStamp = this.GainTimeStamp;
    newData.WeaponSeqID = this.WeaponSeqID;
    newData.IsNetworkedPlayer = this.IsNetworkedPlayer;
    newData.NetworkedId = this.NetworkedId;
    newData.CurrentSkin = this.CurrentSkin;
    newData.SlotByAttachment = this.SlotByAttachment;
  }

  public NetworkAccessoryData GetNetWorkAccessory(CommonAccessoryType type)
  {
    NetworkAccessoryData networkAccessoryData;
    return this.NetworkedAccessory != null && this.NetworkedAccessory.TryGetValue(type, out networkAccessoryData) ? networkAccessoryData : new NetworkAccessoryData();
  }
}
