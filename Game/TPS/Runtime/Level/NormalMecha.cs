// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.NormalMecha
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class NormalMecha : IMechaInterface
{
  private ItemData[] MechaDataArray = new ItemData[GameConfigUtilities.SquadMechaNum[1]];
  private Dictionary<int, int> mecha2CharaDict = new Dictionary<int, int>();

  public bool calculateAttr => true;

  public int mechaCount
  {
    get
    {
      return !LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.MechaDataArray) ? ((IEnumerable<ItemData>) this.MechaDataArray).Count<ItemData>((Func<ItemData, bool>) (t => t != null)) : 0;
    }
  }

  public NormalMecha(Dictionary<int, ItemData> characterIDs)
  {
    for (int index = 0; index < this.MechaDataArray.Length; ++index)
    {
      ItemData itemData;
      this.MechaDataArray[index] = !characterIDs.TryGetValue(index + 1, out itemData) ? (ItemData) null : itemData;
    }
    this.SetMecha2CharaData();
  }

  public void RefreshItemData()
  {
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.MechaDataArray))
      return;
    foreach (ItemData mechaData in this.MechaDataArray)
    {
      if (mechaData != null)
        GameEntry.Lua.GetBagItemData(mechaData.SeqID, ItemType.Mecha)?.CopyData(mechaData);
    }
  }

  bool IMechaInterface.GetMechaCharaByID(int id, out int charaID)
  {
    return this.mecha2CharaDict.TryGetValue(id, out charaID);
  }

  bool IMechaInterface.GetMechaByCharacterID(int characterID, out ItemData mechaData)
  {
    mechaData = (ItemData) null;
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.MechaDataArray))
      return false;
    foreach (ItemData mechaData1 in this.MechaDataArray)
    {
      if (mechaData1 != null)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(mechaData1.ItemID);
        if ((itemSht != null ? (itemSht.LinkID == characterID ? 1 : 0) : 0) != 0)
        {
          mechaData = mechaData1;
          return true;
        }
      }
    }
    return false;
  }

  int IMechaInterface.GetMechaID()
  {
    ItemData mechaData;
    this.GetMechaData(out mechaData);
    int mechaId = 0;
    if (mechaData != null)
      mechaId = ExcelUtility.GetShtByItemLinkID<FrameSht>(mechaData.ItemID).Character;
    return mechaId;
  }

  ItemData[] IMechaInterface.GetAllMecha() => this.MechaDataArray;

  public bool GetMechaData(out ItemData mechaData)
  {
    mechaData = (ItemData) null;
    if (this.MechaDataArray != null && this.MechaDataArray.Length != 0)
      mechaData = this.MechaDataArray[0];
    return mechaData != null;
  }

  void IMechaInterface.Dispose()
  {
    this.mecha2CharaDict?.Clear();
    this.MechaDataArray = (ItemData[]) null;
  }

  private void SetMecha2CharaData()
  {
    if (this.mecha2CharaDict == null)
      this.mecha2CharaDict = new Dictionary<int, int>();
    this.mecha2CharaDict.Clear();
    foreach (ItemData mechaData in this.MechaDataArray)
    {
      if (mechaData != null)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(mechaData.ItemID);
        if (itemSht != null)
        {
          int linkId = itemSht.LinkID;
          this.mecha2CharaDict[mechaData.SeqID] = linkId;
        }
      }
    }
  }
}
