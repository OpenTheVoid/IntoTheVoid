// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.MechaUnitAttrStrategy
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

public class MechaUnitAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public MechaUnitAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData)
  {
    return AttributeCalculateUtility.GetUnitSkinPrefabByFrameItemID(frameData.ItemID);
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
    weaponID = -1;
    weaponExp = weaponItemID = 0;
    weaponRank = 1;
    weaponSeqID = -1;
    CharacterSht shtByFrameItemId = AttributeCalculateUtility.GetCharacterShtByFrameItemID(frameData.ItemID);
    if (shtByFrameItemId == null)
    {
      LogManager.LogError($"@策划 dont find characterSht ItemID={frameData.ItemID}");
    }
    else
    {
      weaponItemID = shtByFrameItemId.DefaultWeapon;
      ref int local = ref weaponID;
      WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(shtByFrameItemId.DefaultWeapon);
      int id = shtByItemLinkId != null ? shtByItemLinkId.ID : 0;
      local = id;
    }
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
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find frameSht ItemID={frameData.ItemID}");
      return false;
    }
    frameItemID = frameData.ItemID;
    frameShtID = shtByItemLinkId.ID;
    frameRank = frameData.Rank;
    frameExp = frameData.Exp;
    return true;
  }

  public float GetUnitFinalOutAttr(ItemData frameData, AttributeType attriType)
  {
    int weaponSeqID;
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(frameData, out int _, out weaponSeqID, out weaponItemID, out int _, out weaponRank);
    ItemData itemData;
    if (weaponItemID <= 0)
    {
      itemData = (ItemData) null;
    }
    else
    {
      itemData = new ItemData();
      itemData.ItemID = weaponItemID;
      itemData.SeqID = weaponSeqID;
      itemData.Rank = weaponRank;
    }
    ItemData weaponItemData = itemData;
    return this.calRegister.GetUnitFinalOutAttr(frameData, weaponItemData, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.MechaCharacter);
  }

  public bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    ModGroupData modGroupData;
    if (frameData.LoadModInfoGroup == null || !frameData.LoadModInfoGroup.TryGetValue(frameData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return false;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetModByItemData(frameData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    modList.Clear();
    return true;
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = new Dictionary<int, int>();
    if (frameData.LoadModInfoGroup == null)
      return (Dictionary<int, int>) null;
    ModGroupData modGroupData;
    if (!frameData.LoadModInfoGroup.TryGetValue(frameData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return (Dictionary<int, int>) null;
    List<Tuple<ModSht, int>> modList = new List<Tuple<ModSht, int>>();
    AttributeCalculateUtility.GetModByItemData(frameData, ref modList);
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

  public bool GetUnitSingleElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    int attributeType,
    out float finalNum)
  {
    finalNum = 0.0f;
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    this.GetUnitElementFlagAttr(frameData, weaponData, ref elementAttrDict);
    // ISSUE: explicit non-virtual call
    int num = elementAttrDict != null ? ((elementAttrDict.TryGetValue(attributeType, out finalNum)) ? 1 : 0) : 0;
    IDictionaryPool<int, float>.Release(elementAttrDict);
    return num != 0;
  }

  public bool GetUnitElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find Weapon ID={weaponData.ItemID}");
      return false;
    }
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(frameData, AttributeType.WeaponElementFlagDmgFix);
    return AttributeCalculateUtility.GetCharacterElementFlagAttr(weaponData, shtByItemLinkId.ID, ref elementAttrDict, unitFinalOutAttr);
  }

  public void GetWeaponMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
  }

  public bool GetWeaponRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> result)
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

  public void GetFrameMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
  }
}
