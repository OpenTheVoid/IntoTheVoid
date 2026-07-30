// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterAttr : CharaUnitAttr
{
  private Dictionary<int, Dictionary<System.Type, float>> wfModAttrDict;
  private Dictionary<int, Dictionary<System.Type, float>> weaponModAttrDict;
  private Dictionary<int, Dictionary<System.Type, float>> frameModAttrDict;
  public Dictionary<int, float> dynamicModMultDict;
  public Dictionary<int, float> dynamicModAddDict;
  private Dictionary<int, float> weaponBaseAttrDict;
  private Dictionary<int, float> frameAttrDict;
  private Dictionary<int, float> baseOutAttrDict;
  private float[] allElementDmgArray;
  private ElementFlag[] oriElementAttr;
  private float[] oriElementNum;
  private List<(AttributeType, float)> oriElementAttrList;
  private List<(AttributeType, float)> elementAttrByOrder;
  private Dictionary<int, UnitFinalOutAttrResult> webAttrDict;
  private float _minAtkSpd;
  private float _maxAtkSpd;
  protected AttrValues m_FinalOutAttrValue;

  public ElementFlag[] elFlagArray { private set; get; }

  public float[] elDmgArray { private set; get; }

  public float elementConstTotalNum { get; private set; }

  public List<(AttributeType, float)> elementMultDict { get; private set; }

  public List<(AttributeType, float)> dynamicelementMultDict { get; private set; }

  public ElementFlag[] systemElementFlags { get; private set; }

  public float[] systemElementNumbers { get; private set; }

  public ElementFlag[] systemElementFlags_R { get; private set; }

  public float[] systemElementNumbers_R { get; private set; }

  public float GhostCardBonusValue { get; set; }

  public float GhostCardBonusValue_R { get; set; }

  public Dictionary<int, float> weaponModMultDict { get; private set; }

  public Dictionary<int, float> AffectsSkillMultDict { get; private set; }

  public Dictionary<int, Dictionary<int, float>> BuffAffectsSkillMultDict { get; private set; }

  public override void Initial(BeUnit character)
  {
    base.Initial(character);
    this.m_AttrHolder = (CharacterUnit) character;
    this.m_FinalOutAttrValue = ReferencePool.Acquire<AttrValues>();
    this.InitialCalculateAttrs();
  }

  public void InitialCalculateAttrs()
  {
    this.allElementDmgArray = new float[11];
    this.oriElementAttrList = new List<(AttributeType, float)>();
    this.elementAttrByOrder = new List<(AttributeType, float)>();
    this.weaponBaseAttrDict = new Dictionary<int, float>();
    this.frameAttrDict = new Dictionary<int, float>();
    this.baseOutAttrDict = new Dictionary<int, float>();
    this.weaponModAttrDict = new Dictionary<int, Dictionary<System.Type, float>>();
    this.frameModAttrDict = new Dictionary<int, Dictionary<System.Type, float>>();
    this.wfModAttrDict = new Dictionary<int, Dictionary<System.Type, float>>();
    this.dynamicModMultDict = new Dictionary<int, float>();
    this.dynamicModAddDict = new Dictionary<int, float>();
    this.RecalculateModData();
    List<AttributeType> attributeTypeList = IPool<AttributeType>.Get();
    foreach (int attr in Enumerable.Range(0, 449))
    {
      if (this.IsGetFromFinalOutAttr((AttributeType) attr))
        attributeTypeList.Add((AttributeType) attr);
    }
    ItemData itemData;
    ItemData weaponItemData;
    FriendCampUnitType characterType;
    this.GetAttrTargetWithCampType(out itemData, out weaponItemData, out characterType);
    this.webAttrDict = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttrs(itemData, weaponItemData, attributeTypeList, characterType);
    IPool<AttributeType>.Release(attributeTypeList);
    foreach (int attributeType in Enumerable.Range(0, 449))
    {
      int baseAttrValue = this.GetBaseAttrValue(attributeType);
      this.m_BaseAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_ConstAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_FinalOutAttrValue.ValueArray[attributeType] = baseAttrValue;
    }
    foreach (KeyValuePair<int, float> keyValuePair in this.weaponBaseAttrDict)
      this.m_ConstAttrValue.ValueArray[keyValuePair.Key] = this.LimitMinValue(keyValuePair.Key, keyValuePair.Value);
    foreach (KeyValuePair<int, float> keyValuePair in this.frameAttrDict)
      this.m_ConstAttrValue.ValueArray[keyValuePair.Key] = this.LimitMinValue(keyValuePair.Key, keyValuePair.Value);
    this.InitialElementAttrs(weaponItemData);
    this.CalculateWeaponMultMod(weaponItemData);
    this.ResetElementArray();
    this._minAtkSpd = this.m_AttrHolder.weaponSht.MinAtkSpd;
    this._maxAtkSpd = this.m_AttrHolder.weaponSht.MaxAtkSpd;
  }

  public void RecalculateAllAttrs()
  {
    this.RecalculateModData();
    List<AttributeType> attributeTypeList = IPool<AttributeType>.Get();
    foreach (int attr in Enumerable.Range(0, 449))
    {
      if (this.IsGetFromFinalOutAttr((AttributeType) attr))
        attributeTypeList.Add((AttributeType) attr);
    }
    ItemData itemData;
    ItemData weaponItemData;
    FriendCampUnitType characterType;
    this.GetAttrTargetWithCampType(out itemData, out weaponItemData, out characterType);
    Singleton<LevelManager>.instance.levelModData?.ResetCharacterBuffs(this.m_AttrHolder, itemData, characterType);
    Dictionary<int, UnitFinalOutAttrResult> unitFinalOutAttrs = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttrs(itemData, weaponItemData, attributeTypeList, characterType);
    IPool<AttributeType>.Release(attributeTypeList);
    Dictionary<int, float> dict = IDictionaryPool<int, float>.Get();
    foreach (KeyValuePair<int, UnitFinalOutAttrResult> keyValuePair in unitFinalOutAttrs)
    {
      int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(keyValuePair.Key));
      float finalNum = keyValuePair.Value.finalNum;
      float num = this.m_FinalOutAttrValue.ValueArray[keyValuePair.Key].FromPrecision(precisionLevel);
      float f = finalNum - num;
      if ((double) Mathf.Abs(f) > 1.0 / 1000.0)
      {
        dict[keyValuePair.Key] = f;
        this.SetShtBaseAttr(keyValuePair.Key, keyValuePair.Value);
        this.m_FinalOutAttrValue.ValueArray[keyValuePair.Key] = finalNum.ToPrecision(precisionLevel);
      }
    }
    foreach (KeyValuePair<int, float> keyValuePair in dict)
      this.AddValue(keyValuePair.Key, keyValuePair.Value);
    IDictionaryPool<int, float>.Release(dict);
    this.InitialElementAttrs(weaponItemData);
    this.CalculateWeaponMultMod(weaponItemData);
    this.ResetElementArray();
    this._minAtkSpd = this.m_AttrHolder.weaponSht.MinAtkSpd;
    this._maxAtkSpd = this.m_AttrHolder.weaponSht.MaxAtkSpd;
  }

  private void InitialElementAttrs(ItemData weaponData)
  {
    foreach (int attr in Enumerable.Range(0, 449))
    {
      int finalAttr = this.ReCalculateFinalAttr(attr);
      this.m_FinalAttrValue.ValueArray[attr] = finalAttr;
      ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) attr);
      if (element != ElementFlag.Null)
      {
        int index = Util.EnumIntToIndex((int) element);
        int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
        this.allElementDmgArray[index] = finalAttr.FromPrecision(precisionLevel);
      }
    }
    Dictionary<ElementFlag, float> dict = IDictionaryPool<ElementFlag, float>.Get();
    for (int p = 0; p < this.allElementDmgArray.Length; ++p)
    {
      if ((double) this.allElementDmgArray[p] != 0.0)
      {
        ElementFlag key = (ElementFlag) Mathf.Pow(2f, (float) p);
        dict[key] = this.allElementDmgArray[p];
      }
    }
    int count = dict.Count;
    if (count == 0)
    {
      this.oriElementAttr = Array.Empty<ElementFlag>();
      this.oriElementNum = Array.Empty<float>();
    }
    else
    {
      if (this.oriElementAttrList == null)
        this.oriElementAttrList = new List<(AttributeType, float)>(count);
      this.oriElementAttrList.Clear();
      this.oriElementAttr = new ElementFlag[count];
      this.oriElementNum = new float[count];
      int index = 0;
      this.elFlagArray = new ElementFlag[count];
      this.elDmgArray = new float[count];
      foreach (KeyValuePair<ElementFlag, float> keyValuePair in dict)
      {
        this.elFlagArray[index] = keyValuePair.Key;
        this.elDmgArray[index] = keyValuePair.Value;
        this.oriElementAttr[index] = keyValuePair.Key;
        this.oriElementNum[index] = keyValuePair.Value;
        this.oriElementAttrList.Add((ElementFlagUtility.ElementToAttributeType(keyValuePair.Key), keyValuePair.Value));
        ++index;
      }
    }
    IDictionaryPool<ElementFlag, float>.Release(dict);
    this.elementConstTotalNum = ((IEnumerable<float>) this.allElementDmgArray).Sum();
    this.elementMultDict = AttributeCalculateUtility.GetWeaponElementAttr(weaponData).ToList<(AttributeType, float)>();
    this.RecalculateSystemElementAttr();
  }

  private void CalculateWeaponMultMod(ItemData weaponData)
  {
    List<AttributeType> attributeTypeList = IPool<AttributeType>.Get();
    attributeTypeList.Add(AttributeType.Crit);
    attributeTypeList.Add(AttributeType.CritMult);
    attributeTypeList.Add(AttributeType.TriggerRate);
    Dictionary<int, float> resultDict = new Dictionary<int, float>();
    AttributeCalculateUtility.GetWeaponModMultNum(weaponData, attributeTypeList, ref resultDict);
    this.weaponModMultDict = resultDict;
    IPool<AttributeType>.Release(attributeTypeList);
  }

  private bool IsGetFromFinalOutAttr(AttributeType attr)
  {
    bool fromFinalOutAttr;
    switch (attr)
    {
      case AttributeType.Null:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CurHp:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CurShd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CritRateFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Gold:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Level:
        fromFinalOutAttr = false;
        break;
      case AttributeType.WpAtkSpd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.WpAtk:
        fromFinalOutAttr = false;
        break;
      case AttributeType.FocusRadius:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Normal:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Field:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Explosion:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Beam:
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
      case AttributeType.Discount:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CDReduceA:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CDReduceT:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CDReduceR:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CurEnergy:
        fromFinalOutAttr = false;
        break;
      case AttributeType.AttackSpd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.RRange:
        fromFinalOutAttr = false;
        break;
      case AttributeType.RDuration:
        fromFinalOutAttr = false;
        break;
      case AttributeType.RDmg:
        fromFinalOutAttr = false;
        break;
      case AttributeType.ARange:
        fromFinalOutAttr = false;
        break;
      case AttributeType.ADuration:
        fromFinalOutAttr = false;
        break;
      case AttributeType.ADmg:
        fromFinalOutAttr = false;
        break;
      case AttributeType.QRange:
        fromFinalOutAttr = false;
        break;
      case AttributeType.QDuration:
        fromFinalOutAttr = false;
        break;
      case AttributeType.QDmg:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CollisionSize:
        fromFinalOutAttr = false;
        break;
      case AttributeType.TimeStretch:
        fromFinalOutAttr = false;
        break;
      case AttributeType.CurAmmo:
        fromFinalOutAttr = false;
        break;
      case AttributeType.RelicRateFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.SkillDmg:
        fromFinalOutAttr = false;
        break;
      case AttributeType.SkillRange:
        fromFinalOutAttr = false;
        break;
      case AttributeType.SkillDuration:
        fromFinalOutAttr = false;
        break;
      case AttributeType.BaseAttackSpd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Element1DmgFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Element2DmgFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Element3DmgFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Element4DmgFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.Element5DmgFix:
        fromFinalOutAttr = false;
        break;
      case AttributeType.OutsideMoveSpd:
        fromFinalOutAttr = false;
        break;
      case AttributeType.ExpRate:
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

  public override IBeUnitAttr Copy()
  {
    CharacterAttr characterAttr = ReferencePool.Acquire<CharacterAttr>();
    characterAttr.m_AttrHolder = this.m_AttrHolder;
    characterAttr.BlockAttrDic = this.BlockAttrDic;
    characterAttr.wfModAttrDict = this.wfModAttrDict;
    characterAttr.dynamicModMultDict = this.dynamicModMultDict;
    characterAttr.dynamicModAddDict = this.dynamicModAddDict;
    characterAttr.weaponBaseAttrDict = this.weaponBaseAttrDict;
    characterAttr.frameAttrDict = this.frameAttrDict;
    characterAttr.baseOutAttrDict = this.baseOutAttrDict;
    characterAttr.webAttrDict = this.webAttrDict;
    characterAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    characterAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    characterAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    characterAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) characterAttr;
  }

  private float GetWebAttrValue(int attr)
  {
    UnitFinalOutAttrResult data;
    if (this.webAttrDict == null || !this.webAttrDict.TryGetValue(attr, out data))
      return 0.0f;
    this.SetShtBaseAttr(attr, data);
    return data.finalNum;
  }

  private void SetShtBaseAttr(int attrType, UnitFinalOutAttrResult data)
  {
    this.baseOutAttrDict[attrType] = data.charaBase;
    if ((double) data.frameBase != 0.0)
      this.frameAttrDict[attrType] = data.frameBase;
    else if (this.frameAttrDict.ContainsKey(attrType))
      this.frameAttrDict.Remove(attrType);
    if ((double) data.weaponBase != 0.0)
    {
      this.weaponBaseAttrDict[attrType] = data.weaponBase;
    }
    else
    {
      if (!this.weaponBaseAttrDict.ContainsKey(attrType))
        return;
      this.weaponBaseAttrDict.Remove(attrType);
    }
  }

  private void GetAttrTargetWithCampType(
    out ItemData itemData,
    out ItemData weaponItemData,
    out FriendCampUnitType characterType)
  {
    weaponItemData = (ItemData) null;
    if (this.m_AttrHolder.WeaponIndex > 0)
      weaponItemData = GameEntry.Lua.GetBagItemData(this.m_AttrHolder.WeaponIndex, ItemType.Weapon);
    if (weaponItemData == null)
      weaponItemData = new ItemData()
      {
        SeqID = 0,
        ItemID = this.m_AttrHolder.WeaponItemID,
        Rank = this.m_AttrHolder.WeaponRank
      };
    this.GetTargetIDWithCampType(out itemData, out characterType);
  }

  public void GetTargetIDWithCampType(out ItemData itemData, out FriendCampUnitType characterType)
  {
    characterType = FriendCampUnitType.Null;
    itemData = (ItemData) null;
    if (this.m_AttrHolder is TempCharacterUnit)
    {
      characterType = FriendCampUnitType.TempCharacter;
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_AttrHolder);
    }
    else if (this.m_AttrHolder is TempMechaUnit)
    {
      characterType = FriendCampUnitType.TempMechaCharacter;
      Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
    }
    else if (this.m_AttrHolder.AttrCharaID == Singleton<TeamManager>.instance.MechaID)
    {
      characterType = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle ? FriendCampUnitType.TestMechaCharacter : FriendCampUnitType.MechaCharacter;
      Singleton<LevelManager>.instance.levelMechaData?.GetMechaData(out itemData);
    }
    else if (this.m_AttrHolder.IsNetworkedMecha())
    {
      characterType = FriendCampUnitType.MechaCharacter;
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_AttrHolder);
    }
    else if (this.m_AttrHolder.IsNetworkedPlayer())
    {
      characterType = FriendCampUnitType.NetworkedPlayer;
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_AttrHolder);
    }
    else
    {
      characterType = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle ? FriendCampUnitType.TestCharacter : FriendCampUnitType.NormalCharacter;
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_AttrHolder);
    }
  }

  protected override bool GetSpecialAttrValue(int attr, AttributeStateType type, out float value)
  {
    value = 0.0f;
    switch ((AttributeType) attr)
    {
      case AttributeType.AtkSpd:
      case AttributeType.AttackSpd:
        if (type != AttributeStateType.Final)
          return false;
        int precisionLevel1 = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
        float x = this.GetRawValue(30, AttributeStateType.Final).FromPrecision(precisionLevel1);
        if ((double) this._minAtkSpd > 0.0 && (double) this._maxAtkSpd > 0.0)
          x = math.clamp(x, this._minAtkSpd, this._maxAtkSpd);
        value = 1000f / x;
        return true;
      case AttributeType.Penetration:
        if (type != AttributeStateType.Final)
          return false;
        float modValue = this.GetModValue(attr);
        float weaponBaseOut;
        this.weaponBaseAttrDict.TryGetValue(attr, out weaponBaseOut);
        float frameOut;
        this.frameAttrDict.TryGetValue(attr, out frameOut);
        float baseOut;
        this.baseOutAttrDict.TryGetValue(attr, out baseOut);
        value = FormulaCalculate.GetPenetration(baseOut, weaponBaseOut, frameOut, modValue);
        return true;
      case AttributeType.ChargeTime:
        UnitFinalOutAttrResult finalOutAttrResult;
        if (this.webAttrDict == null || !this.webAttrDict.TryGetValue(attr, out finalOutAttrResult) || type != AttributeStateType.Final)
          return false;
        float num1 = (float) this.GetRawValue(30, AttributeStateType.BuffAdd) / (float) this.GetRawValue(30, AttributeStateType.Const);
        float num2 = (float) ((double) finalOutAttrResult.finalNumExceptOther * 1.0 / (1.0 + (double) finalOutAttrResult.otherModMult + (double) num1));
        int precisionLevel2 = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(156));
        value = num2.ToPrecision(precisionLevel2).FromPrecision(precisionLevel2);
        return true;
      case AttributeType.TriggerRate:
        if (type != AttributeStateType.Final)
          return false;
        int attributeValueType1 = (int) BeUnitAttrExFunc.GetAttributeValueType(267);
        AttributeValueType attributeValueType2 = BeUnitAttrExFunc.GetAttributeValueType(121);
        int precisionLevel3 = BeUnitAttrExFunc.GetPrecisionLevel((AttributeValueType) attributeValueType1);
        int precisionLevel4 = BeUnitAttrExFunc.GetPrecisionLevel(attributeValueType2);
        float num3 = this.GetRawValue(267, AttributeStateType.Final).FromPrecision(precisionLevel3);
        float num4 = this.GetRawValue(121, AttributeStateType.Final).FromPrecision(precisionLevel4);
        value = num3 * (1f + num4);
        return true;
      case AttributeType.RealWeaponDmg:
        if (type != AttributeStateType.Final)
          return false;
        int precisionLevel5 = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(387));
        float num5 = this.GetRawValue(387, AttributeStateType.Final).FromPrecision(precisionLevel5);
        if ((double) num5 <= 0.0)
          num5 = 1f;
        value = this.m_AttrHolder.weaponElementFlagDmg * num5;
        return true;
      case AttributeType.ElementWeaponDmgShow:
        ref float local = ref value;
        float[] elDmgArray = this.elDmgArray;
        double num6 = elDmgArray != null ? (double) ((IEnumerable<float>) elDmgArray).Sum() : 0.0;
        local = (float) num6;
        return true;
      default:
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) attr);
        if (element == ElementFlag.Null || type != AttributeStateType.Final)
          return false;
        int index = Util.EnumIntToIndex((int) element);
        value = this.allElementDmgArray[index];
        return true;
    }
  }

  public void GetElementAttrExceptBlock(out ElementFlag[] flags, out float[] elementNums)
  {
    flags = (ElementFlag[]) null;
    elementNums = (float[]) null;
    if (LinqExtensions.IsNullOrEmpty<ElementFlag>((IList<ElementFlag>) this.elFlagArray))
      return;
    if (!Array.Exists<ElementFlag>(this.elFlagArray, (Predicate<ElementFlag>) (flag => this.ExistBlockAttr((int) ElementFlagUtility.ElementToAttributeType(flag), AttributeStateType.Final))))
    {
      flags = this.elFlagArray;
      elementNums = this.elDmgArray;
    }
    else
    {
      List<ElementFlag> list1 = IPool<ElementFlag>.Get();
      List<float> list2 = IPool<float>.Get();
      try
      {
        for (int index = 0; index < this.elFlagArray.Length; ++index)
        {
          ElementFlag elFlag = this.elFlagArray[index];
          if (!this.ExistBlockAttr((int) ElementFlagUtility.ElementToAttributeType(elFlag), AttributeStateType.Final))
          {
            list1.Add(elFlag);
            list2.Add(this.elDmgArray[index]);
          }
        }
        if (list1.Count <= 0)
          return;
        flags = list1.ToArray();
        elementNums = list2.ToArray();
      }
      finally
      {
        IPool<ElementFlag>.Release(list1);
        IPool<float>.Release(list2);
      }
    }
  }

  public void ExceptBlockElement(ref ElementFlag[] flags, ref float[] elementNums)
  {
    if (!Array.Exists<ElementFlag>(this.elFlagArray, (Predicate<ElementFlag>) (flag => this.ExistBlockAttr((int) ElementFlagUtility.ElementToAttributeType(flag), AttributeStateType.Final))))
      return;
    List<ElementFlag> list1 = IPool<ElementFlag>.Get();
    List<float> list2 = IPool<float>.Get();
    try
    {
      for (int index = 0; index < flags.Length; ++index)
      {
        ElementFlag elementFlag = flags[index];
        if (!this.ExistBlockAttr((int) ElementFlagUtility.ElementToAttributeType(elementFlag), AttributeStateType.Final))
        {
          list1.Add(elementFlag);
          list2.Add(elementNums[index]);
        }
      }
      if (list1.Count <= 0)
        return;
      flags = list1.ToArray();
      elementNums = list2.ToArray();
    }
    finally
    {
      IPool<ElementFlag>.Release(list1);
      IPool<float>.Release(list2);
    }
  }

  private float GetModValue(int attrType)
  {
    UnitFinalOutAttrResult finalOutAttrResult;
    return this.webAttrDict.TryGetValue(attrType, out finalOutAttrResult) ? finalOutAttrResult.modAdd + finalOutAttrResult.modMult : 0.0f;
  }

  protected bool NeedRelateMaxAttr(int attr)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.CurEnergy:
        return false;
      case AttributeType.MaxAmmo:
        return false;
      default:
        return true;
    }
  }

  protected override int GetBaseAttrValue(int attr)
  {
    if (this.NeedRelateMaxAttr(attr))
    {
      int relatedMaxAttr = (int) BeUnitAttrExFunc.GetRelatedMaxAttr(attr);
      attr = relatedMaxAttr == 0 ? attr : relatedMaxAttr;
    }
    return this.GetDefaultAttrValue(attr);
  }

  private int GetDefaultAttrValue(int attr)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.Null:
      case AttributeType.CritRateFix:
      case AttributeType.FocusRadius:
      case AttributeType.CDReduceA:
      case AttributeType.CDReduceT:
      case AttributeType.CDReduceR:
      case AttributeType.MaxCount:
        return 0;
      case AttributeType.CurHp:
        return this.LimitMinValue(attr, this.GetWebAttrValue(1));
      case AttributeType.Gold:
        return this.LimitMinValue(attr, 0.0f);
      case AttributeType.Level:
      case AttributeType.AttackSpd:
      case AttributeType.CollisionSize:
      case AttributeType.TimeStretch:
      case AttributeType.RelicRateFix:
      case AttributeType.ExpRate:
        return this.LimitMinValue(attr, 1f);
      case AttributeType.WpAtkSpd:
        return this.LimitMinValue(attr, 0.0f);
      case AttributeType.WpAtk:
        return this.LimitMinValue(attr, 0.0f);
      case AttributeType.Discount:
      case AttributeType.GravityCorrectionFix:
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
      case AttributeType.InsideWEFDmgFix:
      case AttributeType.SpellRigidity:
        return this.LimitMinValue(attr, 1f);
      case AttributeType.CurEnergy:
        return this.LimitMinValue(attr, this.m_AttrHolder.frameSht.CurEnergy);
      case AttributeType.RRange:
      case AttributeType.RDuration:
      case AttributeType.RDmg:
      case AttributeType.ARange:
      case AttributeType.ADuration:
      case AttributeType.ADmg:
      case AttributeType.QRange:
      case AttributeType.QDuration:
      case AttributeType.QDmg:
        return this.GetSkillRawValue(attr);
      case AttributeType.SkillDmg:
        return this.LimitMinValue(attr, 1f);
      case AttributeType.SkillRange:
        return this.LimitMinValue(attr, 1f);
      case AttributeType.SkillDuration:
        return this.LimitMinValue(attr, 1f);
      case AttributeType.BaseAttackSpd:
        return this.m_AttrHolder.characterSht.AtkSpd.Hundred();
      case AttributeType.OutsideMoveSpd:
        return this.LimitMinValue(attr, this.m_AttrHolder.characterSht.OutsideMoveSpd);
      default:
        return this.LimitMinValue(attr, this.GetWebAttrValue(attr));
    }
  }

  protected override int GetSkillRawValue(int attr)
  {
    switch (attr)
    {
      case 112 /*0x70*/:
        return this.GetSkillValue(SkillIndex.Skill_R, SkillAttr.AttrType.Range);
      case 113:
        return this.GetSkillValue(SkillIndex.Skill_R, SkillAttr.AttrType.Duration);
      case 114:
        return this.GetSkillValue(SkillIndex.Skill_R, SkillAttr.AttrType.Dmg);
      case 115:
        return this.GetSkillValue(SkillIndex.Skill_A1, SkillAttr.AttrType.Range);
      case 116:
        return this.GetSkillValue(SkillIndex.Skill_A1, SkillAttr.AttrType.Duration);
      case 117:
        return this.GetSkillValue(SkillIndex.Skill_A1, SkillAttr.AttrType.Dmg);
      default:
        return 0;
    }
  }

  private int GetSkillValue(SkillIndex index, SkillAttr.AttrType skillAttrType)
  {
    int skillId = this.m_AttrHolder.GetSkillID(index);
    if (skillId == 0)
      return 0;
    AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillId);
    if (allSkillSht == null)
      return 0;
    switch (skillAttrType)
    {
      case SkillAttr.AttrType.Range:
        return allSkillSht.Range.Hundred();
      case SkillAttr.AttrType.Duration:
        return allSkillSht.Duration.Hundred();
      case SkillAttr.AttrType.Dmg:
        return allSkillSht.Dmg.Hundred();
      case SkillAttr.AttrType.IntervalTime:
        return allSkillSht.IntervalTime.Hundred();
      default:
        return 0;
    }
  }

  public override void RecalculateModData()
  {
    this.wfModAttrDict.Clear();
    this.dynamicModMultDict.Clear();
    this.dynamicModAddDict.Clear();
    this.weaponModAttrDict.Clear();
    this.frameModAttrDict.Clear();
    AttributeCalculateUtility.GetModAttrExceptElement(this.m_AttrHolder.allMods, ref this.wfModAttrDict);
    AttributeCalculateUtility.GetModAttrExceptElement(this.m_AttrHolder.weaponMods, ref this.weaponModAttrDict);
    AttributeCalculateUtility.GetModAttrExceptElement(this.m_AttrHolder.frameMods, ref this.frameModAttrDict);
  }

  public override float GetWpElementBuffMultVal()
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (AttributeType attr in ElementFlagUtility.GetAllElementAttrType())
    {
      num1 += this.GetValue((int) attr, AttributeStateType.Base, false);
      num2 += this.GetValue((int) attr, AttributeStateType.BuffAdd, false);
    }
    float num3 = num1;
    return (double) num3 == 0.0 ? num2 : num2 / num3;
  }

  public float GetWeaponModMultNum(AttributeType attributeType)
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    this.weaponModMultDict?.TryGetValue((int) attributeType, out num1);
    this.AffectsSkillMultDict?.TryGetValue((int) attributeType, out num2);
    return 1f + num2 + num1;
  }

  public float GetFrameModMultNum(AttributeType attributeType)
  {
    float num1 = 0.0f;
    Dictionary<int, Dictionary<System.Type, float>> frameModAttrDict = this.frameModAttrDict;
    if (frameModAttrDict != null && frameModAttrDict.Count > 0)
    {
      Dictionary<System.Type, float> dictionary;
      this.frameModAttrDict.TryGetValue((int) attributeType, out dictionary);
      dictionary?.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num1);
    }
    float num2 = this.GetValue((int) attributeType, AttributeStateType.Const, false);
    return (float) (1.0 + (double) this.GetValue((int) attributeType, AttributeStateType.BuffAdd, false) / ((double) num2 == 0.0 ? 1.0 : (double) num2)) + num1;
  }

  public void UpdateBuffEffect(int buffId, int attrType, float newValue)
  {
    if (this.BuffAffectsSkillMultDict == null)
    {
      Dictionary<int, Dictionary<int, float>> dictionary;
      this.BuffAffectsSkillMultDict = dictionary = new Dictionary<int, Dictionary<int, float>>();
    }
    Dictionary<int, float> dictionary1;
    if (this.BuffAffectsSkillMultDict.TryGetValue(buffId, out dictionary1) && dictionary1 != null)
    {
      float num;
      if (dictionary1.TryGetValue(attrType, out num))
      {
        float change = newValue - num;
        if ((double) change == 0.0)
          return;
        this.UpdateTotalEffect(attrType, change);
        dictionary1[attrType] = newValue;
      }
      else
      {
        dictionary1.Add(attrType, newValue);
        this.UpdateTotalEffect(attrType, newValue);
      }
    }
    else
    {
      Dictionary<int, float> dictionary2 = new Dictionary<int, float>()
      {
        {
          attrType,
          newValue
        }
      };
      this.BuffAffectsSkillMultDict[buffId] = dictionary2;
      this.UpdateTotalEffect(attrType, newValue);
    }
  }

  private void UpdateTotalEffect(int attrType, float change)
  {
    if (this.AffectsSkillMultDict == null)
    {
      Dictionary<int, float> dictionary;
      this.AffectsSkillMultDict = dictionary = new Dictionary<int, float>();
    }
    if (this.AffectsSkillMultDict.ContainsKey(attrType))
      this.AffectsSkillMultDict[attrType] += change;
    else
      this.AffectsSkillMultDict[attrType] = change;
  }

  public void RemoveBuffEffect(int buffId)
  {
    if (this.BuffAffectsSkillMultDict == null)
    {
      Dictionary<int, Dictionary<int, float>> dictionary;
      this.BuffAffectsSkillMultDict = dictionary = new Dictionary<int, Dictionary<int, float>>();
    }
    Dictionary<int, float> dictionary1;
    if (!this.BuffAffectsSkillMultDict.TryGetValue(buffId, out dictionary1) || dictionary1 == null)
      return;
    foreach (KeyValuePair<int, float> keyValuePair in dictionary1)
      this.UpdateTotalEffect(keyValuePair.Key, -keyValuePair.Value);
    this.BuffAffectsSkillMultDict.Remove(buffId);
  }

  public override bool RecalculateWeaponAttr(WeaponSht weaponSht, int weaponLv)
  {
    if (weaponSht == null || weaponLv < 1)
      return false;
    this._minAtkSpd = weaponSht.MinAtkSpd;
    this._maxAtkSpd = weaponSht.MaxAtkSpd;
    this.m_ConstAttrValue.ValueArray[211] = this.GetValue(211, AttributeStateType.Base, false).Hundred();
    this.m_ConstAttrValue.ValueArray[153] = this.GetValue(153, AttributeStateType.Base, false).Hundred();
    for (int index = 1; index < 449; ++index)
    {
      float attrNum;
      if (index != 211 && index != 153 && AttributeCalculateUtility.GetWeaponBaseAttr(weaponSht.ID, (AttributeType) index, out attrNum))
      {
        float num;
        this.weaponBaseAttrDict.TryGetValue(index, out num);
        if ((double) Mathf.Abs(attrNum - num) >= 0.0099999997764825821)
        {
          this.weaponBaseAttrDict[index] = attrNum;
          this.m_ConstAttrValue.ValueArray[index] = this.LimitMinValue(index, attrNum);
          this.AddValue(index, attrNum - num);
          this.m_ConstAttrValue.ValueArray[index] = this.GetValue(index, AttributeStateType.Base, false).Hundred();
        }
      }
    }
    ItemData itemData;
    FriendCampUnitType characterType;
    this.GetTargetIDWithCampType(out itemData, out characterType);
    ItemData weaponItemData = new ItemData()
    {
      SeqID = 0,
      ItemID = this.m_AttrHolder.WeaponItemID,
      Rank = 1
    };
    this.RecalculateElementAttr(characterType, itemData, weaponItemData);
    this.ResetElementArray();
    return true;
  }

  private void RecalculateElementAttr(
    FriendCampUnitType characterType,
    ItemData itemData,
    ItemData weaponItemData)
  {
    float num1 = 0.0f;
    foreach (int num2 in Enumerable.Range(0, 449))
    {
      if (ElementFlagUtility.AttributeTypeToElement((AttributeType) num2) != ElementFlag.Null)
      {
        float unitFinalOutAttr = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(itemData, weaponItemData, (AttributeType) num2, out float _, out float _, out float _, out float _, out float _, characterType);
        num1 += unitFinalOutAttr;
        this.SetValue(num2, unitFinalOutAttr);
      }
    }
    this.elementConstTotalNum = num1;
    this.elementMultDict = AttributeCalculateUtility.GetWeaponElementAttr(weaponItemData).ToList<(AttributeType, float)>();
    this.InitialElementAttrs(weaponItemData);
  }

  public void RecalculateSystemElementAttr()
  {
    float wepfix = this.GetValue(13, AttributeStateType.Final, false) * this.GetValue(387, AttributeStateType.Final, false);
    this.ResetRangeSystemElement(wepfix);
    this.ResetChargeSystemElement(wepfix);
  }

  private void ResetRangeSystemElement(float wepfix)
  {
    ElementFlag[] elementFlags;
    float[] elementNums;
    this.ResetSystemElementCore(wepfix, this.GhostCardBonusValue_R, true, out elementFlags, out elementNums);
    if (elementFlags == null || elementNums == null)
      return;
    this.systemElementFlags_R = elementFlags;
    this.systemElementNumbers_R = elementNums;
  }

  private void ResetChargeSystemElement(float wepfix)
  {
    ElementFlag[] elementFlags;
    float[] elementNums;
    this.ResetSystemElementCore(wepfix, this.GhostCardBonusValue, false, out elementFlags, out elementNums);
    if (elementFlags == null || elementNums == null)
      return;
    this.systemElementFlags = elementFlags;
    this.systemElementNumbers = elementNums;
  }

  private bool ResetSystemElementCore(
    float wepfix,
    float ghostCardValue,
    bool isMultCal,
    out ElementFlag[] elementFlags,
    out float[] elementNums)
  {
    elementFlags = (ElementFlag[]) null;
    elementNums = (float[]) null;
    Dictionary<int, float> resultDict = IDictionaryPool<int, float>.Get();
    List<(AttributeType, float)> mergedElementList = IPool<(AttributeType, float)>.Get();
    List<(AttributeType, float)> tempBuffList = IPool<(AttributeType, float)>.Get();
    try
    {
      mergedElementList.Clear();
      tempBuffList.Clear();
      this.CopyElementAttributes(this.elementMultDict, mergedElementList);
      if (this.dynamicelementMultDict != null && this.dynamicelementMultDict.Count > 0)
        this.MergeElementAttributes(mergedElementList, this.dynamicelementMultDict);
      if ((double) ghostCardValue > 0.0)
        tempBuffList.Add((AttributeType.WPElement0Dmg, ghostCardValue));
      ElementFlagUtility.CalculateSystemAttributeCombine(this.m_AttrHolder.weaponSht.ID, mergedElementList, wepfix, ref resultDict, isMultCal, out elementFlags, out elementNums, false, tempBuffList);
      return elementFlags != null && elementNums != null && elementFlags.Length == elementNums.Length;
    }
    catch (Exception ex)
    {
      LogManager.LogError("[ResetSystemElementCore]Error => " + ex.Message);
      return false;
    }
    finally
    {
      this.SafeRelease<Dictionary<int, float>>(resultDict, (Action) (() => IDictionaryPool<int, float>.Release(resultDict)));
      this.SafeRelease<List<(AttributeType, float)>>(mergedElementList, (Action) (() => IPool<(AttributeType, float)>.Release(mergedElementList)));
      this.SafeRelease<List<(AttributeType, float)>>(tempBuffList, (Action) (() => IPool<(AttributeType, float)>.Release(tempBuffList)));
    }
  }

  private void CopyElementAttributes(
    List<(AttributeType, float)> source,
    List<(AttributeType, float)> target)
  {
    if (source == null)
      return;
    target.Capacity = Math.Max(target.Capacity, source.Count);
    for (int index = 0; index < source.Count; ++index)
      target.Add(source[index]);
  }

  private void MergeElementAttributes(
    List<(AttributeType, float)> baseList,
    List<(AttributeType, float)> additionalList)
  {
    if (additionalList == null)
      return;
    for (int index1 = 0; index1 < additionalList.Count; ++index1)
    {
      (AttributeType attributeType, float num) = additionalList[index1];
      bool flag = false;
      for (int index2 = 0; index2 < baseList.Count; ++index2)
      {
        if (baseList[index2].Item1 == attributeType)
        {
          baseList[index2] = (attributeType, baseList[index2].Item2 + num);
          flag = true;
          break;
        }
      }
      if (!flag)
        baseList.Add((attributeType, num));
    }
  }

  private void SafeRelease<T>(T resource, Action releaseAction) where T : class
  {
    if ((object) resource == null)
      return;
    try
    {
      releaseAction();
    }
    catch (Exception ex)
    {
      LogManager.LogError("释放资源时发生错误: " + ex.Message);
    }
  }

  public override bool RecalculateFrameAttr(FrameSht frameSht)
  {
    if (frameSht == null)
      return false;
    for (int index = 1; index < 449; ++index)
    {
      float frameBase;
      if (AttributeCalculateUtility.GetFrameShtAttr(frameSht.ID, (AttributeType) index, out frameBase))
      {
        float num;
        this.frameAttrDict.TryGetValue(index, out num);
        if ((double) Mathf.Abs(frameBase - num) >= 0.0099999997764825821)
        {
          this.frameAttrDict[index] = frameBase;
          this.m_ConstAttrValue.ValueArray[index] = this.LimitMinValue(index, frameBase);
          this.AddValue(index, frameBase - num);
        }
      }
    }
    return true;
  }

  private void RecalculateElementAttrs()
  {
    Dictionary<int, float> modValDic = IDictionaryPool<int, float>.Get();
    List<(AttributeType, float)> list = IPool<(AttributeType, float)>.Get();
    this.MergeAndCopyElementAttr(ref list);
    ElementFlagUtility.FightElementAttrCombine(this.oriElementAttr, this.oriElementNum, list, ref modValDic);
    Array.Fill<float>(this.allElementDmgArray, 0.0f);
    foreach (KeyValuePair<int, float> keyValuePair in modValDic)
    {
      ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) keyValuePair.Key);
      if (element != ElementFlag.Null)
        this.allElementDmgArray[Util.EnumIntToIndex((int) element)] = keyValuePair.Value;
    }
    IPool<(AttributeType, float)>.Release(list);
    IDictionaryPool<int, float>.Release(modValDic);
    this.ResetElementArray();
  }

  private void MergeAndCopyElementAttr(ref List<(AttributeType, float)> list)
  {
    if (this.elementAttrByOrder.Count <= 0)
      return;
    Dictionary<AttributeType, float> dict = IDictionaryPool<AttributeType, float>.Get();
    foreach ((AttributeType key, float num) in this.elementAttrByOrder)
    {
      if (!dict.TryAdd(key, num))
        dict[key] += num;
    }
    if (list == null)
      list = new List<(AttributeType, float)>(dict.Count);
    foreach (KeyValuePair<AttributeType, float> keyValuePair in dict)
    {
      if ((double) keyValuePair.Value != 0.0)
        list.Add((keyValuePair.Key, keyValuePair.Value));
    }
    IDictionaryPool<AttributeType, float>.Release(dict);
  }

  protected override void ExecuteAttrValueChangeEvent(int attr, int newValue, int oldValue)
  {
    try
    {
      if (attr == 13)
      {
        this.ResetElementArray();
        this.RecalculateSystemElementAttr();
      }
      else
      {
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) attr);
        if (element != ElementFlag.Null)
        {
          float finalValue;
          float changeValue = this.GetChangeValue(attr, newValue, oldValue, out finalValue);
          this.elementAttrByOrder.Add(((AttributeType) attr, changeValue));
          ElementFlag compositeFlag;
          int combineIndex;
          if (ElementFlagUtility.IsCompositeElement(element) || !ElementFlagUtility.GetCompositeElementIndex(this.elementAttrByOrder, element, out compositeFlag, out combineIndex) && !ElementFlagUtility.GetCompositeElementIndex(this.oriElementAttrList, element, out compositeFlag, out combineIndex))
          {
            this.allElementDmgArray[Util.EnumIntToIndex((int) element)] = finalValue;
            this.ResetElementArray();
          }
          else
            this.RecalculateElementAttrs();
          this.RecalculateSystemElementAttr();
        }
      }
      base.ExecuteAttrValueChangeEvent(attr, newValue, oldValue);
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message + ex.StackTrace);
    }
  }

  protected override void AddRawValue(int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.Gold:
      case AttributeType.RevivalT1:
      case AttributeType.RevivalT2:
      case AttributeType.RevivalT3:
      case AttributeType.GoldFix:
        int precisionLevel1 = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
        this.AddTeamRawValue(attr, (int) rawValue.FromPrecision(precisionLevel1), type);
        return;
      case AttributeType.CurEnergy:
        if (rawValue > 0)
        {
          LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
          float EnergyFix = levelSht != null ? levelSht.EnergyFix : 1f;
          int precisionLevel2 = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
          rawValue = FormulaCalculate.GetEnergyGainAct(rawValue.FromPrecision(precisionLevel2), this.GetValue(272, AttributeStateType.Final, false), EnergyFix).ToPrecision(precisionLevel2);
          break;
        }
        break;
    }
    if (this.DeadCheck(attr, (float) rawValue))
      return;
    base.AddRawValue(attr, rawValue, type);
  }

  private bool DeadCheck(int attr, float rawValue)
  {
    return this.m_AttrHolder.IsDead && attr == 74 && (double) rawValue > 0.0;
  }

  public void AddDynamicModAttr(Dictionary<int, (System.Type, float, string)> modDict)
  {
    if (modDict == null || modDict.Count <= 0)
      return;
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modDict)
    {
      float num1 = keyValuePair.Value.Item2;
      float num2 = num1;
      if (keyValuePair.Value.Item1 == typeof (ValueDesData.ModValueMultFormulate))
      {
        num2 = (!ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key) ? this.GetValue(keyValuePair.Key, AttributeStateType.Const, false) : this.elementConstTotalNum) * keyValuePair.Value.Item2;
        float num3;
        this.dynamicModMultDict.TryGetValue(keyValuePair.Key, out num3);
        this.dynamicModMultDict[keyValuePair.Key] = num3 + num1;
      }
      else
      {
        float num4;
        this.dynamicModAddDict.TryGetValue(keyValuePair.Key, out num4);
        this.dynamicModAddDict[keyValuePair.Key] = num4 + num1;
      }
      this.AddValue(keyValuePair.Key, num2);
    }
    this.dynamicelementMultDict = this.updateDynamicModAttr();
  }

  private List<(AttributeType, float)> updateDynamicModAttr()
  {
    List<(AttributeType, float)> valueTupleList = new List<(AttributeType, float)>();
    foreach (KeyValuePair<int, float> keyValuePair in this.dynamicModMultDict)
    {
      if (ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key))
      {
        AttributeType key = (AttributeType) keyValuePair.Key;
        valueTupleList.Add((key, keyValuePair.Value));
      }
    }
    return valueTupleList;
  }

  public void RemoveDynamicModAttr(Dictionary<int, (System.Type, float, string)> modDict)
  {
    if (modDict == null || modDict.Count <= 0)
      return;
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modDict)
    {
      float num1 = keyValuePair.Value.Item2;
      float num2 = num1;
      if (keyValuePair.Value.Item1 == typeof (ValueDesData.ModValueMultFormulate))
      {
        float num3;
        if (this.dynamicModMultDict.TryGetValue(keyValuePair.Key, out num3))
        {
          float num4 = num3 - num1;
          if ((double) Math.Abs(num4) < 1.4012984643248171E-45)
            this.dynamicModMultDict.Remove(keyValuePair.Key);
          else
            this.dynamicModMultDict[keyValuePair.Key] = num4;
          num2 = (!ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key) ? this.GetValue(keyValuePair.Key, AttributeStateType.Const, false) : this.elementConstTotalNum) * num1;
        }
      }
      else
      {
        float num5;
        if (this.dynamicModAddDict.TryGetValue(keyValuePair.Key, out num5))
        {
          float num6 = num5 - num1;
          if ((double) Math.Abs(num6) < 1.4012984643248171E-45)
            this.dynamicModAddDict.Remove(keyValuePair.Key);
          else
            this.dynamicModAddDict[keyValuePair.Key] = num6;
        }
      }
      this.dynamicelementMultDict = this.updateDynamicModAttr();
      this.AddValue(keyValuePair.Key, -num2);
    }
  }

  private void SetAttrWhileModAttrChange(int attributeType, float modNum, bool isMult)
  {
    if (attributeType != 30 || !isMult)
      return;
    float num = this.GetValue(156, AttributeStateType.Const, false);
    this.AddValue(156, num * modNum - num);
  }

  public override void Clear()
  {
    base.Clear();
    this.m_FinalOutAttrValue?.Clear();
    this.wfModAttrDict?.Clear();
    this.dynamicModMultDict?.Clear();
    this.dynamicModAddDict?.Clear();
    this.weaponModAttrDict?.Clear();
    this.frameModAttrDict?.Clear();
    this.weaponBaseAttrDict?.Clear();
    this.frameAttrDict?.Clear();
    this.baseOutAttrDict?.Clear();
    this.webAttrDict?.Clear();
    this.elementMultDict?.Clear();
    this.weaponModMultDict?.Clear();
    this.elementAttrByOrder?.Clear();
    this.oriElementAttrList?.Clear();
    this.allElementDmgArray = (float[]) null;
    this.elFlagArray = (ElementFlag[]) null;
    this.elDmgArray = (float[]) null;
  }

  private void ResetElementArray()
  {
    Dictionary<ElementFlag, float> dict = IDictionaryPool<ElementFlag, float>.Get();
    float num = this.GetValue(13, AttributeStateType.Final, false);
    for (int p = 0; p < this.allElementDmgArray.Length; ++p)
    {
      if ((double) this.allElementDmgArray[p] != 0.0)
      {
        ElementFlag key = (ElementFlag) Mathf.Pow(2f, (float) p);
        dict[key] = this.allElementDmgArray[p];
      }
    }
    int count = dict.Count;
    if (count == 0)
    {
      this.elFlagArray = Array.Empty<ElementFlag>();
      this.elDmgArray = Array.Empty<float>();
    }
    else
    {
      this.elFlagArray = new ElementFlag[count];
      this.elDmgArray = new float[count];
      int index = 0;
      foreach (KeyValuePair<ElementFlag, float> keyValuePair in dict)
      {
        this.elFlagArray[index] = keyValuePair.Key;
        this.elDmgArray[index] = keyValuePair.Value * num;
        ++index;
      }
    }
    IDictionaryPool<ElementFlag, float>.Release(dict);
  }
}
