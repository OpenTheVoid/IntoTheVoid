// Decompiled with JetBrains decompiler
// Type: SPInteractButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SPInteractButton : MonoBehaviour
{
  private Button _button;
  private Animator _animator;
  private GameObject _lack;
  private TMP_Text _btnHintText;
  private Transform _btnHintTextTrans;
  private CoroutineHandle delayTimer;
  private KeyCode keyCode;
  private bool hasText;

  public void Awake()
  {
    this._button = this.transform.Find("Button1").GetComponent<Button>();
    this._animator = this.transform.GetComponent<Animator>();
    this._lack = this.transform.Find("Button1/LackBG")?.gameObject;
    this._btnHintText = this.transform.Find("Button1/KeyboardMap/bg/Text").GetComponent<TMP_Text>();
    this._btnHintTextTrans = this.transform.Find("Button1/KeyboardMap/bg");
    if ((bool) (UnityEngine.Object) this._btnHintTextTrans)
      this._btnHintTextTrans.gameObject.CustomActive(false);
    this.UpdateBindBtn();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
  }

  private void OnDestroy()
  {
    this._animator = (Animator) null;
    Timing.KillCoroutines(this.delayTimer);
    this._button.onClick.RemoveAllListeners();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
  }

  private void Update()
  {
    if (!Input.GetKeyDown(this.keyCode))
      return;
    this._button.onClick?.Invoke();
  }

  public void AddOnClick(Action action)
  {
    this._button.onClick.AddListener((UnityAction) (() =>
    {
      this.DoInteract();
      Action action1 = action;
      if (action1 == null)
        return;
      action1();
    }));
  }

  public void RemoveOnClick() => this._button.onClick.RemoveAllListeners();

  public void UIShowHide(bool uiShow)
  {
    if ((UnityEngine.Object) this == (UnityEngine.Object) null || (UnityEngine.Object) this.gameObject == (UnityEngine.Object) null)
      return;
    if ((bool) (UnityEngine.Object) this._btnHintTextTrans)
      this._btnHintTextTrans.gameObject.CustomActive(this.hasText & uiShow);
    if ((bool) (UnityEngine.Object) this._animator)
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

  private void DoInteract()
  {
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.SetTrigger(SkillButtonConfig.UseBtnClick);
  }

  public void DoLack()
  {
    if (!(bool) (UnityEngine.Object) this._animator)
      return;
    this._animator.SetTrigger(SkillButtonConfig.Lack);
  }

  public void SetLack(bool active)
  {
    if (!(bool) (UnityEngine.Object) this._lack)
      return;
    this._lack.CustomActive(active);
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
      this.keyCode = data.key1;
      string content = ButtonMask.GetContent(SkillConfig.GetKeyboardMap(this.keyCode));
      this.hasText = content.Length != 0;
      if (!(bool) (UnityEngine.Object) this._btnHintText || !(this._btnHintText.text != content))
        return;
      this._btnHintText.text = content;
    }
  }
}
