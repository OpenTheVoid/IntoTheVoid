// Decompiled with JetBrains decompiler
// Type: FuelSkillButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class FuelSkillButtonUI : EnergySkillButtonUI
{
  public override SkillCost CostType => SkillCost.Fuel;

  protected override void OnValueChange(
    BeUnit beUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (this._skillOwner == null || this._skillOwner != beUnit)
      return;
    switch ((AttributeType) attr)
    {
      case AttributeType.TimeStretch:
        this._animator.speed = finalValue;
        break;
      case AttributeType.MaxFuel:
      case AttributeType.CurFuel:
      case AttributeType.HenshinFuel:
        if (!Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this._skillIndex))
          break;
        float attrValue1 = this._skillOwner.GetAttrValue(AttributeType.CurFuel, AttributeStateType.Final, false);
        float skillAttr = this._skillOwner.GetSkillAttr(this.SkillID, SkillAttr.AttrType.CostValue);
        float attrValue2 = this._skillOwner.GetAttrValue(AttributeType.MaxFuel, AttributeStateType.Final, false);
        this.chargeMax = (double) attrValue1 >= (double) skillAttr;
        this.ChargeUpdate(attrValue1, skillAttr, attrValue2);
        break;
    }
  }

  protected override void OnSkillValueChange(
    BeUnit beUnit,
    int skillID,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (skillID != this.SkillID || this._skillOwner != beUnit || attr != 21 || !Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this._skillIndex))
      return;
    float attrValue1 = this._skillOwner.GetAttrValue(AttributeType.CurFuel, AttributeStateType.Final, false);
    float attrValue2 = this._skillOwner.GetAttrValue(AttributeType.MaxFuel, AttributeStateType.Final, false);
    this.chargeMax = (double) attrValue1 >= (double) finalValue;
    this.ChargeUpdate(attrValue1, finalValue, attrValue2);
  }
}
