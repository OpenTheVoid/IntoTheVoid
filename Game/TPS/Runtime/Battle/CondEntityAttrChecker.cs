// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEntityAttrChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEntityAttrChecker : CondFloatCheckerBase
{
  public EntityAttr.AttrType attributeType;
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public SharedPFloat CheckValue;

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  public override bool IsStateless => true;

  protected override float GetCheckerFloatTarget(int uid) => this.CheckValue.GetValue(uid);

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    if (!(unit is EntityUnit entityUnit))
      return 0.0f;
    EventParams.OnAttrValueChange onAttrValueChange;
    if (!entityUnit.TryGetSubEventArg<EventParams.OnAttrValueChange>(EntitySubTriggerEventType.OnAttrValueChange, out onAttrValueChange))
      return entityUnit.GetAttrValue(this.attributeType);
    int attrType = onAttrValueChange.AttrType;
    int attributeType = (int) this.attributeType;
    return entityUnit.GetAttrValue(this.attributeType);
  }

  public override IConditionComponent Copy() => (IConditionComponent) this;
}
