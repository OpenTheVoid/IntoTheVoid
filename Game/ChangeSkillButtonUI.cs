// Decompiled with JetBrains decompiler
// Type: ChangeSkillButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ChangeSkillButtonUI : SkillButtonUIBase
{
  [SerializeField]
  private Image m_CharHPImg;
  [SerializeField]
  private Image m_CharShieldImg;
  private bool hasSupportBeSelectedBool;
  private bool hasCharDeadBool;

  public override void InitComponent()
  {
    base.InitComponent();
    int[] parametersHashArray1 = this.animatorParametersHashArray;
    this.hasSupportBeSelectedBool = parametersHashArray1 != null && ((IEnumerable<int>) parametersHashArray1).Contains<int>(SkillButtonConfig.UISupportBeSelectedBool);
    int[] parametersHashArray2 = this.animatorParametersHashArray;
    this.hasCharDeadBool = parametersHashArray2 != null && ((IEnumerable<int>) parametersHashArray2).Contains<int>(SkillButtonConfig.UICharDeadBool);
  }

  protected override void OnDestroy()
  {
    this.m_CharHPImg = (Image) null;
    this.m_CharShieldImg = (Image) null;
    this._animator = (Animator) null;
    base.OnDestroy();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("ChangeChara", new Action<int>(this.UpdateSupportUIOnCharaChanged));
  }

  protected override void UnregisterEvent()
  {
    base.UnregisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("ChangeChara", new Action<int>(this.UpdateSupportUIOnCharaChanged));
  }

  protected override void InitSkillUI(SkillIndex skillIndex)
  {
    this._skillOwner = (BeUnit) Singleton<TeamManager>.GetInstance().GetChangeCharacterBySkillIndex(skillIndex);
    this.UpdateSupportUIOnCharaChanged(Singleton<CharacterManager>.instance.characterID);
  }

  protected override void InitIcon()
  {
    if (!(this._skillOwner is CharacterUnit skillOwner))
      return;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(skillOwner.frameItemID);
    if (itemSht == null)
      return;
    this.SetIcon(itemSht.Icon);
  }

  protected override void RefreshBtnUI()
  {
    this.RefreshCharHpUI((CharacterUnit) this._skillOwner);
    this.OnShieldChangeUI((CharacterUnit) this._skillOwner);
  }

  protected override void OnGlobalTimeScaleChange()
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      return;
    this._animator.speed = GameGlobalManager.GlobalTimeScale;
  }

  protected override void OnValueChange(
    BeUnit beUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (this._skillOwner == null || this._skillOwner != beUnit || !Singleton<SkillUIManager>.GetInstance().ButtonCanUse(this._skillIndex))
      return;
    switch ((AttributeType) attr)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        this.RefreshCharHpUI((CharacterUnit) this._skillOwner);
        break;
      case AttributeType.CurShd:
        this.OnShieldChangeUI((CharacterUnit) this._skillOwner);
        break;
    }
  }

  protected override void OnValueChange(
    CharacterUnit characterUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
    if (attr != 4)
      return;
    this.OnShieldChangeUI(characterUnit);
  }

  private void RefreshCharHpUI(CharacterUnit characterUnit)
  {
    if (characterUnit == null || characterUnit != this._skillOwner || !(bool) (UnityEngine.Object) this.m_CharHPImg)
      return;
    float attrValue1 = characterUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
    AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr(2);
    float attrValue2 = characterUnit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
    this.m_CharHPImg.fillAmount = attrValue1 / attrValue2;
  }

  private void OnShieldChangeUI(CharacterUnit characterUnit)
  {
    if (characterUnit == null || characterUnit != this._skillOwner || !(bool) (UnityEngine.Object) this.m_CharShieldImg)
      return;
    this.m_CharShieldImg.fillAmount = characterUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false) / characterUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
  }

  public void OnUISupportSkillStartCoolDown(int maxCd)
  {
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.UISkillStartCoolDown(maxCd);
  }

  public void OnUISupportSkillUpdateCoolDown(int curCd, int maxCd)
  {
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.UISkillUpdateCoolDown(curCd, maxCd);
  }

  public void OnUISupportSkillCompleteCoolDown()
  {
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.UISkillCompleteCoolDown();
  }

  private void UpdateSupportUIOnCharaChanged(int charaID)
  {
    if (this._skillOwner == null || (UnityEngine.Object) this._animator == (UnityEngine.Object) null || !this.hasSupportBeSelectedBool)
      return;
    bool flag = this._skillOwner.ExcelID == charaID;
    this._animator.SetBool(SkillButtonConfig.UISupportBeSelectedBool, flag);
  }

  protected override void OnCharacterAlive()
  {
    base.OnCharacterAlive();
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null) || !this.hasCharDeadBool)
      return;
    this._animator.SetBool(SkillButtonConfig.UICharDeadBool, this.isDead);
  }

  protected override void OnCharacterDead()
  {
    base.OnCharacterDead();
    if ((UnityEngine.Object) this._animator != (UnityEngine.Object) null && this.hasCharDeadBool)
      this._animator.SetBool(SkillButtonConfig.UICharDeadBool, this.isDead);
    if (!(bool) (UnityEngine.Object) this.m_CharHPImg)
      return;
    this.m_CharHPImg.fillAmount = 0.0f;
  }
}
