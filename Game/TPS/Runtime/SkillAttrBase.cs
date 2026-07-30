// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAttrBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class SkillAttrBase : ISkillAttr, IReference
{
  protected BeUnit m_AttrHolder;
  protected int ExcelID;
  protected AllSkillSht _skillSht;
  protected Dictionary<SkillAttr.AttrType, int> m_ConstAttrValue;
  protected Dictionary<SkillAttr.AttrType, int> m_BaseAttrValue;
  protected Dictionary<SkillAttr.AttrType, int> m_BuffAddAttrValue;
  protected Dictionary<SkillAttr.AttrType, int> m_FinalAttrValue;

  public SkillAttrBase()
  {
    this.InitDictionary(ref this.m_ConstAttrValue);
    this.InitDictionary(ref this.m_BaseAttrValue);
    this.InitDictionary(ref this.m_BuffAddAttrValue);
    this.InitDictionary(ref this.m_FinalAttrValue);
  }

  public void Init(BeUnit attrHolder, AllSkillSht skillSht)
  {
    this.m_AttrHolder = attrHolder;
    this._skillSht = skillSht;
    this.ExcelID = skillSht.ID;
    this.InitFromSkillSht(skillSht);
  }

  public void Clear()
  {
    this.m_AttrHolder = (BeUnit) null;
    this._skillSht = (AllSkillSht) null;
    this.ExcelID = 0;
    this.ResetValue(this.m_ConstAttrValue);
    this.ResetValue(this.m_BaseAttrValue);
    this.ResetValue(this.m_BuffAddAttrValue);
    this.ResetValue(this.m_FinalAttrValue);
  }

  public void SetAttrHolder(BeUnit attrHolder) => this.m_AttrHolder = attrHolder;

  protected virtual void InitFromSkillSht(AllSkillSht skillSht)
  {
    this.m_ConstAttrValue[SkillAttr.AttrType.SkillMult] = skillSht.SkillMult.Precision2();
    float num = skillSht != null ? skillSht.Tier : 0.0f;
    this.m_ConstAttrValue[SkillAttr.AttrType.CurTier] = num.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.MaxTier] = num.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.MaxCd] = 0;
    this.m_ConstAttrValue[SkillAttr.AttrType.CdReduceFix] = 0;
    this.m_ConstAttrValue[SkillAttr.AttrType.Range] = skillSht.Range.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.Duration] = skillSht.Duration.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.Dmg] = skillSht.Dmg.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.IntervalTime] = skillSht.IntervalTime.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.RangeFix] = skillSht.RangeFix.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.DurationFix] = skillSht.DurationFix.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.DmgFix] = skillSht.DmgFix.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.IntervalTimeFix] = skillSht.IntervalTimeFix.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.TriggerEnergy] = skillSht.CostValue.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.MaxEnergy] = skillSht.QteEnergyMax.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.CostValue] = skillSht.CostValue.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.SkillLv] = this.GetSkillLv(skillSht).Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.SkillTriggerRate] = skillSht.SkillTriggerRate.Precision2();
    this.m_ConstAttrValue[SkillAttr.AttrType.SkillSpeedFix] = 1.Precision2();
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(this.ExcelID);
    if (allValueSht != null)
      this.InitValue(allValueSht);
    this.CalculateDynamicSkillAttr();
    this.m_BaseAttrValue = new Dictionary<SkillAttr.AttrType, int>((IDictionary<SkillAttr.AttrType, int>) this.m_ConstAttrValue);
    this.m_FinalAttrValue = new Dictionary<SkillAttr.AttrType, int>((IDictionary<SkillAttr.AttrType, int>) this.m_ConstAttrValue);
  }

  private int GetSkillLv(AllSkillSht skillSht)
  {
    int val2 = 1;
    if (this.m_AttrHolder is CharacterUnit attrHolder)
    {
      if (this.m_AttrHolder is TeamUnit)
        return 1;
      SkillIndex skillIndexById = Singleton<SkillManager>.instance.GetSkillIndexByID(this.ExcelID);
      val2 = attrHolder.GetSkillLv(skillSht, skillIndexById);
    }
    return Math.Max(1, val2);
  }

  private void CalculateDynamicSkillAttr()
  {
    if (!(this.m_AttrHolder is CharacterUnit attrHolder) || this.m_AttrHolder is TeamUnit)
      return;
    ItemData itemData;
    FriendCampUnitType characterType;
    (attrHolder.Attr as CharacterAttr).GetTargetIDWithCampType(out itemData, out characterType);
    AllSkillSht skillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(this.ExcelID);
    if (skillSht == null)
      return;
    int skillLv = this.GetSkillLv(skillSht);
    Dictionary<SkillAttr.AttrType, float> finalValue;
    // ISSUE: explicit non-virtual call
    if (!ValueDesData.SkillAttrCalculate(itemData, characterType, this.ExcelID, skillLv, out finalValue) || finalValue == null || (finalValue.Count) <= 0)
      return;
    foreach (KeyValuePair<SkillAttr.AttrType, float> keyValuePair in finalValue)
      this.m_ConstAttrValue[keyValuePair.Key] = keyValuePair.Value.Hundred();
  }

  public void RecalculateAttrWhileUpgrade()
  {
    if (!(this.m_AttrHolder is CharacterUnit attrHolder) || this.m_AttrHolder is TeamUnit)
      return;
    ItemData itemData;
    FriendCampUnitType characterType;
    (attrHolder.Attr as CharacterAttr).GetTargetIDWithCampType(out itemData, out characterType);
    AllSkillSht skillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(this.ExcelID);
    if (skillSht == null)
      return;
    int skillLv = this.GetSkillLv(skillSht);
    this.m_ConstAttrValue[SkillAttr.AttrType.SkillLv] = skillLv.Precision2();
    this.SetAttrValue(SkillAttr.AttrType.SkillLv, (float) skillLv);
    Dictionary<SkillAttr.AttrType, float> finalValue;
    // ISSUE: explicit non-virtual call
    if (!ValueDesData.SkillAttrCalculate(itemData, characterType, this.ExcelID, skillLv, out finalValue) || finalValue == null || (finalValue.Count) <= 0)
      return;
    foreach (KeyValuePair<SkillAttr.AttrType, float> keyValuePair in finalValue)
    {
      float num = this.GetValue(keyValuePair.Key, SkillAttr.AttrLayer.Const);
      this.m_ConstAttrValue[keyValuePair.Key] = keyValuePair.Value.Hundred();
      this.AddValue(keyValuePair.Key, keyValuePair.Value - num);
    }
  }

  protected void InitValue(AllValueSht allValueSht)
  {
    this.m_ConstAttrValue[SkillAttr.AttrType.Val1] = allValueSht.Val_1.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val2] = allValueSht.Val_2.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val3] = allValueSht.Val_3.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val4] = allValueSht.Val_4.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val5] = allValueSht.Val_5.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val6] = allValueSht.Val_6.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val7] = allValueSht.Val_7.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val8] = allValueSht.Val_8.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val9] = allValueSht.Val_9.Hundred();
    this.m_ConstAttrValue[SkillAttr.AttrType.Val10] = allValueSht.Val_10.Hundred();
  }

  private void InitDictionary(ref Dictionary<SkillAttr.AttrType, int> dic)
  {
    if (dic == null)
    {
      dic = new Dictionary<SkillAttr.AttrType, int>(55);
      for (int key = 0; key < 55; ++key)
        dic[(SkillAttr.AttrType) key] = 0;
    }
    else
    {
      for (int key = 0; key < 55; ++key)
        dic[(SkillAttr.AttrType) key] = 0;
    }
  }

  private void ResetValue(Dictionary<SkillAttr.AttrType, int> attrValueDic)
  {
    for (int key = 0; key < 55; ++key)
      attrValueDic[(SkillAttr.AttrType) key] = 0;
  }

  public float GetValue(SkillAttr.AttrType attr, SkillAttr.AttrLayer type = SkillAttr.AttrLayer.Final)
  {
    return this.GetRawValue(attr, type).DivideHundred();
  }

  public void AddValue(SkillAttr.AttrType attr, float value)
  {
    int rawValue = value.Hundred();
    this.AddRawValue(attr, rawValue);
    this.UpdateFinalAttr(attr);
  }

  public void SetAttrValue(SkillAttr.AttrType attr, float value)
  {
    int rawValue1 = this.GetRawValue(attr, SkillAttr.AttrLayer.Base);
    int rawValue2 = value.Hundred() - rawValue1;
    this.AddRawValue(attr, rawValue2);
  }

  public void BuffAddValue(SkillAttr.AttrType attr, float value)
  {
    int rawValue = value.Hundred();
    this.AddRawValue(attr, rawValue, SkillAttr.AttrLayer.BuffAdd);
    this.UpdateFinalAttr(attr);
  }

  public void BuffMultValue(SkillAttr.AttrType attr, float value)
  {
    int rawValue = Utility.MultInt(this.GetRawValue(attr, SkillAttr.AttrLayer.Const), value, int.MaxValue, int.MinValue);
    this.AddRawValue(attr, rawValue, SkillAttr.AttrLayer.BuffAdd);
    this.UpdateFinalAttr(attr);
  }

  public void RestoreDefaultValue(SkillAttr.AttrType attr)
  {
    this.m_BuffAddAttrValue[attr] = 0;
    this.m_BaseAttrValue[attr] = this.m_ConstAttrValue[attr];
    this.UpdateFinalAttr(attr);
  }

  private void UpdateFinalAttr(SkillAttr.AttrType attr)
  {
    int rawValue1 = this.GetRawValue(attr, SkillAttr.AttrLayer.Final);
    this.m_FinalAttrValue[attr] = this.m_BaseAttrValue[attr] + this.m_BuffAddAttrValue[attr];
    int rawValue2 = this.GetRawValue(attr, SkillAttr.AttrLayer.Final);
    if (rawValue2 == rawValue1)
      return;
    this.ExecuteAttrValueChangeEvent(this.ExcelID, (int) attr, rawValue2, rawValue1);
    this.CheckMaxAttr(attr);
  }

  private void ExecuteAttrValueChangeEvent(int skillID, int attr, int newValue, int oldValue)
  {
    float num1 = newValue.DivideHundred();
    float num2 = (newValue - oldValue).DivideHundred();
    if (!(this.m_AttrHolder is CharacterUnit))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, float, float>("UIOnSkillAttrValueChange", this.m_AttrHolder, skillID, attr, num1, num2);
  }

  private void CheckMaxAttr(SkillAttr.AttrType attr)
  {
    switch (attr)
    {
      case SkillAttr.AttrType.MaxTier:
        this.AddRawValue(SkillAttr.AttrType.CurTier, 0);
        break;
      case SkillAttr.AttrType.MaxCd:
        this.AddRawValue(SkillAttr.AttrType.CurCd, 0);
        break;
      case SkillAttr.AttrType.MaxEnergy:
        this.AddRawValue(SkillAttr.AttrType.CurEnergy, 0);
        break;
    }
  }

  private void AddRawValue(SkillAttr.AttrType attr, int rawValue, SkillAttr.AttrLayer type = SkillAttr.AttrLayer.Base)
  {
    Dictionary<SkillAttr.AttrType, int> dictionary;
    switch (type)
    {
      case SkillAttr.AttrLayer.Base:
        dictionary = this.m_BaseAttrValue;
        break;
      case SkillAttr.AttrLayer.BuffAdd:
        dictionary = this.m_BuffAddAttrValue;
        break;
      default:
        LogManager.UnitLogError((BaseUnit) this.m_AttrHolder, $"修改了不允许修改的属性层级 {type}");
        return;
    }
    int max = this.LimitMaxValue(attr);
    int min = this.LimitMinValue(attr, type);
    int a = dictionary[attr];
    dictionary[attr] = Utility.AddInt(a, rawValue, max, min);
    this.UpdateFinalAttr(attr);
  }

  private int LimitMaxValue(SkillAttr.AttrType attr, SkillAttr.AttrLayer type = SkillAttr.AttrLayer.Base)
  {
    switch (attr)
    {
      case SkillAttr.AttrType.MaxTier:
        return 3.Precision2();
      case SkillAttr.AttrType.CurTier:
        return this.GetRawValue(SkillAttr.AttrType.MaxTier, SkillAttr.AttrLayer.Final);
      case SkillAttr.AttrType.CurEnergy:
        return this.GetRawValue(SkillAttr.AttrType.MaxEnergy, SkillAttr.AttrLayer.Final);
      default:
        return int.MaxValue;
    }
  }

  private int LimitMinValue(SkillAttr.AttrType attr, SkillAttr.AttrLayer type = SkillAttr.AttrLayer.Base)
  {
    switch (attr)
    {
      case SkillAttr.AttrType.CurCd:
      case SkillAttr.AttrType.CdReduceFix:
      case SkillAttr.AttrType.CdReduce:
      case SkillAttr.AttrType.SubtractCoolDown:
        return int.MinValue;
      default:
        int num = 0;
        switch (type)
        {
          case SkillAttr.AttrLayer.Base:
            num = 0;
            break;
          case SkillAttr.AttrLayer.BuffAdd:
            num = int.MinValue;
            break;
        }
        return num;
    }
  }

  private int GetRawValue(SkillAttr.AttrType attr, SkillAttr.AttrLayer type)
  {
    Dictionary<SkillAttr.AttrType, int> dictionary;
    switch (type)
    {
      case SkillAttr.AttrLayer.Const:
        dictionary = this.m_ConstAttrValue;
        break;
      case SkillAttr.AttrLayer.Base:
        dictionary = this.m_BaseAttrValue;
        break;
      case SkillAttr.AttrLayer.BuffAdd:
        dictionary = this.m_BuffAddAttrValue;
        break;
      case SkillAttr.AttrLayer.Final:
        dictionary = this.m_FinalAttrValue;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (type), (object) type, (string) null);
    }
    return attr == SkillAttr.AttrType.MaxCd ? this.CalSkillMaxCdValue() : CollectionExtensions.GetValueOrDefault<SkillAttr.AttrType, int>((IReadOnlyDictionary<SkillAttr.AttrType, int>) dictionary, attr, 0);
  }

  protected virtual int CalSkillMaxCdValue()
  {
    float skillBaseCoolDown = this.GetSkillBaseCoolDown();
    FormulaCalculate.coolDown.CD = (double) skillBaseCoolDown;
    float attrValue = this.m_AttrHolder.GetAttrValue(AttributeType.CDReduce, AttributeStateType.Final, false);
    float num1 = this.GetValue(SkillAttr.AttrType.CdReduceFix, SkillAttr.AttrLayer.Final) + 1f;
    double num2 = 0.0;
    switch (Singleton<SkillManager>.instance.GetSkillIndexByID(this.ExcelID))
    {
      case SkillIndex.Skill_R:
        num2 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.CDReduceR, AttributeStateType.Final, false);
        break;
      case SkillIndex.Skill_A1:
      case SkillIndex.Skill_A4:
      case SkillIndex.Skill_A5:
        num2 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.CDReduceA, AttributeStateType.Final, false);
        break;
      case SkillIndex.Skill_QTE:
      case SkillIndex.Temp2:
        num2 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.CDReduceT, AttributeStateType.Final, false);
        break;
    }
    double num3 = num2 + 1.0;
    FormulaCalculate.coolDown.FinalCDReduce = (double) attrValue * (double) num1 * num3;
    return ((float) FormulaCalculate.coolDown.GetValue()).Hundred();
  }

  private float GetSkillBaseCoolDown()
  {
    BeUnit attrHolder = this.m_AttrHolder;
    return attrHolder == null ? 0.0f : attrHolder.GetSkillCoolDownByID(this.ExcelID);
  }
}
