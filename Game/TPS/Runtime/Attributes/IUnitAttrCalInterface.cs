// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.IUnitAttrCalInterface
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
public interface IUnitAttrCalInterface
{
  float GetUnitFinalOutAttr(
    ItemData frameData,
    AttributeType attriType,
    FriendCampUnitType characterType);

  float GetUnitFinalOutAttr(
    ItemData frameData,
    ItemData weaponData,
    AttributeType attrType,
    out float charaBase,
    out float weaponBase,
    out float frameBase,
    out float modAdd,
    out float modMult,
    FriendCampUnitType characterType);

  Dictionary<int, UnitFinalOutAttrResult> GetUnitFinalOutAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<AttributeType> attrs,
    FriendCampUnitType characterType);

  FrameSuitSht GetUnitSkinPrefab(ItemData frameData, FriendCampUnitType characterType);

  bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int rank,
    out int exp,
    FriendCampUnitType characterType);

  void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponLv,
    out int weaponRank,
    FriendCampUnitType characterType);

  Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType);

  FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType);

  void GetWeaponMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType);

  void GetFrameMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType);

  Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict,
    FriendCampUnitType characterType);
}
