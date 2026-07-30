// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.FullBattleSkillUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class FullBattleSkillUI : SkillUIBase
{
  private List<Sprite> _sprite;
  private int oldIconID;

  public override void OnEnter()
  {
  }

  public override void OnExit()
  {
    this.UnInitJoyStick();
    this.ClearSpriteReferences();
    base.OnExit();
  }

  private void ClearSpriteReferences()
  {
    foreach (GameObject gameObject in this.BtnMap.Values)
    {
      TouchButtonSpriteAnimator componentInChildren = gameObject.GetComponentInChildren<TouchButtonSpriteAnimator>();
      if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null)
      {
        componentInChildren.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Neutral, (Sprite) null);
        componentInChildren.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Pressed, (Sprite) null);
      }
    }
    foreach (CommonEntityData commonEntityData in this.DynamicSkillBtnMap.Values)
    {
      if (commonEntityData != null)
        EntityExtension.HideEntityWithLoading(commonEntityData.Id);
    }
    if (this._sprite == null)
      return;
    for (int index = 0; index < this._sprite.Count; ++index)
    {
      if ((UnityEngine.Object) this._sprite[index] != (UnityEngine.Object) null)
        GameEntry.Resource.UnloadAsset((object) this._sprite[index]);
    }
    this._sprite = (List<Sprite>) null;
  }

  public override Transform GetEnemyBarCanvas()
  {
    if ((UnityEngine.Object) this.EnemyBarCanvas == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.LevelSetup == (UnityEngine.Object) null)
        return (Transform) null;
      this.EnemyBarCanvas = this.LevelSetup.transform.Find("CanvasRoot/EnemyBarCanvas");
    }
    return this.EnemyBarCanvas;
  }

  public override Transform GetEnemy2DBarCanvas()
  {
    if ((UnityEngine.Object) this.Enemy2DBarCanvas == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.LevelSetup == (UnityEngine.Object) null)
        return (Transform) null;
      this.Enemy2DBarCanvas = this.LevelSetup.transform.Find("CanvasRoot/Enemy2DBarCanvas");
    }
    return this.Enemy2DBarCanvas;
  }

  public override Transform GetScreenEffectCanvas()
  {
    if ((UnityEngine.Object) this.ScreenEffectCanvas == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.LevelSetup == (UnityEngine.Object) null)
        return (Transform) null;
      this.ScreenEffectCanvas = this.LevelSetup.transform.Find("CanvasRoot/ScreenEffectCanvas");
      Canvas component = this.ScreenEffectCanvas.GetComponent<Canvas>();
      component.renderMode = RenderMode.ScreenSpaceCamera;
      component.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    }
    return this.ScreenEffectCanvas;
  }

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

  protected override string canvasRootPath => "UI/Prefab/BattleCanvas/CanvasRoot";

  protected override string opsivePath => "UI/Prefab/BattleCanvas/CF2-Opsive-UCC-Rig";

  protected override void InitCharacterSkillUI(Transform Parent)
  {
    base.InitCharacterSkillUI(Parent);
    this.InitNormalBtnGroup();
    this.InitNormalBtnKeyboard();
    this.InitTouchJoystick();
    this.InitSkillBtnGroup();
    this.InitMoveJoyStick();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadCF2");
  }

  public override void BindFireButtonAsync(
    SkillIndex skillIndex,
    string skillInputName,
    AllSkillSht skillSht,
    SkillAbility skillAbility)
  {
    GameObject btnUI;
    if (this.BtnMap.TryGetValue(skillIndex, out btnUI))
      this.BindFireButton(skillInputName, skillSht, btnUI);
    else
      EntityExtension.ShowCommonEntity("UI/Buttons/Fire-Button", (TPSFramework.CreateBeObjectSuccessCallback) (btnGO =>
      {
        btnGO.CachedTransform.SetParent(this.TouchPanel.transform);
        this.BindFireButton(skillInputName, skillSht, btnGO.gameObject);
        this.AddBtn(skillIndex, btnGO.gameObject);
      }));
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
    if (buttonSkillIndex <= SkillIndex.Skill_A4)
    {
      if (buttonSkillIndex != SkillIndex.Skill_A1 && buttonSkillIndex != SkillIndex.Skill_A4)
        goto label_5;
    }
    else if (buttonSkillIndex != SkillIndex.Skill_R1 && buttonSkillIndex != SkillIndex.Skill_A5)
      goto label_5;
    this.CreateDynamicSkillBtn(skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
    return;
label_5:
    SkillButtonUIBase btnUI;
    if (!this.TryGetSkillBtn(buttonSkillIndex, out btnUI))
      return;
    Singleton<SkillUIManager>.instance.SetBtnActiveByFlag(buttonSkillIndex, true, SkillUIManager.ActiveControlFlag.Logic);
    this.RecordChangeBtn(skillIndex, btnUI.gameObject);
    this.BindSkillButtonRefresh(skillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack, btnUI);
  }

  private TouchButton BindFireButton(string skillInputName, AllSkillSht skillSht, GameObject btnUI)
  {
    TouchButton cachedComponent = GameObjectExtensions.GetCachedComponent<TouchButton>(btnUI);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
      return (TouchButton) null;
    cachedComponent.toggleOnAction = TouchButton.ToggleOnAction.OnPress;
    cachedComponent.toggleOffAction = TouchButton.ToggleOffAction.OnRelease;
    cachedComponent.autoToggleOff = false;
    cachedComponent.toggle = false;
    cachedComponent.linkToggleToRigSwitch = false;
    cachedComponent.pressBinding.enabled = true;
    cachedComponent.pressBinding.axisList[0].axisName = skillInputName;
    GameSettingKeyboard.KeyboardSetData data;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Skill_N, out data))
    {
      InputRig rig = cachedComponent.rig;
      if ((UnityEngine.Object) rig != (UnityEngine.Object) null && rig.axes != null)
      {
        InputRig.AxisConfig axisConfig = rig.axes.Add("Skill_N", InputRig.AxisType.Digital, true);
        axisConfig.keyboardPositive = data.key1;
        axisConfig.keyboardPositiveAlt0 = data.key2;
      }
    }
    cachedComponent.pressBinding.ReplaceOrAddKey(1, KeyCode.Mouse0);
    cachedComponent.touchPressureBinding.ReplaceOrAddTarget(0, skillInputName, false);
    TouchButtonSpriteAnimator spriteAnimator = btnUI.GetComponentInChildren<TouchButtonSpriteAnimator>();
    int icon = skillSht.Icon;
    if ((UnityEngine.Object) spriteAnimator != (UnityEngine.Object) null && this.oldIconID != icon)
    {
      this.oldIconID = icon;
      string path = "";
      if (ResourceSheetMananger.GetPath(icon, ref path))
        ResourceManager.LoadIcon(AssetPathUtility.GetSpriteAsset(path), (CallBack<Sprite>) (sprite =>
        {
          spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Neutral, sprite);
          spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Pressed, sprite);
          if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
            return;
          if (this._sprite == null)
            this._sprite = new List<Sprite>();
          this._sprite.Add(sprite);
        }));
      else
        LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {skillSht.ID} ---> Icon:{skillSht.Icon}");
    }
    return cachedComponent;
  }

  private void InitNormalBtnGroup()
  {
    foreach (KeyValuePair<SkillIndex, string> normalBtnPath in SkillConfig.NormalBtnPathMap)
    {
      SkillIndex key = normalBtnPath.Key;
      Transform transform = this.TouchPanel.transform.Find(normalBtnPath.Value);
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
      {
        if (normalBtnPath.Key == SkillIndex.Skill_Slide)
          transform.gameObject.CustomActive(false);
        this.AddBtn(key, transform.gameObject);
      }
    }
  }

  private void InitNormalBtnKeyboard()
  {
    foreach (KeyValuePair<SkillIndex, GameObject> btn in this.BtnMap)
    {
      Transform transform = btn.Value.transform.Find("KeyboardMap");
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null && (UnityEngine.Object) transform.gameObject != (UnityEngine.Object) null)
        transform.gameObject.CustomActive(true);
    }
  }

  private void InitMoveJoyStick()
  {
    if ((UnityEngine.Object) this.MoveJoyStick == (UnityEngine.Object) null)
      return;
    this.observer = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 0, (Action<object>) (value => this.SetJoystickType((JoystickType) value)));
  }

  private void UnInitJoyStick()
  {
    if ((UnityEngine.Object) this.MoveJoyStick == (UnityEngine.Object) null)
      return;
    this.MoveJoyStick = (TouchJoystick) null;
    this.observer?.Release();
    this.observer = (GameSettingManager.GameSettingFieldObserver) null;
  }

  private void InitSkillBtnGroup()
  {
    this.SkillBtnMap = new Dictionary<SkillIndex, SkillButtonUIBase>();
    this.DynamicSkillBtnMap = new Dictionary<SkillIndex, CommonEntityData>();
    foreach (KeyValuePair<SkillIndex, string> skillBtnName in SkillConfig.SkillBtnNameMap)
    {
      Transform transform = this.SkillBtnGroup.transform.Find(skillBtnName.Value);
      if ((bool) (UnityEngine.Object) transform)
      {
        this.AddBtn(skillBtnName.Key, transform.gameObject);
        SkillButtonUIBase component = transform.GetComponent<SkillButtonUIBase>();
        if ((bool) (UnityEngine.Object) component)
        {
          component.InitComponent();
          this.SetSkillBtn(skillBtnName.Key, component);
          this.RecordChangeBtn(skillBtnName.Key, component.gameObject);
          component.gameObject.CustomActive(false);
        }
      }
      else
        LogManager.LogError("[InitSkillBtnGroup] 找不到按钮:" + skillBtnName.Value);
    }
  }
}
