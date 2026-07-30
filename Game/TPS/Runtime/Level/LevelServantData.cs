// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelServantData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelServantData : IUnitModBuff
{
  public ItemData[] servantDataList = new ItemData[GameConfigUtilities.SquadServantNum[1]];
  private Dictionary<int, Dictionary<int, int>> servantBuffsDic;
  private Dictionary<int, int> buff2ModDic;

  public int servantCount
  {
    get
    {
      return !LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.servantDataList) ? ((IEnumerable<ItemData>) this.servantDataList).Count<ItemData>((Func<ItemData, bool>) (t => t != null)) : 0;
    }
  }

  public LevelServantData(Dictionary<int, ItemData> characterIDs)
  {
    for (int index = 0; index < this.servantDataList.Length; ++index)
    {
      ItemData itemData;
      this.servantDataList[index] = !characterIDs.TryGetValue(index + 1, out itemData) ? (ItemData) null : itemData;
    }
    this.SetServantBuffs();
  }

  public void SetServantBuffs()
  {
    if (this.servantDataList.Length == 0)
      return;
    this.servantBuffsDic = new Dictionary<int, Dictionary<int, int>>();
    foreach (ItemData servantData in this.servantDataList)
    {
      if (servantData != null)
      {
        AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(servantData.ItemID);
        if (shtByItemLinkId != null)
        {
          Dictionary<int, int> modLvDict;
          Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(servantData, out modLvDict, FriendCampUnitType.Allied);
          if (battleModBuffs == null || battleModBuffs.Count <= 0)
            break;
          this.servantBuffsDic[shtByItemLinkId.ID] = battleModBuffs;
          this.SetBuff2ModDict(modLvDict);
        }
      }
    }
  }

  public void RefreshItemData()
  {
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.servantDataList))
      return;
    foreach (ItemData servantData in this.servantDataList)
    {
      if (servantData != null)
        GameEntry.Lua.GetBagItemData(servantData.SeqID, ItemType.Servant)?.CopyData(servantData);
    }
  }

  private void SetBuff2ModDict(Dictionary<int, int> modDict)
  {
    if (modDict == null)
      return;
    if (this.buff2ModDic == null)
      this.buff2ModDic = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> keyValuePair in modDict)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
      if (modSht != null && modSht.ModBuff > 0)
        this.buff2ModDic[modSht.ModBuff] = modSht.ID;
    }
  }

  public ItemData GetServantByCharacterID(int alliedLevelID)
  {
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.servantDataList))
      return (ItemData) null;
    foreach (ItemData servantData in this.servantDataList)
    {
      if (servantData != null)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(servantData.ItemID);
        if ((itemSht != null ? (itemSht.LinkID == alliedLevelID ? 1 : 0) : 0) != 0)
          return servantData;
      }
    }
    return (ItemData) null;
  }

  public ItemData[] GetServantData()
  {
    return this.servantDataList != null && this.servantDataList.Length != 0 ? this.servantDataList : (ItemData[]) null;
  }

  public bool GetModByBuff(int buffID, out int modID)
  {
    modID = 0;
    Dictionary<int, int> buff2ModDic = this.buff2ModDic;
    // ISSUE: explicit non-virtual call
    return buff2ModDic != null && (buff2ModDic.TryGetValue(buffID, out modID));
  }

  public (bool, int) GetCacheModLv(int modID, int alliedLevelID = 0)
  {
    Dictionary<int, int> dictionary;
    int num;
    return this.servantBuffsDic != null && this.servantBuffsDic.TryGetValue(alliedLevelID, out dictionary) && dictionary.TryGetValue(modID, out num) ? (true, num) : (false, 0);
  }

  public void Dispose()
  {
    this.servantDataList = (ItemData[]) null;
    this.buff2ModDic?.Clear();
    this.servantBuffsDic?.Clear();
  }
}
