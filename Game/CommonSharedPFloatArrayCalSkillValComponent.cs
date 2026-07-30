// Decompiled with JetBrains decompiler
// Type: CommonSharedPFloatArrayCalSkillValComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;

#nullable disable
public class CommonSharedPFloatArrayCalSkillValComponent : CommonComponentBase
{
  public SharedPFloatArray2 Value12;
  public SharedPFloat Value2;
  public SharedPFloat Value3;
  public SharedPFloatArray2 R_result2;
  public SharedPBool R_absResult;
  public SpecifyCalType _calType = SpecifyCalType.Additive;

  public override void EditorInit()
  {
    this.Value12 = SharedPFloatArray2.Acquire();
    this.R_result2 = SharedPFloatArray2.Acquire();
    this.Value2 = SharedPFloat.EditorAcquire(1f);
    this.R_absResult = SharedPBool.Acquire();
    this.Value3 = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Value12?.SafeSetReferenceID(uid);
    this.Value2?.SafeSetReferenceID(uid);
    this.R_result2?.SafeSetReferenceID(uid);
    this.R_absResult?.SafeSetReferenceID(uid);
    this.Value3?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSharedPFloatArrayCalSkillValComponent skillValComponent = ReferencePool.Acquire<CommonSharedPFloatArrayCalSkillValComponent>();
    skillValComponent.Value12 = this.Value12?.Copy();
    skillValComponent.Value2 = this.Value2?.Copy();
    skillValComponent.R_result2 = this.R_result2?.Copy();
    skillValComponent.R_absResult = this.R_absResult?.Copy();
    skillValComponent.Value3 = this.Value3?.Copy();
    skillValComponent._calType = this._calType;
    return (IComponent) skillValComponent;
  }

  public override void Clear()
  {
    SharedPFloatArray2 reference1 = this.Value12;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPFloat reference2 = this.Value2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPFloat reference3 = this.Value3;
    if (reference3 != null)
      ((IReference) reference3).Release();
    SharedPFloatArray2 rResult2 = this.R_result2;
    if (rResult2 != null)
      ((IReference) rResult2).Release();
    SharedPBool rAbsResult = this.R_absResult;
    if (rAbsResult == null)
      return;
    ((IReference) rAbsResult).Release();
  }

  public override bool OnEnter()
  {
    if (this.Value12 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray技能伤害专属计算组件] 组件 Value1 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    if (this.Value2 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray技能伤害专属计算组件] 组件 Value2 == null @ID:{this.Self?.ExcelID} ");
      return false;
    }
    if (this.Value3 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray技能伤害专属计算组件] 组件 Value3 == null @ID:{this.Self?.ExcelID} ");
      return false;
    }
    if (this.Owner == null)
      return false;
    SharedPBool rAbsResult = this.R_absResult;
    int num1 = rAbsResult != null ? (rAbsResult.Value ? 1 : 0) : 0;
    float d1 = this.Value2.Value;
    float num2 = d1;
    float[] source = this.Value12.Value;
    float d2 = this.Value3.Value;
    if (double.IsNaN((double) d2))
    {
      d2 = 0.0f;
      LogManager.UnitLogError((BaseUnit) this.Owner, $"@策划 value3[通用FloatArray技能伤害专属计算组件],伤害为NaN,请检查配置 {this.OwnerExcelID}");
    }
    if (double.IsNaN((double) d1))
    {
      d1 = 0.0f;
      LogManager.UnitLogError((BaseUnit) this.Owner, $"@策划 value2[通用FloatArray技能伤害专属计算组件],伤害为NaN,请检查配置 {this.OwnerExcelID}");
    }
    if (double.IsNaN((double) source[0]))
    {
      source[0] = 1f;
      LogManager.UnitLogError((BaseUnit) this.Owner, $"@策划 value1[通用FloatArray技能伤害专属计算组件],伤害为NaN,请检查配置 {this.OwnerExcelID}");
    }
    else if ((double) source[0] == 0.0)
      source[0] = 1f;
    float[] numArray = new float[source.Length];
    if (num1 != 0)
    {
      for (int index = 0; index < source.Length; ++index)
        numArray[index] = (double) d2 != 0.0 ? source[index] / ((IEnumerable<float>) source).Sum() * d2 : 0.0f;
      this.R_result2.SetValue(numArray);
    }
    else
    {
      float num3 = d2 / (((IEnumerable<float>) this.Value12.Value).Sum() * d1);
      switch (this._calType)
      {
        case SpecifyCalType.Multi:
          for (int index = 0; index < source.Length; ++index)
            numArray[index] = source[index] * num3;
          this.R_result2.SetValue(numArray);
          break;
        case SpecifyCalType.Add:
          for (int index = 0; index < source.Length; ++index)
            numArray[index] = source[index] + num3;
          this.R_result2.SetValue(numArray);
          break;
        case SpecifyCalType.Subtract:
          for (int index = 0; index < source.Length; ++index)
            numArray[index] = source[index] - num3;
          this.R_result2.SetValue(numArray);
          break;
        case SpecifyCalType.Divide:
          if ((double) num3 == 0.0)
          {
            LogManager.LogError($"@策划 @ID:{this.Self?.ExcelID}[通用FloatArray技能伤害专属计算组件] 组件 除数 Value2 == 0");
            return false;
          }
          for (int index = 0; index < source.Length; ++index)
            numArray[index] = source[index] / num3;
          this.R_result2.SetValue(numArray);
          break;
        case SpecifyCalType.Additive:
          for (int index = 0; index < source.Length; ++index)
            numArray[index] = (float) ((double) source[index] * (double) num2 * (1.0 + (double) num3));
          this.R_result2.SetValue(numArray);
          break;
        case SpecifyCalType.Pow:
          for (int index = 0; index < source.Length; ++index)
          {
            float y = num3;
            numArray[index] = (float) Math.Pow((double) source[index], (double) y);
          }
          this.R_result2.SetValue(numArray);
          break;
        default:
          LogManager.LogError($"未实现{this._calType}");
          break;
      }
    }
    return base.OnEnter();
  }
}
