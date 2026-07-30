// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class SkillAttr : IReference
{
  public static readonly SkillAttr.AttrType[] s_AttrTypes = new SkillAttr.AttrType[24]
  {
    SkillAttr.AttrType.Val1,
    SkillAttr.AttrType.Val2,
    SkillAttr.AttrType.Val3,
    SkillAttr.AttrType.Val4,
    SkillAttr.AttrType.Val5,
    SkillAttr.AttrType.Val6,
    SkillAttr.AttrType.Val7,
    SkillAttr.AttrType.Val8,
    SkillAttr.AttrType.Val9,
    SkillAttr.AttrType.Val10,
    SkillAttr.AttrType.Val11,
    SkillAttr.AttrType.Val12,
    SkillAttr.AttrType.Val13,
    SkillAttr.AttrType.Val14,
    SkillAttr.AttrType.Val15,
    SkillAttr.AttrType.Val16,
    SkillAttr.AttrType.Val17,
    SkillAttr.AttrType.Val18,
    SkillAttr.AttrType.Val19,
    SkillAttr.AttrType.Val20,
    SkillAttr.AttrType.Range,
    SkillAttr.AttrType.Duration,
    SkillAttr.AttrType.Dmg,
    SkillAttr.AttrType.IntervalTime
  };
  public static readonly float[] s_ResultsArray = new float[SkillAttr.s_AttrTypes.Length];
  protected readonly Dictionary<int, ISkillAttr> m_AllSkillAttr = new Dictionary<int, ISkillAttr>();
  private SkillUnitBase _skillUnit;
  private static readonly Dictionary<SkillAttr.AttrType, SkillAttr.AttributeConfig> _attrConfigs = new Dictionary<SkillAttr.AttrType, SkillAttr.AttributeConfig>()
  {
    [SkillAttr.AttrType.SkillCrit] = new SkillAttr.AttributeConfig()
    {
      WeaponModType = AttributeType.Crit,
      FixType = SkillAttr.AttrType.SkillCritFix,
      AddType = SkillAttr.AttrType.SkillCritAdd,
      BaseValueGetter = (Func<AllSkillSht, float>) (s => s.SkillCrit)
    },
    [SkillAttr.AttrType.SkillCritMult] = new SkillAttr.AttributeConfig()
    {
      WeaponModType = AttributeType.CritMult,
      FixType = SkillAttr.AttrType.SkillCritMultFix,
      AddType = SkillAttr.AttrType.SkillCritMultAdd,
      BaseValueGetter = (Func<AllSkillSht, float>) (s => s.SkillCritMult)
    },
    [SkillAttr.AttrType.SkillTriggerRate] = new SkillAttr.AttributeConfig()
    {
      WeaponModType = AttributeType.TriggerRate,
      FixType = SkillAttr.AttrType.SkillTriggerRateFix,
      AddType = SkillAttr.AttrType.SkillTriggerRateAdd,
      BaseValueGetter = (Func<AllSkillSht, float>) (s => s.SkillTriggerRate)
    }
  };

  protected BeUnit m_AttrHolder { get; set; }

  public void Init(BeUnit attrHolder) => this.m_AttrHolder = attrHolder;

  public void Clear()
  {
    this._skillUnit = (SkillUnitBase) null;
    if (this.m_AllSkillAttr == null)
      return;
    foreach (KeyValuePair<int, ISkillAttr> keyValuePair in this.m_AllSkillAttr)
    {
      ISkillAttr reference = keyValuePair.Value;
      if (reference != null)
        ((IReference) reference).Release();
    }
    this.m_AllSkillAttr?.Clear();
  }

  public void AddSkillAttr(SkillIndex skillIndex, int skillID)
  {
    if (skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_N2)
      this.AddFireAttr(skillID);
    else
      this.AddSkillAttr(skillID);
  }

  public void AddFireAttr(int skillID) => this.AddSkillAttr<FireSkillAttr>(skillID);

  public void AddSkillAttr(int skillID) => this.AddSkillAttr<SkillAttrBase>(skillID);

  private SkillAttrBase AddSkillAttr<T>(int id) where T : SkillAttrBase
  {
    if (this.m_AllSkillAttr.ContainsKey(id))
      return (SkillAttrBase) null;
    AllSkillSht skillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(id);
    if (skillSht == null)
    {
      LogManager.LogError($"[AddSkillAttr Error] not find skillId:{id}");
      return (SkillAttrBase) null;
    }
    if (typeof (T) == typeof (SkillAttrBase))
      return this.AddOtherSkill(skillSht);
    return typeof (T) == typeof (FireSkillAttr) ? this.AddNormalSkillAttr(skillSht) : (SkillAttrBase) null;
  }

  private SkillAttrBase AddNormalSkillAttr(AllSkillSht skillSht)
  {
    FireSkillAttr fireSkillAttr = ReferencePool.Acquire<FireSkillAttr>();
    fireSkillAttr.Init(this.m_AttrHolder, skillSht);
    this.m_AllSkillAttr[skillSht.ID] = (ISkillAttr) fireSkillAttr;
    return (SkillAttrBase) fireSkillAttr;
  }

  private SkillAttrBase AddOtherSkill(AllSkillSht skillSht)
  {
    SkillAttrBase skillAttrBase = ReferencePool.Acquire<SkillAttrBase>();
    skillAttrBase.Init(this.m_AttrHolder, skillSht);
    this.m_AllSkillAttr[skillSht.ID] = (ISkillAttr) skillAttrBase;
    return skillAttrBase;
  }

  public virtual float GetValue(int skillID, SkillAttr.AttrType attrType)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return 0.0f;
    if (this._skillUnit == null)
      Singleton<SkillManager>.instance.TryGetSkill(skillID, this.m_AttrHolder, out this._skillUnit);
    if (this._skillUnit == null)
      return 0.0f;
    if (attrType == SkillAttr.AttrType.MaxCd && this._skillUnit.HasFlag(SkillFlag.SkillCDOneSecond))
      return 1f;
    return attrType == SkillAttr.AttrType.CostValue && this._skillUnit.HasFlag(SkillFlag.SkillNoConsume) ? 0.0f : attr.GetValue(attrType);
  }

  public virtual float GetBaseValue(int skillID, SkillAttr.AttrType attrType)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return 0.0f;
    if (this._skillUnit == null)
      Singleton<SkillManager>.instance.TryGetSkill(skillID, this.m_AttrHolder, out this._skillUnit);
    if (this._skillUnit == null)
      return 0.0f;
    if (attrType == SkillAttr.AttrType.MaxCd && this._skillUnit.HasFlag(SkillFlag.SkillCDOneSecond))
      return 1f;
    return attrType == SkillAttr.AttrType.CostValue && this._skillUnit.HasFlag(SkillFlag.SkillNoConsume) ? 0.0f : attr.GetValue(attrType, SkillAttr.AttrLayer.Base);
  }

  public virtual void BuffAddValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.BuffAddValue(attrType, value);
  }

  public bool HasSkillID(int skillID) => this.m_AllSkillAttr.TryGetValue(skillID, out ISkillAttr _);

  public virtual void BuffMultValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.BuffMultValue(attrType, value);
  }

  public virtual void AddAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.AddValue(attrType, value);
  }

  public virtual void SetAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.SetAttrValue(attrType, value);
  }

  public Dictionary<int, ISkillAttr> GetAllSkillAttr() => this.m_AllSkillAttr;

  protected bool TryGetSkillAttr(int skillID, out ISkillAttr attr)
  {
    if (!this.m_AllSkillAttr.TryGetValue(skillID, out attr))
      attr = (ISkillAttr) this.AddSkillAttr<SkillAttrBase>(skillID);
    return false;
  }

  public float CalSpecialAttr(AllSkillSht skillSht, SkillAttr.AttrType attrType)
  {
    int id = skillSht.ID;
    switch (attrType)
    {
      case SkillAttr.AttrType.Range:
        FormulaCalculate.SumAttribute.Val1 = (double) this.GetValue(id, attrType);
        FormulaCalculate.SumAttribute.Val2 = (double) this.GetValue(id, SkillAttr.AttrType.RangeFix);
        FormulaCalculate.SumAttribute.Val3 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.SkillRange, AttributeStateType.Final, false);
        FormulaCalculate.SumAttribute.Val4 = 1.0;
        float num1 = (float) FormulaCalculate.SumAttribute.GetValue();
        this.SetAttrValue(id, attrType, num1);
        return num1;
      case SkillAttr.AttrType.Duration:
        FormulaCalculate.SumAttribute.Val1 = (double) this.GetValue(id, attrType);
        FormulaCalculate.SumAttribute.Val2 = (double) this.GetValue(id, SkillAttr.AttrType.DurationFix);
        FormulaCalculate.SumAttribute.Val3 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.SkillDuration, AttributeStateType.Final, false);
        FormulaCalculate.SumAttribute.Val4 = 1.0;
        float num2 = (float) FormulaCalculate.SumAttribute.GetValue();
        this.SetAttrValue(id, attrType, num2);
        return num2;
      case SkillAttr.AttrType.Dmg:
        FormulaCalculate.SumAttribute.Val1 = (double) this.GetValue(id, attrType);
        FormulaCalculate.SumAttribute.Val2 = (double) this.GetValue(id, SkillAttr.AttrType.DmgFix);
        FormulaCalculate.SumAttribute.Val3 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.SkillDmg, AttributeStateType.Final, false);
        FormulaCalculate.SumAttribute.Val4 = 1.0;
        float num3 = (float) FormulaCalculate.SumAttribute.GetValue();
        this.SetAttrValue(id, attrType, num3);
        return num3;
      case SkillAttr.AttrType.IntervalTime:
        FormulaCalculate.SumAttribute.Val1 = (double) this.GetValue(id, attrType);
        FormulaCalculate.SumAttribute.Val2 = (double) this.GetValue(id, SkillAttr.AttrType.IntervalTimeFix);
        FormulaCalculate.SumAttribute.Val3 = (double) this.m_AttrHolder.GetAttrValue(AttributeType.SkillIntervalTime, AttributeStateType.Final, false);
        FormulaCalculate.SumAttribute.Val4 = 1.0;
        float num4 = (float) FormulaCalculate.SumAttribute.GetValue();
        this.SetAttrValue(id, attrType, num4);
        return num4;
      case SkillAttr.AttrType.SkillCrit:
      case SkillAttr.AttrType.SkillCritMult:
      case SkillAttr.AttrType.SkillTriggerRate:
        SkillAttr.AttributeConfig attributeConfig;
        if (!SkillAttr._attrConfigs.TryGetValue(attrType, out attributeConfig))
          return 0.0f;
        double num5 = (double) attributeConfig.BaseValueGetter(skillSht);
        float num6 = (float) (num5 * (num5 == 0.0 ? 0.0 : (double) this.GetUnitModMultNum(attributeConfig.WeaponModType)) * (1.0 + (double) this.GetValue(id, attributeConfig.FixType))) + this.GetValue(id, attributeConfig.AddType);
        this.SetAttrValue(id, attrType, num6);
        return num6;
      default:
        LogManager.LogError("枚举未实现");
        return 0.0f;
    }
  }

  public float GetCalSpecialBaseAttr(AllSkillSht skillSht, SkillAttr.AttrType attrType)
  {
    switch (attrType)
    {
      case SkillAttr.AttrType.SkillCrit:
      case SkillAttr.AttrType.SkillCritMult:
      case SkillAttr.AttrType.SkillTriggerRate:
        SkillAttr.AttributeConfig attributeConfig;
        return !SkillAttr._attrConfigs.TryGetValue(attrType, out attributeConfig) ? 0.0f : attributeConfig.BaseValueGetter(skillSht);
      default:
        LogManager.LogError("枚举未实现");
        return 0.0f;
    }
  }

  private float GetUnitModMultNum(AttributeType attr)
  {
    if (this.m_AttrHolder == null)
      return 1f;
    BeUnit mAttrHolder = this.m_AttrHolder;
    BeUnitCamp beUnitCamp = mAttrHolder.BeUnitCamp;
    IBeUnitAttr attr1 = mAttrHolder.Attr;
    if (mAttrHolder is AlliedUnit && mAttrHolder.OriginalCreator is CharacterUnit originalCreator && BeUnitCampUtility.IsTeam(BeUnitCamp.Character1, beUnitCamp))
      attr1 = originalCreator.Attr;
    bool flag = this.m_AttrHolder.ExcelID == Singleton<TeamManager>.instance.MechaID;
    if (!(attr1 is CharacterAttr characterAttr))
      return 1f;
    if (flag)
      return characterAttr.GetFrameModMultNum(attr);
    if (attr != AttributeType.TriggerRate)
      return characterAttr.GetWeaponModMultNum(attr);
    float num = 0.0f;
    Dictionary<int, float> affectsSkillMultDict = characterAttr.AffectsSkillMultDict;
    // ISSUE: explicit non-virtual call
    return (float) (1.0 + (affectsSkillMultDict == null || !(affectsSkillMultDict.TryGetValue((int) attr, out num)) ? 0.0 : (double) num));
  }

  public enum AttrType
  {
    Null,
    SkillMult,
    MaxTier,
    CurTier,
    MaxCd,
    CurCd,
    CdReduceFix,
    CdReduce,
    Range,
    Duration,
    Dmg,
    SubtractCoolDown,
    SubtractCoolDownPercent,
    SkillMultOnlyTriggerOnce,
    CurEnergy,
    MaxEnergy,
    TriggerEnergy,
    ElementFlag,
    RangeFix,
    DmgFix,
    DurationFix,
    CostValue,
    SkillLv,
    Val1,
    Val2,
    Val3,
    Val4,
    Val5,
    Val6,
    Val7,
    Val8,
    Val9,
    Val10,
    IntervalTime,
    IntervalTimeFix,
    SkillCrit,
    SkillCritMult,
    SkillTriggerRate,
    SkillCritFix,
    SkillCritMultFix,
    SkillTriggerRateFix,
    SkillCritAdd,
    SkillCritMultAdd,
    SkillTriggerRateAdd,
    SkillSpeedFix,
    Val11,
    Val12,
    Val13,
    Val14,
    Val15,
    Val16,
    Val17,
    Val18,
    Val19,
    Val20,
    MaxCount,
  }

  public enum AttrLayer
  {
    Const,
    Base,
    BuffAdd,
    Final,
  }

  private struct AttributeConfig
  {
    public AttributeType WeaponModType;
    public SkillAttr.AttrType FixType;
    public SkillAttr.AttrType AddType;
    public Func<AllSkillSht, float> BaseValueGetter;
  }
}
