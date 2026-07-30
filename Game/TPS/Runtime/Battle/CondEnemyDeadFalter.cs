// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEnemyDeadFalter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEnemyDeadFalter : CondFloatCheckerBase
{
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    return this.GetOwnerFromUnit() is EnemyUnit ownerFromUnit ? (float) ownerFromUnit.DeadFalter : 0.0f;
  }

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override float GetCheckerFloatTarget(int uid)
  {
    if (this.GetOwnerFromUnit() is EnemyUnit ownerFromUnit)
    {
      switch (ownerFromUnit.EnemyLevelSht.EnmType)
      {
        case EnmType.Elite:
        case EnmType.Epic:
          return 480f;
      }
    }
    return 140f;
  }
}
