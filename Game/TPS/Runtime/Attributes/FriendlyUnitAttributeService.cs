// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.FriendlyUnitAttributeService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class FriendlyUnitAttributeService : 
  Singleton<FriendlyUnitAttributeService>,
  IUnitAttrCalInterface
{
  private IUnitAttrCalInterface _mUnitAttrCalInterface;

  public IUnitAttrCalInterface UnitAttrCalInterface
  {
    get
    {
      this._mUnitAttrCalInterface = this._mUnitAttrCalInterface ?? (IUnitAttrCalInterface) new CharacterAttrCal();
      return this._mUnitAttrCalInterface;
    }
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameData, FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter)
  {
    return this.UnitAttrCalInterface.GetUnitSkinPrefab(frameData, characterType);
  }

  public float GetUnitFinalOutAttr(
    ItemData frameData,
    AttributeType attriType,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetUnitFinalOutAttr(frameData, attriType, characterType);
  }

  public Dictionary<int, UnitFinalOutAttrResult> GetUnitFinalOutAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<AttributeType> attrs,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetUnitFinalOutAttrs(frameData, weaponData, attrs, characterType);
  }

  public float GetUnitFinalOutAttr(
    ItemData frameItemData,
    ItemData weaponItemData,
    AttributeType attriType,
    out float charaBase,
    out float weaponBase,
    out float frameBase,
    out float modAdd,
    out float modMult,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetUnitFinalOutAttr(frameItemData, weaponItemData, attriType, out charaBase, out weaponBase, out frameBase, out modAdd, out modMult, characterType);
  }

  public ItemData GetFrameDataBySeqID(int seqID)
  {
    return GameEntry.Lua.GetBagItemData(seqID, ItemType.Frame) ?? (ItemData) null;
  }

  public bool GetUnitFrameData(
    ItemData itemData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetUnitFrameData(itemData, out frameShtID, out frameItemID, out frameRank, out frameExp, characterType);
  }

  public void GetUnitWeaponData(
    ItemData frameData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank,
    FriendCampUnitType characterType)
  {
    this.UnitAttrCalInterface.GetUnitWeaponData(frameData, out weaponID, out weaponSeqID, out weaponItemID, out weaponExp, out weaponRank, characterType);
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetUnitAccessoryData(frameData, characterType);
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetCommonAccSht(commonAccessoryType, frameData, characterType);
  }

  public void GetWeaponMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType)
  {
    this.UnitAttrCalInterface.GetWeaponMod(frameData, modList, characterType);
  }

  public void GetFrameMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType)
  {
    this.UnitAttrCalInterface.GetFrameMod(frameData, modList, characterType);
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict,
    FriendCampUnitType characterType)
  {
    return this.UnitAttrCalInterface.GetBattleModBuffs(frameData, out modLvDict, characterType);
  }
}
