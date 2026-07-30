// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillDash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;

#nullable disable
namespace TPS.RunTime.Skill;

[DefaultInputName("Reload1")]
[DefaultState("Use")]
public class SkillDash : SkillAbility
{
  private bool inCombat;

  public override void Initialize(CharacterUnit characterUnit) => base.Initialize(characterUnit);

  public override void OnDestroy() => base.OnDestroy();

  protected bool DashInCombat()
  {
    return this.m_CharacterUnit.beObject.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    Singleton<SkillManager>.instance.ReBindSkillButton((SkillAbility) this, this.m_CharacterUnit, this.m_SkillId);
  }

  protected override bool TryGetSkillUnitBase(out SkillUnitBase skillUnit)
  {
    this.inCombat = this.DashInCombat();
    this.m_SkillId = this.m_CharacterUnit.GetSkillA4Id(this.inCombat);
    if (!this.m_CharacterUnit.HasSkill(this.m_SkillId))
    {
      this.m_CharacterUnit.AddSkillGraph(this.m_SkillId);
      this.m_CharacterUnit.AddSkillAttr(this.m_SkillId);
    }
    if (!Singleton<SkillManager>.GetInstance().TryGetSkill(this.m_SkillId, (BeUnit) this.m_CharacterUnit, out skillUnit))
      return false;
    skillUnit.RuntimeType = SkillIndex.Skill_A4;
    skillUnit.CacheInputs(this.m_PlayerInput, this.m_SkillId.ToString());
    skillUnit.SkillButtonUI = this.m_SkillButtonUI;
    this._priority = skillUnit.Priority;
    return true;
  }

  public override void CheckInput(PlayerInput playerInput)
  {
  }

  protected override void AbilityStopped(bool force)
  {
    if (this.inCombat && !this.m_AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InFly))
      this.m_AnimatorMonitor.SetCombatDashBrake(true);
    base.AbilityStopped(force);
  }
}
