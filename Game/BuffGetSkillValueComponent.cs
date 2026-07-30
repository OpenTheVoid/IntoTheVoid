// Decompiled with JetBrains decompiler
// Type: BuffGetSkillValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class BuffGetSkillValueComponent : BuffComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPInt skillIDParams;
  public SharedPFloat GetSetskillLv;
  public SharedPFloat R_Val1;
  public SharedPFloat R_Val2;
  public SharedPFloat R_Val3;
  public SharedPFloat R_Val4;
  public SharedPFloat R_Val5;
  public SharedPFloat R_Val6;
  public SharedPFloat R_Val7;
  public SharedPFloat R_Val8;
  public SharedPFloat R_Val9;
  public SharedPFloat R_Val10;
  public SharedPFloat R_HitRecoveryPower;
  public SharedPFloat R_Range;
  public SharedPFloat R_Duration;
  public SharedPFloat R_Dmg;
  public SharedPFloat R_IntervalTime;
  public SharedPFloat R_Cost;
  public SharedPFloat R_SkillLV;
  public SharedPBool IsModoVal;
  public SharedPFloat R_Val11;
  public SharedPFloat R_Val12;
  public SharedPFloat R_Val13;
  public SharedPFloat R_Val14;
  public SharedPFloat R_Val15;
  public SharedPFloat R_Val16;
  public SharedPFloat R_Val17;
  public SharedPFloat R_Val18;
  public SharedPFloat R_Val19;
  public SharedPFloat R_Val20;
  private bool isModoVal;

  public override void EditorInit()
  {
    this.R_Val1 = SharedPFloat.Acquire();
    this.R_Val2 = SharedPFloat.Acquire();
    this.R_Val3 = SharedPFloat.Acquire();
    this.R_Val4 = SharedPFloat.Acquire();
    this.R_Val5 = SharedPFloat.Acquire();
    this.R_Val6 = SharedPFloat.Acquire();
    this.R_Val7 = SharedPFloat.Acquire();
    this.R_Val8 = SharedPFloat.Acquire();
    this.R_Val9 = SharedPFloat.Acquire();
    this.R_Val10 = SharedPFloat.Acquire();
    this.R_HitRecoveryPower = SharedPFloat.Acquire();
    this.R_Range = SharedPFloat.Acquire();
    this.R_Duration = SharedPFloat.Acquire();
    this.R_Dmg = SharedPFloat.Acquire();
    this.R_IntervalTime = SharedPFloat.Acquire();
    this.R_Cost = SharedPFloat.Acquire();
    this.R_SkillLV = SharedPFloat.Acquire();
    this.IsModoVal = SharedPBool.Acquire();
    this.R_Val11 = SharedPFloat.Acquire();
    this.R_Val12 = SharedPFloat.Acquire();
    this.R_Val13 = SharedPFloat.Acquire();
    this.R_Val14 = SharedPFloat.Acquire();
    this.R_Val15 = SharedPFloat.Acquire();
    this.R_Val16 = SharedPFloat.Acquire();
    this.R_Val17 = SharedPFloat.Acquire();
    this.R_Val18 = SharedPFloat.Acquire();
    this.R_Val19 = SharedPFloat.Acquire();
    this.R_Val20 = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
    this.skillIDParams?.SafeSetReferenceID(uid);
    this.R_Val1?.SafeSetReferenceID(uid);
    this.R_Val2?.SafeSetReferenceID(uid);
    this.R_Val3?.SafeSetReferenceID(uid);
    this.R_Val4?.SafeSetReferenceID(uid);
    this.R_Val5?.SafeSetReferenceID(uid);
    this.R_Val6?.SafeSetReferenceID(uid);
    this.R_Val7?.SafeSetReferenceID(uid);
    this.R_Val8?.SafeSetReferenceID(uid);
    this.R_Val9?.SafeSetReferenceID(uid);
    this.R_Val10?.SafeSetReferenceID(uid);
    this.R_Val11?.SafeSetReferenceID(uid);
    this.R_Val12?.SafeSetReferenceID(uid);
    this.R_Val13?.SafeSetReferenceID(uid);
    this.R_Val14?.SafeSetReferenceID(uid);
    this.R_Val15?.SafeSetReferenceID(uid);
    this.R_Val16?.SafeSetReferenceID(uid);
    this.R_Val17?.SafeSetReferenceID(uid);
    this.R_Val18?.SafeSetReferenceID(uid);
    this.R_Val19?.SafeSetReferenceID(uid);
    this.R_Val20?.SafeSetReferenceID(uid);
    this.IsModoVal?.SafeSetReferenceID(uid);
    this.R_HitRecoveryPower?.SafeSetReferenceID(uid);
    this.R_Range?.SafeSetReferenceID(uid);
    this.R_Duration?.SafeSetReferenceID(uid);
    this.R_Dmg?.SafeSetReferenceID(uid);
    this.R_IntervalTime?.SafeSetReferenceID(uid);
    this.R_Cost?.SafeSetReferenceID(uid);
    this.GetSetskillLv?.SafeSetReferenceID(uid);
    this.R_SkillLV?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetSkillValueComponent skillValueComponent = ReferencePool.Acquire<BuffGetSkillValueComponent>();
    skillValueComponent.inputUnit = this.inputUnit?.Copy();
    skillValueComponent.skillIDParams = this.skillIDParams?.Copy();
    skillValueComponent.R_Val1 = this.R_Val1?.Copy();
    skillValueComponent.R_Val2 = this.R_Val2?.Copy();
    skillValueComponent.R_Val3 = this.R_Val3?.Copy();
    skillValueComponent.R_Val4 = this.R_Val4?.Copy();
    skillValueComponent.R_Val5 = this.R_Val5?.Copy();
    skillValueComponent.R_Val6 = this.R_Val6?.Copy();
    skillValueComponent.R_Val7 = this.R_Val7?.Copy();
    skillValueComponent.R_Val8 = this.R_Val8?.Copy();
    skillValueComponent.R_Val9 = this.R_Val9?.Copy();
    skillValueComponent.R_Val10 = this.R_Val10?.Copy();
    skillValueComponent.R_Val11 = this.R_Val11?.Copy();
    skillValueComponent.R_Val12 = this.R_Val12?.Copy();
    skillValueComponent.R_Val13 = this.R_Val13?.Copy();
    skillValueComponent.R_Val14 = this.R_Val14?.Copy();
    skillValueComponent.R_Val15 = this.R_Val15?.Copy();
    skillValueComponent.R_Val16 = this.R_Val16?.Copy();
    skillValueComponent.R_Val17 = this.R_Val17?.Copy();
    skillValueComponent.R_Val18 = this.R_Val18?.Copy();
    skillValueComponent.R_Val19 = this.R_Val19?.Copy();
    skillValueComponent.R_Val20 = this.R_Val20?.Copy();
    skillValueComponent.IsModoVal = this.IsModoVal?.Copy();
    skillValueComponent.R_HitRecoveryPower = this.R_HitRecoveryPower?.Copy();
    skillValueComponent.R_Range = this.R_Range?.Copy();
    skillValueComponent.R_Duration = this.R_Duration?.Copy();
    skillValueComponent.R_Dmg = this.R_Dmg?.Copy();
    skillValueComponent.R_IntervalTime = this.R_IntervalTime?.Copy();
    skillValueComponent.R_Cost = this.R_Cost?.Copy();
    skillValueComponent.GetSetskillLv = this.GetSetskillLv?.Copy();
    skillValueComponent.R_SkillLV = this.R_SkillLV?.Copy();
    return (IComponent) skillValueComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPInt skillIdParams = this.skillIDParams;
    if (skillIdParams != null)
      ((IReference) skillIdParams).Release();
    SharedPFloat rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPFloat rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPFloat rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPFloat rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPFloat rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPFloat rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPFloat rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPFloat rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPFloat rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPFloat rVal10 = this.R_Val10;
    if (rVal10 != null)
      ((IReference) rVal10).Release();
    SharedPFloat rVal11 = this.R_Val11;
    if (rVal11 != null)
      ((IReference) rVal11).Release();
    SharedPFloat rVal12 = this.R_Val12;
    if (rVal12 != null)
      ((IReference) rVal12).Release();
    SharedPFloat rVal13 = this.R_Val13;
    if (rVal13 != null)
      ((IReference) rVal13).Release();
    SharedPFloat rVal14 = this.R_Val14;
    if (rVal14 != null)
      ((IReference) rVal14).Release();
    SharedPFloat rVal15 = this.R_Val15;
    if (rVal15 != null)
      ((IReference) rVal15).Release();
    SharedPFloat rVal16 = this.R_Val16;
    if (rVal16 != null)
      ((IReference) rVal16).Release();
    SharedPFloat rVal17 = this.R_Val17;
    if (rVal17 != null)
      ((IReference) rVal17).Release();
    SharedPFloat rVal18 = this.R_Val18;
    if (rVal18 != null)
      ((IReference) rVal18).Release();
    SharedPFloat rVal19 = this.R_Val19;
    if (rVal19 != null)
      ((IReference) rVal19).Release();
    SharedPFloat rVal20 = this.R_Val20;
    if (rVal20 != null)
      ((IReference) rVal20).Release();
    SharedPBool isModoVal = this.IsModoVal;
    if (isModoVal != null)
      ((IReference) isModoVal).Release();
    SharedPFloat hitRecoveryPower = this.R_HitRecoveryPower;
    if (hitRecoveryPower != null)
      ((IReference) hitRecoveryPower).Release();
    SharedPFloat rRange = this.R_Range;
    if (rRange != null)
      ((IReference) rRange).Release();
    SharedPFloat rDuration = this.R_Duration;
    if (rDuration != null)
      ((IReference) rDuration).Release();
    SharedPFloat rDmg = this.R_Dmg;
    if (rDmg != null)
      ((IReference) rDmg).Release();
    SharedPFloat rIntervalTime = this.R_IntervalTime;
    if (rIntervalTime != null)
      ((IReference) rIntervalTime).Release();
    SharedPFloat rCost = this.R_Cost;
    if (rCost != null)
      ((IReference) rCost).Release();
    SharedPFloat getSetskillLv = this.GetSetskillLv;
    if (getSetskillLv != null)
      ((IReference) getSetskillLv).Release();
    SharedPFloat rSkillLv = this.R_SkillLV;
    if (rSkillLv == null)
      return;
    ((IReference) rSkillLv).Release();
  }

  public override bool OnEnter()
  {
    this.R_Val1?.SetValue(0.0f);
    this.R_Val2?.SetValue(0.0f);
    this.R_Val3?.SetValue(0.0f);
    this.R_Val4?.SetValue(0.0f);
    this.R_Val5?.SetValue(0.0f);
    this.R_Val6?.SetValue(0.0f);
    this.R_Val7?.SetValue(0.0f);
    this.R_Val8?.SetValue(0.0f);
    this.R_Val9?.SetValue(0.0f);
    this.R_Val10?.SetValue(0.0f);
    this.R_HitRecoveryPower?.SetValue(0.0f);
    this.R_Range?.SetValue(0.0f);
    this.R_Duration?.SetValue(0.0f);
    this.R_Dmg?.SetValue(0.0f);
    this.R_IntervalTime?.SetValue(0.0f);
    this.R_Cost?.SetValue(0.0f);
    this.R_SkillLV?.SetValue(0.0f);
    SharedPBool isModoVal = this.IsModoVal;
    this.isModoVal = isModoVal != null && isModoVal.GetValue();
    if (this.isModoVal)
    {
      this.R_Val10?.SetValue(0.0f);
      this.R_Val11?.SetValue(0.0f);
      this.R_Val12?.SetValue(0.0f);
      this.R_Val13?.SetValue(0.0f);
      this.R_Val14?.SetValue(0.0f);
      this.R_Val15?.SetValue(0.0f);
      this.R_Val16?.SetValue(0.0f);
      this.R_Val17?.SetValue(0.0f);
      this.R_Val18?.SetValue(0.0f);
      this.R_Val19?.SetValue(0.0f);
      this.R_Val20?.SetValue(0.0f);
    }
    int id = 0;
    BeUnit beUnit = this.inputUnit?.Value ?? this.m_Buff.OriginalCreator;
    if (beUnit == null)
    {
      LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 目标单位无效: {(this.inputUnit?.Value == null ? (object) "inputUnit.Value和m_Entity.OriginalCreator均为null" : (object) "m_Entity.OriginalCreator为null")}");
      return false;
    }
    if ((beUnit is CharacterUnit ? 0 : (!(beUnit is AlliedUnit) ? 1 : 0)) != 0)
    {
      SharedPInt skillIdParams = this.skillIDParams;
      int excelId = skillIdParams != null ? skillIdParams.Value : 0;
      if (excelId == 0)
      {
        SkillUnitBase skillUnit;
        if (!Singleton<ContextManager>.instance.BuffTryGetSkillData(this.m_Buff, out skillUnit))
        {
          LogManager.BCLogError($"ERROR --> Check [Buff] ID:[{this.m_Buff.ExcelID}] UID:[{this.m_Buff.UID}]: @策划 获取技能数据错误,此Buff不是技能创建");
          return false;
        }
        excelId = skillUnit.ExcelID;
      }
      AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(excelId);
      if (allSkillSht == null)
      {
        LogManager.LogError($"@没有发现AllSkillSht id={excelId}");
      }
      else
      {
        this.ClearPropertyModValue(Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(excelId));
        this.R_Range?.SetValue(allSkillSht.Range);
        this.R_Duration?.SetValue(allSkillSht.Duration);
        this.R_Dmg?.SetValue(allSkillSht.Dmg);
        this.R_IntervalTime?.SetValue(allSkillSht.IntervalTime);
        this.R_HitRecoveryPower?.SetValue(allSkillSht.HitRecoveryPower);
      }
    }
    else
    {
      SkillUnitBase skillUnitBase;
      if (this.skillIDParams != null && this.skillIDParams.Value > 0)
      {
        id = this.skillIDParams.Value;
        Singleton<SkillManager>.GetInstance().TryGetSkillComponentExclusive(id, beUnit, out skillUnitBase);
      }
      else if (!Singleton<ContextManager>.instance.BuffTryGetSkillData(this.m_Buff, out skillUnitBase))
      {
        LogManager.BCLogError($"ERROR --> Check [Buff] ID:[{this.m_Buff.ExcelID}] UID:[{this.m_Buff.UID}]: @策划 获取技能数据错误,此Buff不是技能创建");
        return false;
      }
      if (skillUnitBase == null)
      {
        LogManager.BCLogError($"ERROR --> Check [Buff] ID:[{this.m_Buff.ExcelID}] UID:[{this.m_Buff.UID}]: @策划 获取技能数据错误,此Buff不是技能创建+{beUnit.ExcelID}+{id}");
        return false;
      }
      float[] multVals = (float[]) null;
      float[] addVals = (float[]) null;
      float rangeMult = 1f;
      float durMult = 1f;
      float dmgMult = 1f;
      float interTimeMult = 1f;
      float rangeAdd = 0.0f;
      float durAdd = 0.0f;
      float dmgAdd = 0.0f;
      float interTimeAdd = 0.0f;
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter(beUnit);
      AllSkillSht skillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(skillUnitBase.ExcelID);
      if (skillSht == null)
        LogManager.LogError($"@没有发现AllSkillSht id={skillUnitBase.ExcelID}");
      else
        skillSht.GetSkillValNum(itemDataByCharacter, skillUnitBase.OriginalCreator.BeUnitToFriendCampType(), out multVals, out addVals, out rangeMult, out rangeAdd, out durMult, out durAdd, out dmgMult, out dmgAdd, out interTimeMult, out interTimeAdd);
      SharedPFloat getSetskillLv = this.GetSetskillLv;
      float skillLv = getSetskillLv != null ? getSetskillLv.GetValue() : 0.0f;
      if ((double) skillLv != 0.0)
      {
        float[] values = new float[24];
        SkillAttr.AttrType attrType = SkillAttr.AttrType.Null;
        string[] strArray = new string[24]
        {
          "1",
          "2",
          "3",
          "4",
          "5",
          "6",
          "7",
          "8",
          "9",
          "10",
          "11",
          "12",
          "13",
          "14",
          "15",
          "16",
          "17",
          "18",
          "19",
          "20",
          "R",
          "D",
          "Dmg",
          "I"
        };
        for (int index = 0; index < strArray.Length; ++index)
          skillSht.GetSkillValByLv(strArray[index], (int) skillLv, ref values[index], ref attrType);
        this.SetSkillValues(values, multVals, addVals, rangeMult, rangeAdd, durMult, durAdd, dmgMult, dmgAdd, interTimeMult, interTimeAdd);
      }
      else if (skillUnitBase.OriginalCreator.GetSkillAttrsArray(skillUnitBase.ExcelID, SkillAttr.s_AttrTypes, SkillAttr.s_ResultsArray))
        this.SetSkillValues(SkillAttr.s_ResultsArray, multVals, addVals, rangeMult, rangeAdd, durMult, durAdd, dmgMult, dmgAdd, interTimeMult, interTimeAdd);
      this.R_HitRecoveryPower?.SetValue(skillUnitBase.HitRecoveryPower);
      this.R_Cost?.SetValue(skillUnitBase.OriginalCreator.GetSkillAttr(skillUnitBase.ExcelID, SkillAttr.AttrType.CostValue));
      this.R_SkillLV?.SetValue(beUnit.GetSkillAttr(skillUnitBase.ExcelID, SkillAttr.AttrType.SkillLv));
    }
    return base.OnEnter();
  }

  private void SetSkillValues(
    float[] values,
    float[] multValArray,
    float[] addValArray,
    float rangeMult,
    float rangeAdd,
    float durMult,
    float durAdd,
    float dmgMult,
    float dmgAdd,
    float interTimeMult,
    float interTimeAdd)
  {
    if (values == null || values.Length < 14)
      return;
    for (int index = 0; index < 10; ++index)
      this.SetPropertyValue(index, values[index] * multValArray[index] + addValArray[index]);
    if (this.isModoVal)
    {
      for (int index = 10; index < 20; ++index)
        this.SetPropertyModValue(index, values[index] * multValArray[index] + addValArray[index]);
    }
    this.R_Range?.SetValue(values[20] * rangeMult + rangeAdd);
    this.R_Duration?.SetValue(values[21] * durMult + durAdd);
    this.R_Dmg?.SetValue(values[22] * dmgMult + dmgAdd);
    this.R_IntervalTime?.SetValue(values[23] * interTimeMult + interTimeAdd);
  }

  private void SetPropertyValue(int index, float value)
  {
    switch (index)
    {
      case 0:
        this.R_Val1?.SetValue(value);
        break;
      case 1:
        this.R_Val2?.SetValue(value);
        break;
      case 2:
        this.R_Val3?.SetValue(value);
        break;
      case 3:
        this.R_Val4?.SetValue(value);
        break;
      case 4:
        this.R_Val5?.SetValue(value);
        break;
      case 5:
        this.R_Val6?.SetValue(value);
        break;
      case 6:
        this.R_Val7?.SetValue(value);
        break;
      case 7:
        this.R_Val8?.SetValue(value);
        break;
      case 8:
        this.R_Val9?.SetValue(value);
        break;
      case 9:
        this.R_Val10?.SetValue(value);
        break;
    }
  }

  private void SetPropertyModValue(int index, float value)
  {
    switch (index)
    {
      case 10:
        this.R_Val11?.SetValue(value);
        break;
      case 11:
        this.R_Val12?.SetValue(value);
        break;
      case 12:
        this.R_Val13?.SetValue(value);
        break;
      case 13:
        this.R_Val14?.SetValue(value);
        break;
      case 14:
        this.R_Val15?.SetValue(value);
        break;
      case 15:
        this.R_Val16?.SetValue(value);
        break;
      case 16 /*0x10*/:
        this.R_Val17?.SetValue(value);
        break;
      case 17:
        this.R_Val18?.SetValue(value);
        break;
      case 18:
        this.R_Val19?.SetValue(value);
        break;
      case 19:
        this.R_Val20?.SetValue(value);
        break;
    }
  }

  private void ClearPropertyModValue(AllValueSht data)
  {
    this.R_Val1?.SetValue(data.Val_1);
    this.R_Val2?.SetValue(data.Val_2);
    this.R_Val3?.SetValue(data.Val_3);
    this.R_Val4?.SetValue(data.Val_4);
    this.R_Val5?.SetValue(data.Val_5);
    this.R_Val6?.SetValue(data.Val_6);
    this.R_Val7?.SetValue(data.Val_7);
    this.R_Val8?.SetValue(data.Val_8);
    this.R_Val9?.SetValue(data.Val_9);
    this.R_Val10?.SetValue(data.Val_10);
    if (!this.isModoVal)
      return;
    this.R_Val11?.SetValue(data.Val_11);
    this.R_Val12?.SetValue(data.Val_12);
    this.R_Val13?.SetValue(data.Val_13);
    this.R_Val14?.SetValue(data.Val_14);
    this.R_Val15?.SetValue(data.Val_15);
    this.R_Val16?.SetValue(data.Val_16);
    this.R_Val17?.SetValue(data.Val_17);
    this.R_Val18?.SetValue(data.Val_18);
    this.R_Val19?.SetValue(data.Val_19);
    this.R_Val20?.SetValue(data.Val_20);
  }
}
