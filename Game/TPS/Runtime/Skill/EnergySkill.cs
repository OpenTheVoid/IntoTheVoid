// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.EnergySkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.Skill;

public class EnergySkill : NormalSkill
{
  protected override void CalculateSkillSpeed(bool restart) => this.skillSpeed = 1f;

  public override bool CanStartSkill()
  {
    if (!this.CheckState() || this.CheckCD())
      return false;
    SkillIndex skillIndexById = Singleton<SkillManager>.GetInstance().GetSkillIndexByID(this.excelID);
    return Singleton<SkillUIManager>.GetInstance().ButtonCanUse(skillIndexById) && this.IsValidSpendCost();
  }

  protected override void ExecuteOnSkillStartCoolDownEvent(int maxCd)
  {
    BeUnit beUnit = this.OriginalCreator.ExcelID == Singleton<TeamManager>.instance.MechaID ? this.OriginalCreator : (BeUnit) Singleton<TeamManager>.instance.TeamUnit;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int>("UISkillStartCoolDown", beUnit, this.excelID, maxCd);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase>((object) beUnit, "OnSkillStartCoolDown", (SkillUnitBase) this);
  }

  protected override void ExecuteEventsAfterUpdateValues()
  {
    if (!this.CheckCD())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>("UISkillUpdateCoolDown", this.OriginalCreator.ExcelID == Singleton<TeamManager>.instance.MechaID ? this.OriginalCreator : (BeUnit) Singleton<TeamManager>.instance.TeamUnit, this.excelID, this._curCd, this._maxCd);
  }

  protected override void OnCoolDownComplete()
  {
    this.RemoveStatus(SkillStatus.InCooling);
    BeUnit beUnit = this.OriginalCreator.ExcelID == Singleton<TeamManager>.instance.MechaID ? this.OriginalCreator : (BeUnit) Singleton<TeamManager>.instance.TeamUnit;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int>("UISkillCompleteCoolDown", beUnit, this.excelID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EnergySkill>((object) beUnit, "OnSkillEndCoolDown", this);
  }
}
