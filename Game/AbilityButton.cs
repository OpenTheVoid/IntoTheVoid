// Decompiled with JetBrains decompiler
// Type: AbilityButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using ControlFreak2.Internal;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (DynamicTouchControl))]
public class AbilityButton : MonoBehaviour
{
  public SkillConfig.CustomKeyboardType CustomKeyboardType;
  private Transform _btnHintTextTrans;
  private TMP_Text _btnHintText;
  private Image _sliderImg;

  private void Awake()
  {
    this._btnHintTextTrans = this.transform.Find("KeyboardMap/bg");
    this._btnHintText = this.transform.Find("KeyboardMap/bg/Text").GetComponent<TMP_Text>();
    this._btnHintTextTrans.gameObject.CustomActive(false);
    this.UpdateBindBtn();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    this.ChangeSliderBtn();
  }

  private void ChangeSliderBtn()
  {
    if (this.CustomKeyboardType != SkillConfig.CustomKeyboardType.Slider)
      return;
    if ((UnityEngine.Object) this._sliderImg == (UnityEngine.Object) null)
    {
      TouchButtonSpriteAnimator componentInChildren = this.transform.GetComponentInChildren<TouchButtonSpriteAnimator>();
      if ((bool) (UnityEngine.Object) componentInChildren.sourceControl)
        componentInChildren.sourceControl.AddAnimator((TouchControlAnimatorBase) componentInChildren);
      this._sliderImg = componentInChildren.GetComponent<Image>();
    }
    if (!(bool) (UnityEngine.Object) this._sliderImg || this._sliderImg.enabled)
      return;
    this._sliderImg.enabled = true;
    this._sliderImg.color = new Color(this._sliderImg.color.r, this._sliderImg.color.g, this._sliderImg.color.b, 1f);
  }

  private void Update() => this.ChangeSliderBtn();

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
  }

  private void UpdateBindBtn()
  {
    GameSettingKeyboard.KeyboardSetData data;
    if (Singleton<GameSettingManager>.instance == null || (UnityEngine.Object) Singleton<GameSettingManager>.instance.keyboardData == (UnityEngine.Object) null || !Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(this.CustomKeyboardType, out data))
      return;
    string content = ButtonMask.GetContent(SkillConfig.GetKeyboardMap(data.key1));
    this._btnHintTextTrans.gameObject.CustomActive(content.Length != 0);
    if (!(bool) (UnityEngine.Object) this._btnHintText || !(this._btnHintText.text != content))
      return;
    this._btnHintText.text = content;
  }
}
