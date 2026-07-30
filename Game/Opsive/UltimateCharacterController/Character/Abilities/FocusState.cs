// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.FocusState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("FocusState")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultAbilityIndex(1000)]
public class FocusState : Ability
{
  private UltimateCharacterLocomotionHandler m_Handler;
  private ActiveInputEvent m_HoldInput;
  public bool Block;
  private ClickFocusMobileMode m_ClickFocusMobileMode;
  private ClickFocusMobileType m_ClickFocusMobileType;
  private float enterFocusTime;
  private GameSettingManager.GameSettingFieldObserver clickFocusObserver;
  private GameSettingManager.GameSettingFieldObserver clickFocusMobileModeObserver;
  private GameSettingManager.GameSettingFieldObserver clickFocusMobileTypeObserver;
  private SkillUnitBase oldShootSkill;
  private List<Ability> pauseSkills;
  private bool isReload;
  private WeaponAsset _weaponAsset;
  private bool isOn;

  public override bool IsConcurrent => true;

  public bool IsEffect => this.IsActive && !this.IsPause();

  public override void Awake()
  {
    base.Awake();
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    this.pauseSkills = IPool<Ability>.Get();
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.OnRefreshBindBtn();
    this.clickFocusObserver = Singleton<GameSettingManager>.instance.ObserveSettingField(GameSettingTag.Control, 33, (Action<object>) (value => this.StopType = (bool) value ? Ability.AbilityStopType.ButtonToggle : Ability.AbilityStopType.ButtonUp));
  }

