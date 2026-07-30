// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.PetAttrStrategy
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

public class PetAttrStrategy : IUnitAttrStrategyInterface
{
  private readonly CharacterAttrCal calRegister;

  public PetAttrStrategy(CharacterAttrCal attrCal) => this.calRegister = attrCal;

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData) => (FrameSuitSht) null;

  public float GetUnitBaseAttr(ItemData frameData, AttributeType attributeType)
  {
    PetItemData petItemData = this.ItemData2PetData(frameData);
    PetSht petSht = Singleton<ExcelDataLoader>.GetInstance().Get<PetSht>(petItemData.PetID);
    if (petSht == null)
    {
      LogManager.LogError($"[PetSht] 找不到id {petItemData.PetID}");
      return 0.0f;
    }
    int linkAlliedlevelId = petSht.LinkAlliedlevelID;
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(linkAlliedlevelId);
    return alliedLevelSht == null ? 0.0f : (float) Math.Round((double) alliedLevelSht.GetDroneAttr(attributeType), 2);
  }

  private PetItemData ItemData2PetData(ItemData itemData)
  {
    if (itemData == null)
      return (PetItemData) null;
    if (itemData is PetItemData)
      return (PetItemData) itemData;
    LogManager.LogError($"[PetItemData] 找不到id {itemData.SeqID}");
    return (PetItemData) null;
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

  public float GetUnitFinalOutAttr(ItemData frameData, AttributeType attriType)
  {
    return this.calRegister.GetUnitFinalOutAttr(frameData, (ItemData) null, attriType, out float _, out float _, out float _, out float _, out float _, FriendCampUnitType.Pet);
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
    ItemData weaonData,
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
    ItemData weaonData,
    ref Dictionary<int, float> elementAttrDict)
  {
    PetItemData petItemData = this.ItemData2PetData(frameData);
    PetSht petSht = Singleton<ExcelDataLoader>.GetInstance().Get<PetSht>(petItemData.PetID);
    if (petSht == null)
    {
      LogManager.LogError($"[PetSht] 找不到id {petItemData.PetID}");
      return false;
    }
    int linkAlliedlevelId = petSht.LinkAlliedlevelID;
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(linkAlliedlevelId);
    if (alliedLevelSht == null)
      return false;
    float unitFinalOutAttr = this.GetUnitFinalOutAttr(frameData, AttributeType.AtkFix);
    return AttributeCalculateUtility.GetTowerElementFlagAttr(frameData, alliedLevelSht, ref elementAttrDict, unitFinalOutAttr);
  }

  public bool GetWeaponRivenAttr(ItemData weaonData, ref Dictionary<int, (Type, float)> result)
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
