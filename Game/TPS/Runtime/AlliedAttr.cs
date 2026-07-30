// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AlliedAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AlliedAttr : BeUnitAttr<AlliedUnit>
{
  private Dictionary<int, UnitFinalOutAttrResult> webAttrDict;

  public override void Initial(BeUnit drone)
  {
    base.Initial(drone);
    this.m_AttrHolder = (AlliedUnit) drone;
    List<AttributeType> attributeTypeList = IPool<AttributeType>.Get();
    foreach (int attr in Enumerable.Range(0, 449))
    {
      if (this.IsGetFromFinalOutAttr((AttributeType) attr))
        attributeTypeList.Add((AttributeType) attr);
    }
    ItemData frameItemData;
    FriendCampUnitType characterType;
    this.GetAttrTargetWithCampType(out frameItemData, out characterType);
    this.webAttrDict = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttrs(frameItemData, (ItemData) null, attributeTypeList, characterType);
    IPool<AttributeType>.Release(attributeTypeList);
    foreach (int attributeType in Enumerable.Range(0, 449))
    {
      int baseAttrValue = this.GetBaseAttrValue(attributeType);
      this.m_BaseAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_ConstAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_BuffAddAttrValue.ValueArray[attributeType] = 0;
      this.m_FinalAttrValue.ValueArray[attributeType] = baseAttrValue;
    }
    Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(frameItemData, out Dictionary<int, int> _, characterType);
    if (battleModBuffs == null || battleModBuffs.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in battleModBuffs)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this.m_AttrHolder, keyValuePair.Key, keyValuePair.Value, originalCreator: (BeUnit) this.m_AttrHolder);
  }

  private void SetInitialElementAttr()
  {
    ElementFlag initialElementFlag = this.m_AttrHolder.AlliedLevelSht.InitialElementFlag;
    if (initialElementFlag == ElementFlag.Null)
      return;
    AttributeType attributeType = ElementFlagUtility.ElementToAttributeType(initialElementFlag);
    if (attributeType == AttributeType.Null)
      return;
    int initialElementDmg = (int) this.m_AttrHolder.AlliedLevelSht.InitialElementDmg;
    this.m_BaseAttrValue.ValueArray[(int) attributeType] = initialElementDmg;
    this.m_ConstAttrValue.ValueArray[(int) attributeType] = initialElementDmg;
    this.m_FinalAttrValue.ValueArray[(int) attributeType] = initialElementDmg;
  }

  private bool IsGetFromFinalOutAttr(AttributeType attr)
  {
    bool fromFinalOutAttr;
    switch (attr)
    {
      case AttributeType.Null:
        fromFinalOutAttr = false;
        break;
      case AttributeType.MaxShd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.EnmRange:
        fromFinalOutAttr = false;
        break;
      case AttributeType.EnmSeek:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Level:
        fromFinalOutAttr = false;
        break;
      case AttributeType.NormalResist:
        fromFinalOutAttr = false;
        break;
      case AttributeType.FieldResist:
        fromFinalOutAttr = false;
        break;
      case AttributeType.ExplosionResist:
        fromFinalOutAttr = false;
        break;
      case AttributeType.BeamResist:
        fromFinalOutAttr = false;
        break;
      case AttributeType.EnmMoveSpd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.EnmSize:
        fromFinalOutAttr = false;
        break;
      case AttributeType.TimeStretch:
        fromFinalOutAttr = false;
        break;
      case AttributeType.MaxTmpShd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.MaxCount:
        fromFinalOutAttr = false;
        break;
      default:
        fromFinalOutAttr = true;
        break;
    }
    return fromFinalOutAttr;
  }

  private void GetAttrTargetWithCampType(
    out ItemData frameItemData,
    out FriendCampUnitType characterType)
  {
    frameItemData = (ItemData) null;
    AlliedLevelSht alliedLevelSht1 = this.m_AttrHolder.AlliedLevelSht;
    int id = alliedLevelSht1 != null ? alliedLevelSht1.ID : 0;
    if (this.m_AttrHolder.AlliedType == CampType.Pet)
    {
      characterType = FriendCampUnitType.Pet;
      frameItemData = (ItemData) Singleton<LevelManager>.instance.levelPetData?.petItemData;
      if (!RoomManagerDemo.IsInRoom || !(this.m_AttrHolder is PetUnit mAttrHolder) || !mAttrHolder.OriginalCreator.IsNetworkedPlayer())
        return;
      PetItemData petItemData = (PetItemData) null;
      Dictionary<PetUnit, PetItemData> unitToPetItemData = Singleton<RoomManagerDemo>.instance.petUnitToPetItemData;
      // ISSUE: explicit non-virtual call
      if (unitToPetItemData != null && (unitToPetItemData.TryGetValue(mAttrHolder, out petItemData)))
        frameItemData = (ItemData) petItemData;
      else
        LogManager.LogError($"联机宠物没有对应的petItemData pet:{mAttrHolder.ExcelID} petDict:{unitToPetItemData?.Count}");
    }
    else
    {
      characterType = this.m_AttrHolder.AlliedType == CampType.Tower ? FriendCampUnitType.Tower : FriendCampUnitType.Allied;
      frameItemData = this.m_AttrHolder.AlliedType == CampType.Tower ? Singleton<LevelManager>.instance.GetTowerItemData(id) : Singleton<LevelManager>.instance.levelServantData?.GetServantByCharacterID(id);
      if (this.m_AttrHolder.AlliedSht.AlliedType == CampType.AfkTower)
        frameItemData = Singleton<LevelManager>.instance.GetTowerUnitItemData(this.m_AttrHolder);
      if (frameItemData != null)
        return;
      ref ItemData local = ref frameItemData;
      ItemData itemData = new ItemData();
      itemData.SeqID = 0;
      AlliedLevelSht alliedLevelSht2 = this.m_AttrHolder.AlliedLevelSht;
      itemData.ItemID = alliedLevelSht2 != null ? alliedLevelSht2.ID : 0;
      local = itemData;
      characterType = FriendCampUnitType.TestAllied;
    }
  }

  public override IBeUnitAttr Copy()
  {
    AlliedAttr alliedAttr = ReferencePool.Acquire<AlliedAttr>();
    alliedAttr.m_AttrHolder = this.m_AttrHolder;
    alliedAttr.BlockAttrDic = this.BlockAttrDic;
    alliedAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    alliedAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    alliedAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    alliedAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    alliedAttr.webAttrDict = this.webAttrDict;
    return (IBeUnitAttr) alliedAttr;
  }

  private float GetWebAttrValue(int attr)
  {
    UnitFinalOutAttrResult finalOutAttrResult;
    return this.webAttrDict != null && this.webAttrDict.TryGetValue(attr, out finalOutAttrResult) ? finalOutAttrResult.finalNum : 0.0f;
  }

  protected override int GetBaseAttrValue(int attributeType)
  {
    switch ((AttributeType) attributeType)
    {
      case AttributeType.Null:
      case AttributeType.NormalResist:
      case AttributeType.FieldResist:
      case AttributeType.ExplosionResist:
      case AttributeType.BeamResist:
      case AttributeType.MaxCount:
        return 0;
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        float baseHp = this.GetWebAttrValue(1);
        if (this.m_AttrHolder.AlliedType == CampType.Servant)
          baseHp = FormulaCalculate.GetServantHp(baseHp, (float) this.m_AttrHolder.AlliedLevel);
        return this.LimitMinValue(attributeType, baseHp);
      case AttributeType.MaxShd:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.AlliedLevelSht.MaxShd);
      case AttributeType.Attack:
        float baseAtk = this.GetWebAttrValue(5) * this.GetWebAttrValue(13);
        if (this.m_AttrHolder.AlliedType == CampType.Servant)
          baseAtk = FormulaCalculate.GetServantAtk(baseAtk, (float) this.m_AttrHolder.AlliedLevel);
        return this.LimitMinValue(attributeType, baseAtk);
      case AttributeType.RunScale:
      case AttributeType.SkillDmg:
      case AttributeType.SkillRange:
      case AttributeType.SkillDuration:
      case AttributeType.SpecialAtk1:
      case AttributeType.SpecialAtk2:
      case AttributeType.SpecialAtk3:
      case AttributeType.SpecialAtk4:
      case AttributeType.DmgIncrease:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.DefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.AlliedLevelSht.DefFix);
      case AttributeType.EnmSeek:
      case AttributeType.EnmMoveSpd:
        return this.LimitMinValue(attributeType, this.GetWebAttrValue(6));
      case AttributeType.Armor:
        float baseDef = this.GetWebAttrValue(20);
        if (this.m_AttrHolder.AlliedType == CampType.Servant)
          baseDef = FormulaCalculate.GetServantDef(baseDef, (float) this.m_AttrHolder.AlliedLevel);
        return this.LimitMinValue(attributeType, baseDef);
      case AttributeType.Level:
        return this.m_AttrHolder.AlliedLevel * 100;
      case AttributeType.CDReduce:
        AlliedSht alliedSht1 = this.m_AttrHolder.AlliedSht;
        if ((alliedSht1 != null ? (alliedSht1.AlliedType == CampType.Tower ? 1 : 0) : 0) == 0)
          return this.LimitMinValue(attributeType, 1f);
        int num1;
        float num2 = (float) (num1 = this.LimitMinValue(attributeType, this.GetWebAttrValue(30))) / 100f;
        float num3 = num1 == 0 ? 1000f : 1f / num2;
        return this.LimitMinValue(attributeType, num3);
      case AttributeType.EnmSize:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.AlliedSht.Size);
      case AttributeType.EnmAttackSpd:
        return this.LimitMinValue(attributeType, 1000f / this.GetWebAttrValue(78));
      case AttributeType.ResurgenceTime:
        return this.LimitMinValue(attributeType, this.GetWebAttrValue(95));
      case AttributeType.TimeStretch:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.Element0DmgResistFix:
      case AttributeType.Element1DmgResistFix:
      case AttributeType.Element2DmgResistFix:
      case AttributeType.Element3DmgResistFix:
      case AttributeType.Element4DmgResistFix:
      case AttributeType.Element5DmgResistFix:
      case AttributeType.Element6DmgResistFix:
      case AttributeType.Element7DmgResistFix:
      case AttributeType.Element8DmgResistFix:
      case AttributeType.Element9DmgResistFix:
      case AttributeType.Element10DmgResistFix:
      case AttributeType.PostCastDelaySpeed:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.ExtraAttachFix:
        AlliedSht alliedSht2 = this.m_AttrHolder.AlliedSht;
        if ((alliedSht2 != null ? (alliedSht2.AlliedType == CampType.CharBuilding ? 1 : 0) : 0) != 0 && this.m_AttrHolder.OriginalCreator != null)
          return this.LimitMinValue(attributeType, this.m_AttrHolder.OriginalCreator.GetAttrValue(AttributeType.ExtraAttachFix, AttributeStateType.Final, false));
        break;
      case AttributeType.DotDuration:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.AlliedLevelSht.DotDuration);
    }
    return this.LimitMinValue(attributeType, this.GetWebAttrValue(attributeType));
  }

  public override void Clear()
  {
    this.webAttrDict?.Clear();
    base.Clear();
  }
}
