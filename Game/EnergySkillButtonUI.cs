// Decompiled with JetBrains decompiler
// Type: EnergySkillButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPS.RunTime.Tools;
using TPSData;
using UnityEngine;

#nullable disable
public class EnergySkillButtonUI : SkillButtonUIBase
{
  private bool hasChargeMaxKeepBool;
  private bool hasChargeMaxKeepTrigger;
  private bool hasCharDeadBool;
  protected bool chargeMax;
  private bool oldDead;
  protected AttributeType costAttr;
  protected AttributeType maxAttr;

  public override SkillCost CostType => SkillCost.Energy;

  public override void InitComponent()
  {
    base.InitComponent();
    this.chargeMax = false;
    this.oldDead = false;
    int[] parametersHashArray1 = this.animatorParametersHashArray;
    this.hasChargeMaxKeepBool = parametersHashArray1 != null && ((IEnumerable<int>) parametersHashArray1).Contains<int>(SkillButtonConfig.UIChargeMaxKeepBool);
    int[] parametersHashArray2 = this.animatorParametersHashArray;
    this.hasChargeMaxKeepTrigger = parametersHashArray2 != null && ((IEnumerable<int>) parametersHashArray2).Contains<int>(SkillButtonConfig.UIChargeMaxTrigger);
    int[] parametersHashArray3 = this.animatorParametersHashArray;
    this.hasCharDeadBool = parametersHashArray3 != null && ((IEnumerable<int>) parametersHashArray3).Contains<int>(SkillButtonConfig.UICharDeadBool);
  }

  public override void Update()
  {
    base.Update();
    this.UpdateChargeMaxAnim();
    this.UpdateDeadAnim();
  }

  public override void SetAlive(bool isAlive)
  {
    if ((Object) this._touchBtn == (Object) null || (Object) this._touchBtn.cdSpriteBase == (Object) null)
      return;
    this.KeyMapSetActive(isAlive);
    this._touchBtn.touchPressureBinding.enabled = isAlive;
    if (isAlive)
    {
      this._touchBtn.cdSpriteBase.SetClickable();
      this.InitEnergyAnim();
      this.OnCharacterAlive();
    }
    else
    {
      this._touchBtn.cdSpriteBase.SetUnClickable();
      this.UnInitEnergyAnim();
      this.OnCharacterDead();
    }
  }

  private void UpdateChargeMaxAnim()
  {
    if (!(bool) (Object) this._animator || this._skillOwner == null || this._skillOwner.IsDead || !this.hasChargeMaxKeepBool)
      return;
    bool flag = this._animator.GetBool(SkillButtonConfig.UIChargeMaxKeepBool);
    if (flag == this.chargeMax)
      return;
    this._animator.SetBool(SkillButtonConfig.UIChargeMaxKeepBool, this.chargeMax);
    if (!flag || !this.hasChargeMaxKeepTrigger)
      return;
    this._animator.SetTrigger(SkillButtonConfig.UIChargeMaxTrigger);
  }

  private void UpdateDeadAnim()
  {
    if (!(bool) (Object) this._animator || this.animatorParametersHashArray == null || this.oldDead == this.isDead)
      return;
    this.oldDead = this.isDead;
    if (!this.hasCharDeadBool)
      return;
    this._animator.SetBool(SkillButtonConfig.UICharDeadBool, this.isDead);
  }

