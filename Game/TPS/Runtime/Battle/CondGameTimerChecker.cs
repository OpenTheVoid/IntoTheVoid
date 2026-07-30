// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondGameTimerChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public class CondGameTimerChecker : CondIntCheckerBase
{
  public SharedPInt gameTimer;
  public CondIntCheckerBase.Operator TheOperator;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override int GetCheckerIntValue(BaseUnit unit) => (int) FightDataManager.BattleTimer;

  protected override CondIntCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override int GetCheckerIntTarget(int uid) => this.gameTimer.GetValue(uid);
}
