// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.SupportWheel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Input;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("SupportWheel")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultAbilityIndex(3000)]
public class SupportWheel : Ability
{
  private bool hasSupport;
  private SupportWheelEventType eventType;

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.OnRefreshBindBtn();
    this.hasSupport = Singleton<LevelManager>.instance.supportWheel != null;
    GameObject btnUI;
    if (this.hasSupport || !Singleton<SkillUIManager>.instance.TryGetBtnObjBySkillIndex(SkillIndex.SupportWheel, out btnUI))
      return;
    btnUI.CustomActive(false);
  }

  public override void Initialize(GameObject gameObject) => base.Initialize(gameObject);

  public override void OnBeObjectInit() => base.OnBeObjectInit();

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  public override void CheckInput(PlayerInput playerInput)
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null || this.m_ButtonUp == null)
      return;
    bool flag = this.m_StartType == Ability.AbilityStartType.Automatic || this.m_StartType == Ability.AbilityStartType.Axis || this.m_StartType == Ability.AbilityStartType.Manual || !this.ShouldCheckInput();
    for (int index = 0; index < this.m_ButtonUp.Length; ++index)
      this.m_ButtonUp[index] = flag || !playerInput.GetButton(this.m_InputNames[index]);
  }

  public override bool CanStartAbility() => base.CanStartAbility() && this.hasSupport;

  public override bool CanInputStopAbility(PlayerInput playerInput)
  {
    if (UnityEngine.Input.GetKeyDown(KeyCode.Mouse1))
    {
      this.eventType = SupportWheelEventType.CloseOnly;
      return false;
    }
    if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1) || UnityEngine.Input.GetKeyDown(KeyCode.Keypad1))
    {
      this.eventType = SupportWheelEventType.Select1;
      return false;
    }
    if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha2) || UnityEngine.Input.GetKeyDown(KeyCode.Keypad2))
    {
      this.eventType = SupportWheelEventType.Select2;
      return false;
    }
    if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha3) || UnityEngine.Input.GetKeyDown(KeyCode.Keypad3))
    {
      this.eventType = SupportWheelEventType.Select3;
      return false;
    }
    if (!UnityEngine.Input.GetKeyDown(KeyCode.Alpha4) && !UnityEngine.Input.GetKeyDown(KeyCode.Keypad4))
      return base.CanInputStopAbility(playerInput);
    this.eventType = SupportWheelEventType.Select4;
    return false;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.ExecuteEvent(SupportWheelEventType.StartSkill);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.ExecuteEvent(SupportWheelEventType.StopSkill);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return !(startingAbility is Jump);
  }

  private void OnRefreshBindBtn()
  {
    this.RefreshBindBtn(SkillConfig.CustomKeyboardType.SupportWheel);
  }

  private void ExecuteEvent(SupportWheelEventType eventType)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SupportWheelEventType>("SupportWheelEvent", eventType);
  }

  public override void LateUpdate()
  {
    switch (this.eventType)
    {
      case SupportWheelEventType.CloseOnly:
        this.ExecuteEvent(this.eventType);
        this.StopAbility(true);
        this.eventType = SupportWheelEventType.None;
        break;
      case SupportWheelEventType.Select1:
      case SupportWheelEventType.Select2:
      case SupportWheelEventType.Select3:
      case SupportWheelEventType.Select4:
        this.ExecuteEvent(this.eventType);
        this.eventType = SupportWheelEventType.None;
        break;
    }
  }
}
