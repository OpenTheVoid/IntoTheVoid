// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicIntChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class DynamicIntChecker : DynamicParamsChecker
{
  public EditorDynamicInt IntValue;
  public int TargetInt;

  public override bool CanTrigger(SkillUnitBase skillUnit)
  {
    int num = this.IntValue.GetValue(skillUnit.ExcelID, skillUnit.UID);
    switch (this.CheckerOperator)
    {
      case DynamicParamsChecker.Operator.大于:
        return num > this.TargetInt;
      case DynamicParamsChecker.Operator.大于等于:
        return num >= this.TargetInt;
      case DynamicParamsChecker.Operator.等于:
        return num == this.TargetInt;
      case DynamicParamsChecker.Operator.小于:
        return num < this.TargetInt;
      case DynamicParamsChecker.Operator.小于等于:
        return num <= this.TargetInt;
      case DynamicParamsChecker.Operator.不等于:
        return num != this.TargetInt;
      default:
        return false;
    }
  }
}
