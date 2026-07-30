// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondAttributeValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondAttributeValue : CondFloatCheckerBase
{
  public AttributeType attributeType;
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public CondAttributeValue.ValueCondType valueCondType;
  public SharedPFloat CheckValue;
  public SharedPFloat CheckPercentage;
  public SharedPBeUnit CheckTarget;

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  public override bool IsStateless => true;

  protected override float GetCheckerFloatTarget(int uid)
  {
    return this.valueCondType != CondAttributeValue.ValueCondType.值 ? this.CheckPercentage.GetValue(uid) : this.CheckValue.GetValue(uid);
  }

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    BeUnit beUnit = this.CheckTarget?.GetValue(unit.UID) ?? this.GetOwnerFromUnit();
    float attrValue1 = beUnit.GetAttrValue(this.attributeType, AttributeStateType.Final, false);
    if (this.valueCondType == CondAttributeValue.ValueCondType.值)
      return attrValue1;
    AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.attributeType);
    float attrValue2 = beUnit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
    return attrValue1 / attrValue2;
  }

  public override void EditorInit()
  {
    this.CheckValue = SharedPFloat.Acquire();
    this.CheckPercentage = SharedPFloat.Acquire();
    this.CheckTarget = SharedPBeUnit.Acquire();
  }

  public override IConditionComponent Copy() => (IConditionComponent) this;

  public enum ValueCondType
  {
    值,
    百分比,
  }
}