  protected override void InitSkillUI(SkillIndex skillIndex)
  {
    this.costAttr = SkillTools.GetCostAttr(this._skillSht.CostType);
    this.maxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.costAttr);
    this.ChargeComplete(this.SkillID);
    if (this._beUnit is TeamUnit)
      this.InitButtonEnergyText((BeUnit) Singleton<TeamManager>.GetInstance().GetChangeCharacterBySkillIndex(skillIndex));
    else
      this.InitButtonEnergyText(this._beUnit);
  }

  private void InitButtonEnergyText(BeUnit skillOwner)
  {
    if (skillOwner == null)
      return;
    this._skillOwner = skillOwner;
    this.InitEnergyAnim();
  }

  private void InitEnergyAnim()
  {
    if (this._skillOwner == null)
      return;
    float attrValue1 = this._skillOwner.GetAttrValue(this.costAttr, AttributeStateType.Final, false);
    float skillAttr = this._skillOwner.GetSkillAttr(this.SkillID, SkillAttr.AttrType.CostValue);
    float attrValue2 = this._skillOwner.GetAttrValue(this.maxAttr, AttributeStateType.Final, false);
    this.chargeMax = (double) attrValue1 >= (double) skillAttr;
    this.ChargeUpdate(attrValue1, skillAttr, attrValue2);
  }

  private void UnInitEnergyAnim()
  {
    if (this.hasChargeMaxKeepBool)
      this._animator.SetBool(SkillButtonConfig.UIChargeMaxKeepBool, false);
    this.chargeMax = false;
    this.ChargeUpdate(0.0f, 100f, 100f);
  }

  protected override void OnGlobalTimeScaleChange()
  {
    if ((Object) this._animator == (Object) null)
      return;
    this._animator.speed = GameGlobalManager.GlobalTimeScale;
  }

  protected override void OnValueChange(
    BeUnit beUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (this._skillOwner == null || this._skillOwner != beUnit)
      return;
    switch ((AttributeType) attr)
    {
      case AttributeType.MaxEnergy:
      case AttributeType.CurEnergy:
      case AttributeType.SkillRCostA:
      case AttributeType.SkillRCostR:
      case AttributeType.SkillRCost:
        if (this.costAttr != AttributeType.CurEnergy || !Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this._skillIndex))
          break;
        float attrValue1 = this._skillOwner.GetAttrValue(AttributeType.CurEnergy, AttributeStateType.Final, false);
        float skillAttr = this._skillOwner.GetSkillAttr(this.SkillID, SkillAttr.AttrType.CostValue);
        float attrValue2 = this._skillOwner.GetAttrValue(AttributeType.MaxEnergy, AttributeStateType.Final, false);
        this.chargeMax = (double) attrValue1 >= (double) skillAttr;
        this.ChargeUpdate(attrValue1, skillAttr, attrValue2);
        break;
      case AttributeType.TimeStretch:
        this._animator.speed = finalValue;
        break;
    }
  }

  protected override void OnSkillValueChange(
    BeUnit beUnit,
    int skillID,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (skillID != this.SkillID || this._skillOwner != beUnit || attr != 21 || !Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this._skillIndex))
      return;
    finalValue = this._skillOwner.GetSkillAttr(this.SkillID, SkillAttr.AttrType.CostValue);
    float attrValue1 = this._skillOwner.GetAttrValue(AttributeType.CurEnergy, AttributeStateType.Final, false);
    float attrValue2 = this._skillOwner.GetAttrValue(AttributeType.MaxEnergy, AttributeStateType.Final, false);
    this.chargeMax = (double) attrValue1 >= (double) finalValue;
    this.ChargeUpdate(attrValue1, finalValue, attrValue2);
  }

  protected void ChargeUpdate(float curEnergy, float costEnergy, float maxEnergy)
  {
    if (!(this._touchBtn.cdSpriteBase is TouchButtonSkill cdSpriteBase))
      return;
    cdSpriteBase.UISkillUpdateCharge(curEnergy, costEnergy, maxEnergy);
  }

  private void ChargeComplete(int skillID)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !(this._touchBtn.cdSpriteBase is TouchButtonSkill cdSpriteBase))
      return;
    cdSpriteBase.UISkillCompleteCharge();
  }

  protected override void UpdateAlpha()
  {
    if (this._skillUnit == null || !(bool) (Object) this._spriteAnimator)
      return;
    this._spriteAnimator.SetAlpha(this.chargeMax ? 1f : this.disableAlpha);
  }
}
