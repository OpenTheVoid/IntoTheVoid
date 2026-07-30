// Decompiled with JetBrains decompiler
// Type: CondFloatCheckerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public abstract class CondFloatCheckerBase : ConditionBase
{
  protected virtual float GetCheckerFloatValue(BaseUnit unit) => 0.0f;

  protected abstract CondFloatCheckerBase.Operator CheckerOperator { get; }

  protected virtual float GetCheckerFloatTarget(int uid) => 0.0f;

  public override bool OnCondition() => this.OnCondition(this.beUnit);

  public override bool OnCondition(BaseUnit unit)
  {
    this.UpdateBeUnit(unit);
    if (unit == null)
      return false;
    int uid = unit.UID;
    float checkerFloatValue = this.GetCheckerFloatValue(unit);
    float checkerFloatTarget = this.GetCheckerFloatTarget(uid);
    switch (this.CheckerOperator)
    {
      case CondFloatCheckerBase.Operator.大于:
        return (double) checkerFloatValue > (double) checkerFloatTarget;
      case CondFloatCheckerBase.Operator.大于等于:
        return (double) checkerFloatValue >= (double) checkerFloatTarget;
      case CondFloatCheckerBase.Operator.小于:
        return (double) checkerFloatValue < (double) checkerFloatTarget;
      case CondFloatCheckerBase.Operator.小于等于:
        return (double) checkerFloatValue <= (double) checkerFloatTarget;
      case CondFloatCheckerBase.Operator.等于:
        return (double) Mathf.Abs(checkerFloatValue - checkerFloatTarget) < 1.4012984643248171E-45;
      case CondFloatCheckerBase.Operator.不等于:
        return (double) checkerFloatValue != (double) checkerFloatTarget;
      default:
        return false;
    }
  }

  public enum Operator
  {
    大于,
    大于等于,
    小于,
    小于等于,
    等于,
    不等于,
  }
}
