// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillUIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillUIManager : BattleSingletonBase<SkillUIManager>
{
  public SkillUIBase skillUI;
  private readonly Dictionary<SkillIndex, SkillUIManager.ActiveControlFlag> _skillActiveFlagMap = new Dictionary<SkillIndex, SkillUIManager.ActiveControlFlag>();
  private readonly Vector3[] _QteButtonPos = new Vector3[8]
  {
    (Vector3) new Vector2(-397f, -226f),
    (Vector3) new Vector2(-564f, -259f),
    (Vector3) new Vector2(-720f, -335f),
    (Vector3) new Vector2(-873f, -398f),
    (Vector3) new Vector2(-397f, -391f),
    (Vector3) new Vector2(-564f, -424f),
    (Vector3) new Vector2(-720f, -500f),
    (Vector3) new Vector2(-873f, -563f)
  };
  private static SkillIndex[] BtnArray = new SkillIndex[4]
  {
    SkillIndex.Skill_N,
    SkillIndex.Move_Joystick,
    SkillIndex.Skill_Jump,
    SkillIndex.Skill_FocusState
  };

  public override void OnEnter()
  {
    base.OnEnter();
    this.skillUI = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle ? (SkillUIBase) new SimpleBattleSkillUI() : (SkillUIBase) new FullBattleSkillUI();
    this.skillUI.OnEnter();
    GlobalEvent.AddEvent("ResetKeywordSeting", new EventHandle(this.ResetSkillBtnPos));
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillIndex>("DispatchUICloseButtonMask", new Action<SkillIndex>(this.CloseButtonMask));
  }

  protected override void OnExit()
  {
    this.skillUI?.OnExit();
    this.skillUI = (SkillUIBase) null;
    GlobalEvent.RemoveEvent("ResetKeywordSeting", new EventHandle(this.ResetSkillBtnPos));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillIndex>("DispatchUICloseButtonMask", new Action<SkillIndex>(this.CloseButtonMask));
  }

  public Transform GetPlayerCanvas() => this.skillUI?.GetPlayerCanvas();

  public void SetPlayerCanvasActive(bool b)
  {
    Transform playerCanvas = this.GetPlayerCanvas();
    if (playerCanvas == null)
      return;
    playerCanvas.gameObject.UICustomActive(b);
  }

  public Transform GetPlayerCanvasForMapGuide() => this.skillUI?.GetPlayerCanvasForMapGuide();

  public Transform GetEnemyBarCanvas()
  {
    return this.skillUI != null ? this.skillUI.GetEnemyBarCanvas() : (Transform) null;
  }

  public Transform GetEnemy2DBarCanvas()
  {
    return this.skillUI != null ? this.skillUI.GetEnemy2DBarCanvas() : (Transform) null;
  }

  public Transform GetScreenEffectCanvas()
  {
    return this.skillUI != null ? this.skillUI.GetScreenEffectCanvas() : (Transform) null;
  }

  public Transform GetMiniMapCanvas()
  {
    return this.skillUI != null ? this.skillUI.GetMiniMapCanvas() : (Transform) null;
  }

  public void SetBattleUICanvasMode()
  {
    if (this.skillUI == null)
      return;
    if ((UnityEngine.Object) this.skillUI.UICanvasRoot == (UnityEngine.Object) null)
    {
      LogManager.LogError("Dont Find canvasRoot");
    }
    else
    {
      Canvas[] componentsInChildren = this.skillUI.UICanvasRoot.transform.GetComponentsInChildren<Canvas>();
      if (!LinqExtensions.IsNullOrEmpty<Canvas>((IList<Canvas>) componentsInChildren))
      {
        foreach (Canvas canvas in componentsInChildren)
        {
          string name = canvas.gameObject.name;
          if (name == "CF2-Canvas" || name == "Enemy2DBarCanvas" || name == "ScreenEffectCanvas" || name == "TextDamageManager_SCREENSPACE" || name == "UIMapCanvas")
          {
            canvas.gameObject.layer = LayerManager.UI;
            canvas.worldCamera = GameEntry.Lua.GetUICamera();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
          }
        }
      }
      GameEntry.Lua.Set2DCanvasMode(RenderMode.ScreenSpaceCamera);
    }
  }

  public void InitSkillGroupUI(SkillUIBase.LoadCallBack initCanvasCallback)
  {
    initCanvasCallback += (SkillUIBase.LoadCallBack) (_ => Singleton<UIGuidManager>.GetInstance().FindCanvas());
    this.skillUI?.Init(initCanvasCallback);
  }

  public void UpdateAbilityBindBtn()
  {
    InputRig activeRig = CF2Input.activeRig;
    if ((UnityEngine.Object) activeRig == (UnityEngine.Object) null || activeRig.axes == null)
      return;
    InputRig.AxisConfig axisConfig1 = activeRig.axes.Get("Horizontal");
    GameSettingKeyboard.KeyboardSetData data1;
    if (axisConfig1 != null && Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Right, out data1))
    {
      axisConfig1.keyboardPositive = data1.key1;
      axisConfig1.keyboardPositiveAlt0 = data1.key2;
    }
    GameSettingKeyboard.KeyboardSetData data2;
    if (axisConfig1 != null && Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Left, out data2))
    {
      axisConfig1.keyboardNegative = data2.key1;
      axisConfig1.keyboardNegativeAlt0 = data2.key2;
    }
    InputRig.AxisConfig axisConfig2 = activeRig.axes.Get("Vertical");
    GameSettingKeyboard.KeyboardSetData data3;
    if (axisConfig2 != null && Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Forward, out data3))
    {
      axisConfig2.keyboardPositive = data3.key1;
      axisConfig2.keyboardPositiveAlt0 = data3.key2;
    }
    GameSettingKeyboard.KeyboardSetData data4;
    if (axisConfig2 != null && Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Back, out data4))
    {
      axisConfig2.keyboardNegative = data4.key1;
      axisConfig2.keyboardNegativeAlt0 = data4.key2;
    }
    this.SaveConfig("Jump", SkillConfig.CustomKeyboardType.Jump);
    this.SaveConfig("Fire3", SkillConfig.CustomKeyboardType.Interact);
    this.SaveConfig("FocusState", SkillConfig.CustomKeyboardType.Skill_FocusState);
    this.SaveConfig("FocusGear", SkillConfig.CustomKeyboardType.Skill_FocusGear);
    this.SaveConfig("FlyDown", SkillConfig.CustomKeyboardType.Slider);
    this.SaveConfig("SupportWheel", SkillConfig.CustomKeyboardType.SupportWheel);
  }

  private void SaveConfig(string name, SkillConfig.CustomKeyboardType keyboardType)
  {
    InputRig.AxisConfig axisConfig = CF2Input.activeRig.axes.Get(name);
    GameSettingKeyboard.KeyboardSetData data;
    if (axisConfig == null || !Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(keyboardType, out data))
      return;
    axisConfig.keyboardPositive = data.key1;
    axisConfig.keyboardPositiveAlt0 = data.key2;
  }

  public void HideSkillButton(SkillIndex skillIndex) => this.skillUI?.HideSkillButton(skillIndex);

  public void OnChangeCharacterAbility(CharacterUnit characterUnit)
  {
    if (LevelManager.InCity)
      return;
    this.UpdateDefaultAbilityButton(characterUnit);
  }

  private void UpdateDefaultAbilityButton(CharacterUnit characterUnit)
  {
    foreach ((GameObject gameObject, SkillIndex skillIndex) in this.GetScreenButton())
    {
      gameObject.CustomActive(this.HasAbility(characterUnit, skillIndex));
      if (this.HasAbility(characterUnit, skillIndex))
        this.RemoveSkillActiveFlag(skillIndex);
    }
  }

  private bool HasAbility(CharacterUnit characterUnit, SkillIndex skillIndex)
  {
    CharacterObject beObject = characterUnit.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return false;
    if (skillIndex != SkillIndex.Skill_FocusState)
      return true;
    return beObject.FocusStateAbility != null && beObject.FocusStateAbility.Enabled;
  }

  public void BindSkillButtonAsync(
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
    this.skillUI?.BindSkillButtonAsync(skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
  }

  public void BindFireButtonAsync(
    SkillIndex skillIndex,
    string skillInputName,
    AllSkillSht skillSht,
    SkillAbility skillAbility)
  {
    this.skillUI?.BindFireButtonAsync(skillIndex, skillInputName, skillSht, skillAbility);
  }

  public bool CheckBtnActive(int characterID)
  {
    return characterID != 0 && Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true) != null;
  }

  private void ResetSkillBtnPos(params object[] objects) => this.ResetSkillBtnPos();

  public void ResetSkillBtnPos()
  {
    if ((UnityEngine.Object) Singleton<GameSettingManager>.instance.keywordDataAsset == (UnityEngine.Object) null)
      return;
    int keywordSelectIndex = Singleton<GameSettingManager>.instance.keywordSelectIndex;
    SingleKeywordData keywordSetData1 = Singleton<GameSettingManager>.instance.GetKeywordSetData(keywordSelectIndex);
    Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> dict;
    bool cityOverrideData = Singleton<GameSettingManager>.instance.GetMainCityOverrideData(keywordSelectIndex, out dict);
    Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> keywordDict = keywordSetData1?.keywordDict;
    if (keywordDict == null || keywordDict.Count <= 0)
      return;
    bool flag1 = Singleton<LevelManager>.instance.GetBattleSupport1CharacterID() > 0;
    Singleton<LevelManager>.instance.GetBattleSupport2CharacterID();
    bool flag2 = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle;
    foreach (KeyValuePair<SkillIndex, string> skillBtnSetting in SkillConfig.SkillBtnSettingMap)
    {
      bool flag3 = Singleton<GameSettingManager>.instance.IsShowSkillIndex(skillBtnSetting.Key);
      Transform transform = this.skillUI.TouchPanel.transform.Find(skillBtnSetting.Value);
      if ((bool) (UnityEngine.Object) transform)
      {
        TouchControl component = transform.GetComponent<TouchControl>();
        transform.gameObject.SafeAddComponent<CanvasGroup>().alpha = flag2 ? (flag3 ? 1f : 0.0f) : 0.0f;
        if ((bool) (UnityEngine.Object) component)
          component.enabled = flag3;
      }
    }
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle)
      return;
    foreach (KeyValuePair<KeywordBtnType, SingleKeywordData.KeywordSetData> keyValuePair in keywordSetData1.keywordDict)
    {
      SkillIndex skillIndex = SingleKeywordData.UIType2SkillIndex(keyValuePair.Key);
      string n;
      if (Singleton<GameSettingManager>.instance.IsShowSkillIndex(skillIndex) && SkillConfig.SkillBtnSettingMap.TryGetValue(skillIndex, out n))
      {
        Transform transform = this.skillUI.TouchPanel.transform.Find(n);
        if ((bool) (UnityEngine.Object) transform)
        {
          SingleKeywordData.KeywordSetData keywordSetData2;
          SingleKeywordData.KeywordSetData keywordSetData3 = !cityOverrideData || !dict.TryGetValue(keyValuePair.Key, out keywordSetData2) ? keyValuePair.Value : keywordSetData2;
          SingleKeywordData.KeywordSetData keywordSetData4;
          if (skillIndex == SkillIndex.Skill_T3 && !flag1 && keywordSetData1.keywordDict.TryGetValue(KeywordBtnType.UI_Skill_T2, out keywordSetData4))
            keywordSetData3 = keywordSetData4;
          float num = keywordSetData3.isHide ? 0.0f : keywordSetData3.fade;
          float scale1 = keywordSetData3.scale;
          float xPos1 = keywordSetData3.xPos;
          float yPos1 = keywordSetData3.yPos;
          RectTransform component1 = transform.GetComponent<RectTransform>();
          RectTransform component2 = this.skillUI.TouchPanel.GetComponent<RectTransform>();
          Rect rect;
          if (keyValuePair.Key == KeywordBtnType.UI_Skill_Fixed_joy)
          {
            RectTransform rt = component1;
            double xPivot = (double) keywordSetData3.xPivot;
            double yPivot = (double) keywordSetData3.yPivot;
            double anchorsMinX = (double) keywordSetData3.anchorsMinX;
            double anchorsMinY = (double) keywordSetData3.anchorsMinY;
            double anchorsMaxX = (double) keywordSetData3.anchorsMaxX;
            double anchorsMaxY = (double) keywordSetData3.anchorsMaxY;
            double xPos2 = (double) xPos1;
            double yPos2 = (double) yPos1;
            rect = component2.rect;
            Vector2 size = rect.size;
            Vector2 normalizedPosition = rt.CalculateNormalizedPosition((float) xPivot, (float) yPivot, (float) anchorsMinX, (float) anchorsMinY, (float) anchorsMaxX, (float) anchorsMaxY, (float) xPos2, (float) yPos2, size);
            this.SetJoystick((Transform) component1, normalizedPosition.x, normalizedPosition.y);
          }
          RectTransform rt1 = component1;
          double scale2 = (double) scale1;
          double xPivot1 = (double) keywordSetData3.xPivot;
          double yPivot1 = (double) keywordSetData3.yPivot;
          double anchorsMinX1 = (double) keywordSetData3.anchorsMinX;
          double anchorsMinY1 = (double) keywordSetData3.anchorsMinY;
          double anchorsMaxX1 = (double) keywordSetData3.anchorsMaxX;
          double anchorsMaxY1 = (double) keywordSetData3.anchorsMaxY;
          double xPos3 = (double) xPos1;
          double yPos3 = (double) yPos1;
          rect = component2.rect;
          Vector2? parentSize = new Vector2?(rect.size);
          rt1.ChangeToCenterPivot((float) scale2, (float) xPivot1, (float) yPivot1, (float) anchorsMinX1, (float) anchorsMinY1, (float) anchorsMaxX1, (float) anchorsMaxY1, (float) xPos3, (float) yPos3, parentSize);
          TouchJoystick component3 = component1.gameObject.GetComponent<TouchJoystick>();
          if ((bool) (UnityEngine.Object) component3)
          {
            DynamicRegion componentInChildren = this.skillUI.TouchPanel.GetComponentInChildren<DynamicRegion>();
            component3.transform.SetParent(componentInChildren.transform);
            component3.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
            component3.RefreshDefaultPos();
          }
          component1.gameObject.SafeAddComponent<CanvasGroup>().alpha = num;
          TouchButtonSpriteAnimator componentInChildren1 = component1.GetComponentInChildren<TouchButtonSpriteAnimator>();
          if ((bool) (UnityEngine.Object) componentInChildren1 && componentInChildren1.IsInitialized)
          {
            if (componentInChildren1.isActiveAndEnabled)
              componentInChildren1.ForceInit();
            else
              componentInChildren1.ResetInitialPos();
          }
        }
      }
    }
  }

  public void SetBtnActiveByFlag(
    SkillIndex skillIndex,
    bool shouldActive,
    SkillUIManager.ActiveControlFlag flag)
  {
    SkillUIManager.ActiveControlFlag flag1 = shouldActive ? CollectionExtensions.GetValueOrDefault<SkillIndex, SkillUIManager.ActiveControlFlag>((IReadOnlyDictionary<SkillIndex, SkillUIManager.ActiveControlFlag>) this._skillActiveFlagMap, skillIndex) & ~flag : CollectionExtensions.GetValueOrDefault<SkillIndex, SkillUIManager.ActiveControlFlag>((IReadOnlyDictionary<SkillIndex, SkillUIManager.ActiveControlFlag>) this._skillActiveFlagMap, skillIndex) | flag;
    this._skillActiveFlagMap[skillIndex] = flag1;
    this.SetButtonActive(skillIndex, flag1);
  }

  public void RemoveSkillActiveFlag() => this._skillActiveFlagMap.Clear();

  public void RemoveSkillActiveFlag(SkillIndex obj)
  {
    SkillUIManager.ActiveControlFlag flag = SkillUIManager.ActiveControlFlag.None;
    this._skillActiveFlagMap[obj] = flag;
    this.SetButtonActive(obj, flag);
  }

  public bool ButtonCanUse(SkillIndex skillIndex)
  {
    SkillUIManager.ActiveControlFlag activeControlFlag;
    return !this._skillActiveFlagMap.TryGetValue(skillIndex, out activeControlFlag) || activeControlFlag == SkillUIManager.ActiveControlFlag.None;
  }

  public bool SkillBtnHasFlag(SkillIndex skillIndex, out bool isShow)
  {
    SkillUIManager.ActiveControlFlag activeControlFlag;
    if (!this._skillActiveFlagMap.TryGetValue(skillIndex, out activeControlFlag))
    {
      isShow = false;
      return false;
    }
    isShow = activeControlFlag == SkillUIManager.ActiveControlFlag.None;
    return true;
  }

  private void SetButtonActive(SkillIndex skillIndex, SkillUIManager.ActiveControlFlag flag)
  {
    bool flag1 = flag == SkillUIManager.ActiveControlFlag.None;
    if (skillIndex == SkillIndex.Skill_Jump)
    {
      if (flag1)
      {
        foreach (IBeUnitState enumerateAllUnit in Singleton<CharacterManager>.GetInstance().EnumerateAllUnits())
          enumerateAllUnit.RemoveState(StateFlag.BlockInputJump);
      }
      else
      {
        foreach (IBeUnitState enumerateAllUnit in Singleton<CharacterManager>.GetInstance().EnumerateAllUnits())
          enumerateAllUnit.AddState(StateFlag.BlockInputJump);
      }
    }
    if (skillIndex == SkillIndex.Skill_FocusState)
    {
      foreach (CharacterUnit enumerateAllUnit in Singleton<CharacterManager>.GetInstance().EnumerateAllUnits())
      {
        if (enumerateAllUnit != null && (UnityEngine.Object) enumerateAllUnit.beObject != (UnityEngine.Object) null && (UnityEngine.Object) enumerateAllUnit.beObject.CharacterLocomotion != (UnityEngine.Object) null)
        {
          FocusState focusStateAbility = enumerateAllUnit.beObject.FocusStateAbility;
          if (focusStateAbility != null)
            focusStateAbility.Block = !flag1;
        }
      }
    }
    GameObject btnUI1;
    if (this.skillUI == null || !this.TryGetBtnObjBySkillIndex(skillIndex, out btnUI1))
      return;
    btnUI1.CustomActive(flag1);
    SkillButtonUIBase btnUI2;
    if (!flag1 || !this.TryGetSkillBtn(skillIndex, out btnUI2))
      return;
    btnUI2.SetAlive(flag1);
  }

  private void SetJoystick(Transform moveJoy, float xPos, float yPos)
  {
    RectTransform component = moveJoy.transform.parent.GetComponent<RectTransform>();
    float width = component.rect.width;
    float height = component.rect.height;
    component.anchorMin = new Vector2(0.5f, 0.5f);
    component.anchorMax = new Vector2(0.5f, 0.5f);
    component.pivot = new Vector2(0.5f, 0.5f);
    component.anchoredPosition3D = new Vector3(xPos, yPos, 0.0f);
    component.sizeDelta = new Vector2(width, height);
  }

  public void CreateQteSkillButtonAsync(
    int skillID,
    string skillInputName,
    CallBack<SkillButtonUIBase> callBack)
  {
    AllSkillSht skillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID);
    EntityExtension.ShowCommonEntity("UI/Buttons/SkillBtnPrefab", (TPSFramework.CreateBeObjectSuccessCallback) (btnGO =>
    {
      btnGO.CachedTransform.SetParent(this.skillUI.SkillBtnGroup.transform);
      btnGO.GetComponent<RectTransform>().pivot = Vector2.one;
      btnGO.GetComponent<RectTransform>().anchorMax = Vector2.one;
      btnGO.GetComponent<RectTransform>().anchorMin = Vector2.one;
      btnGO.GetComponent<RectTransform>().anchoredPosition = (Vector2) this._QteButtonPos[0];
      SkillButtonUIBase skillButtonUiBase = btnGO.gameObject.SafeAddComponent<SkillButtonUIBase>();
      skillButtonUiBase.CustomActive(true);
      skillButtonUiBase.InitComponent();
      skillButtonUiBase.RefreshButton((BeUnit) Singleton<CharacterManager>.GetInstance().Character, skillSht, skillInputName, KeyCode.None, KeyCode.None, false, SkillIndex.Null);
      skillButtonUiBase.OnObjectCreate();
      CallBack<SkillButtonUIBase> callBack1 = callBack;
      if (callBack1 == null)
        return;
      callBack1(skillButtonUiBase);
    }));
  }

  public void SetSkillScreenActive(bool bShow)
  {
    CommonEntityObject beObject = this.skillUI?.m_OpsiveRoot?.BeObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    beObject.gameObject.UICustomActive(bShow);
  }

  private IEnumerable<(GameObject, SkillIndex)> GetScreenButton()
  {
    SkillIndex[] skillIndexArray = SkillUIManager.BtnArray;
    for (int index = 0; index < skillIndexArray.Length; ++index)
    {
      SkillIndex skillIndex = skillIndexArray[index];
      GameObject btnUI;
      if (this.TryGetBtnObjBySkillIndex(skillIndex, out btnUI))
        yield return (btnUI, skillIndex);
    }
    skillIndexArray = (SkillIndex[]) null;
  }

  public bool TryGetBtnObjBySkillIndex(SkillIndex skillIndex, out GameObject btnUI)
  {
    if (this.skillUI?.BtnMap != null)
      return this.skillUI.BtnMap.TryGetValue(skillIndex, out btnUI);
    btnUI = (GameObject) null;
    return false;
  }

  public bool ContainsSkillBtn(SkillIndex skillIndex)
  {
    if (this.skillUI?.SkillBtnMap == null)
      return false;
    Dictionary<SkillIndex, SkillButtonUIBase> skillBtnMap = this.skillUI.SkillBtnMap;
    // ISSUE: explicit non-virtual call
    return skillBtnMap != null && (skillBtnMap.ContainsKey(skillIndex));
  }

  public bool TryGetSkillBtn(SkillIndex skillIndex, out SkillButtonUIBase btnUI)
  {
    if (this.skillUI != null && this.skillUI.SkillBtnMap != null)
      return this.skillUI.SkillBtnMap.TryGetValue(skillIndex, out btnUI);
    btnUI = (SkillButtonUIBase) null;
    return false;
  }

  public float GetCrossHairAimRadius()
  {
    return this.skillUI == null || (UnityEngine.Object) this.skillUI.UIAimFocus == (UnityEngine.Object) null ? 0.0f : this.skillUI.UIAimFocus.GetCrossHairAimRadius();
  }

  public void SetTouchPanelActive(bool bActive)
  {
    if ((bool) (UnityEngine.Object) this.skillUI?.TouchPanel)
      this.skillUI.TouchPanel.gameObject.UICustomActive(bActive);
    InputRig activeRig = CF2Input.activeRig;
    if (!(bool) (UnityEngine.Object) activeRig)
      return;
    GraphicRaycaster componentInChildren = activeRig.transform.GetComponentInChildren<GraphicRaycaster>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.enabled = bActive;
  }

  public Transform GetCanvasRoot() => this.skillUI?.UICanvasRoot;

  public void SetOnlineDeadUIActive(bool active)
  {
    if (this.skillUI != null && (bool) (UnityEngine.Object) this.skillUI.MoveJoyStick)
      this.skillUI.MoveJoyStick.gameObject.UICustomActive(active);
    this.SetTouchPanelActive(active);
    this.SetPlayerCanvasActive(active);
  }

  public void SetCanvasRootUIActive(bool active)
  {
    if (this.skillUI == null || !(bool) (UnityEngine.Object) this.skillUI.UICanvasRoot)
      return;
    this.skillUI.UICanvasRoot.gameObject.UICustomActive(active);
  }

  public void SetSkillRaycasterActive(bool active)
  {
    if (this.skillUI == null || !(bool) (UnityEngine.Object) this.skillUI.raycaster)
      return;
    this.skillUI.raycaster.enabled = active;
  }

  public Transform GetCF2Opsive() => this.skillUI.OpsiveCanvas;

  public void SetOpsiveCanvasActive(bool bShow)
  {
    SkillUIBase skillUi = this.skillUI;
    if (skillUi == null)
      return;
    skillUi.OpsiveCanvas.gameObject.UICustomActive(bShow);
  }

  public void CloseButtonMask(SkillIndex skillIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("UICloseButtonMask", skillIndex);
    QuestEvent.SkillUse(skillIndex);
  }

  [Flags]
  public enum ActiveControlFlag
  {
    None = 0,
    Default = 1,
    UserPreference = 2,
    SkillFly = 4,
    Wheel = 8,
    Config = 16, // 0x00000010
    Logic = 32, // 0x00000020
  }
}
