// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AttrPercentageCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class AttrPercentageCondition : FloatChecker
{
  public AttributeType attrType;

  protected override float CheckerFloatValue { get; set; }

  public override bool CanTrigger(SkillUnitBase skillUnit)
  {
    this.CheckerFloatValue = skillUnit.OriginalCreator.GetAttrValue(this.attrType, AttributeStateType.Final, false);
    AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.attrType);
    this.CheckerFloatValue /= skillUnit.OriginalCreator.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
    return base.CanTrigger(skillUnit);
  }
}