  public override void OnBeObjectInit()
  {
    base.OnBeObjectInit();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_characterObject, "OnLoadWeaponAsset", new Action(this.OnLoadWeaponAsset));
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    if ((bool) (UnityEngine.Object) this.m_characterObject)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_characterObject, "OnLoadWeaponAsset", new Action(this.OnLoadWeaponAsset));
    this.clickFocusObserver?.Release();
    this.clickFocusMobileModeObserver?.Release();
    this.clickFocusMobileTypeObserver?.Release();
    if (this.pauseSkills == null)
      return;
    IPool<Ability>.Release(this.pauseSkills);
    this.pauseSkills = (List<Ability>) null;
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && !this.Block && Singleton<LevelManager>.instance.battleModeType != BattleModeType.InSimplerBattle;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
    {
      this.m_HoldInput = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_HoldInput.Initialize(ActiveInputEvent.Type.ButtonUp, this.InputNames[0], "OnFocusAbilityReleaseHold");
      this.m_Handler.RegisterInputEvent(this.m_HoldInput);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_FocusState);
    if (this.IsPause())
      return;
    this.OnFocusState();
  }

  protected override void AbilityStopped(bool force)
  {
    this.OffFocusState();
    this.pauseSkills.Clear();
    base.AbilityStopped(force);
  }

  public override void CheckInput(PlayerInput playerInput)
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null)
      return;
    base.CheckInput(playerInput);
  }

  public override void Update()
  {
    if (this.IsPause())
      return;
    bool flag = (UnityEngine.Object) this._weaponAsset != (UnityEngine.Object) null && this._weaponAsset.focusStateNoIK;
    if (!this.isReload && !flag)
      this.m_characterObject.SetFocusIK();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnAimFocusStay");
    base.Update();
  }

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!this.IsPause() || !this.pauseSkills.Contains(ability) || active)
      return;
    this.pauseSkills.Remove(ability);
    if (this.pauseSkills.Count != 0)
      return;
    if (this.IsActive)
    {
      this.OnFocusState();
    }
    else
    {
      if (this.StopType != Ability.AbilityStopType.ButtonToggle)
        return;
      this.OffFocusState();
    }
  }

  private void OnFocusState()
  {
    this.CharaOnFocusEnter();
    if (this.m_characterObject is SelfObject characterObject)
      characterObject.OnCameraChange(CameraOffsetType.Focus);
    if ((UnityEngine.Object) this._weaponAsset != (UnityEngine.Object) null && this._weaponAsset.overrideFocusCamera && this._weaponAsset.focusCameraWeaponData.Length != 0)
    {
      if (this._weaponAsset.focusCameraWeaponData.Length > 1 && this.m_characterObject.beUnit.IsLocalPlayer())
      {
        Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_FocusGear, true, SkillUIManager.ActiveControlFlag.Default);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("ShowHideFocusGearHint", true);
      }
      this.m_characterObject.FocusGearAbility.Enabled = true;
    }
    this.m_characterObject.beUnit.SetStateMachine("STATE_AIM8DIR", true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "EnterAim");
    ((Adventure) this.m_characterObject.CharacterLocomotion.ActiveMovementType).SetAim(true);
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null)
    {
      this.m_AnimatorMonitor.SetInCombat(true);
      this.m_AnimatorMonitor.SetInAim(true);
      this.m_AnimatorMonitor.SetIsFocus(true);
      this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Aim);
    }
    if (this.StopType != Ability.AbilityStopType.ButtonToggle)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnFocusAbilityReleaseHold", new Action(this.TryOffFocusStateByEvent));
    if (this.m_characterObject.beUnit.IsLocalPlayer())
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (OnFocusState));
      Singleton<TeamManager>.instance.TeamUnit.AddFlag(TeamStateFlag.FocusState);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnAimFocusEnter");
    if ((double) this.enterFocusTime != 0.0)
      return;
    this.enterFocusTime = Time.realtimeSinceStartup;
  }

  private void TryOffFocusStateByEvent() => this.OffFocusState();

  private void OffFocusState()
  {
    if ((UnityEngine.Object) this._weaponAsset != (UnityEngine.Object) null && this._weaponAsset.overrideFocusCamera && this._weaponAsset.focusCameraWeaponData.Length != 0)
    {
      if (this.m_characterObject.beUnit.IsLocalPlayer())
      {
        Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_FocusGear, false, SkillUIManager.ActiveControlFlag.Default);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("ShowHideFocusGearHint", false);
      }
      this.m_characterObject.FocusGearAbility.Enabled = false;
    }
    this.enterFocusTime = 0.0f;
    if (this.m_characterObject is SelfObject characterObject)
      characterObject.OnCameraChange(CameraOffsetType.Walk);
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null)
      this.m_AnimatorMonitor.SetIsFocus(false);
    this.CharaOnFocusExit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnFocusAbilityReleaseHold", new Action(this.TryOffFocusStateByEvent));
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnAimFocusExit");
    if (!this.m_characterObject.beUnit.IsLocalPlayer())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (OffFocusState));
    Singleton<TeamManager>.instance.TeamUnit.RemoveFlag(TeamStateFlag.FocusState);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    this.PauseCamera(startingAbility);
    return base.ShouldBlockAbilityStart(startingAbility);
  }

  private void PauseCamera(Ability startingAbility)
  {
    if (!(startingAbility is SkillAbility skillAbility) || skillAbility is SkillAutoFire)
      return;
    switch (skillAbility.m_SkillIndex)
    {
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
        this.OffFocusState();
        break;
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
        break;
      case SkillIndex.Skill_AC:
        this.isReload = true;
        Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_characterObject.beUnit, "ReloadAbility", new Action<bool>(this.Reload));
        if (!Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillAbility.m_SkillId).ExitFocus)
          break;
        this.pauseSkills.Add((Ability) skillAbility);
        this.OffFocusState();
        break;
      case SkillIndex.Skill_A5:
        if (Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillAbility.m_SkillId).ExitFocus)
          break;
        this.pauseSkills.Add((Ability) skillAbility);
        this.OffFocusState();
        break;
      case SkillIndex.Skill_R3:
        break;
      case SkillIndex.Skill_R4:
        break;
      default:
        this.pauseSkills.Add((Ability) skillAbility);
        this.OffFocusState();
        break;
    }
  }

  private void Reload(bool active)
  {
    if (!this.IsActive || active)
      return;
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null)
    {
      this.m_AnimatorMonitor.SetInCombat(true);
      this.m_AnimatorMonitor.SetInAim(true);
      this.m_AnimatorMonitor.SetIsFocus(true);
      this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Aim);
    }
    this.isReload = false;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_characterObject.beUnit, "ReloadAbility", new Action<bool>(this.Reload));
  }

  private void CharaOnFocusEnter()
  {
    if ((UnityEngine.Object) this._weaponAsset == (UnityEngine.Object) null || this.isOn)
      return;
    this.isOn = true;
    CharacterUnit beUnit = this.m_characterObject.beUnit;
    float focusStateRate = this._weaponAsset.focusStateRate;
    float focusStateRecoilRate = this._weaponAsset.focusStateRecoilRate;
    beUnit.MultMultAttrValue(AttributeType.CrosshairRange, focusStateRate);
    beUnit.MultMultAttrValue(AttributeType.VertRecoilFix, focusStateRecoilRate);
    beUnit.MultMultAttrValue(AttributeType.HoriRecoilFix, focusStateRecoilRate);
  }

  private void CharaOnFocusExit()
  {
    if ((UnityEngine.Object) this._weaponAsset == (UnityEngine.Object) null || !this.isOn)
      return;
    this.isOn = false;
    CharacterUnit beUnit = this.m_characterObject.beUnit;
    float num1 = 1f / this._weaponAsset.focusStateRate;
    float num2 = 1f / this._weaponAsset.focusStateRecoilRate;
    beUnit.MultMultAttrValue(AttributeType.CrosshairRange, num1);
    beUnit.MultMultAttrValue(AttributeType.VertRecoilFix, num2);
    beUnit.MultMultAttrValue(AttributeType.HoriRecoilFix, num2);
  }

  public void Pause(SkillAbility skillAbility)
  {
    if (skillAbility is SkillAutoFire)
      return;
    switch (skillAbility.m_SkillIndex)
    {
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
        if (!this.IsActive)
          break;
        this.OffFocusState();
        break;
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
        break;
      case SkillIndex.Skill_AC:
        this.isReload = true;
        Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_characterObject.beUnit, "ReloadAbility", new Action<bool>(this.Reload));
        if (Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillAbility.m_SkillId).ExitFocus)
          this.pauseSkills.Add((Ability) skillAbility);
        if (!this.IsActive)
          break;
        this.OffFocusState();
        break;
      case SkillIndex.Skill_R3:
        break;
      case SkillIndex.Skill_R4:
        break;
      default:
        this.pauseSkills.Add((Ability) skillAbility);
        if (!this.IsActive)
          break;
        this.OffFocusState();
        break;
    }
  }

  private bool IsPause() => this.pauseSkills != null && this.pauseSkills.Count > 0;

  private void OnRefreshBindBtn()
  {
    this.RefreshBindBtn(SkillConfig.CustomKeyboardType.Skill_FocusState);
  }

  private void OnLoadWeaponAsset()
  {
    this._weaponAsset = (WeaponAsset) this.m_characterObject.weaponObjectAsset;
  }

  private void OnChangeSkillAbility(SkillAbility skillAbility)
  {
    if (skillAbility == null || skillAbility.m_SkillIndex != SkillIndex.Skill_N)
      return;
    SkillUnitBase oldShootSkill = this.oldShootSkill;
    if (oldShootSkill != null)
      oldShootSkill.RemoveFlag(SkillFlag.AutoFire);
    CharacterUnit beUnit = this.m_characterObject.beUnit;
    SkillUnitBase outSkillUnit;
    if (!Singleton<SkillManager>.instance.TryGetSkill(beUnit.GetSkillID(SkillIndex.Skill_N), (BeUnit) beUnit, out outSkillUnit))
      return;
    outSkillUnit.AddFlag(SkillFlag.AutoFire);
    this.oldShootSkill = outSkillUnit;
  }
}
