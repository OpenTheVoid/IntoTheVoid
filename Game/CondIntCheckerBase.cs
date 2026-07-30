// Decompiled with JetBrains decompiler
// Type: CondIntCheckerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public abstract class CondIntCheckerBase : ConditionBase
{
  protected virtual int GetCheckerIntValue(BaseUnit unit) => 0;

  protected abstract CondIntCheckerBase.Operator CheckerOperator { get; }

  protected virtual int GetCheckerIntTarget(int uid) => 0;

  public override bool OnCondition() => this.OnCondition(this.beUnit);

  public override bool OnCondition(BaseUnit unit)
  {
    this.UpdateBeUnit(unit);
    if (unit == null)
      return false;
    int uid = unit.UID;
    int checkerIntValue = this.GetCheckerIntValue(unit);
    int checkerIntTarget = this.GetCheckerIntTarget(uid);
    switch (this.CheckerOperator)
    {
      case CondIntCheckerBase.Operator.大于:
        return checkerIntValue > checkerIntTarget;
      case CondIntCheckerBase.Operator.大于等于:
        return checkerIntValue >= checkerIntTarget;
      case CondIntCheckerBase.Operator.小于:
        return checkerIntValue < checkerIntTarget;
      case CondIntCheckerBase.Operator.小于等于:
        return checkerIntValue <= checkerIntTarget;
      case CondIntCheckerBase.Operator.等于:
        return checkerIntValue == checkerIntTarget;
      case CondIntCheckerBase.Operator.不等于:
        return checkerIntValue != checkerIntTarget;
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
