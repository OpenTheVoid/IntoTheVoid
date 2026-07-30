// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitAttr`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class BeUnitAttr<T> : IBeUnitAttr, IReference where T : BeUnit
{
  private const int m_MaxAttrCount = 449;
  protected AttrValues m_ConstAttrValue;
  protected AttrValues m_BaseAttrValue;
  protected AttrValues m_BuffAddAttrValue;
  protected AttrValues m_FinalAttrValue;
  protected Dictionary<int, float> AddMultDic;
  protected Dictionary<int, float> MultMultDic;
  protected Dictionary<int, float> AddDic;
  protected Dictionary<int, float> MultDic;
  protected Dictionary<int, Dictionary<AttributeStateType, int>> BlockAttrDic;
  public AttrDelegate onUpdateFinalAttrEvent;

  protected T m_AttrHolder { get; set; }

  public virtual void Clear()
  {
    AttrValues constAttrValue = this.m_ConstAttrValue;
    if (constAttrValue != null)
      ((IReference) constAttrValue).Release();
    AttrValues baseAttrValue = this.m_BaseAttrValue;
    if (baseAttrValue != null)
      ((IReference) baseAttrValue).Release();
    AttrValues buffAddAttrValue = this.m_BuffAddAttrValue;
    if (buffAddAttrValue != null)
      ((IReference) buffAddAttrValue).Release();
    AttrValues finalAttrValue = this.m_FinalAttrValue;
    if (finalAttrValue != null)
      ((IReference) finalAttrValue).Release();
    this.BlockAttrDic?.Clear();
  }

  public virtual void Initial(BeUnit beUnit)
  {
    this.m_ConstAttrValue = ReferencePool.Acquire<AttrValues>();
    this.m_BaseAttrValue = ReferencePool.Acquire<AttrValues>();
    this.m_BuffAddAttrValue = ReferencePool.Acquire<AttrValues>();
    this.m_FinalAttrValue = ReferencePool.Acquire<AttrValues>();
    this.BlockAttrDic = new Dictionary<int, Dictionary<AttributeStateType, int>>();
  }

  public abstract IBeUnitAttr Copy();

  public void BlockAttr(int attr, AttributeStateType type, int value)
  {
    Dictionary<AttributeStateType, int> dictionary;
    if (this.BlockAttrDic.TryGetValue(attr, out dictionary))
    {
      if (!dictionary.TryGetValue(type, out int _))
        dictionary.Add(type, value);
    }
    else
      this.BlockAttrDic.Add(attr, new Dictionary<AttributeStateType, int>()
      {
        {
          type,
          value
        }
      });
    if (!(this is CharacterAttr characterAttr))
      return;
    characterAttr.RecalculateSystemElementAttr();
  }

  public void RemoveBlockAttr(int attr, AttributeStateType type)
  {
    Dictionary<AttributeStateType, int> dictionary;
    if (!this.BlockAttrDic.TryGetValue(attr, out dictionary) || !dictionary.TryGetValue(type, out int _))
      return;
    dictionary.Remove(type);
    if (!(this is CharacterAttr characterAttr))
      return;
    characterAttr.RecalculateSystemElementAttr();
  }

  protected virtual int GetBaseAttrValue(int attributeType) => 0;

  public float GetUnitRawValue(int attr)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    switch ((AttributeType) attr)
    {
      case AttributeType.RRange:
      case AttributeType.RDuration:
      case AttributeType.RDmg:
      case AttributeType.ARange:
      case AttributeType.ADuration:
      case AttributeType.ADmg:
      case AttributeType.QRange:
      case AttributeType.QDuration:
      case AttributeType.QDmg:
        return this.GetSkillRawValue(attr).DivideHundred();
      case AttributeType.RevivalT1:
      case AttributeType.RevivalT2:
      case AttributeType.RevivalT3:
        return this.GetTeamRawValue(attr);
      default:
        return this.GetRawValue(attr, AttributeStateType.Final).FromPrecision(precisionLevel);
    }
  }

  public virtual float GetValue(int attr, AttributeStateType type = AttributeStateType.Final, bool ignoreBlock = false)
  {
    float num1 = this.CalValue(attr, type, ignoreBlock);
    float num2;
    if (this.AddMultDic != null && this.AddMultDic.TryGetValue(attr, out num2))
      num1 *= 1f + num2;
    float num3;
    if (this.MultMultDic != null && this.MultMultDic.TryGetValue(attr, out num3))
      num1 *= num3;
    return num1;
  }

  public virtual float CalValue(int attr, AttributeStateType type = AttributeStateType.Final, bool ignoreBlock = false)
  {
    if (!ignoreBlock && this.ExistBlockAttr(attr, type))
      return 0.0f;
    float num;
    if (this.GetSpecialAttrValue(attr, type, out num))
      return num;
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    switch ((AttributeType) attr)
    {
      case AttributeType.RRange:
      case AttributeType.RDuration:
      case AttributeType.RDmg:
      case AttributeType.ARange:
      case AttributeType.ADuration:
      case AttributeType.ADmg:
      case AttributeType.QRange:
      case AttributeType.QDuration:
      case AttributeType.QDmg:
        return this.GetSkillRawValue(attr).FromPrecision(precisionLevel);
      case AttributeType.RevivalT1:
      case AttributeType.RevivalT2:
      case AttributeType.RevivalT3:
        return this.GetTeamRawValue(attr);
      default:
        return this.GetRawValue(attr, type, ignoreBlock).FromPrecision(precisionLevel);
    }
  }

  protected virtual bool GetSpecialAttrValue(int attr, AttributeStateType type, out float value)
  {
    value = 0.0f;
    if ((object) this.m_AttrHolder is BeAIUnit)
      return false;
    switch ((AttributeType) attr)
    {
      case AttributeType.AtkSpd:
        FormulaUtilities.ExAtkSpd exAtkSpd = FormulaCalculate.exAtkSpd;
        exAtkSpd.BaseAttackSpd = (double) this.GetValue(210, AttributeStateType.Final, false);
        value = (float) exAtkSpd.GetValue();
        return true;
      case AttributeType.AttackSpd:
        FormulaUtilities.AttackSpd attackSpd = FormulaCalculate.attackSpd;
        attackSpd.ExAtkSpd = (double) this.GetValue(30, AttributeStateType.Final, false);
        attackSpd.BuffAtkSpdFix = (double) this.GetValue(7, AttributeStateType.BuffAdd, false);
        value = 1000f / (float) attackSpd.GetValue();
        return true;
      default:
        return false;
    }
  }

  public void AddEvent(AttrDelegate func) => this.onUpdateFinalAttrEvent += func;

  public void RemoveEvent(AttrDelegate func) => this.onUpdateFinalAttrEvent -= func;

  protected virtual float GetTeamRawValue(int attr)
  {
    return Singleton<TeamManager>.GetInstance().GetTeamValue(attr);
  }

  protected virtual void AddTeamRawValue(int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    Singleton<TeamManager>.GetInstance().AddRawValue((BeUnit) this.m_AttrHolder, attr, rawValue, type);
  }

  protected virtual int GetSkillRawValue(int attr) => 0;

  public virtual void MultAddValue(int attr, float value)
  {
    if (this.AddMultDic == null)
      this.AddMultDic = new Dictionary<int, float>();
    float num;
    if (this.AddMultDic.TryGetValue(attr, out num))
      this.AddMultDic[attr] = num + value;
    else
      this.AddMultDic[attr] = value;
  }

  public virtual void SetAddValue(int attr, float value)
  {
    if (this.AddDic == null)
      this.AddDic = new Dictionary<int, float>();
    float num;
    if (this.AddDic.TryGetValue(attr, out num))
      this.AddDic[attr] = num + value;
    else
      this.AddDic[attr] = value;
  }

  public virtual void SetMultValue(int attr, float value)
  {
    if (this.MultDic == null)
      this.MultDic = new Dictionary<int, float>();
    float num;
    if (this.MultDic.TryGetValue(attr, out num))
      this.MultDic[attr] = num + value;
    else
      this.MultDic[attr] = value;
  }

  public virtual void MultMultValue(int attr, float value)
  {
    if (this.MultMultDic == null)
      this.MultMultDic = new Dictionary<int, float>();
    float num;
    if (this.MultMultDic.TryGetValue(attr, out num))
      this.MultMultDic[attr] = num * value;
    else
      this.MultMultDic[attr] = value;
  }

  public float GetBuffMultValue(int attr)
  {
    float num;
    return this.MultDic != null && this.MultDic.TryGetValue(attr, out num) ? num : 0.0f;
  }

  public float GetBuffAddValue(int attr)
  {
    float num;
    return this.AddDic != null && this.AddDic.TryGetValue(attr, out num) ? num : 0.0f;
  }

  public virtual void AddValue(int attr, float value)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    int precision = value.ToPrecision(precisionLevel);
    this.AddRawValue(attr, precision);
  }

  public void SetValue(int attr, float value)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    int rawValue1 = this.GetRawValue(attr, AttributeStateType.Base);
    int rawValue2 = value.ToPrecision(precisionLevel) - rawValue1;
    this.AddRawValue(attr, rawValue2);
  }

  public void SetBaseValue(int attr, float value)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    int precision = value.ToPrecision(precisionLevel);
    int rawValue1 = this.GetRawValue(attr, AttributeStateType.Const);
    int rawValue2 = this.GetRawValue(attr, AttributeStateType.Base);
    int rawValue3 = this.GetRawValue(attr, AttributeStateType.Final);
    float num = (float) rawValue2 / (float) rawValue1;
    this.SetRawValue(attr, (int) ((double) precision * (double) num), AttributeStateType.Base);
    this.SetRawValue(attr, precision, AttributeStateType.Const);
    float rawValue4 = (float) this.GetRawValue(attr, AttributeStateType.Final);
    if ((object) this.m_AttrHolder != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float, float>((object) this.m_AttrHolder, "OnAttrValueChange", attr, rawValue4, 0.0f);
    this.UpdateFinalAttr(attr, rawValue3);
  }

  public void BuffAddValue(int attr, float value, bool isRemoveBuff)
  {
    if (!BeUnitAttr<T>.ValidAttrType(attr))
      return;
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    int precision = value.ToPrecision(precisionLevel);
    this.SetAddValue(attr, value);
    this.BuffAddRawValue(attr, precision, isRemoveBuff);
  }

  public void BuffMultValue(int attr, float value, bool isRemoveBuff)
  {
    if (!BeUnitAttr<T>.ValidAttrType(attr))
      return;
    int rawValue = Utility.MultInt(this.GetRawValue(attr, AttributeStateType.Const), value, int.MaxValue, int.MinValue);
    this.SetMultValue(attr, value);
    this.BuffAddRawValue(attr, rawValue, isRemoveBuff);
  }

  public void BuffMultAddValue(int attr, float value, bool isRemoveBuff)
  {
    if (!BeUnitAttr<T>.ValidAttrType(attr))
      return;
    int oldValue = this.GetRawValue(attr, AttributeStateType.Final, true);
    float num1;
    if (this.AddMultDic != null && this.AddMultDic.TryGetValue(attr, out num1))
      oldValue = (int) ((double) oldValue * (1.0 + (double) num1));
    float num2;
    if (this.MultMultDic != null && this.MultMultDic.TryGetValue(attr, out num2))
      oldValue = (int) ((double) oldValue * (double) num2);
    this.MultAddValue(attr, value);
    this.UpdateFinalAttr(attr, oldValue);
  }

  public void BuffMultMultValue(int attr, float value, bool isRemoveBuff)
  {
    if (!BeUnitAttr<T>.ValidAttrType(attr))
      return;
    int oldValue = this.GetRawValue(attr, AttributeStateType.Final, true);
    float num1;
    if (this.AddMultDic != null && this.AddMultDic.TryGetValue(attr, out num1))
      oldValue = (int) ((double) oldValue * (1.0 + (double) num1));
    float num2;
    if (this.MultMultDic != null && this.MultMultDic.TryGetValue(attr, out num2))
      oldValue = (int) ((double) oldValue * (double) num2);
    this.MultMultValue(attr, value);
    this.UpdateFinalAttr(attr, oldValue);
  }

  private void BuffAddRawValue(int attr, int rawValue, bool isRemoveBuff)
  {
    if (BeUnitAttrExFunc.GetRelatedMaxAttr(attr) != AttributeType.Null)
    {
      if (isRemoveBuff)
        return;
      this.AddRawValue(attr, rawValue);
    }
    else
      this.AddRawValue(attr, rawValue, AttributeStateType.BuffAdd);
    this.UpdateFinalAttr(attr);
  }

  protected void CheckMaxAttr(int attr)
  {
    switch (attr)
    {
      case 1:
        this.AddRawValue(2, 0);
        break;
      case 3:
        this.AddRawValue(4, 0);
        break;
      case 33:
        this.AddRawValue(74, 0);
        break;
      case 153:
        this.AddRawValue(152, 0);
        break;
      case 294:
        this.AddRawValue(295, 0);
        break;
      case 436:
        this.AddRawValue(437, 0);
        break;
    }
  }

  public void RestoreDefaultValue(int attr)
  {
    this.m_BuffAddAttrValue.ValueArray[attr] = 0;
    this.m_BaseAttrValue.ValueArray[attr] = this.m_ConstAttrValue.ValueArray[attr];
    this.LimitBaseMinMaxValue(attr);
    this.UpdateFinalAttr(attr);
  }

  protected virtual int ReCalculateFinalAttr(int attr)
  {
    return this.m_BaseAttrValue.ValueArray[attr] + this.m_BuffAddAttrValue.ValueArray[attr];
  }

  protected virtual void UpdateFinalAttr(int attr)
  {
    int rawValue = this.GetRawValue(attr, AttributeStateType.Final, true);
    this.UpdateFinalAttr(attr, rawValue);
  }

  protected virtual void UpdateFinalAttr(int attr, int oldValue)
  {
    this.m_FinalAttrValue.ValueArray[attr] = this.LimitFinalMinValue(attr, this.ReCalculateFinalAttr(attr));
    int rawValue = this.GetRawValue(attr, AttributeStateType.Final, true);
    int newValue = rawValue;
    float num1;
    if (this.AddMultDic != null && this.AddMultDic.TryGetValue(attr, out num1))
      newValue = (int) ((double) newValue * (1.0 + (double) num1));
    float num2;
    if (this.MultMultDic != null && this.MultMultDic.TryGetValue(attr, out num2))
      newValue = (int) ((double) newValue * (double) num2);
    int calValue;
    if (this.onUpdateFinalAttrEvent != null && this.onUpdateFinalAttrEvent(attr, rawValue, out calValue))
    {
      this.m_FinalAttrValue.ValueArray[attr] = calValue;
      newValue = calValue;
    }
    if (newValue == oldValue)
      return;
    this.ExecuteAttrValueChangeEvent(attr, newValue, oldValue);
    this.CheckMaxAttr(attr);
  }

  protected virtual void ExecuteAttrValueChangeEvent(int attr, int newValue, int oldValue)
  {
    float finalValue;
    float changeValue = this.GetChangeValue(attr, newValue, oldValue, out finalValue);
    if ((object) this.m_AttrHolder == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float, float>((object) this.m_AttrHolder, "OnAttrValueChange", attr, finalValue, changeValue);
  }

  protected float GetChangeValue(int attr, int newValue, int oldValue, out float finalValue)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    finalValue = newValue.FromPrecision(precisionLevel);
    return (newValue - oldValue).FromPrecision(precisionLevel);
  }

  protected virtual void AddRawValue(int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    this.InternalAddRawValue(attr, rawValue, type);
  }

  protected void InternalAddRawValue(int attr, int rawValue, AttributeStateType type)
  {
    int maxValue = int.MaxValue;
    AttrValues attrValues;
    int minValue;
    switch (type)
    {
      case AttributeStateType.Const:
        float attrValue1 = this.m_AttrHolder.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
        float attrValue2 = this.m_AttrHolder.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
        float attrValue3 = this.m_AttrHolder.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
        float attrValue4 = this.m_AttrHolder.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
        float attrValue5 = this.m_AttrHolder.GetAttrValue(AttributeType.DefFix, AttributeStateType.Final, false);
        float attrValue6 = this.m_AttrHolder.GetAttrValue(AttributeType.SkillRDmg, AttributeStateType.Final, false);
        float attrValue7 = this.m_AttrHolder.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
        float attrValue8 = this.m_AttrHolder.GetAttrValue(AttributeType.ShieldChargingDelay, AttributeStateType.Final, false);
        LogManager.UnitLogError((BaseUnit) this.m_AttrHolder, $"修改了不允许修改的属性层级 {type}, 怀疑开挂, 该单位一些属性值, @策划 看看是否合理 curHp{attrValue1} maxHp{attrValue2} curShield{attrValue3} maxShd{attrValue4} defFix{attrValue5} skillRDmg{attrValue6} shdReg{attrValue7} shieldChargingDelay{attrValue8}");
        return;
      case AttributeStateType.Base:
        attrValues = this.m_BaseAttrValue;
        minValue = this.GetMinValue(attr);
        break;
      case AttributeStateType.BuffAdd:
        attrValues = this.m_BuffAddAttrValue;
        minValue = int.MinValue;
        break;
      default:
        LogManager.UnitLogError((BaseUnit) this.m_AttrHolder, $"修改了不允许修改的属性层级 {type}");
        return;
    }
    int a = attrValues.ValueArray[attr];
    attrValues.ValueArray[attr] = Utility.AddInt(a, rawValue, maxValue, minValue);
    int rawValue1 = this.GetRawValue(attr, AttributeStateType.Final, true);
    int finalAttr1 = this.ReCalculateFinalAttr(attr);
    if (type == AttributeStateType.Base)
    {
      AttributeType influenceCurAttr = this.GetMaxAttrInfluenceCurAttr(attr, finalAttr1, rawValue1, out int _);
      if (influenceCurAttr != AttributeType.Null)
      {
        int oldValue = this.m_FinalAttrValue.ValueArray[(int) influenceCurAttr];
        int finalAttr2 = this.ReCalculateFinalAttr((int) influenceCurAttr);
        this.ExecuteAttrValueChangeEvent((int) influenceCurAttr, finalAttr2, oldValue);
      }
      this.LimitBaseMinMaxValue(attr);
    }
    this.UpdateFinalAttr(attr);
  }

  private int GetMinValue(int attr)
  {
    AttributeType attributeType = (AttributeType) attr;
    if (attributeType <= AttributeType.CDReduce)
    {
      if (attributeType != AttributeType.CurHp && attributeType != AttributeType.CDReduce)
        goto label_4;
    }
    else if (attributeType != AttributeType.ExtraFalter && (uint) (attributeType - 250) > 13U)
      goto label_4;
    return int.MinValue;
label_4:
    return 0;
  }

  private void LimitBaseMinMaxValue(int attr)
  {
    AttributeType relatedMinAttr = BeUnitAttrExFunc.GetRelatedMinAttr(attr);
    AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr(attr);
    bool flag1 = relatedMinAttr != 0;
    bool flag2 = relatedMaxAttr != 0;
    if (!flag1 && !flag2)
      return;
    int a = this.GetRawValue(attr, AttributeStateType.Base);
    if (flag1)
    {
      int rawValue = this.GetRawValue((int) relatedMinAttr, AttributeStateType.Final);
      a = Mathf.Max(a, rawValue);
    }
    if (flag2)
    {
      int rawValue = this.GetRawValue((int) relatedMaxAttr, AttributeStateType.Final);
      a = Mathf.Min(a, rawValue);
    }
    this.m_BaseAttrValue.ValueArray[attr] = a;
  }

  private AttributeType GetMaxAttrInfluenceCurAttr(
    int changeAttr,
    int newVal,
    int oldVal,
    out int lastBaseVal)
  {
    lastBaseVal = 0;
    AttributeType curAttrByMaxAttr = BeUnitAttrExFunc.GetCurAttrByMaxAttr(changeAttr);
    if (curAttrByMaxAttr == AttributeType.Null)
      return AttributeType.Null;
    int rawValue = this.GetRawValue((int) curAttrByMaxAttr, AttributeStateType.Final);
    lastBaseVal = this.GetRawValue((int) curAttrByMaxAttr, AttributeStateType.Base);
    int num = newVal - oldVal;
    if ((double) Math.Abs(rawValue - oldVal) < 1.0 / 1000.0)
    {
      this.m_BaseAttrValue.ValueArray[(int) curAttrByMaxAttr] = num + lastBaseVal;
      return curAttrByMaxAttr;
    }
    if (rawValue <= newVal)
      return AttributeType.Null;
    this.m_BaseAttrValue.ValueArray[(int) curAttrByMaxAttr] = lastBaseVal + (newVal - rawValue);
    return curAttrByMaxAttr;
  }

  protected int LimitFinalMinValue(int attr, int finalValue)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(attr));
    float num = finalValue.FromPrecision(precisionLevel);
    return this.LimitMinValue(attr, num);
  }

  protected virtual int GetRawValue(int attr, AttributeStateType type, bool ignoreBlock = false)
  {
    if (!ignoreBlock && this.ExistBlockAttr(attr, type))
      return 0;
    AttrValues attrValues;
    switch (type)
    {
      case AttributeStateType.Const:
        attrValues = this.m_ConstAttrValue;
        break;
      case AttributeStateType.Base:
        attrValues = this.m_BaseAttrValue;
        break;
      case AttributeStateType.BuffAdd:
        attrValues = this.m_BuffAddAttrValue;
        break;
      case AttributeStateType.Final:
        attrValues = this.m_FinalAttrValue;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (type), (object) type, (string) null);
    }
    return attrValues.ValueArray[attr];
  }

  protected void SetRawValue(int attr, int setValue, AttributeStateType type, bool ignoreBlock = false)
  {
    if (!ignoreBlock && this.ExistBlockAttr(attr, type))
      return;
    AttrValues attrValues;
    switch (type)
    {
      case AttributeStateType.Const:
        attrValues = this.m_ConstAttrValue;
        break;
      case AttributeStateType.Base:
        attrValues = this.m_BaseAttrValue;
        break;
      case AttributeStateType.BuffAdd:
        attrValues = this.m_BuffAddAttrValue;
        break;
      case AttributeStateType.Final:
        attrValues = this.m_FinalAttrValue;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (type), (object) type, (string) null);
    }
    attrValues.ValueArray[attr] = setValue;
  }

  protected virtual bool ExistBlockAttr(int attr, AttributeStateType type)
  {
    Dictionary<AttributeStateType, int> dictionary;
    return this.BlockAttrDic != null && this.BlockAttrDic.TryGetValue(attr, out dictionary) && dictionary.TryGetValue(type, out int _);
  }

  private static bool ValidAttrType(int at) => at >= 0 && at <= 449;

  protected virtual int LimitValue(int type, float value) => 0;

  protected int LimitMinValue(int type, float value)
  {
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType(type));
    float num = value;
    switch ((AttributeType) type)
    {
      case AttributeType.MaxHp:
        num = math.max(value, 1f);
        break;
      case AttributeType.MaxShd:
      case AttributeType.MaxTmpShd:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.Attack:
        num = math.max(value, 1f);
        break;
      case AttributeType.MoveSpd:
        num = math.max(value, 0.1f);
        break;
      case AttributeType.AtkSpdFix:
        num = math.max(value, 0.1f);
        break;
      case AttributeType.Crit:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.CritMult:
        num = math.max(value, 0.1f);
        break;
      case AttributeType.CritRateFix:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.Gold:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.MaxEnergy:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.CDReduce:
        num = math.max(value, 0.1f);
        break;
      case AttributeType.ReloadTime:
        num = math.max(value, 0.0f);
        break;
      case AttributeType.SkillRCost:
        num = math.max(value, 0.25f);
        break;
    }
    return num.ToPrecision(precisionLevel);
  }
}
