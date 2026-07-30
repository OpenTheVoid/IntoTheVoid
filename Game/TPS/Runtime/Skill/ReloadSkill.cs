// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.ReloadSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPSData;

#nullable disable
namespace TPS.RunTime.Skill;

public class ReloadSkill : SkillUnitBase
{
  private float _reloadTimer;
  private float _delayTimer;
  private CoroutineHandle _reLoadUpdateTimer;
  private CoroutineHandle _delayTimerHandle;
  public bool getWeaponAsset;
  public bool notReloadingVoice;

  protected override bool HasVisual => true;

  protected override float ProtectCD => 0.2f;

  public SkillReloadAmmoAbility ReloadAmmo { get; set; }

  protected override void CalculateSkillSpeed(bool restart)
  {
    if (this.skillSht.SkillSpeedType == SkillSpeedType.Multiply)
      this.skillSpeed = 1f;
    else
      this.skillSpeed = (float) ((double) this.totalFrames / 30.0 / ((double) this.OriginalCreator.GetAttrValue(AttributeType.ReloadTime, AttributeStateType.Final, false) / 1000.0));
  }

  public override bool CanStartSkill()
  {
    if (!Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType))
      return false;
    SkillReloadAmmoAbility reloadAmmo = this.ReloadAmmo;
    return (reloadAmmo != null ? (reloadAmmo.IsActive ? 1 : 0) : 0) == 0 && this.CheckState() && !this.FullAmmo();
  }

  protected override void RunSkill(float timer)
  {
    base.RunSkill(timer);
    this.OriginalCreator.beObject.AnimatorMonitor.SetInBrake(false);
  }

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.OriginalCreator, "OnBeginReload", (int) this.OriginalCreator.GetAttrValue(AttributeType.CurAmmo, AttributeStateType.Final, false));
    base.StartSkill();
    if (!this.getWeaponAsset && this.OriginalCreator is CharacterUnit originalCreator && originalCreator.beObject.weaponObjectAsset is WeaponAsset weaponObjectAsset)
    {
      this.getWeaponAsset = true;
      this.notReloadingVoice = weaponObjectAsset.notReloadingVoice;
    }
    if (this.notReloadingVoice)
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250254, this.OriginalCreator.ExcelID, this.OriginalCreator.beObject.gameObject, beUnit: this.OriginalCreator);
  }

  public override void StopSkill()
  {
    if (this.skillState == SkillState.SkillStop)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.OriginalCreator, "OnReloadComplete", (int) this.OriginalCreator.GetAttrValue(AttributeType.CurAmmo, AttributeStateType.Final, false));
    base.StopSkill();
  }

  protected override void UpdateSkillAnim(int skillId, int groupIndex, SkillFrameData frameData)
  {
    this.OriginalCreator.beObject.AnimatorMonitor.SetRunBackward(false, 180f);
    this.OriginalCreator.beObject.AnimatorMonitor.SetRunBackward(false, -180f);
    this.OriginalCreator?.beObject.UpdateSkillAnim(skillId, groupIndex, frameData);
  }
}
