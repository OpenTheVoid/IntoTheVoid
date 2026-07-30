// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.ShootSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime.Tools;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class ShootSkill : SkillUnitBase
{
  private float _reloadTimer;
  private float _delayTimer;
  private CoroutineHandle _reLoadUpdateTimer;
  private CoroutineHandle _delayTimerHandle;

  public override int mCombatState => 1;

  protected override bool HasVisual => true;

  protected override float ProtectCD => 0.2f;

  protected override void CalculateSkillSpeed(bool restart)
  {
    if (this.skillSht.SkillSpeedType == SkillSpeedType.Multiply)
      this.skillSpeed = 1f;
    else if (this.skillSht.SkillSpeedType == SkillSpeedType.ZoomX)
      this.CalZoomX();
    else
      this.NewCal(restart);
  }

  private void NewCal(bool restart)
  {
    float num1 = this.OriginalCreator.GetSkillAttr(this.ExcelID, SkillAttr.AttrType.MaxCd) / 1000f;
    int num2 = this.logicEndFrame - (restart ? this.restartFrame : 0);
    float num3 = Mathf.Max(Mathf.Round(GameEntry.Base.FrameRate > -1 ? num1 / (1f / (float) GameEntry.Base.FrameRate) : num1 / Time.deltaTime) - 1f, 1f);
    if ((double) num2 < (double) num1)
      this.skillSpeed = 1f;
    else
      this.skillSpeed = (float) num2 / num3;
  }

  private void CalZoomX()
  {
    float num = this.OriginalCreator.GetSkillAttr(this.ExcelID, SkillAttr.AttrType.MaxCd) / 1000f;
    if ((double) num <= 0.0)
      num = 1f;
    this.skillSpeed = 1f / num;
  }

  protected override float CalSkillSpeed(float timer, float skillSelfSpeed)
  {
    skillSelfSpeed = this.skillSht.SkillSpeedType != SkillSpeedType.Multiply ? (this.skillSht.SkillSpeedType != SkillSpeedType.ZoomX ? this.NewCalSpeed(timer, skillSelfSpeed) : this.ZoomXCalSpeed(timer, skillSelfSpeed)) : this.OldCalSpeed(skillSelfSpeed);
    return skillSelfSpeed;
  }

  private float NewCalSpeed(float timer, float skillSelfSpeed)
  {
    double num1 = (double) skillSelfSpeed;
    BeUnit originalCreator = this.OriginalCreator;
    double num2 = originalCreator != null ? (double) originalCreator.TimeScale : 1.0;
    skillSelfSpeed = (float) (num1 * num2);
    if (GameEntry.Base.FrameRate <= -1)
      skillSelfSpeed *= 1f / timer * timer;
    else
      skillSelfSpeed *= (float) GameEntry.Base.FrameRate * timer;
    return skillSelfSpeed;
  }

  private float ZoomXCalSpeed(float timer, float skillSelfSpeed)
  {
    double num1 = (double) skillSelfSpeed;
    BeUnit originalCreator = this.OriginalCreator;
    double num2 = originalCreator != null ? (double) originalCreator.TimeScale : 1.0;
    skillSelfSpeed = (float) (num1 * num2);
    float b = 0.06666667f;
    float num3 = Mathf.Min(timer, b);
    skillSelfSpeed *= num3 * 30f;
    return skillSelfSpeed;
  }

  private float OldCalSpeed(float skillSelfSpeed)
  {
    float num1 = 1f / Time.deltaTime;
    skillSelfSpeed *= 30f / num1;
    double num2 = (double) skillSelfSpeed;
    BeUnit originalCreator = this.OriginalCreator;
    double num3 = originalCreator != null ? (double) originalCreator.TimeScale : 1.0;
    skillSelfSpeed = (float) (num2 * num3);
    return skillSelfSpeed;
  }

  protected override bool HasState()
  {
    return this.OriginalCreator.HasState(StateFlag.InterruptSkills) || this.OriginalCreator.HasState(StateFlag.Frozen) || this.OriginalCreator.HasState(StateFlag.Stun) || this.OriginalCreator.HasState(StateFlag.BlockShootSkill) || this.OriginalCreator.HasState(StateFlag.UnArm);
  }

  public override bool CanStartSkill()
  {
    return Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this.RuntimeType) && this.CheckSkillCD() && this.HasAmmo() && this.CheckCostAttr();
  }

  public override bool CanStartOnActive() => this.skillSht.Interactive != SkillInteractive.Click;

  public override void StartSkill(SkillAbility skillAbility = null)
  {
    if (this.skillState == SkillState.SkillRunning && this.skillSht.Reentry)
      this.ReStartSkill();
    base.StartSkill();
  }

  public virtual void ReStartSkill()
  {
    bool skillStopped = false;
    for (int lastFrame = this.lastFrame; lastFrame <= this.curFrame; ++lastFrame)
    {
      this.TryTriggerSkillControl(lastFrame, ref skillStopped);
      if (skillStopped || !this.SkillRunning)
        return;
    }
    for (int index = 0; index < this.frameSnapshot.triggeredSkillEvents.Count; ++index)
      this.TriggerSkillEventByFrameTagId(this.frameSnapshot.triggeredSkillEvents[index]);
  }

  private bool CheckSkillCD()
  {
    if (!this.skillSht.IgnoreCD)
    {
      if (this.CheckCD())
        return false;
    }
    else if (this.SkillRunning)
      return false;
    return true;
  }

  public override void SpendCost(bool isOverride = false, float costValue = 0.0f)
  {
    AttributeType costAttr = SkillTools.GetCostAttr(this.CostType);
    switch (costAttr)
    {
      case AttributeType.Null:
        return;
      case AttributeType.CurAmmo:
        if (GlobalConfig.instance.InfiniteBullet || this.OriginalCreator.HasState(StateFlag.InfiniteBullet))
          return;
        break;
    }
    if (!isOverride)
      costValue = this.OriginalCreator.GetSkillAttr(this.excelID, SkillAttr.AttrType.CostValue);
    this.OriginalCreator.AddAttrValue(costAttr, -costValue);
  }

  protected override void DynamicReduceCoolDown()
  {
  }

  protected override void RecordInput(string input)
  {
    bool flag1;
    bool flag2 = !(flag1 = this.HasFlag(SkillFlag.AutoFire) || this.OriginalCreator.HasState(StateFlag.AutoFire));
    if (!(this.OriginalCreator is CharacterUnit originalCreator))
      return;
    if (!GlobalConfig.instance.useMobileKeyword && Input.GetKey(KeyCode.Mouse0) && !LevelManager.InCity)
      flag1 = true;
    if (flag1 || this.mPlayerInput.GetButtonDown(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonDownEvent;
    else if (flag2 || this.mPlayerInput.GetButtonUp(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpEvent;
    if (flag1 || this.mPlayerInput.GetButton(input))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonDownState;
    else
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpState;
    if (Application.isMobilePlatform || GlobalConfig.instance.useMobileKeyword)
    {
      if (this.mPlayerInput.GetButton(input))
        this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonDownState;
      else
        this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonUpState;
    }
    else if (originalCreator.weaponSht.FireMode == FireMode.ChargeShot)
    {
      if (!LevelManager.InCity && this.mPlayerInput.GetButton(this.inputName))
        this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonDownState;
      else
        this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonUpState;
    }
    else if (!LevelManager.InCity && Input.GetKey(KeyCode.Mouse0))
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonDownState;
    else
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.RealButtonUpState;
  }

  public override void WillTryStopAbility() => base.WillTryStopAbility();

  public override void StopSkill()
  {
    if (this.frameSnapshot != null && !this.mPlayerInput.GetButtonDown(this.inputName) && !this.mPlayerInput.GetButton(this.inputName))
    {
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpEvent;
      this.frameSnapshot.inputStatus |= SkillFrameSnapshot.InputStatus.ButtonUpState;
    }
    base.StopSkill();
  }
}
