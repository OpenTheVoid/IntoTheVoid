// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillAutoFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillAutoFire : SkillAbility
{
  private bool first = true;
  private bool buttonDown;
  private bool buttonUp = true;

  protected override bool CommonConditionCanStartSkill()
  {
    if (this.m_SkillUnit == null)
      this.TryGetSkillUnitBase(out this.m_SkillUnit);
    return this.m_SkillUnit != null && this.m_SkillUnit.CanStartSkill() && (!this.IsActive || this.m_SkillUnit.CanStartOnActive()) && base.CommonConditionCanStartSkill();
  }

  public override bool CanStartAbility()
  {
    bool flag = this.CommonConditionCanStartSkill();
    if (this.m_SkillUnit != null && this.m_SkillUnit.HasFlag(SkillFlag.BlockSkill))
      flag = false;
    if (this.m_CharacterUnit.HasState(StateFlag.UnArm) || this.m_CharacterUnit.HasState(StateFlag.BlockSkill))
      flag = false;
    return flag;
  }

  protected override void AbilityStarted()
  {
    this.TryGetSkillUnitBase(out this.m_SkillUnit);
    if (this.m_OldSkillUnit != this.m_SkillUnit)
    {
      this.m_OldSkillUnit?.StopSkill();
      this.m_OldSkillUnit = this.m_SkillUnit;
    }
    this.RecordSkillStartTime();
    this.m_SkillUnit?.StartSkill();
    this.m_CharacterUnit.SetStateMachine("STATE_AIM8DIR", true);
    Singleton<CameraManager>.instance.AimAssist.RefreshCancelVerticalForceTimer();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("FireAbility", true);
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (teamUnit != null)
      teamUnit.AddFlag(TeamStateFlag.Fire);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", this.m_SkillIndex);
  }

  protected override bool TryGetSkillUnitBase(out SkillUnitBase skillUnit)
  {
    if (!Singleton<SkillManager>.GetInstance().TryGetSkill(this.m_SkillId, (BeUnit) this.m_CharacterUnit, out skillUnit))
      return false;
    skillUnit.RuntimeType = this.m_SkillIndex;
    skillUnit.CacheInputs(this.m_PlayerInput, this.InputNames[0]);
    skillUnit.SkillButtonUI = this.m_SkillButtonUI;
    return true;
  }

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    if (this._skillSht == null || this._skillSht.Interactive != SkillInteractive.Click)
      return playerInput.GetButton(this.m_InputNames[0]);
    this.buttonDown = playerInput.GetButton(this.m_InputNames[0]);
    if (this.first && this.buttonDown)
    {
      this.first = false;
      return true;
    }
    this.buttonUp = playerInput.GetButtonUp(this.m_InputNames[0]);
    if (this.buttonUp)
      this.first = true;
    return false;
  }

  public override bool CanInputStopAbility(PlayerInput playerInput)
  {
    bool flag = playerInput.GetButtonUp(this.m_InputNames[0]);
    if (this.m_SkillUnit.HasFlag(SkillFlag.BlockSkill))
      flag = true;
    if (this.m_CharacterUnit.HasState(StateFlag.UnArm) || this.m_CharacterUnit.HasState(StateFlag.BlockSkill))
      flag = true;
    return flag;
  }

  protected override void AbilityStopped(bool force)
  {
    this.m_AnimatorMonitor.StopSkill(this.m_SkillId, 0.0f);
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (teamUnit != null)
      teamUnit.RemoveFlag(TeamStateFlag.Fire);
    base.AbilityStopped(force);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return !(startingAbility is FocusState) && base.ShouldBlockAbilityStart(startingAbility);
  }

  public override bool ShouldBeInterruptedByActiveAbility(Ability startingAbility)
  {
    int num = base.ShouldBeInterruptedByActiveAbility(startingAbility) ? 1 : 0;
    if (num == 0)
      return num != 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("FireAbility", false);
    return num != 0;
  }
}
