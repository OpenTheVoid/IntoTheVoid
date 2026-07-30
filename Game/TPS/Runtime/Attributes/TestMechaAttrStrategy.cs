// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.TestMechaAttrStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class TestMechaAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public TestMechaAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public FrameSuitSht GetUnitSkinPrefab(ItemData itemData)
  {
    FrameSht frameSht = (FrameSht) null;
    if (itemData.ItemID > 0)
      frameSht = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID);
    if (frameSht == null)
    {
      int frameShtID;
      this.GetUnitFrameData(itemData, out frameShtID, out int _, out int _, out int _);
      frameSht = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameShtID);
    }
    return frameSht != null ? ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameSht.DefaultSuit) : (FrameSuitSht) null;
  }

  public float GetUnitBaseAttr(ItemData itemData, AttributeType attributeType)
  {
    CharacterSht chara = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(itemData.ItemID);
    return chara == null ? 0.0f : (float) Math.Round((double) chara.GetCharacterAttr(attributeType), 2);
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
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameData.ItemID);
    ref int local = ref frameID;
    FrameSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame);
    int id = shtByItemLinkId1 != null ? shtByItemLinkId1.ID : 0;
    local = id;
  }

  public void GetUnitWeaponData(
    ItemData charaData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    weaponID = -1;
    weaponExp = weaponItemID = 0;
    weaponRank = 1;
    weaponSeqID = -1;
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(charaData.ItemID);
    if (characterSht == null)
    {
      LogManager.LogError($"@策划 dont find characterSht id={charaData.ItemID}");
    }
    else
    {
      weaponItemID = characterSht.DefaultWeapon;
      ref int local = ref weaponID;
      WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(characterSht.DefaultWeapon);
      int id = shtByItemLinkId != null ? shtByItemLinkId.ID : 0;
      local = id;
    }
  }

  public bool GetUnitFrameData(
    ItemData charaData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameRank = 1;
    frameShtID = frameExp = frameItemID = 0;
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(charaData.ItemID);
    frameItemID = characterSht.DefaultFrame;
    ref int local = ref frameShtID;
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame);
    int id = shtByItemLinkId != null ? shtByItemLinkId.ID : 0;
    local = id;
    return frameShtID >= 0;
  }

  public float GetUnitFinalOutAttr(ItemData charaData, AttributeType attriType)
  {
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(charaData, out int _, out int _, out weaponItemID, out int _, out weaponRank);
    ItemData itemData;
    if (weaponItemID <= 0)
    {
      itemData = (ItemData) null;
    }
    else
    {
      itemData = new ItemData();
      itemData.SeqID = 0;
      itemData.Rank = weaponRank;
      itemData.ItemID = weaponItemID;
    }
    ItemData weaponItemData = itemData;
    return this.calRegister.GetUnitFinalOutAttr(charaData, weaponItemData, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.TestMechaCharacter);
  }

  public bool GetUnitSingleElementFlagAttr(
    ItemData charaData,
    ItemData weaponData,
    int attributeType,
    out float finalNum)
  {
    finalNum = 0.0f;
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    this.GetUnitElementFlagAttr(charaData, weaponData, ref elementAttrDict);
    // ISSUE: explicit non-virtual call
    int num = elementAttrDict != null ? ((elementAttrDict.TryGetValue(attributeType, out finalNum)) ? 1 : 0) : 0;
    IDictionaryPool<int, float>.Release(elementAttrDict);
    return num != 0;
  }

  public bool GetUnitElementFlagAttr(
    ItemData charaData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find Weapon ID={weaponData.ItemID}");
      return false;
    }
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(charaData, AttributeType.WeaponElementFlagDmgFix);
    return AttributeCalculateUtility.GetCharacterElementFlagAttr(weaponData, shtByItemLinkId.ID, ref elementAttrDict, unitFinalOutAttr);
  }

  public bool GetUnitModInfos(
    ItemData charaData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = (Dictionary<int, Dictionary<Type, float>>) null;
    return false;
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData charaData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = (Dictionary<int, int>) null;
    return modLvDict;
  }

  public void GetWeaponMod(ItemData charaData, List<Tuple<ModSht, int>> modList)
  {
  }

  public bool GetWeaponRivenAttr(ItemData charaData, ref Dictionary<int, (Type, float)> result)
  {
    return false;
  }

  public bool GetFrameRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> resultDict)
  {
    return false;
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return (Dictionary<int, FrameAccessorySht>) null;
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return (FrameCommonAccessorySht) null;
  }

  public void GetFrameMod(ItemData charaData, List<Tuple<ModSht, int>> modList)
  {
  }
}
