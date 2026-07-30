// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.ExchangeSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class ExchangeSkill : NormalSkill
{
  private int SupportCharacterID;

  public override bool CanStartSkill()
  {
    this.SetSupportCharaID();
    return this.SupportCharacterID != Singleton<CharacterManager>.GetInstance().characterID && this.CheckCharacterValid(this.SupportCharacterID) && base.CanStartSkill();
  }

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    this.SetSupportCharaID();
    this.SkillChangeCharacter(skillAbility, this.SupportCharacterID);
    this.StartOtherCoolDown();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", this.RuntimeType);
    GameObject gameObject = this.OriginalCreator?.beObject?.gameObject;
    if (!((Object) gameObject != (Object) null))
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250256, gameObject: gameObject);
  }

  private void StartOtherCoolDown()
  {
    SkillUnitBase outSkillUnit;
    if (!Singleton<SkillManager>.instance.TryGetSkill(Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(Singleton<TeamManager>.instance.LastCharacterID, true).GetSkillID(SkillIndex.Skill_Replace), (BeUnit) Singleton<TeamManager>.instance.TeamUnit, out outSkillUnit))
      return;
    outSkillUnit.StartCoolDown();
  }

  protected virtual void SetSupportCharaID()
  {
    this.SupportCharacterID = Singleton<TeamManager>.GetInstance().GetChangeCharacterIDBySkillIndex(this.RuntimeType);
  }

  protected override void ExecuteEventsAfterUpdateValues()
  {
    if (!this.CheckCD())
      return;
    if (this.SkillButtonUI is ChangeSkillButtonUI skillButtonUi)
      skillButtonUi.OnUISupportSkillUpdateCoolDown(this._curCd, this._maxCd);
    else
      LogManager.LogError($"换人技能{this.excelID}的SkillButtonUI为空");
  }

  protected override void OnCoolDownComplete()
  {
    this.RemoveStatus(SkillStatus.InCooling);
    if (!(this.SkillButtonUI is ChangeSkillButtonUI skillButtonUi))
      return;
    skillButtonUi.OnUISupportSkillCompleteCoolDown();
  }
}
