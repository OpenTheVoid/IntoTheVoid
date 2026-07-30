// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondShieldValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondShieldValue : CondFloatCheckerBase
{
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public SharedPFloat CheckValue;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatTarget(int uid) => this.CheckValue.GetValue(uid);

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    BeUnit ownerFromUnit = this.GetOwnerFromUnit();
    return ownerFromUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false) / ownerFromUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
  }

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;
}
