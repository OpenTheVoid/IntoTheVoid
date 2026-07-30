// Decompiled with JetBrains decompiler
// Type: CondFloatChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CondFloatChecker : CondFloatCheckerBase
{
  public SharedPFloat R_Value;
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public SharedPFloat CheckValue;

  public override void EditorInit()
  {
    this.R_Value = SharedPFloat.Acquire();
    this.CheckValue = SharedPFloat.Acquire();
  }

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatValue(BaseUnit unit) => this.R_Value.GetValue(unit.UID);

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override float GetCheckerFloatTarget(int uid) => this.CheckValue.GetValue(uid);
}
