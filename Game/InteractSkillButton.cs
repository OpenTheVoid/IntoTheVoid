// Decompiled with JetBrains decompiler
// Type: InteractSkillButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (DynamicTouchControl))]
public class InteractSkillButton : MonoBehaviour
{
  private RectTransform _rect;
  private Animator _animator;
  private TMP_Text _text;
  private Transform _btnHintTextTrans;
  private TMP_Text _btnHintText;
  private Image _sprite;
  private CoroutineHandle delayTimer;
  private const float InteractTime = 0.21f;
  private Tween moveTween;
  private int oldIndex;
  private int spriteID;
  private bool hasText;

  public int Index { get; set; }

  public int SelectIndex { get; set; }

  private void Awake()
  {
    this.transform.GetComponent<DynamicTouchControl>().StartTouchAction = new Action(this.OnClickButton);
    this._rect = this.GetComponent<RectTransform>();
    this._animator = this.GetComponent<Animator>();
    this._text = this.transform.Find("InteractText").GetComponent<TMP_Text>();
    this._btnHintTextTrans = this.transform.Find("KeyboardMap/bg");
    this._btnHintText = this.transform.Find("KeyboardMap/bg/Text").GetComponent<TMP_Text>();
    this._sprite = this.transform.Find("Use-Button-Sprite").GetComponent<Image>();
    this.UpdateBindBtn();
    this._btnHintTextTrans.gameObject.CustomActive(false);
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    this._animator = (Animator) null;
    this._sprite.ReleaseImgSprite();
    Timing.KillCoroutines(this.delayTimer);
    if (this.moveTween != null && TweenExtensions.IsActive(this.moveTween))
      TweenExtensions.Kill(this.moveTween);
    this.moveTween = (Tween) null;
  }

  public void UpdatePosition(bool force = false)
  {
    if (force)
    {
      if (this.moveTween != null && TweenExtensions.IsActive(this.moveTween))
        TweenExtensions.Kill(this.moveTween);
      this.moveTween = (Tween) null;
      this._rect.anchoredPosition = new Vector2(0.0f, (float) (-95 * this.Index));
    }
    else
    {
      if (this.oldIndex == this.Index)
        return;
      this.oldIndex = this.Index;
      if (this.moveTween != null && TweenExtensions.IsActive(this.moveTween))
        TweenExtensions.Kill(this.moveTween);
      this.moveTween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector2, Vector2, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTween.To((DOGetter<Vector2>) (() => this._rect.anchoredPosition), (DOSetter<Vector2>) (pos => this._rect.anchoredPosition = pos), new Vector2(0.0f, (float) (-95 * this.Index)), 0.21f), Ease.Linear), false);
    }
  }

  public void UIShowHide(bool uiShow, bool force = false)
  {
    if ((UnityEngine.Object) this == (UnityEngine.Object) null || (UnityEngine.Object) this.gameObject == (UnityEngine.Object) null)
      return;
    if ((bool) (UnityEngine.Object) this._animator && !force)
    {
      Timing.KillCoroutines(this.delayTimer);
      if (uiShow)
      {
        this.gameObject.CustomActive(true);
        this._animator.SetBool(SkillButtonConfig.UseBtnCanUse, true);
        Singleton<AudioManager>.instance.PlayVoice(61250447);
      }
      else
      {
        this._animator.SetBool(SkillButtonConfig.UseBtnCanUse, false);
        this.delayTimer = Timing.CallDelayed(1f, (Action) (() => this.gameObject.CustomActive(false)));
      }
    }
    else
      this.gameObject.CustomActive(uiShow);
  }

  public void SetText(string text)
  {
    if (this._text.text == text)
      return;
    this._text.text = text;
  }

  public void SetSprite(int resID)
  {
    if ((UnityEngine.Object) this._sprite == (UnityEngine.Object) null || this.spriteID == resID)
      return;
    this._sprite.CustomActive(resID != 0);
    if (resID == 0)
      return;
    this._sprite.SetSprite(resID);
    this.spriteID = resID;
  }

  public void DoInteract()
  {
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.SetTrigger(SkillButtonConfig.UseBtnClick);
    this.OnClickButton();
  }

  private void OnClickButton()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("ShiftInteractIndex", this.Index, this.SelectIndex);
  }

  private void UpdateBindBtn()
  {
    if (Singleton<GameSettingManager>.instance == null || (UnityEngine.Object) Singleton<GameSettingManager>.instance.keyboardData == (UnityEngine.Object) null)
    {
      LogManager.LogError("GameSettingManager未初始化成功");
    }
    else
    {
      GameSettingKeyboard.KeyboardSetData data;
      if (!Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Interact, out data))
        return;
      string content = ButtonMask.GetContent(SkillConfig.GetKeyboardMap(data.key1));
      this.hasText = content.Length != 0;
      if (!(bool) (UnityEngine.Object) this._btnHintText || !(this._btnHintText.text != content))
        return;
      this._btnHintText.text = content;
    }
  }

  private void ShowHideHint(bool isShow)
  {
    if (!(bool) (UnityEngine.Object) this._btnHintTextTrans)
      return;
    this._btnHintTextTrans.gameObject.CustomActive(this.hasText & isShow);
  }

  public void Select()
  {
    this.ShowHideHint(true);
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.SetBool(SkillButtonConfig.UseBtnSelect, true);
  }

  public void Cancel()
  {
    this.ShowHideHint(false);
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.SetBool(SkillButtonConfig.UseBtnSelect, false);
  }

  public void MouseEnter()
  {
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.SetBool(SkillButtonConfig.UseBtnMouse, true);
    Singleton<AudioManager>.instance.PlayVoice(61250448);
  }

  public void MouseExit()
  {
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.SetBool(SkillButtonConfig.UseBtnMouse, false);
  }
}
