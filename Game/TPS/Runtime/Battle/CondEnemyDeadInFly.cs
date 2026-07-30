// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEnemyDeadInFly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEnemyDeadInFly : ConditionBase
{
  public CondEnemyDeadInFly.Operator TheOperator;

  public override void OnAwake(int UID)
  {
  }

  public override bool OnCondition()
  {
    if (!(this.GetOwnerFromUnit() is EnemyUnit ownerFromUnit))
      return false;
    switch (this.TheOperator)
    {
      case CondEnemyDeadInFly.Operator.等于:
        return ownerFromUnit.HasFlag(AIFlag.CanFly);
      case CondEnemyDeadInFly.Operator.不等于:
        return !ownerFromUnit.HasFlag(AIFlag.CanFly);
      default:
        return false;
    }
  }

  public override void Clear()
  {
  }

  public override IConditionComponent Copy()
  {
    CondEnemyDeadInFly condEnemyDeadInFly = ReferencePool.Acquire<CondEnemyDeadInFly>();
    condEnemyDeadInFly.TheOperator = this.TheOperator;
    return (IConditionComponent) condEnemyDeadInFly;
  }

  public enum Operator
  {
    等于,
    不等于,
  }
}
