// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.IUnitAttrStrategyInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;
using XLua;

#nullable disable
namespace TPS.RunTime.Attributes;

[LuaCallCSharp(GenFlag.No)]
public interface IUnitAttrStrategyInterface
{
  float GetUnitFinalOutAttr(ItemData frameData, AttributeType attriType);

  FrameSuitSht GetUnitSkinPrefab(ItemData frameData);

  bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp);

  bool GetUnitModInfos(
    ItemData frameData,
    ItemData weaponData,
    out Dictionary<int, Dictionary<Type, float>> modValDic);

  void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank);

  bool GetUnitElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    ref Dictionary<int, float> elementAttrDict);

  bool GetUnitSingleElementFlagAttr(
    ItemData frameData,
    ItemData weaponData,
    int attributeType,
    out float finalNum);

  float GetUnitBaseAttr(ItemData frameData, AttributeType attributeType);

  void GetFrameWithWeaponData(
    ItemData frameData,
    ItemData weaponData,
    out int frameID,
    out int weaponID);

  void GetWeaponMod(ItemData frameData, List<Tuple<ModSht, int>> modList);

  void GetFrameMod(ItemData frameData, List<Tuple<ModSht, int>> modList);

  Dictionary<int, int> GetBattleModBuffs(ItemData frameData, out Dictionary<int, int> modLvDict);

  bool GetWeaponRivenAttr(ItemData weaponData, ref Dictionary<int, (Type, float)> resultDict);

  bool GetFrameRivenAttr(ItemData frameData, ref Dictionary<int, (Type, float)> resultDict);

  Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType);

  FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType);
}
