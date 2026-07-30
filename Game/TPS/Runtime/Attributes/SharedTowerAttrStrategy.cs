// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.SharedTowerAttrStrategy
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

public class SharedTowerAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public SharedTowerAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData) => (FrameSuitSht) null;

  public float GetUnitBaseAttr(ItemData towerItemData, AttributeType attributeType)
  {
    if (towerItemData == null)
      return 0.0f;
    AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(towerItemData.ItemID);
    return shtByItemLinkId == null ? 0.0f : (float) Math.Round((double) shtByItemLinkId.GetDroneAttr(attributeType), 2);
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
  }

  public bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameExp = frameRank = frameShtID = frameItemID = 0;
    return false;
  }

  public float GetUnitFinalOutAttr(ItemData frameItemData, AttributeType attriType)
  {
    return this.calRegister.GetUnitFinalOutAttr(frameItemData, (ItemData) null, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.SharedTower);
  }

  public bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    modValDic = new Dictionary<int, Dictionary<Type, float>>();
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle || frameData == null)
      return false;
    this.GetTreeNodeMods(frameData, ref modValDic);
    ModGroupData modGroupData;
    if (frameData.LoadModInfoGroup == null || frameData.LoadModInfoGroup.Count <= 0 || !frameData.LoadModInfoGroup.TryGetValue(frameData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return false;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetShareModByItemData((ShareItemData) frameData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    return true;
  }

  private void GetTreeNodeMods(
    ItemData frameData,
    ref Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(frameData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"没找到ItemID={frameData.ItemID} 对应的AlliedLevelSht表");
    }
    else
    {
      int alliedId = shtByItemLinkId.AlliedID;
      AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(alliedId);
      if (alliedSht == null)
        LogManager.LogError($"没找到AlliedLevelShtID={shtByItemLinkId.ID},AlliedID={alliedId} 对应的AlliedSht表");
      else
        AttributeCalculateUtility.GetAFKTowerModData(alliedSht, ref modValDic);
    }
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict)
  {
    modLvDict = new Dictionary<int, int>();
    if (frameData == null)
      return (Dictionary<int, int>) null;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return modLvDict;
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
    return false;
  }

  public void GetWeaponMod(ItemData frameData, List<Tuple<ModSht, int>> modList)
  {
  }

  public bool GetUnitElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict)
  {
    AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(frameData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"没找到这个对应的友军levelID ={frameData.ItemID}");
      return false;
    }
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(frameData, AttributeType.AtkFix);
    return AttributeCalculateUtility.GetTowerElementFlagAttr(frameData, shtByItemLinkId, ref elementAttrDict, unitFinalOutAttr);
  }

  public bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> result)
  {
    return false;
  }

  public bool GetFrameRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> resultDict)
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
