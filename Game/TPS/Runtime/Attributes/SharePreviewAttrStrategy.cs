// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.SharePreviewAttrStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class SharePreviewAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public SharePreviewAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public float GetUnitFinalOutAttr(ItemData charaData, AttributeType attrType)
  {
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(charaData, out int _, out int _, out weaponItemID, out int _, out weaponRank);
    ShareItemData shareItemData = new ShareItemData();
    shareItemData.SeqID = 0;
    shareItemData.Rank = weaponRank;
    shareItemData.ItemID = weaponItemID;
    ShareItemData weaponItemData = shareItemData;
    return this.calRegister.GetUnitFinalOutAttr(charaData, (ItemData) weaponItemData, attrType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.SharedCharacter);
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
    frameID = weaponID = 0;
    if (weaponData != null && weaponData.ItemID > 0)
    {
      WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
      if (shtByItemLinkId != null)
        weaponID = shtByItemLinkId.ID;
    }
    FrameSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID);
    frameID = shtByItemLinkId1 != null ? shtByItemLinkId1.ID : 0;
  }

  public void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    CharacterSht shtByFrameItemId = AttributeCalculateUtility.GetCharacterShtByFrameItemID(frameData.ItemID);
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(shtByFrameItemId.DefaultWeapon);
    weaponID = itemSht.LinkID;
    weaponItemID = shtByFrameItemId.DefaultWeapon;
    weaponExp = 0;
    weaponRank = 1;
    weaponSeqID = -1;
  }

  public bool GetFrameRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> resultDict)
  {
    return AttributeCalculateUtility.GetShareRivenAttr((ShareItemData) frameData, ref resultDict, ItemType.Frame);
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return AttributeCalculateUtility.GetAccessory(Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID).FrameUI));
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return (FrameCommonAccessorySht) null;
  }

  public bool GetUnitElementFlagAttr(
    ItemData charaData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
      return false;
    float unitFinalOutAttr = this.calRegister.GetUnitFinalOutAttr(charaData, weaponData, AttributeType.WeaponElementFlagDmgFix, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.SharedCharacter);
    return AttributeCalculateUtility.GetShareCharacterElementFlagAttr((ShareItemData) weaponData, shtByItemLinkId.ID, ref elementAttrDict, unitFinalOutAttr);
  }

  public bool GetUnitSingleElementFlagAttr(
    ItemData charaData,
    ItemData weaponData,
    int attributeType,
    out float finalNum)
  {
    finalNum = float.NaN;
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    this.GetUnitElementFlagAttr(charaData, weaponData, ref elementAttrDict);
    // ISSUE: explicit non-virtual call
    int num = elementAttrDict != null ? ((elementAttrDict.TryGetValue(attributeType, out finalNum)) ? 1 : 0) : 0;
    IDictionaryPool<int, float>.Release(elementAttrDict);
    return num != 0;
  }

  public bool GetUnitFrameData(
    ItemData itemData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameRank = 1;
    frameExp = frameShtID = frameItemID = 0;
    FrameSht frameSht = itemData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID) : ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.PreinstallID);
    frameShtID = frameSht != null ? frameSht.ID : 0;
    return frameShtID > 0;
  }

  public bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetShareModByItemData((ShareItemData) weaponData, ref modList);
    AttributeCalculateUtility.GetShareModByItemData((ShareItemData) frameData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    return true;
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData)
  {
    if (frameData == null)
    {
      LogManager.LogError("GetSharePreviewUnitSkinPrefab Error frameData == null");
      return (FrameSuitSht) null;
    }
    FrameSht frameSht = frameData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID) : ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.PreinstallID);
    return frameSht != null ? ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameSht.DefaultSuit) : (FrameSuitSht) null;
  }

  public void GetWeaponMod(ItemData weaponData, List<Tuple<ModSht, int>> modList)
  {
    AttributeCalculateUtility.GetShareModByItemData((ShareItemData) weaponData, ref modList);
  }

  public void GetFrameMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
    AttributeCalculateUtility.GetShareModByItemData((ShareItemData) frameData, ref modList);
  }

  public bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> result)
  {
    return AttributeCalculateUtility.GetShareRivenAttr((ShareItemData) weaponData, ref result);
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData itemData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = (Dictionary<int, int>) null;
    return modLvDict;
  }
}
