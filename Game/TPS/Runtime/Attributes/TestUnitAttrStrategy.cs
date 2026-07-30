// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.TestUnitAttrStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class TestUnitAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public TestUnitAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public float GetUnitFinalOutAttr(ItemData charaData, AttributeType attrType)
  {
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(charaData, out int _, out int _, out weaponItemID, out int _, out weaponRank);
    ItemData weaponItemData = new ItemData()
    {
      SeqID = 0,
      Rank = weaponRank,
      ItemID = weaponItemID
    };
    return this.calRegister.GetUnitFinalOutAttr(charaData, weaponItemData, attrType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.TestCharacter);
  }

  public float GetUnitBaseAttr(ItemData frameData, AttributeType attributeType)
  {
    CharacterSht chara = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameData.ItemID);
    if (chara != null)
      return (float) Math.Round((double) chara.GetCharacterAttr(attributeType), 2);
    LogManager.LogError($"Dont Find CharacterSht ={frameData.ItemID}");
    return 0.0f;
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
    FrameSht frameSht = frameData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameData.ItemID).DefaultFrame) : ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.PreinstallID);
    frameID = frameSht != null ? frameSht.ID : 0;
  }

  public void GetUnitWeaponData(
    ItemData charaData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    CharacterSht characterSht = (CharacterSht) Singleton<ExcelDataLoader>.GetInstance().Get(charaData.ItemID, typeof (CharacterSht));
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(characterSht.DefaultWeapon);
    weaponID = itemSht.LinkID;
    weaponItemID = characterSht.DefaultWeapon;
    weaponExp = 0;
    weaponRank = 1;
    weaponSeqID = -1;
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameData.ItemID);
    FrameSht frameSht = frameData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame) : ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.PreinstallID);
    return frameSht == null ? (Dictionary<int, FrameAccessorySht>) null : AttributeCalculateUtility.GetAccessory(Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(frameSht.FrameUI));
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
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(charaData, AttributeType.WeaponElementFlagDmgFix);
    return AttributeCalculateUtility.GetCharacterElementFlagAttr(weaponData, shtByItemLinkId.ID, ref elementAttrDict, unitFinalOutAttr);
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
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(itemData.ItemID);
    FrameSht frameSht = itemData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame) : ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.PreinstallID);
    frameShtID = frameSht != null ? frameSht.ID : 0;
    return frameShtID > 0;
  }

  public bool GetUnitModInfos(
    ItemData charaData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    return false;
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData)
  {
    if (frameData == null)
    {
      LogManager.LogError("GetTestUnitSkinPrefab Error frameData == null");
      return (FrameSuitSht) null;
    }
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameData.ItemID);
    if (characterSht == null)
    {
      LogManager.LogError($"Dont Find CharacterSht ={frameData.ItemID}");
      return (FrameSuitSht) null;
    }
    FrameSht frameSht = frameData.PreinstallID <= 0 ? ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame) : ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.PreinstallID);
    return frameSht != null ? ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameSht.DefaultSuit) : (FrameSuitSht) null;
  }

  public void GetWeaponMod(ItemData itemData, List<Tuple<ModSht, int>> modList)
  {
  }

  public void GetFrameMod(ItemData itemData, List<Tuple<ModSht, int>> modList)
  {
  }

  public bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> result)
  {
    return false;
  }

  public bool GetFrameRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> resultDict)
  {
    return false;
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData itemData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = (Dictionary<int, int>) null;
    return modLvDict;
  }
}
