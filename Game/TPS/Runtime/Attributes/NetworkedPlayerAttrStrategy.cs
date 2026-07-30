// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.NetworkedPlayerAttrStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class NetworkedPlayerAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public NetworkedPlayerAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public float GetUnitFinalOutAttr(ItemData frameData, AttributeType attriType)
  {
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(frameData, out int _, out int _, out weaponItemID, out int _, out weaponRank);
    ItemData weaponItemData = new ItemData()
    {
      SeqID = 0,
      Rank = weaponRank,
      ItemID = weaponItemID
    };
    return this.calRegister.GetUnitFinalOutAttr(frameData, weaponItemData, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.NetworkedPlayer);
  }

  public float GetUnitFinalOutAttr(
    ItemData frameData,
    ItemData weaponData,
    AttributeType attriType)
  {
    if (frameData != null)
      return this.calRegister.GetUnitFinalOutAttr(frameData, weaponData, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.NetworkedPlayer);
    LogManager.LogError("frameData ==null ");
    return 0.0f;
  }

  public bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetModByItemData(weaponData, ref modList);
    AttributeCalculateUtility.GetModByItemData(frameData, ref modList);
    AttributeCalculateUtility.GetLevelAddMod(frameData, weaponData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    return true;
  }

  public float GetUnitBaseAttr(ItemData frameData, AttributeType attributeType)
  {
    return AttributeCalculateUtility.GetUnitBaseAttrByFrameItemID(frameData.ItemID, attributeType);
  }

  public void GetFrameWithWeaponData(
    ItemData frameData,
    ItemData weaponData,
    out int frameID,
    out int weaponID)
  {
    AttributeCalculateUtility.GetFrameWithWeaponDataByItemID(frameData != null ? frameData.ItemID : 0, weaponData != null ? weaponData.ItemID : 0, out frameID, out weaponID);
  }

  public void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    weaponExp = weaponID = weaponItemID = 0;
    weaponRank = 1;
    weaponSeqID = -1;
    weaponItemID = frameData.NetworkedPlayerWeaponId;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(weaponItemID);
    weaponID = itemSht.LinkID;
  }

  public bool GetUnitElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find Weapon ByItemID={weaponData.ItemID}");
      return false;
    }
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(frameData, weaponData, AttributeType.WeaponElementFlagDmgFix);
    return AttributeCalculateUtility.GetCharacterElementFlagAttr(weaponData, shtByItemLinkId.ID, ref elementAttrDict, unitFinalOutAttr);
  }

  public bool GetUnitSingleElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    int attributeType,
    out float finalNum)
  {
    finalNum = float.NaN;
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    this.GetUnitElementFlagAttr(frameData, weaponData, ref elementAttrDict);
    // ISSUE: explicit non-virtual call
    int num = elementAttrDict != null ? ((elementAttrDict.TryGetValue(attributeType, out finalNum)) ? 1 : 0) : 0;
    IDictionaryPool<int, float>.Release(elementAttrDict);
    return num != 0;
  }

  public void GetWeaponMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(frameData.WeaponSeqID, ItemType.Weapon);
    ModGroupData modGroupData;
    if (bagItemData == null || bagItemData.LoadModInfoGroup == null || !bagItemData.LoadModInfoGroup.TryGetValue(bagItemData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return;
    AttributeCalculateUtility.GetModByItemData(bagItemData, ref modList);
  }

  public bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> result)
  {
    return AttributeCalculateUtility.GetWeaponRivenAttr(weaponData, ref result);
  }

  public bool GetFrameRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> resultDict)
  {
    return AttributeCalculateUtility.GetFrameRivenAttr(frameData, ref resultDict);
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return AttributeCalculateUtility.GetAccessoryByItemData(frameData);
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return AttributeCalculateUtility.GetCommonAccShtByItemData(commonAccessoryType, frameData);
  }

  public void GetFrameMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
    AttributeCalculateUtility.GetModByItemData(frameData, ref modList);
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = new Dictionary<int, int>();
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return modLvDict;
    List<Tuple<ModSht, int>> modList = new List<Tuple<ModSht, int>>();
    this.GetWeaponMod(frameData, modList);
    this.GetFrameMod(frameData, modList);
    if (LinqExtensions.IsNullOrEmpty<Tuple<ModSht, int>>((IList<Tuple<ModSht, int>>) modList))
      return (Dictionary<int, int>) null;
    Dictionary<int, int> battleModBuffs = new Dictionary<int, int>();
    foreach (Tuple<ModSht, int> tuple in modList)
    {
      int num1 = tuple.Item2;
      modLvDict[tuple.Item1.ID] = num1;
      int modBuff = tuple.Item1.ModBuff;
      if (modBuff > 0)
      {
        int num2;
        if (battleModBuffs.TryGetValue(modBuff, out num2))
          num1 += num2;
        battleModBuffs[modBuff] = num1;
      }
    }
    return battleModBuffs;
  }

  public bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameRank = 1;
    frameShtID = frameExp = frameItemID = 0;
    if (frameData == null)
      return false;
    frameRank = frameData.Rank;
    frameExp = frameData.Exp;
    frameItemID = frameData.ItemID;
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID);
    frameShtID = shtByItemLinkId != null ? shtByItemLinkId.ID : 0;
    return frameShtID > 0;
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData)
  {
    if (frameData != null)
      return AttributeCalculateUtility.GetUnitSkinPrefabBySuitID(frameData.CurrentSkin);
    LogManager.LogError("GetNetworkedPlayerUnitSkinPrefab Error frameData == null");
    return (FrameSuitSht) null;
  }
}
