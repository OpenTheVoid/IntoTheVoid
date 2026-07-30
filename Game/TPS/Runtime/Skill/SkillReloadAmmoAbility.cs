// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillReloadAmmoAbility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

[DefaultInputName("Reload1")]
[DefaultState("Use")]
public class SkillReloadAmmoAbility : SkillAbility
{
  public override bool CanStartAbility()
  {
    if (this.IsActive || this.m_CharacterUnit == null || this.m_SkillUnit == null || !this.m_SkillUnit.CanStartSkill())
      return false;
    double attrValue1 = (double) this.m_CharacterUnit.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false);
    float attrValue2 = this.m_CharacterUnit.GetAttrValue(AttributeType.CurAmmo, AttributeStateType.Final, false);
    if (attrValue1 <= 0.0 || (double) attrValue2 >= 1.0)
      return true;
    return !this.m_CharacterUnit.GetSkillAbility(SkillIndex.Skill_N).IsActive && this._skillSht.SkillAnimationType == SkillAnimationType.Particular;
  }

  protected override void AbilityStarted()
  {
    this.TryGetSkillUnitBase(out this.m_SkillUnit);
    if (this.m_SkillUnit == null)
      return;
    this.RecordSkillStartTime();
    this.m_SkillUnit.StartSkill();
    this.m_AnimatorMonitor.UpdateSkillAnim(this.m_SkillId, 0, SkillFrameData.Default());
    this.m_CharacterUnit.SetStateMachine("STATE_AIM8DIR");
    if (this.m_CharacterUnit.beObject is SelfObject beObject)
      beObject.ResetNormalCamera();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_CharacterUnit, "ReloadAbility", true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", this.m_SkillIndex);
    this.m_characterObject.TryExitFocusBySkill();
  }

  protected override bool TryGetSkillUnitBase(out SkillUnitBase skillUnit)
  {
    if (!Singleton<SkillManager>.GetInstance().TryGetSkill(this.m_SkillId, (BeUnit) this.m_CharacterUnit, out skillUnit))
      return false;
    ReloadSkill reloadSkill = (ReloadSkill) skillUnit;
    reloadSkill.ReloadAmmo = this;
    reloadSkill.RuntimeType = this.m_SkillIndex;
    skillUnit.CacheInputs(this.m_PlayerInput, this.m_SkillId.ToString());
    skillUnit.SkillButtonUI = this.m_SkillButtonUI;
    return true;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_CharacterUnit, "ReloadAbility", false);
  }
}
