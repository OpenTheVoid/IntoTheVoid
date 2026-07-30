// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.GuideManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPS.UI;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

[LuaCallCSharp(GenFlag.No)]
public class GuideManager : Singleton<GuideManager>
{
  private GuidanceMaskUI _maskUI;
  private ShadowWaySht currentShadowWaySht;
  private RectTransform currentTarget;
  private bool isLoading;

  public GuideHandle guideHandle { get; private set; }

  public override void Init()
  {
    base.Init();
    this.guideHandle = new GuideHandle();
    GlobalEvent.AddEvent("RefreshGuideItem", new EventHandle(this.CheckDynamicItem));
  }

  public override void UnInit()
  {
    base.UnInit();
    GlobalEvent.RemoveEvent("RefreshGuideItem", new EventHandle(this.CheckDynamicItem));
  }

  public void EnterMask(ShadowWaySht _shadowWaySht)
  {
    if (_shadowWaySht == null)
      return;
    this.currentShadowWaySht = _shadowWaySht;
    if (this.currentShadowWaySht.GetShadowWayType == GetShadowWayType.PDABtn)
    {
      if (!LuaCSharpBridgeUtil.UsePcWindowAsset(LuaWindowConfig.PadWindow))
      {
        GameObject guideTarget = GameEntry.Lua.GetGuideTarget($"GetPDAButton,{int.Parse(this.currentShadowWaySht.GetDynamicBtn[0])}", string.Empty);
        if ((UnityEngine.Object) guideTarget == (UnityEngine.Object) null)
        {
          LogManager.LogError("[引导系统], 获取PDAButton错误>>>>>>>>>>>>>>>>>>>>>");
          return;
        }
        this.EnterMask(guideTarget.GetComponent<RectTransform>());
        return;
      }
    }
    else if (GuideHandle.CheckDynamicTarget(this.currentShadowWaySht))
      return;
    Transform maskRoot = this.GetMaskRoot();
    if ((UnityEngine.Object) maskRoot == (UnityEngine.Object) null)
      LogManager.LogError($"[引导系统],未找到目标UI:{this.currentShadowWaySht.EffectPrefab[0]}>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
    else
      this.EnterMask(GuideHandle.GetMaskTarget(maskRoot.transform, this.currentShadowWaySht));
  }

  public void FixGuideTarget(GameObject target) => this.guideHandle?.FixGuideTarget(target);

  public void EnterMask(RectTransform target)
  {
    if ((UnityEngine.Object) target == (UnityEngine.Object) null || (UnityEngine.Object) this.currentTarget == (UnityEngine.Object) target)
      return;
    this.currentTarget = target;
    if (this.currentShadowWaySht.ShadowEffect == ShadowEffect.AlwaysLight)
      GuideAlwaysLightMask.ShowGuideMsk(this.currentTarget, this.currentShadowWaySht);
    else
      this.InternalEnterMask();
  }

  private void CheckDynamicItem(params object[] param)
  {
    if ((long) GuideHandle.currentMaskItemID != (long) param[1] || (UnityEngine.Object) this.currentTarget == (UnityEngine.Object) ((GameObject) param[0]).GetComponent<RectTransform>())
      return;
    this.InternalEnterMask();
  }

  private Transform GetMaskRoot()
  {
    switch (this.currentShadowWaySht.EffectPrefab[0])
    {
      case "CanvasRoot":
        return Singleton<SkillUIManager>.instance.GetCanvasRoot();
      case "CF2-Opsive-UCC-Rig":
        return Singleton<SkillUIManager>.instance.GetCF2Opsive();
      default:
        Transform ui;
        return this.CheckTargetUI(this.currentShadowWaySht.EffectPrefab[0], out ui) ? ui : (Transform) null;
    }
  }

  private bool CheckTargetUI(string uiName, out Transform ui)
  {
    ui = (Transform) null;
    int winID;
    if (!LuaWindowConfig.GetWindowIDByName(uiName, out winID))
    {
      LogManager.LogError("[引导系统] Dont Find Window By Name Is=" + uiName);
      return false;
    }
    ui = GameEntry.Lua.GetWindowByID(winID);
    if ((bool) (UnityEngine.Object) ui)
      return true;
    LogManager.LogError($"[引导系统],未获取到需要被引导的界面:{uiName}>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
    return false;
  }

  private void InternalEnterMask()
  {
    if (this.isLoading)
      return;
    this.SetShowDialogueWindow(61279015, new Action(this.OnInternalEnterMask));
  }

  private void OnInternalEnterMask()
  {
    if (!(bool) (UnityEngine.Object) this.currentTarget)
      return;
    this._maskUI.EnterMask(this.currentShadowWaySht, this.currentTarget);
  }

  public void ExitMask(Action _ExitCallBack = null)
  {
    GuideHandle.Clear();
    this.currentTarget = (RectTransform) null;
    if (!(bool) (UnityEngine.Object) this._maskUI)
      return;
    this._maskUI.ExitMaskUI(_ExitCallBack);
  }

  private void SetShowDialogueWindow(int resID, Action OnLoadCB)
  {
    if ((bool) (UnityEngine.Object) this._maskUI)
    {
      OnLoadCB();
    }
    else
    {
      string resFullPath = AssetPathUtility.GetResFullPath(resID);
      this.isLoading = true;
      int num = (int) Singleton<UIResManager>.instance.LoadAssets(resFullPath, (Action<uint, GameObject>) ((serID, obj) =>
      {
        this.isLoading = false;
        this._maskUI = obj.GetComponent<GuidanceMaskUI>();
        if (!(bool) (UnityEngine.Object) this._maskUI)
        {
          LogManager.LogError($"[引导系统]  objName={obj.name} 没有挂载配置GuidanceMaskUI");
          Singleton<UIResManager>.instance.ReleaseAsset(serID);
        }
        else
        {
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) obj);
          Canvas component = obj.GetComponent<Canvas>();
          component.gameObject.layer = LayerMask.NameToLayer("UI");
          component.renderMode = RenderMode.ScreenSpaceCamera;
          component.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
          component.sortingOrder = 550;
          OnLoadCB();
        }
      }), (GameObject) null, false);
    }
  }
}
