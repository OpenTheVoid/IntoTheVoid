// Decompiled with JetBrains decompiler
// Type: DoubleSliderTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Slider))]
public class DoubleSliderTool : MonoBehaviour
{
  [SerializeField]
  private Image fileImg;
  [SerializeField]
  private int perNumber;
  [SerializeField]
  private float timer;
  [SerializeField]
  private float delayTime;
  [SerializeField]
  private Ease ease;
  private Slider Slider;
  private float nowNumber;
  private Tweener tween;

  private void Start()
  {
    this.Slider = this.GetComponent<Slider>();
    this.fileImg.fillAmount = this.Slider.value;
    this.nowNumber = this.Slider.value;
    this.Slider.onValueChanged.AddListener(new UnityAction<float>(this.SliderChange));
  }

  private void SliderChange(float value)
  {
    double num = (double) Mathf.Abs(this.nowNumber - value) * 100.0;
    Tweener tween = this.tween;
    if (tween != null)
      TweenExtensions.Kill((Tween) tween, true);
    this.tween = (Tweener) null;
    double perNumber = (double) this.perNumber;
    if (num >= perNumber)
      this.tween = (Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(this.fileImg.DOFillAmount(value, this.timer), this.delayTime), this.ease));
    else
      this.fileImg.fillAmount = value;
    this.nowNumber = value;
  }

  private void OnDestroy()
  {
    this.Slider.onValueChanged.RemoveListener(new UnityAction<float>(this.SliderChange));
  }
}
