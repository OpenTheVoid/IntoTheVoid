// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.TestAlliedAttrStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class TestAlliedAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public TestAlliedAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public FrameSuitSht GetUnitSkinPrefab(ItemData itemData) => (FrameSuitSht) null;

  public float GetUnitBaseAttr(ItemData itemData, AttributeType attributeType)
  {
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.instance.Get<AlliedLevelSht>(itemData.ItemID);
    return alliedLevelSht == null ? 0.0f : (float) Math.Round((double) alliedLevelSht.GetDroneAttr(attributeType), 2);
  }

  public void GetFrameWithWeaponData(
    ItemData frameData,
    ItemData weaponData,
    out int frameID,
    out int weaponID)
  {
    frameID = weaponID = 0;
  }

  public void GetUnitWeaponData(
    ItemData itemData,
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
  }

  public float GetUnitFinalOutAttr(ItemData itemData, AttributeType attriType)
  {
    return this.calRegister.GetUnitFinalOutAttr(itemData, (ItemData) null, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.MechaCharacter);
  }

  public bool GetUnitFrameData(
    ItemData itemData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameExp = frameRank = frameShtID = frameItemID = 0;
    return false;
  }

  public bool GetUnitModInfos(
    ItemData itemData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = (Dictionary<int, Dictionary<Type, float>>) null;
    return false;
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData itemData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = (Dictionary<int, int>) null;
    return (Dictionary<int, int>) null;
  }

  public bool GetUnitSingleElementFlagAttr(
    ItemData itemData,
    ItemData weaponData,
    int attributeType,
    out float finalNum)
  {
    finalNum = 0.0f;
    return false;
  }

  public void GetWeaponMod(ItemData itemData, List<Tuple<ModSht, int>> modList)
  {
  }

  public bool GetUnitElementFlagAttr(
    ItemData itemData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(itemData.ItemID);
    if (alliedLevelSht == null)
    {
      LogManager.LogError($"没找到这个对应的友军levelID ={itemData.ItemID}");
      return false;
    }
    float atkFix = alliedLevelSht.AtkFix;
    return AttributeCalculateUtility.GetTowerElementFlagAttr(itemData, alliedLevelSht, ref elementAttrDict, atkFix);
  }

  public bool GetWeaponRivenAttr(ItemData itemData, ref Dictionary<int, (Type, float)> result)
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

  public void GetFrameMod(ItemData itemData, List<Tuple<ModSht, int>> modList)
  {
  }
}
