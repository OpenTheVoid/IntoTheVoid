// Decompiled with JetBrains decompiler
// Type: TPS.UI.TimelinePlayUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using Opsive.Shared.Events;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class TimelinePlayUI : MonoBehaviour
{
  public bool canSkip = true;
  private Canvas _Canvas;
  private Button _ConfirmButton;
  private bool _isSkipped;
  private CanvasGroup _MaskCanvasGroup;
  private Sequence _sequence;
  private Button _ShowButton;
  private Button _SkipButton;

  private void Update()
  {
    if (!Input.GetKeyUp(KeyCode.Space) && !Input.GetKeyUp(KeyCode.Escape) || !(bool) (UnityEngine.Object) this._SkipButton || !this.canSkip)
      return;
    if (!this._SkipButton.gameObject.activeSelf)
      this.ClickShowButtonEvent();
    else
      this.ClickSkipButtonEvent();
  }

  private void OnEnable()
  {
    this.FindComponents();
    this.AddEvent();
    this.RegisterEvent();
    this.InitData();
    this.InitUIState();
  }

  private void InitData() => this._isSkipped = false;

  private void FindComponents()
  {
    this._ShowButton = this.transform.Find("root/ButtonGroup/ContinueButton")?.GetComponent<Button>();
    this._SkipButton = this.transform.Find("root/ButtonGroup/SkipButton")?.GetComponent<Button>();
    this._ConfirmButton = this.transform.Find("root/ButtonGroup/ConfirmBtn")?.GetComponent<Button>();
    this._MaskCanvasGroup = this.transform.Find("Mask")?.GetComponent<CanvasGroup>();
  }

  private void AddEvent()
  {
    if ((bool) (UnityEngine.Object) this._ShowButton)
      this._ShowButton.onClick.AddListener(new UnityAction(this.ClickShowButtonEvent));
    if (!(bool) (UnityEngine.Object) this._SkipButton)
      return;
    this._SkipButton.onClick.AddListener(new UnityAction(this.ClickSkipButtonEvent));
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("RoomSwitchFinished", new Action(this.OnRoomSwitchFinished));
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("RoomSwitchFinished", new Action(this.OnRoomSwitchFinished));
  }

  private void InitUIState()
  {
    if ((bool) (UnityEngine.Object) this._ShowButton)
      this._ShowButton.gameObject.CustomActive(this.canSkip);
    if ((bool) (UnityEngine.Object) this._SkipButton)
      this._SkipButton.gameObject.CustomActive(false);
    if ((bool) (UnityEngine.Object) this._ConfirmButton)
      this._ConfirmButton.gameObject.CustomActive(false);
    this.SetCanvas();
  }

  private void SetCanvas()
  {
    Canvas canvas = this.gameObject.SafeAddComponent<Canvas>();
    if ((UnityEngine.Object) canvas != (UnityEngine.Object) null)
    {
      canvas.renderMode = RenderMode.ScreenSpaceOverlay;
      canvas.sortingOrder = 102;
    }
    this.gameObject.SafeAddComponent<GraphicRaycaster>();
  }

  private void ClickShowButtonEvent()
  {
    if (this._isSkipped || !(bool) (UnityEngine.Object) this._SkipButton)
      return;
    this._SkipButton.gameObject.CustomActive(true);
  }

  private void ClickSkipButtonEvent()
  {
    if (this._isSkipped || (UnityEngine.Object) this._MaskCanvasGroup == (UnityEngine.Object) null)
      return;
    this._SkipButton.gameObject.CustomActive(false);
    this._MaskCanvasGroup.gameObject.CustomActive(true);
    this._isSkipped = true;
    this.ResetSequence();
    this._sequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    this.ExecuteSkipEvent(0);
    this.SetMaskFadeIn(this._sequence);
    this.SetMaskFadeOut(this._sequence);
    this.SetFadeEnd(this._sequence);
  }

  private void ResetSequence()
  {
    if (this._sequence != null && TweenExtensions.IsActive((Tween) this._sequence))
      TweenExtensions.Kill((Tween) this._sequence);
    this._sequence = (Sequence) null;
  }

  private void SetMaskFadeIn(Sequence sequence)
  {
    if (sequence == null)
      return;
    this.ExecuteSkipFadeInEvent();
    TweenSettingsExtensions.Append(this._sequence, (Tween) TweenSettingsExtensions.OnComplete<Tweener>(DOTween.To((DOSetter<float>) (v => this._MaskCanvasGroup.alpha = v), 0.0f, 1f, 0.5f), (TweenCallback) (() =>
    {
      this.ExecuteSkipEvent(1);
      this.ExecuteSkipFadeOutEvent();
    })));
  }

  private void SetMaskFadeOut(Sequence sequence)
  {
    if (sequence == null)
      return;
    TweenSettingsExtensions.Append(this._sequence, (Tween) TweenSettingsExtensions.OnComplete<Tweener>(DOTween.To((DOSetter<float>) (v => this._MaskCanvasGroup.alpha = v), 1f, 0.0f, 0.5f), (TweenCallback) (() => this.ExecuteSkipEvent(2))));
  }

  private void SetFadeEnd(Sequence sequence)
  {
    if (sequence == null)
      return;
    TweenSettingsExtensions.OnComplete<Sequence>(this._sequence, new TweenCallback(this.Exit));
    TweenExtensions.Play<Sequence>(this._sequence);
  }

  private void OnRoomSwitchFinished()
  {
    if (!(bool) (UnityEngine.Object) this._SkipButton)
      return;
    this._SkipButton.gameObject.CustomActive(true);
  }

  private void ExecuteSkipFadeInEvent() => Opsive.Shared.Events.EventHandler.ExecuteEvent("TimelineSkipFadeIn");

  private void ExecuteSkipFadeOutEvent() => Opsive.Shared.Events.EventHandler.ExecuteEvent("TimelineSkipFadeOut");

  private void ExecuteSkipEvent() => Opsive.Shared.Events.EventHandler.ExecuteEvent("TimelineSkip");

  private void ExecuteSkipEvent(int state)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("CameraMoveSkipEvent", state);
  }

  public void SetCanSkip(bool skip)
  {
    this.canSkip = skip;
    if (!(bool) (UnityEngine.Object) this._ShowButton)
      return;
    this._ShowButton.gameObject.CustomActive(skip);
  }

  private void Exit()
  {
    if ((bool) (UnityEngine.Object) this._MaskCanvasGroup)
    {
      this._MaskCanvasGroup.gameObject.CustomActive(false);
      this._MaskCanvasGroup.alpha = 0.0f;
    }
    this.UnregisterEvent();
    this.ExecuteSkipEvent();
    this.ResetSequence();
  }
}
