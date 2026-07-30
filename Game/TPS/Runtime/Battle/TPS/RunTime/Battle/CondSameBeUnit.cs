// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.TPS.RunTime.Battle.CondSameBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle.TPS.RunTime.Battle;

public class CondSameBeUnit : CondIntCheckerBase
{
  public SharedPBeUnit Origin;
  public CondIntCheckerBase.Operator TheOperator;
  public SharedPBeUnit Target;

  public override void EditorInit()
  {
    this.Origin = SharedPBeUnit.Acquire();
    this.Target = SharedPBeUnit.Acquire();
  }

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override int GetCheckerIntValue(BaseUnit unit)
  {
    return this.Origin?.GetValue(unit.UID)?.UID ?? default;
  }

  protected override CondIntCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override int GetCheckerIntTarget(int uid)
  {
    BeUnit beUnit = this.Target.GetValue(uid);
    return beUnit == null ? 0 : beUnit.UID;
  }
}
