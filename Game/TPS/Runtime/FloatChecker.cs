// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FloatChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class FloatChecker : ISkillControlCondition
{
  public FloatChecker.Operator CheckerOperator;
  public float CheckerFloatTarget;

  protected abstract float CheckerFloatValue { get; set; }

  public virtual bool CanTrigger(SkillUnitBase skillUnit)
  {
    switch (this.CheckerOperator)
    {
      case FloatChecker.Operator.大于:
        return (double) this.CheckerFloatValue > (double) this.CheckerFloatTarget;
      case FloatChecker.Operator.大于等于:
        return (double) this.CheckerFloatValue >= (double) this.CheckerFloatTarget;
      case FloatChecker.Operator.等于:
        return (double) Mathf.Abs(this.CheckerFloatValue - this.CheckerFloatTarget) < 1.4012984643248171E-45;
      case FloatChecker.Operator.小于:
        return (double) this.CheckerFloatValue < (double) this.CheckerFloatTarget;
      case FloatChecker.Operator.小于等于:
        return (double) this.CheckerFloatValue <= (double) this.CheckerFloatTarget;
      case FloatChecker.Operator.不等于:
        return (double) this.CheckerFloatValue != (double) this.CheckerFloatTarget;
      default:
        return false;
    }
  }

  public enum Operator
  {
    大于,
    大于等于,
    等于,
    小于,
    小于等于,
    不等于,
  }
}
