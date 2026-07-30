// Decompiled with JetBrains decompiler
// Type: GetSkillValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Profiling;

#nullable disable
public class GetSkillValueComponent : EntityComponentBase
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
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (GetSkillValueComponent));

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
    this.inputUnit = SharedPBeUnit.Acquire();
    this.skillIDParams = SharedPInt.Acquire();
    this.GetSetskillLv = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is EntityUnit beEntity))
      return;
    int uid = beEntity.UID;
    using (GetSkillValueComponent.s_PreparePerfMarker.Auto())
    {
      this.R_Val1?.SetValue(uid, 0.0f);
      this.R_Val2?.SetValue(uid, 0.0f);
      this.R_Val3?.SetValue(uid, 0.0f);
      this.R_Val4?.SetValue(uid, 0.0f);
      this.R_Val5?.SetValue(uid, 0.0f);
      this.R_Val6?.SetValue(uid, 0.0f);
      this.R_Val7?.SetValue(uid, 0.0f);
      this.R_Val8?.SetValue(uid, 0.0f);
      this.R_Val9?.SetValue(uid, 0.0f);
      this.R_HitRecoveryPower?.SetValue(uid, 0.0f);
      this.R_Range?.SetValue(uid, 0.0f);
      this.R_Duration?.SetValue(uid, 0.0f);
      this.R_Dmg?.SetValue(uid, 0.0f);
      this.R_IntervalTime?.SetValue(uid, 0.0f);
      this.R_SkillLV?.SetValue(uid, 0.0f);
      SharedPBool isModoVal1 = this.IsModoVal;
      bool isModoVal2 = isModoVal1 != null && isModoVal1.GetValue(uid);
      if (isModoVal2)
      {
        this.R_Val10?.SetValue(uid, 0.0f);
        this.R_Val11?.SetValue(uid, 0.0f);
        this.R_Val12?.SetValue(uid, 0.0f);
        this.R_Val13?.SetValue(uid, 0.0f);
        this.R_Val14?.SetValue(uid, 0.0f);
        this.R_Val15?.SetValue(uid, 0.0f);
        this.R_Val16?.SetValue(uid, 0.0f);
        this.R_Val17?.SetValue(uid, 0.0f);
        this.R_Val18?.SetValue(uid, 0.0f);
        this.R_Val19?.SetValue(uid, 0.0f);
        this.R_Val20?.SetValue(uid, 0.0f);
      }
      BeUnit caster = this.inputUnit?.GetValue(uid) ?? beEntity.OriginalCreator;
      if (caster == null)
        LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 目标单位无效: {(this.inputUnit?.GetValue(uid) == null ? (object) "inputUnit.Value和entity.OriginalCreator均为null" : (object) "entity.OriginalCreator为null")}");
      else if ((caster is CharacterUnit ? 0 : (!(caster is AlliedUnit) ? 1 : 0)) != 0)
      {
        SharedPInt skillIdParams = this.skillIDParams;
        int excelId = skillIdParams != null ? skillIdParams.GetValue(uid) : 0;
        if (excelId == 0)
        {
          if (beEntity == null)
          {
            LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 实体为null");
            return;
          }
          SkillUnitBase skillUnit;
          if (!Singleton<ContextManager>.instance.TryGetSkillData(beEntity, out skillUnit))
            return;
          excelId = skillUnit.ExcelID;
        }
        AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(excelId);
        if (allSkillSht == null)
        {
          LogManager.LogError($"@没有发现AllSkillSht id={excelId}");
        }
        else
        {
          AllValueSht data = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(excelId);
          this.ClearPropertyModValue(uid, data, isModoVal2);
          this.R_Range?.SetValue(uid, allSkillSht.Range);
          this.R_Duration?.SetValue(uid, allSkillSht.Duration);
          this.R_Dmg?.SetValue(uid, allSkillSht.Dmg);
          this.R_IntervalTime?.SetValue(uid, allSkillSht.IntervalTime);
          this.R_HitRecoveryPower?.SetValue(uid, allSkillSht.HitRecoveryPower);
        }
      }
      else
      {
        SharedPInt skillIdParams = this.skillIDParams;
        int id = skillIdParams != null ? skillIdParams.GetValue(uid) : 0;
        SkillUnitBase skillUnitBase;
        if (id > 0)
        {
          if (!Singleton<SkillManager>.GetInstance().TryGetSkillComponentExclusive(id, caster, out skillUnitBase))
          {
            LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 技能ID:{id}不存在或获取失败");
            return;
          }
        }
        else
        {
          if (beEntity == null)
          {
            LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 实体为null");
            return;
          }
          if (!Singleton<ContextManager>.instance.TryGetSkillData(beEntity, out skillUnitBase))
            return;
        }
        if (skillUnitBase == null || skillUnitBase.OriginalCreator == null)
        {
          LogManager.LogError($"@策划 获取技能数据错误{this.OwnerExcelID}, 技能或技能创建者为空");
        }
        else
        {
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
          AllSkillSht skillSht = Singleton<ExcelDataLoader>.instance.Get<AllSkillSht>(skillUnitBase.ExcelID);
          ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter(skillUnitBase.OriginalCreator);
          if (skillSht == null)
            LogManager.LogError($"@没有发现AllSkillSht id={skillUnitBase.ExcelID}");
          else
            skillSht.GetSkillValNum(itemDataByCharacter, skillUnitBase.OriginalCreator.BeUnitToFriendCampType(), out multVals, out addVals, out rangeMult, out rangeAdd, out durMult, out durAdd, out dmgMult, out dmgAdd, out interTimeMult, out interTimeAdd);
          SharedPFloat getSetskillLv = this.GetSetskillLv;
          float skillLv = getSetskillLv != null ? getSetskillLv.GetValue(uid) : 0.0f;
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
            this.SetSkillValues(uid, values, multVals, addVals, rangeMult, rangeAdd, durMult, durAdd, dmgMult, dmgAdd, interTimeMult, interTimeAdd, isModoVal2);
          }
          else if (skillUnitBase.OriginalCreator.GetSkillAttrsArray(skillUnitBase.ExcelID, SkillAttr.s_AttrTypes, SkillAttr.s_ResultsArray))
            this.SetSkillValues(uid, SkillAttr.s_ResultsArray, multVals, addVals, rangeMult, rangeAdd, durMult, durAdd, dmgMult, dmgAdd, interTimeMult, interTimeAdd, isModoVal2);
          this.R_HitRecoveryPower?.SetValue(uid, skillUnitBase.HitRecoveryPower);
          this.R_SkillLV?.SetValue(uid, caster.GetSkillAttr(skillUnitBase.ExcelID, SkillAttr.AttrType.SkillLv));
        }
      }
    }
  }

  public override bool OnEnter() => base.OnEnter();

  private void SetSkillValues(
    int uid,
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
    float interTimeAdd,
    bool isModoVal)
  {
    if (values == null || values.Length < 14)
      return;
    for (int index = 0; index < 10; ++index)
      this.SetPropertyValue(uid, index, values[index] * multValArray[index] + addValArray[index]);
    if (isModoVal)
    {
      for (int index = 10; index < 20; ++index)
        this.SetPropertyModValue(uid, index, values[index] * multValArray[index] + addValArray[index]);
    }
    this.R_Range?.SetValue(uid, values[20] * rangeMult + rangeAdd);
    this.R_Duration?.SetValue(uid, values[21] * durMult + durAdd);
    this.R_Dmg?.SetValue(uid, values[22] * dmgMult + dmgAdd);
    this.R_IntervalTime?.SetValue(uid, values[23] * interTimeMult + interTimeAdd);
  }

  private void SetPropertyValue(int uid, int index, float value)
  {
    switch (index)
    {
      case 0:
        this.R_Val1?.SetValue(uid, value);
        break;
      case 1:
        this.R_Val2?.SetValue(uid, value);
        break;
      case 2:
        this.R_Val3?.SetValue(uid, value);
        break;
      case 3:
        this.R_Val4?.SetValue(uid, value);
        break;
      case 4:
        this.R_Val5?.SetValue(uid, value);
        break;
      case 5:
        this.R_Val6?.SetValue(uid, value);
        break;
      case 6:
        this.R_Val7?.SetValue(uid, value);
        break;
      case 7:
        this.R_Val8?.SetValue(uid, value);
        break;
      case 8:
        this.R_Val9?.SetValue(uid, value);
        break;
      case 9:
        this.R_Val10?.SetValue(uid, value);
        break;
    }
  }

  private void SetPropertyModValue(int uid, int index, float value)
  {
    switch (index)
    {
      case 10:
        this.R_Val11?.SetValue(uid, value);
        break;
      case 11:
        this.R_Val12?.SetValue(uid, value);
        break;
      case 12:
        this.R_Val13?.SetValue(uid, value);
        break;
      case 13:
        this.R_Val14?.SetValue(uid, value);
        break;
      case 14:
        this.R_Val15?.SetValue(uid, value);
        break;
      case 15:
        this.R_Val16?.SetValue(uid, value);
        break;
      case 16 /*0x10*/:
        this.R_Val17?.SetValue(uid, value);
        break;
      case 17:
        this.R_Val18?.SetValue(uid, value);
        break;
      case 18:
        this.R_Val19?.SetValue(uid, value);
        break;
      case 19:
        this.R_Val20?.SetValue(uid, value);
        break;
    }
  }

  private void ClearPropertyModValue(int uid, AllValueSht data, bool isModoVal)
  {
    this.R_Val1?.SetValue(uid, data.Val_1);
    this.R_Val2?.SetValue(uid, data.Val_2);
    this.R_Val3?.SetValue(uid, data.Val_3);
    this.R_Val4?.SetValue(uid, data.Val_4);
    this.R_Val5?.SetValue(uid, data.Val_5);
    this.R_Val6?.SetValue(uid, data.Val_6);
    this.R_Val7?.SetValue(uid, data.Val_7);
    this.R_Val8?.SetValue(uid, data.Val_8);
    this.R_Val9?.SetValue(uid, data.Val_9);
    this.R_Val10?.SetValue(uid, data.Val_10);
    if (!isModoVal)
      return;
    this.R_Val11?.SetValue(uid, data.Val_11);
    this.R_Val12?.SetValue(uid, data.Val_12);
    this.R_Val13?.SetValue(uid, data.Val_13);
    this.R_Val14?.SetValue(uid, data.Val_14);
    this.R_Val15?.SetValue(uid, data.Val_15);
    this.R_Val16?.SetValue(uid, data.Val_16);
    this.R_Val17?.SetValue(uid, data.Val_17);
    this.R_Val18?.SetValue(uid, data.Val_18);
    this.R_Val19?.SetValue(uid, data.Val_19);
    this.R_Val20?.SetValue(uid, data.Val_20);
  }
}
