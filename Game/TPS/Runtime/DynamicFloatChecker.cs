// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicFloatChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynamicFloatChecker : DynamicParamsChecker
{
  public EditorDynamicFloat FloatValue;
  public float CheckerFloatTarget;

  public override bool CanTrigger(SkillUnitBase skillUnit)
  {
    float num = this.FloatValue.GetValue(skillUnit.ExcelID, skillUnit.UID);
    switch (this.CheckerOperator)
    {
      case DynamicParamsChecker.Operator.大于:
        return (double) num > (double) this.CheckerFloatTarget;
      case DynamicParamsChecker.Operator.大于等于:
        return (double) num >= (double) this.CheckerFloatTarget;
      case DynamicParamsChecker.Operator.等于:
        return (double) Mathf.Abs(num - this.CheckerFloatTarget) < 1.4012984643248171E-45;
      case DynamicParamsChecker.Operator.小于:
        return (double) num < (double) this.CheckerFloatTarget;
      case DynamicParamsChecker.Operator.小于等于:
        return (double) num <= (double) this.CheckerFloatTarget;
      case DynamicParamsChecker.Operator.不等于:
        return (double) Mathf.Abs(num - this.CheckerFloatTarget) >= 1.4012984643248171E-45;
      default:
        return false;
    }
  }
}
