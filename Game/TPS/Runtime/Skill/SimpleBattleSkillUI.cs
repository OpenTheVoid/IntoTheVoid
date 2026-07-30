// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SimpleBattleSkillUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Frame.Render;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class SimpleBattleSkillUI : SkillUIBase
{
  private GameSettingManager.GameSettingFieldObserver joystickTypeObserver;

  protected override string canvasRootPath => "UI/Prefab/BattleCanvas/CanvasRoot_Simple";

  protected override string opsivePath => "UI/Prefab/BattleCanvas/CF2-Opsive-UCC-Rig_Simple";

  public override Transform GetEnemyBarCanvas() => (Transform) null;

  public override Transform GetEnemy2DBarCanvas() => (Transform) null;

  public override Transform GetScreenEffectCanvas() => (Transform) null;

  public override Transform GetMiniMapCanvas()
  {
    if ((UnityEngine.Object) this.MinimapCanvas == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.LevelSetup == (UnityEngine.Object) null)
        return (Transform) null;
      this.MinimapCanvas = this.LevelSetup.transform.Find("CanvasRoot/UIMapCanvas");
      Canvas component = this.MinimapCanvas.GetComponent<Canvas>();
      component.renderMode = RenderMode.ScreenSpaceCamera;
      component.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    }
    return this.MinimapCanvas;
  }

  public override void BindFireButtonAsync(
    SkillIndex skillIndex,
    string skillInputName,
    AllSkillSht skillSht,
    SkillAbility skillAbility)
  {
  }

  protected override void ShowTextDamageManager()
  {
  }

  protected override void HideOnTextDamageManager()
  {
  }

  public override void OnEnter()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<StateBase, StateBase>("RenderStateChange", new Action<StateBase, StateBase>(this.RenderStateEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("PlayWindowOpenAnimator", new Action<int>(this.PlayWindowOpenAnimator));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("PlayWindowCloseAnimator", new Action<int>(this.PlayWindowCloseAnimator));
  }

  public override void OnExit()
  {
    base.OnExit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<StateBase, StateBase>("RenderStateChange", new Action<StateBase, StateBase>(this.RenderStateEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("PlayWindowOpenAnimator", new Action<int>(this.PlayWindowOpenAnimator));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("PlayWindowCloseAnimator", new Action<int>(this.PlayWindowCloseAnimator));
    this.joystickTypeObserver?.Release();
  }

  private void RenderStateEvent(StateBase newState, StateBase lastState)
  {
    RenderStateType? renderStateType = newState?.renderStateType;
    if (!renderStateType.HasValue)
      return;
    switch (renderStateType ?? default)
    {
      case RenderStateType.MainState:
        this.SetBattleUIState(true);
        break;
      case RenderStateType.WindowState:
      case RenderStateType.TeamChooseState:
      case RenderStateType.MapState:
      case RenderStateType.MainMenuState:
        this.SetBattleUIState(false);
        break;
    }
  }

  private void PlayWindowOpenAnimator(int windowID)
  {
    if (windowID != LuaWindowConfig.MainWindow_Roam || (UnityEngine.Object) this.windowAnimator == (UnityEngine.Object) null)
      return;
    this.windowAnimator.SetTrigger("Open");
  }

  private void PlayWindowCloseAnimator(int windowID)
  {
    if (windowID != LuaWindowConfig.MainWindow_Roam || (UnityEngine.Object) this.windowAnimator == (UnityEngine.Object) null)
      return;
    this.windowAnimator.SetTrigger("Close");
  }

  private void SetBattleUIState(bool isShow)
  {
    InputRig.globalInput = isShow;
    Singleton<SkillUIManager>.instance.SetTouchPanelActive(isShow);
    Singleton<MapManager>.instance.SetMapCanvasActive(isShow);
    GameEventInteractBubble.SetCanvasActive(isShow);
  }

  public override void BindSkillButtonAsync(
    SkillIndex skillIndex,
    SkillIndex buttonSkillIndex,
    AllSkillSht skillSht,
    string skillInputName,
    bool isBtnActive,
    BeUnit beUnit,
    KeyCode mainKeyCode,
    KeyCode subKeyCode,
    CallBack<SkillButtonUIBase> callBack = null)
  {
    if (buttonSkillIndex == SkillIndex.Skill_A4)
    {
      this.CreateDynamicSkillBtn(skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
    }
    else
    {
      SkillButtonUIBase btnUI;
      if (!this.TryGetSkillBtn(buttonSkillIndex, out btnUI))
        return;
      btnUI.gameObject.CustomActive(true);
      this.RecordChangeBtn(skillIndex, btnUI.gameObject);
      this.BindSkillButtonRefresh(skillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack, btnUI);
    }
  }

  protected override void InitCharacterSkillUI(Transform Parent)
  {
    base.InitCharacterSkillUI(Parent);
    this.InitNormalBtnGroup();
    this.InitTouchJoystick();
    this.SkillBtnMap = new Dictionary<SkillIndex, SkillButtonUIBase>();
    if ((UnityEngine.Object) this.MoveJoyStick != (UnityEngine.Object) null)
      this.SetJoystickType(JoystickType.Fixed);
    Singleton<SkillUIManager>.instance.ResetSkillBtnPos();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadCF2");
    this.joystickTypeObserver = Singleton<GameSettingManager>.instance.ObserveSettingField(GameSettingTag.Control, 0, (Action<object>) (value =>
    {
      JoystickType type = (JoystickType) value;
      if (!((UnityEngine.Object) this.MoveJoyStick != (UnityEngine.Object) null))
        return;
      this.SetJoystickType(type);
    }));
    this.DynamicSkillBtnMap = new Dictionary<SkillIndex, CommonEntityData>();
    string n;
    if (!SkillConfig.SkillBtnNameMap.TryGetValue(SkillIndex.Skill_A4, out n))
      return;
    Transform transform = this.SkillBtnGroup.transform.Find(n);
    if (!(bool) (UnityEngine.Object) transform)
      return;
    this.AddBtn(SkillIndex.Skill_A4, transform.gameObject);
    SkillButtonUIBase component = transform.GetComponent<SkillButtonUIBase>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.InitComponent();
    this.SetSkillBtn(SkillIndex.Skill_A4, component);
    this.RecordChangeBtn(SkillIndex.Skill_A4, component.gameObject);
    component.gameObject.CustomActive(false);
  }

  private void InitNormalBtnGroup()
  {
    foreach (KeyValuePair<SkillIndex, string> normalBtnPath in SkillConfig.NormalBtnPathMap)
    {
      SkillIndex key = normalBtnPath.Key;
      Transform transform = this.TouchPanel.transform.Find(normalBtnPath.Value);
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
      {
        if (normalBtnPath.Key == SkillIndex.Skill_N)
        {
          if ((bool) (UnityEngine.Object) transform)
            transform.gameObject.CustomActive(false);
        }
        else
        {
          if (normalBtnPath.Key == SkillIndex.Skill_Slide && (bool) (UnityEngine.Object) transform)
            transform.gameObject.CustomActive(false);
          this.AddBtn(key, transform.gameObject);
        }
      }
    }
  }
}
