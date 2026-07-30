// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.OnlyClickMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using Michsky.UI.Hex;
using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

internal class OnlyClickMask : CommonMask
{
  private Button maskMapButton { get; }

  public OnlyClickMask(GameObject root)
    : base(root)
  {
    this._Finger = root.transform.Find("ClickPlace").GetComponent<RectTransform>();
    this.maskMapButton = root.transform.Find("ClickPlace/MaskMapButton").GetComponent<Button>();
    this.AddEvent();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    GlobalEvent.AddEvent("GuideMaskShortcutClick", new EventHandle(this.InputShortCut));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    GlobalEvent.RemoveEvent("GuideMaskShortcutClick", new EventHandle(this.InputShortCut));
  }

  private void AddEvent()
  {
    this.maskMapButton.onClick.AddListener(new UnityAction(this.ClickMaskButtonEvent));
  }

  private void InputShortCut(object[] args) => this.ForceClick();

  protected override void ForceClick() => this.ClickMaskButtonEvent();

  private void ClickMaskButtonEvent()
  {
    Action _ExitCallBack = (Action) null;
    PanelButton component1;
    if (this.currentMaskTarget.TryGetComponent<PanelButton>(out component1))
    {
      _ExitCallBack = new Action(component1.InvokeOnClick);
    }
    else
    {
      ButtonManager component2;
      if (this.currentMaskTarget.TryGetComponent<ButtonManager>(out component2))
      {
        _ExitCallBack = new Action(component2.InvokeOnClick);
      }
      else
      {
        UICustomButton component3;
        if (this.currentMaskTarget.TryGetComponent<UICustomButton>(out component3))
        {
          _ExitCallBack = new Action(component3.InvokeOnClick);
        }
        else
        {
          Button button;
          if (this.currentMaskTarget.TryGetComponent<Button>(out button))
          {
            _ExitCallBack = (Action) (() => button.onClick?.Invoke());
          }
          else
          {
            Toggle toggleSwitch;
            if (this.currentMaskTarget.TryGetComponent<Toggle>(out toggleSwitch))
              _ExitCallBack = (Action) (() => toggleSwitch.isOn = true);
            else
              LogManager.LogError($"[引导系统], 你要透传的  按钮:{this.currentMaskTarget}, shadowWayShtID:{this._shadowWaySht.ID} 既不是按钮也不是toggle>>>>>>>>>>>>>>>>>>>");
          }
        }
      }
    }
    Singleton<GuideManager>.instance.ExitMask(_ExitCallBack);
  }
}
