// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.MultiRSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime.Tools;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

public class MultiRSkill : RSKill
{
  public override CharacterUnit _characterUnit { get; set; }

  protected new virtual SkillIndex SkillIndex => SkillIndex.Skill_R;

  protected override void SetSupportCharaID()
  {
    if (this._characterUnit == null)
      return;
    int skillId = this._characterUnit.GetSkillID(this.SkillIndex);
    if (this._characterUnit.IsDead)
      return;
    SkillUnitBase.TryGetCharacterSkillUnit(skillId, this._characterUnit, this.SkillIndex, out this._skillUnit);
  }

  public override bool CanStartSkill()
  {
    if (!Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType) || !this.CheckState())
      return false;
    this.SetSupportCharaID();
    if (this._characterUnit == null)
      return false;
    SkillUnitBase skillUnit = this._skillUnit;
    return (skillUnit != null ? (skillUnit.HasStatus(SkillStatus.InCooling) ? 1 : 0) : 0) == 0 && (this.SupportCharacterID == 0 || this.CheckCharacterValid(this.SupportCharacterID)) && this.CheckCostAttr(true);
  }

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    Singleton<SkillManager>.GetInstance().TryStartSkillAbility(this.SkillIndex, this._characterUnit);
  }

  protected override bool CheckCostAttr(bool showTips = true)
  {
    if (this._characterUnit == null)
      return false;
    AttributeType costAttr = SkillTools.GetCostAttr(this.CostType);
    if (costAttr == AttributeType.Null)
      return true;
    float attrValue = this._characterUnit.GetAttrValue(costAttr, AttributeStateType.Final, false);
    float skillAttr = this._characterUnit.GetSkillAttr(this.excelID, SkillAttr.AttrType.CostValue);
    bool flag = (double) attrValue >= (double) skillAttr;
    if (this.CostType == SkillCost.Hp)
      flag = (double) attrValue > (double) skillAttr;
    return flag;
  }
}
