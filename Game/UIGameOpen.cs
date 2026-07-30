// Decompiled with JetBrains decompiler
// Type: UIGameOpen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using Opsive.Shared.Events;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class UIGameOpen : MonoBehaviour
{
  private CanvasGroup healthText;
  private CanvasGroup logo;
  private CoroutineHandle? timer;
  private CoroutineHandle? cycleTimer;
  private Button ClickBtn;
  private Text healthTips;
  private float totalTime = 2f;
  private float initialTime;
  private float minTime = 1f;

  private void Awake()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("HideGameOpenGroup", new Action(this.HideRoot));
    this.healthText = this.transform.Find("BlackBG/Text").GetComponent<CanvasGroup>();
    this.logo = this.transform.Find("BlackBG/logo").GetComponent<CanvasGroup>();
    this.healthTips = this.transform.Find("BlackBG/Text").GetComponent<Text>();
    this.ClickBtn = this.transform.Find("BlackBG").GetComponent<Button>();
    this.healthText.alpha = 0.0f;
    this.logo.alpha = 1f;
    this.initialTime = 0.0f;
    this.ClickBtn.interactable = Application.isEditor;
    this.ClickBtn.onClick.AddListener(new UnityAction(this.ClickButtonEvent));
  }

  public void RefreshUI(string str)
  {
    this.healthTips.text = str;
    this.cycleTimer = new CoroutineHandle?(Timing.CallPeriodically(1f, 0.0f, (Action) (() => ++this.initialTime)));
    TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(this.logo.DOFade(0.0f, 1f), (TweenCallback) (() => this.healthText.DOFade(1f, 1f)));
  }

  private void ClickButtonEvent()
  {
    if (!Application.isEditor || !Application.isPlaying)
      return;
    this.gameObject.CustomActive(false);
    this.ClearTimer();
    GlobalEvent.DispatchEvent("UIGameOpenClose");
  }

  public void HideRoot()
  {
    this.cycleTimer = new CoroutineHandle?();
    this.timer = new CoroutineHandle?(Timing.CallDelayed(Mathf.Clamp(this.totalTime - this.initialTime, this.minTime, this.totalTime), (Action) (() =>
    {
      TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(this.healthText.DOFade(0.0f, 1f), (TweenCallback) (() =>
      {
        GlobalEvent.DispatchEvent("UIGameOpenClose");
        UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
      }));
      this.timer = new CoroutineHandle?();
    })));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("HideGameOpenGroup", new Action(this.HideRoot));
    this.ClearTimer();
  }

  private void ClearTimer()
  {
    ShortcutExtensions.DOKill((Component) this.logo);
    ShortcutExtensions.DOKill((Component) this.healthText);
    this.timer = new CoroutineHandle?();
    this.cycleTimer = new CoroutineHandle?();
  }
}
