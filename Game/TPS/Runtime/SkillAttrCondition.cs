// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAttrCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class SkillAttrCondition : FloatChecker
{
  public int skillID;
  public SkillAttr.AttrType attrType;

  protected override float CheckerFloatValue { get; set; }

  public override bool CanTrigger(SkillUnitBase skillUnit)
  {
    this.CheckerFloatValue = skillUnit.OriginalCreator.GetSkillAttr(this.skillID, this.attrType);
    return base.CanTrigger(skillUnit);
  }
}
