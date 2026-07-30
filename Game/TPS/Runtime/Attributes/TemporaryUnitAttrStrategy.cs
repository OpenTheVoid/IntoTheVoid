// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.TemporaryUnitAttrStrategy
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

public class TemporaryUnitAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public TemporaryUnitAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public float GetUnitFinalOutAttr(ItemData frameData, AttributeType attriType)
  {
    int weaponItemID;
    int weaponRank;
    this.GetUnitWeaponData(frameData, out int _, out int _, out weaponItemID, out int _, out weaponRank);
    ItemData itemData;
    if (weaponItemID <= 0)
    {
      itemData = (ItemData) null;
    }
    else
    {
      itemData = new ItemData();
      itemData.SeqID = 0;
      itemData.ItemID = weaponItemID;
      itemData.Rank = weaponRank;
    }
    ItemData weaponItemData = itemData;
    return this.calRegister.GetUnitFinalOutAttr(frameData, weaponItemData, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.TempCharacter);
  }

  public bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    return AttributeCalculateUtility.GetPreinstallFrameData(frameData.PreinstallID, out frameShtID, out frameItemID, out frameRank, out frameExp);
  }

  public bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    if (this.GetCharaPreSht(frameData.PreinstallID) == null)
      return false;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetPreinstallWeaponMod(frameData.PreinstallID, ref modList);
    AttributeCalculateUtility.GetPreinstallFrameMod(frameData.PreinstallID, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    return true;
  }

  public float GetUnitBaseAttr(ItemData frameData, AttributeType attributeType)
  {
    return AttributeCalculateUtility.GetPreinstallCharacterBaseAttr(frameData.PreinstallID, attributeType);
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
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(frameData.PreinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dot find CharacterPreinstallSht id ={frameData.PreinstallID}");
    }
    else
    {
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
      if (shtByItemLinkId == null)
        return;
      frameID = shtByItemLinkId.ID;
    }
  }

  public void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    AttributeCalculateUtility.GetPreinstallWeaponData(frameData.PreinstallID, out weaponID, out weaponSeqID, out weaponItemID, out weaponExp, out weaponRank);
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return AttributeCalculateUtility.GetPreinstallAccessory(frameData.PreinstallID);
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return (FrameCommonAccessorySht) null;
  }

  public void GetWeaponMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
    AttributeCalculateUtility.GetPreinstallWeaponMod(frameData.PreinstallID, ref modList);
  }

  public void GetFrameMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
    AttributeCalculateUtility.GetPreinstallFrameMod(frameData.PreinstallID, ref modList);
  }

  public bool GetUnitElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
      return false;
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(frameData, AttributeType.WeaponElementFlagDmgFix);
    AttributeCalculateUtility.GetPreinstallElementFlagAttr(frameData.PreinstallID, shtByItemLinkId.ID, unitFinalOutAttr, ref elementAttrDict);
    Dictionary<int, float> dictionary = elementAttrDict;
    // ISSUE: explicit non-virtual call
    return dictionary != null && (dictionary.Count) > 0;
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

  public bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> result)
  {
    return false;
  }

  public bool GetFrameRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> resultDict)
  {
    return false;
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = new Dictionary<int, int>();
    List<Tuple<ModSht, int>> modList = new List<Tuple<ModSht, int>>();
    this.GetWeaponMod(frameData, modList);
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

  public CharacterPreinstallSht GetCharaPreSht(int shtID)
  {
    return Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(shtID);
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData)
  {
    if (frameData != null)
      return AttributeCalculateUtility.GetPreinstallSkinSht(frameData.PreinstallID);
    LogManager.LogError("GetTemporaryUnitSkinPrefab Error frameData == null");
    return (FrameSuitSht) null;
  }
}
