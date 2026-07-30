// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillUIBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using ControlFreak2;
using Guirao.UltimateTextDamage;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Skill;

public abstract class SkillUIBase
{
  public Transform UICanvasRoot;
  public Transform OpsiveCanvas;
  public GameObject LevelSetup;
  public AimFocus UIAimFocus;
  protected Animator windowAnimator;
  public Transform PlayerCanvas;
  public Transform PlayerCanvasForMapGuide;
  public Transform EnemyBarCanvas;
  public Transform Enemy2DBarCanvas;
  public Transform ScreenEffectCanvas;
  public Transform MinimapCanvas;
  public Dictionary<SkillIndex, GameObject> BtnMap;
  public Dictionary<SkillIndex, SkillButtonUIBase> SkillBtnMap;
  public Dictionary<SkillIndex, CommonEntityData> DynamicSkillBtnMap;
  public GameObject SkillBtnGroup;
  public Transform TouchPanel;
  public TouchJoystick MoveJoyStick;
  protected GameSettingManager.GameSettingFieldObserver observer;
  public ParentEntityData TextDamageRoot;
  public ParentEntityData CanvasRoot;
  public ParentEntityData m_OpsiveRoot;
  protected SkillUIBase.LoadCallBack OnLoadCanvasRoot;
  protected SkillUIBase.LoadCallBack OnLoadCF2Canvas;

  public GraphicRaycaster raycaster { get; private set; }

  protected abstract string canvasRootPath { get; }

  protected abstract string opsivePath { get; }

  public abstract void OnEnter();

