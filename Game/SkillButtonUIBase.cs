// Decompiled with JetBrains decompiler
// Type: SkillButtonUIBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public abstract class SkillButtonUIBase : BaseUIObject
{
  protected BeUnit _beUnit;
  protected KeyCode _thirdKeyCode;
  protected KeyCode _forthKeyCode;
  protected SkillIndex _skillIndex;
  protected BeUnit _skillOwner;
  protected TouchButton _touchBtn;
  protected bool isDead;
  private int _iconID;
  protected bool _isBtnActive;
  protected KeyCode _mainKeyCode;
  protected KeyCode _subKeyCode;
  private TouchButtonCDSpriteBase _skillCdSprite;
  protected string _skillInputName;
  protected AllSkillSht _skillSht;
  protected TouchButtonSpriteAnimator _spriteAnimator;
  private Transform deadHeadMask;
  private Transform deadSkillMask;
  private GameObject keyMapObj;
  private GameObject keyMapTextObj;
  private TextMeshProUGUI keyMapText;
  protected SkillConfig.BtnHintData _btnHintData;
  private Image _switchTimeImage;
  private List<Sprite> _sprite;
  private bool hasSilence;
  [SerializeField]
  protected Animator _animator;
  [SerializeField]
  protected int[] animatorParametersHashArray;
  private float _switchtime;
  private float _switchDuration;
  protected SkillUnitBase _skillUnit;

  protected virtual float disableAlpha => 0.3f;

  public virtual SkillCost CostType => SkillCost.None;

  protected int SkillID
  {
    get
    {
      AllSkillSht skillSht = this._skillSht;
      return skillSht == null ? 0 : skillSht.ID;
    }
  }

  public void GetAnimatorName()
  {
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    AnimatorControllerParameter[] parameters = this._animator.parameters;
    if (LinqExtensions.IsNullOrEmpty<AnimatorControllerParameter>((IList<AnimatorControllerParameter>) parameters))
      return;
    this.animatorParametersHashArray = new int[parameters.Length];
    for (int index = 0; index < parameters.Length; ++index)
      this.animatorParametersHashArray[index] = parameters[index].nameHash;
  }

  public virtual void InitComponent()
  {
    this._skillCdSprite = this.transform.GetComponentInChildren<TouchButtonCDSpriteBase>();
    this._touchBtn = this.gameObject.GetComponentInParent<TouchButton>();
    this._switchTimeImage = this.transform.Find("Switchtime")?.GetComponent<Image>();
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@策划 {this.gameObject.name} 缺少组件 TouchButton!");
    }
    else
    {
      if ((UnityEngine.Object) this._skillCdSprite != (UnityEngine.Object) null)
        this._touchBtn.cdSpriteBase = this._skillCdSprite;
      this._touchBtn.ForceInit();
      if ((UnityEngine.Object) this._touchBtn.rig == (UnityEngine.Object) null || this._touchBtn.rig.axes == null)
        LogManager.LogError($"@策划 {this.gameObject.name} 缺少组件 _touchBtn.rig!");
      else if (this._touchBtn.rig.axes == null)
        LogManager.LogError($"@策划 {this.gameObject.name} 缺少组件 _touchBtn.rig.axes!");
      this.keyMapObj = this.transform.Find("KeyboardMap")?.gameObject;
      this.keyMapTextObj = this.transform.Find("KeyboardMap/bg")?.gameObject;
      this.keyMapText = this.transform.Find("KeyboardMap/bg/Text")?.GetComponent<TextMeshProUGUI>();
      this.deadSkillMask = this.transform.Find("AnimChongNeng/Skill-Shield-CDSprite/deadmask")?.transform;
      this.deadHeadMask = this.transform.Find("MaskImage/Secondary-Button-Sprite/CD_Image")?.transform;
      this._spriteAnimator = this.transform.GetComponentInChildren<TouchButtonSpriteAnimator>();
      if (this.animatorParametersHashArray == null)
        this.GetAnimatorName();
      this.RegisterEvent();
      int[] parametersHashArray = this.animatorParametersHashArray;
      this.hasSilence = parametersHashArray != null && ((IEnumerable<int>) parametersHashArray).Contains<int>(SkillButtonConfig.UISilenceBool);
    }
  }

  public virtual void UnInit()
  {
    this._beUnit = (BeUnit) null;
    this._skillSht = (AllSkillSht) null;
    this._skillInputName = (string) null;
    this.animatorParametersHashArray = (int[]) null;
    this.UnregisterEvent();
  }

  protected virtual void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int>("UIReverseButtonActive", new Action<BeUnit, int>(this.ReverseButtonActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, bool>("UISetButtonActive", new Action<BeUnit, int, bool>(this.SetUIButtonActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, SkillIndex, float>("StartDelayReset", new Action<BeUnit, SkillIndex, float>(this.StartDelayReset));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, SkillIndex>("OpenSwitchTimeImage", new Action<BeUnit, SkillIndex>(this.OpenSwitchTimeImage));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", new Action<BeUnit, SkillIndex>(this.CloseSwitchTimeImage));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, SkillIndex, int>("ShiftSkillButtonIcon", new Action<BeUnit, SkillIndex, int>(this.EventSetIcon));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, float, float>("UIOnAttrValueChange", new Action<BeUnit, int, float, float>(this.OnValueChange));
    SkillButtonUIBase skillButtonUiBase = this;
    // ISSUE: virtual method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, int, int, float, float>("UIOnSkillAttrValueChange", new Opsive.Shared.Events.Action<BeUnit, int, int, float, float>(skillButtonUiBase.OnSkillValueChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnUIResurrect", new Action<CharacterUnit>(this.OnResurrect));
  }

  protected virtual void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int>("UIReverseButtonActive", new Action<BeUnit, int>(this.ReverseButtonActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, bool>("UISetButtonActive", new Action<BeUnit, int, bool>(this.SetUIButtonActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, SkillIndex, float>("StartDelayReset", new Action<BeUnit, SkillIndex, float>(this.StartDelayReset));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, SkillIndex>("CloseSwitchTimeImage", new Action<BeUnit, SkillIndex>(this.CloseSwitchTimeImage));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, SkillIndex>("OpenSwitchTimeImage", new Action<BeUnit, SkillIndex>(this.OpenSwitchTimeImage));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, SkillIndex, int>("ShiftSkillButtonIcon", new Action<BeUnit, SkillIndex, int>(this.EventSetIcon));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, float, float>("UIOnAttrValueChange", new Action<BeUnit, int, float, float>(this.OnValueChange));
    SkillButtonUIBase skillButtonUiBase = this;
    // ISSUE: virtual method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, int, int, float, float>("UIOnSkillAttrValueChange", new Opsive.Shared.Events.Action<BeUnit, int, int, float, float>(skillButtonUiBase.OnSkillValueChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnUIResurrect", new Action<CharacterUnit>(this.OnResurrect));
  }

  protected override void OnDestroy()
  {
    this.UnInit();
    if (this._sprite != null)
    {
      for (int index = 0; index < this._sprite.Count; ++index)
      {
        if ((UnityEngine.Object) this._sprite[index] != (UnityEngine.Object) null)
          GameEntry.Resource.UnloadAsset((object) this._sprite[index]);
      }
      this._sprite = (List<Sprite>) null;
    }
    this._skillCdSprite = (TouchButtonCDSpriteBase) null;
    this._spriteAnimator = (TouchButtonSpriteAnimator) null;
    this._switchTimeImage = (Image) null;
    this._touchBtn = (TouchButton) null;
    this.keyMapText = (TextMeshProUGUI) null;
  }

  public virtual void Update()
  {
    this.UpdateSwitchTime();
    this.UpdateAlpha();
    this.UpdateSilence();
  }

  private void UpdateSwitchTime()
  {
    if (!(bool) (UnityEngine.Object) this._switchTimeImage || !this._switchTimeImage.gameObject.activeSelf)
      return;
    this._switchtime += Time.deltaTime;
    if ((double) this._switchtime > (double) this._switchDuration)
      this._switchTimeImage.gameObject.SetActive(false);
    this._switchTimeImage.fillAmount = this._switchtime / this._switchDuration;
  }

  private void UpdateSilence()
  {
    switch (this._skillIndex)
    {
      case SkillIndex.Skill_A1:
      case SkillIndex.Skill_QTE:
      case SkillIndex.Skill_Team_QTE1:
      case SkillIndex.Skill_Team_QTE2:
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_A5:
      case SkillIndex.Skill_R3:
      case SkillIndex.Skill_M:
      case SkillIndex.Skill_R4:
      case SkillIndex.Skill_ExitTransform:
        if (!(bool) (UnityEngine.Object) this._animator || this._skillOwner == null || this._skillOwner.IsDead || !this.hasSilence)
          break;
        bool flag = this._skillOwner.HasState(StateFlag.SkillSilence);
        if (this._animator.GetBool(SkillButtonConfig.UISilenceBool) == flag)
          break;
        this._animator.SetBool(SkillButtonConfig.UISilenceBool, flag);
        break;
    }
  }

  protected virtual void OnGlobalTimeScaleChange()
  {
  }

  protected virtual void OnValueChange(
    BeUnit beUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
  }

  protected virtual void OnSkillValueChange(
    BeUnit beUnit,
    int skillID,
    int attr,
    float finalValue,
    float changedValue)
  {
  }

  protected virtual void OnValueChange(
    CharacterUnit characterUnit,
    int attr,
    float finalValue,
    float changedValue)
  {
  }

  public virtual void RefreshButton(
    BeUnit originUnit,
    AllSkillSht skillSht,
    string skillInputName,
    KeyCode mainKeyCode,
    KeyCode subKeyCode,
    bool isBtnActive,
    SkillIndex skillIndex)
  {
    this._skillInputName = skillInputName;
    this._mainKeyCode = mainKeyCode;
    this._subKeyCode = subKeyCode;
    this._skillSht = skillSht;
    this._isBtnActive = isBtnActive;
    this._btnHintData = SkillConfig.GetKeyboardMap(mainKeyCode);
    this._beUnit = originUnit;
    this._skillIndex = skillIndex;
    this.InitSkillUI(skillIndex);
    if (this._skillOwner is CharacterUnit skillOwner)
      SkillUnitBase.TryGetCharacterSkillUnit(this.SkillID, skillOwner, skillIndex, out this._skillUnit);
    this.CheckCharacterDead(skillIndex);
  }

  private void CheckCharacterDead(SkillIndex skillIndex)
  {
    switch (skillIndex)
    {
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_T3:
      case SkillIndex.Skill_R3:
        this.SetAlive(this.CheckCharacterValid(skillIndex));
        break;
    }
  }

  private void OnResurrect(CharacterUnit beUnit) => this.CheckCharacterDead(this._skillIndex);

  private bool CheckCharacterValid(SkillIndex skillIndex)
  {
    return Singleton<TeamManager>.instance.CheckCharacter(Singleton<TeamManager>.GetInstance().GetSupportCharacterID(skillIndex));
  }

  private void StartDelayReset(BeUnit beUnit, SkillIndex index, float timer)
  {
    if (index != this._skillIndex || !this.CheckButtonAndBeUnit(beUnit) || (UnityEngine.Object) this._switchTimeImage == (UnityEngine.Object) null)
      return;
    this._switchtime = 0.0f;
    this._switchDuration = timer;
    this._switchTimeImage.gameObject.SetActive(true);
  }

  private void OpenSwitchTimeImage(BeUnit beUnit, SkillIndex index)
  {
    if (index != this._skillIndex || !this.CheckButtonAndBeUnit(beUnit) || (UnityEngine.Object) this._switchTimeImage == (UnityEngine.Object) null)
      return;
    this._switchTimeImage.gameObject.SetActive(true);
  }

  private void CloseSwitchTimeImage(BeUnit beUnit, SkillIndex index)
  {
    if (index != this._skillIndex || !this.CheckButtonAndBeUnit(beUnit) || (UnityEngine.Object) this._switchTimeImage == (UnityEngine.Object) null)
      return;
    this._switchTimeImage.gameObject.SetActive(false);
  }

  protected abstract void InitSkillUI(SkillIndex skillIndex);

  public void ReplaceInputName(string inputName) => this._skillInputName = inputName;

  public void Replace(string eventName)
  {
    this._touchBtn.touchPressureBinding.ReplaceOrAddTarget(0, eventName, false);
  }

  public override void OnObjectCreate()
  {
    if (this._skillInputName == null)
    {
      LogManager.LogError($"@策划 {this.gameObject.name}  @_skillInputName == null!");
    }
    else
    {
      if ((UnityEngine.Object) this._touchBtn != (UnityEngine.Object) null && (UnityEngine.Object) this._touchBtn.rig != (UnityEngine.Object) null && this._touchBtn.rig.axes != null)
      {
        InputRig.AxisConfig axisConfig = this._touchBtn.rig.axes.Add(this._skillInputName, InputRig.AxisType.Digital, true);
        axisConfig.keyboardPositive = this._mainKeyCode;
        axisConfig.keyboardPositiveAlt0 = this._subKeyCode;
        axisConfig.keyboardPositiveAlt1 = this._thirdKeyCode;
        axisConfig.keyboardPositiveAlt2 = this._forthKeyCode;
      }
      this._touchBtn.touchPressureBinding.ReplaceOrAddTarget(0, this._skillInputName, false);
      this.InitIcon();
      this.SetBtnHint(ButtonMask.GetContent(this._btnHintData));
      if ((bool) (UnityEngine.Object) this)
        this.ActiveButton(this._isBtnActive);
      if (!this._isBtnActive)
        return;
      this.RefreshBtnUI();
    }
  }

  private void EventSetIcon(BeUnit beUnit, SkillIndex skillIndex, int resID)
  {
    if (this._skillIndex != skillIndex || !this.CheckButtonAndBeUnit(beUnit))
      return;
    this.SetIcon(resID == -1 ? this._skillSht.Icon : resID);
  }

  protected virtual void InitIcon() => this.SetIcon(this._skillSht.Icon);

  protected void SetIcon(int iconID)
  {
    if (!((UnityEngine.Object) this._spriteAnimator != (UnityEngine.Object) null) || this._iconID == iconID)
      return;
    this._iconID = iconID;
    string path = "";
    if (!ResourceSheetMananger.GetPath(iconID, ref path))
      LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {this._skillSht.ID} ---> Icon:{this._skillSht.Icon}");
    else
      ResourceManager.LoadIcon(AssetPathUtility.GetSpriteAsset(path), (CallBack<Sprite>) (sprite =>
      {
        if ((UnityEngine.Object) sprite != (UnityEngine.Object) null)
        {
          if (this._sprite == null)
            this._sprite = new List<Sprite>();
          this._sprite.Add(sprite);
        }
        this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Neutral, sprite);
        this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Pressed, sprite);
      }));
  }

  protected void SetBtnHint(string text)
  {
    if (!(bool) (UnityEngine.Object) this.keyMapText || this.keyMapText.text == text)
      return;
    bool bActive = text.Length > 0;
    this.keyMapTextObj.CustomActive(bActive);
    if (!bActive)
      return;
    this.keyMapText.text = text;
  }

  protected bool CheckButtonAndBeUnit(BeUnit beUnit) => beUnit == this._beUnit;

  protected bool CheckButtonAndSkillID(int skillID)
  {
    return !((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null) && !((UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null) && this.SkillID == skillID;
  }

  protected virtual void OnCharacterAlive()
  {
    this.isDead = false;
    if ((bool) (UnityEngine.Object) this.deadHeadMask)
      this.deadHeadMask.gameObject.CustomActive(this.isDead);
    if (!(bool) (UnityEngine.Object) this.deadSkillMask)
      return;
    this.deadSkillMask.gameObject.CustomActive(this.isDead);
  }

  protected virtual void OnCharacterDead()
  {
    this.isDead = true;
    if ((bool) (UnityEngine.Object) this.deadHeadMask)
      this.deadHeadMask.gameObject.CustomActive(this.isDead);
    if (!(bool) (UnityEngine.Object) this.deadSkillMask)
      return;
    this.deadSkillMask.gameObject.CustomActive(this.isDead);
  }

  public virtual void SetAlive(bool isAlive)
  {
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this.KeyMapSetActive(isAlive);
    this._touchBtn.touchPressureBinding.enabled = isAlive;
    if (isAlive)
    {
      this._touchBtn.cdSpriteBase.SetClickable();
      this.OnCharacterAlive();
    }
    else
    {
      this._touchBtn.cdSpriteBase.SetUnClickable();
      this.OnCharacterDead();
    }
  }

  public void SetDisable()
  {
    if ((UnityEngine.Object) this._touchBtn == (UnityEngine.Object) null || (UnityEngine.Object) this._touchBtn.cdSpriteBase == (UnityEngine.Object) null)
      return;
    this._touchBtn.cdSpriteBase.SetDisable();
  }

  protected bool ActiveButton(bool active)
  {
    Singleton<SkillUIManager>.instance.SetBtnActiveByFlag(this._skillIndex, active, SkillUIManager.ActiveControlFlag.Logic);
    return active;
  }

  protected virtual void SetUIButtonActive(BeUnit beUnit, int skillID, bool active)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit))
      return;
    active = this.ActiveButton(active);
    if (!active)
      return;
    this.RefreshBtnUI();
  }

  private void ReverseButtonActive(BeUnit beUnit, int skillID)
  {
    if (!this.CheckButtonAndSkillID(skillID) || !this.CheckButtonAndBeUnit(beUnit) || !this.ActiveButton(!this.gameObject.activeInHierarchy))
      return;
    this.RefreshBtnUI();
  }

  protected virtual void RefreshBtnUI()
  {
  }

  protected void KeyMapSetActive(bool value)
  {
    this.keyMapObj.CustomActive(value && LuaCSharpBridgeUtil.LuaGetPlatformIsPC());
  }

  protected virtual void UpdateAlpha()
  {
    if (this._skillUnit == null || !(bool) (UnityEngine.Object) this._spriteAnimator)
      return;
    this._spriteAnimator.SetAlpha(this._skillUnit.CheckCD() ? this.disableAlpha : 1f);
  }

  public void ForcePress()
  {
    if (!((UnityEngine.Object) this._touchBtn != (UnityEngine.Object) null))
      return;
    this._touchBtn.ForceSyncRigState(true);
  }

  public void ReConnect()
  {
    if (!(bool) (UnityEngine.Object) this._spriteAnimator)
      return;
    TouchControl autoSource = this._spriteAnimator.FindAutoSource();
    this._spriteAnimator.SetSourceControl(autoSource);
    if ((bool) (UnityEngine.Object) this._skillCdSprite)
      this._skillCdSprite.SetSourceControl(autoSource as TouchButton);
    this._spriteAnimator.enabled = true;
  }
}
