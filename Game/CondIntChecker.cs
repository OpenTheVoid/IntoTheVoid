// Decompiled with JetBrains decompiler
// Type: CondIntChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CondIntChecker : CondIntCheckerBase
{
  public SharedPInt R_Value;
  public CondIntCheckerBase.Operator TheOperator = CondIntCheckerBase.Operator.小于等于;
  public SharedPInt CheckValue;

  public override void EditorInit()
  {
    this.R_Value = SharedPInt.Acquire();
    this.CheckValue = SharedPInt.Acquire();
  }

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override int GetCheckerIntValue(BaseUnit unit) => this.R_Value.GetValue(unit.UID);

  protected override CondIntCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override int GetCheckerIntTarget(int uid) => this.CheckValue.GetValue(uid);
}