  public virtual void OnExit()
  {
    this.HideOnTextDamageManager();
    if (this.CanvasRoot != null)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnCanvasRootRecycle");
      EntityExtension.HideCommonEntity(this.CanvasRoot.Id);
      this.CanvasRoot = (ParentEntityData) null;
    }
    if (this.m_OpsiveRoot != null)
    {
      EntityExtension.HideCommonEntity(this.m_OpsiveRoot.Id);
      this.m_OpsiveRoot = (ParentEntityData) null;
    }
    this.TouchPanel = (Transform) null;
    this.BtnMap?.Clear();
    this.SkillBtnMap?.Clear();
    this.DynamicSkillBtnMap?.Clear();
  }

  public virtual void Init(SkillUIBase.LoadCallBack initCanvasCallback)
  {
    this.OnLoadCanvasRoot = (SkillUIBase.LoadCallBack) null;
    this.OnLoadCF2Canvas = (SkillUIBase.LoadCallBack) null;
    this.OnLoadCanvasRoot += new SkillUIBase.LoadCallBack(this.LoadCF2Canvas);
    this.OnLoadCanvasRoot += new SkillUIBase.LoadCallBack(this.FindAimFocus);
    this.OnLoadCanvasRoot += new SkillUIBase.LoadCallBack(this.FindAnimator);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitSkillGroup);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitCharacterSkillUI);
    this.OnLoadCF2Canvas += initCanvasCallback;
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitAbilityBindBtn);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitInteractUI);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.ApplyPerformanceLevel);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitCF2Component);
    this.OnLoadCF2Canvas += new SkillUIBase.LoadCallBack(this.InitSuperTouchZone);
    this.LevelSetup = GameObject.Find("LevelSetup/");
    if ((Object) this.LevelSetup == (Object) null)
    {
      LogManager.LogError("初始化技能UI失败 缺少 LevelSetup");
    }
    else
    {
      this.UICanvasRoot = this.LevelSetup.transform.Find("CanvasRoot");
      if ((Object) this.UICanvasRoot == (Object) null)
      {
        this.ShowCanvasRoot(this.LevelSetup.transform);
      }
      else
      {
        this.UICanvasRoot.gameObject.UICustomActive(true);
        this.FindAimFocus(this.UICanvasRoot);
      }
      this.ShowTextDamageManager();
    }
  }

  private void ApplyPerformanceLevel(Transform parent)
  {
    if ((Object) parent == (Object) null)
      return;
    PerformanceLevel[] componentsInChildren = parent.GetComponentsInChildren<PerformanceLevel>(true);
    if (componentsInChildren == null)
      return;
    foreach (PerformanceLevel performanceLevel in componentsInChildren)
      performanceLevel.SetActiveByLevel(QualityManager.SceneLevel);
  }

  private void InitSuperTouchZone(Transform parent)
  {
    if ((Object) parent == (Object) null)
      return;
    SuperTouchZone component = parent.Find("CF2-Canvas/AdapterRoot/CF2-Panel/Look-Trackpad").GetComponent<SuperTouchZone>();
    if ((Object) component == (Object) null || !LuaCSharpBridgeUtil.LuaGetPlatformIsPC())
      return;
    component.maxFingers = 1;
  }

  protected virtual void ShowTextDamageManager()
  {
    if (this.TextDamageRoot != null)
      return;
    this.TextDamageRoot = EntityExtension.ShowParentEntity("UI/Prefab/BattleCanvas/TextDamageManager_SCREENSPACE", (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      UltimateTextDamageManager.GetInstance().Init();
      EntityExtension.SetEntityInstanceLocked(entity.Entity, true);
    }));
  }

  protected virtual void HideOnTextDamageManager()
  {
    if (this.TextDamageRoot == null)
      return;
    UltimateTextDamageManager.GetInstance().ExitProcedure();
    EntityExtension.SetEntityInstanceLocked(this.TextDamageRoot.Id, false);
    EntityExtension.HideCommonEntity(this.TextDamageRoot.Id);
  }

  public abstract Transform GetEnemyBarCanvas();

  public abstract Transform GetEnemy2DBarCanvas();

  public abstract Transform GetScreenEffectCanvas();

  public abstract Transform GetMiniMapCanvas();

  public abstract void BindFireButtonAsync(
    SkillIndex skillIndex,
    string skillInputName,
    AllSkillSht skillSht,
    SkillAbility skillAbility);

  public abstract void BindSkillButtonAsync(
    SkillIndex skillIndex,
    SkillIndex buttonSkillIndex,
    AllSkillSht skillSht,
    string skillInputName,
    bool isBtnActive,
    BeUnit beUnit,
    KeyCode mainKeyCode,
    KeyCode subKeyCode,
    CallBack<SkillButtonUIBase> callBack = null);

  protected void CreateDynamicSkillBtn(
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
    GameObject gameObject;
    if (!this.BtnMap.TryGetValue(buttonSkillIndex, out gameObject))
      return;
    CommonEntityData commonEntityData;
    if (this.DynamicSkillBtnMap.TryGetValue(buttonSkillIndex, out commonEntityData))
    {
      SkillButtonUIBase btnUI;
      if (this.TryGetSkillBtn(buttonSkillIndex, out btnUI))
      {
        if (skillSht.CostType == btnUI.CostType)
        {
          btnUI.gameObject.CustomActive(true);
          this.RecordChangeBtn(skillIndex, gameObject);
          this.BindSkillButtonRefresh(skillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack, btnUI);
        }
        else
        {
          btnUI.UnInit();
          EntityExtension.HideEntityWithLoading(commonEntityData.Id);
          this.CreateButton(gameObject, skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
        }
      }
      else
      {
        EntityExtension.HideEntityWithLoading(commonEntityData.Id);
        this.CreateButton(gameObject, skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
      }
    }
    else
      this.CreateButton(gameObject, skillIndex, buttonSkillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack);
  }

  private void CreateButton(
    GameObject parent,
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
    SkillCost costType = skillSht.CostType;
    int excelID;
    switch (costType)
    {
      case SkillCost.None:
        excelID = 61210959;
        break;
      case SkillCost.Energy:
        excelID = 61210960;
        break;
      default:
        excelID = 0;
        LogManager.LogError($"技能{skillSht.ID}动态加载按钮：未实现的cost类型{costType}");
        break;
    }
    if (excelID <= 0)
      return;
    CommonEntityData commonEntityData = EntityExtension.ShowCommonEntity(excelID, (TPSFramework.CreateBeObjectSuccessCallback) (btnGO =>
    {
      SkillButtonUIBase skillButtonUiBase = this.BindSkillButtonInit(btnGO, parent.transform);
      ButtonMask component = btnGO.GetComponent<ButtonMask>();
      if ((bool) (Object) component)
        component.SkillIndex = buttonSkillIndex;
      this.SetSkillBtn(buttonSkillIndex, skillButtonUiBase);
      this.AddBtn(buttonSkillIndex, parent);
      this.BindSkillButtonRefresh(skillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, callBack, skillButtonUiBase);
    }));
    this.DynamicSkillBtnMap[buttonSkillIndex] = commonEntityData;
  }

  protected virtual void InitCharacterSkillUI(Transform Parent)
  {
    this.BtnMap = new Dictionary<SkillIndex, GameObject>();
    Singleton<SkillUIManager>.instance.RemoveSkillActiveFlag();
    this.TouchPanel = Parent.transform.Find("CF2-Canvas/AdapterRoot/CF2-Panel");
  }

  protected virtual void InitAbilityBindBtn(Transform Parent)
  {
    Singleton<SkillUIManager>.instance.UpdateAbilityBindBtn();
  }

  protected virtual void InitInteractUI(Transform Parent)
  {
    Singleton<InteractButtonManager>.instance.InitParent();
  }

  protected virtual void InitCF2Component(Transform Parent)
  {
    this.raycaster = Parent.transform.Find("CF2-Canvas").GetComponent<GraphicRaycaster>();
  }

  public Transform GetPlayerCanvas()
  {
    if ((Object) this.PlayerCanvas != (Object) null)
      return this.PlayerCanvas;
    if (!(bool) (Object) this.LevelSetup)
      return (Transform) null;
    this.PlayerCanvas = this.LevelSetup.transform.Find("CanvasRoot/PlayerCanvas");
    this.PlayerCanvas.GetComponent<Canvas>().worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    return this.PlayerCanvas;
  }

  public Transform GetPlayerCanvasForMapGuide()
  {
    if ((Object) this.PlayerCanvasForMapGuide != (Object) null)
      return this.PlayerCanvasForMapGuide;
    if (!(bool) (Object) this.LevelSetup)
      return (Transform) null;
    this.PlayerCanvasForMapGuide = this.LevelSetup.transform.Find("CanvasRoot/CanvasForMapGuide");
    this.PlayerCanvasForMapGuide.transform.position = Vector3.zero;
    this.PlayerCanvasForMapGuide.GetComponent<Canvas>().worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    return this.PlayerCanvasForMapGuide;
  }

  private void InitSkillGroup(Transform Parent)
  {
    Transform transform = Parent.transform.Find("CF2-Canvas/AdapterRoot/CF2-Panel/SkillGroup/");
    if ((Object) transform == (Object) null)
      LogManager.LogError("【流程错误】 SkillBtnGroup丢失");
    else
      this.SkillBtnGroup = transform.gameObject;
  }

  private void FindAimFocus(Transform parent)
  {
    if (!((Object) parent != (Object) null))
      return;
    this.UIAimFocus = parent.GetComponentInChildren<AimFocus>();
  }

  private void FindAnimator(Transform parent)
  {
    if (!((Object) parent != (Object) null))
      return;
    this.windowAnimator = parent.GetComponent<Animator>();
  }

  protected bool PlatformCanShowSkillUI(SkillIndex index)
  {
    switch (index)
    {
      case SkillIndex.Skill_N:
        index = SkillIndex.Skill_Fixed_Fire;
        break;
      case SkillIndex.Move_Joystick:
        index = SkillIndex.Skill_Fixed_joy;
        break;
    }
    return Singleton<GameSettingManager>.instance.IsShowSkillIndex(index);
  }

  protected void AddBtn(SkillIndex skillIndex, GameObject gameObject)
  {
    bool isShow;
    if (Singleton<SkillUIManager>.instance.SkillBtnHasFlag(skillIndex, out isShow))
      this.SetPlatformSkillUI(gameObject, skillIndex, isShow);
    this.BtnMap[skillIndex] = gameObject;
  }

  protected void InitTouchJoystick()
  {
    this.MoveJoyStick = this.BtnMap[SkillIndex.Move_Joystick].GetComponentInChildren<TouchJoystick>();
  }

  protected void SetJoystickType(JoystickType type)
  {
    if ((Object) this.MoveJoyStick == (Object) null)
      return;
    if (type == JoystickType.Fixed)
    {
      this.MoveJoyStick.UseDynamicRegion = false;
    }
    else
    {
      if (type != JoystickType.Dynamic)
        return;
      this.MoveJoyStick.UseDynamicRegion = true;
    }
  }

  protected void ShowCanvasRoot(Transform Parent)
  {
    this.CanvasRoot = EntityExtension.ShowParentEntity(this.canvasRootPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      this.UICanvasRoot = entity.CachedTransform;
      bool flag = SkillActiveFlagEx.HasFlag();
      entity.CachedTransform.gameObject.UICustomActive(!flag);
      entity.CachedTransform.SetParent(Parent.transform);
      entity.CachedTransform.name = "CanvasRoot";
      Transform transform = entity.CachedTransform.Find("UIMapCanvas");
      if (transform != null)
        transform.gameObject.CustomActive(false);
      SkillUIBase.LoadCallBack onLoadCanvasRoot = this.OnLoadCanvasRoot;
      if (onLoadCanvasRoot == null)
        return;
      onLoadCanvasRoot(entity.transform);
    }));
  }

  protected void LoadCF2Canvas(Transform Parent)
  {
    this.m_OpsiveRoot = EntityExtension.ShowParentEntity(this.opsivePath, (TPSFramework.CreateBeObjectSuccessCallback) (opsive =>
    {
      this.OpsiveCanvas = opsive.CachedTransform;
      this.OpsiveCanvas.SetParent(Parent.transform);
      SkillUIBase.LoadCallBack onLoadCf2Canvas = this.OnLoadCF2Canvas;
      if (onLoadCf2Canvas != null)
        onLoadCf2Canvas(opsive.transform);
      if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || GameEntry.Lua.GetTeamMemberCount() <= 1)
        return;
      GlobalEvent.AddEvent("OnTeamChangeNodeEvent", new EventHandle(this.OnTeamChangeNodeEvent));
    }));
  }

  private void OnTeamChangeNodeEvent(object[] param)
  {
    if (GameEntry.Lua.GetTeamMemberCount() > 1)
      return;
    GlobalEvent.RemoveEvent(nameof (OnTeamChangeNodeEvent), new EventHandle(this.OnTeamChangeNodeEvent));
  }

  public void RecordChangeBtn(SkillIndex skillIndex, GameObject gameObject)
  {
    this.BtnMap[skillIndex] = gameObject;
  }

  public void HideSkillButton(SkillIndex skillIndex)
  {
    SkillButtonUIBase skillButtonUiBase;
    if (!this.SkillBtnMap.TryGetValue(skillIndex, out skillButtonUiBase))
      return;
    skillButtonUiBase.gameObject.CustomActive(false);
  }

  public bool TryGetSkillBtn(SkillIndex skillIndex, out SkillButtonUIBase btnUI)
  {
    return this.SkillBtnMap.TryGetValue(skillIndex, out btnUI);
  }

  protected SkillButtonUIBase BindSkillButtonInit(CommonEntityObject btnGO, Transform parent)
  {
    btnGO.CachedTransform.SetParent(parent);
    btnGO.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    btnGO.transform.localScale = Vector3.one;
    SkillButtonUIBase component = btnGO.gameObject.GetComponent<SkillButtonUIBase>();
    component.InitComponent();
    component.ReConnect();
    return component;
  }

  protected void SetSkillBtn(SkillIndex skillIndex, SkillButtonUIBase skillButtonUI)
  {
    this.SkillBtnMap[skillIndex] = skillButtonUI;
  }

  protected void BindSkillButtonRefresh(
    SkillIndex skillIndex,
    AllSkillSht skillSht,
    string skillInputName,
    bool isBtnActive,
    BeUnit beUnit,
    KeyCode mainKeyCode,
    KeyCode subKeyCode,
    CallBack<SkillButtonUIBase> callBack,
    SkillButtonUIBase btnUI)
  {
    SkillUIBase.RefreshButton(skillIndex, skillSht, skillInputName, isBtnActive, beUnit, mainKeyCode, subKeyCode, btnUI);
    btnUI.OnObjectCreate();
    if (callBack == null)
      return;
    callBack(btnUI);
  }

  private static void RefreshButton(
    SkillIndex skillIndex,
    AllSkillSht skillSht,
    string skillInputName,
    bool isBtnActive,
    BeUnit beUnit,
    KeyCode mainKeyCode,
    KeyCode subKeyCode,
    SkillButtonUIBase btnUI)
  {
    switch (skillIndex)
    {
      case SkillIndex.Skill_Team_QTE1:
      case SkillIndex.Skill_Team_QTE2:
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_T3:
      case SkillIndex.Skill_R3:
        btnUI.RefreshButton((BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit, skillSht, skillInputName, mainKeyCode, subKeyCode, isBtnActive, skillIndex);
        break;
      default:
        btnUI.RefreshButton(beUnit, skillSht, skillInputName, mainKeyCode, subKeyCode, isBtnActive, skillIndex);
        break;
    }
  }

  private void SetPlatformSkillUI(GameObject btnUI, SkillIndex skillIndex, bool beShow)
  {
    beShow = beShow && this.PlatformCanShowSkillUI(skillIndex);
    btnUI.UICustomActive(beShow);
  }

  public delegate void LoadCallBack(Transform entityObject);
}
