// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.TimerBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
public class TimerBar : MonoBehaviour
{
  public Sprite icon;
  public float currentValue;
  public float timerValue = 60f;
  public float timeMultiplier = 1f;
  public Image barImage;
  [SerializeField]
  private Image iconObject;
  [SerializeField]
  private Image altIconObject;
  [SerializeField]
  private TextMeshProUGUI textObject;
  [SerializeField]
  private TextMeshProUGUI altTextObject;
  public bool canPlay = true;
  public bool addPrefix;
  public bool addSuffix;
  [Range(0.0f, 5f)]
  public int decimals;
  public string prefix = "";
  public string suffix = "";
  public TimerBar.BarDirection barDirection;
  public TimerBar.TimeMode timeMode = TimerBar.TimeMode.UnscaledDeltaTime;
  public TimerBar.OnValueChanged onValueChanged;
  [HideInInspector]
  public Slider eventSource;

  private void Start()
  {
    this.Initialize();
    this.UpdateUI();
  }

  private void Update()
  {
    if (Application.isPlaying && !this.canPlay)
      return;
    if (Application.isPlaying && this.canPlay)
    {
      if ((double) this.currentValue > 0.0 && this.timeMode == TimerBar.TimeMode.UnscaledDeltaTime)
        this.currentValue -= Time.unscaledDeltaTime * this.timeMultiplier;
      else if ((double) this.currentValue > 0.0 && this.timeMode == TimerBar.TimeMode.DeltaTime)
        this.currentValue -= Time.deltaTime * this.timeMultiplier;
      else
        this.currentValue = 0.0f;
    }
    this.UpdateUI();
    this.SetBarDirection();
  }

  public void UpdateUI()
  {
    if ((UnityEngine.Object) this.barImage != (UnityEngine.Object) null)
      this.barImage.fillAmount = this.currentValue / this.timerValue;
    if ((UnityEngine.Object) this.iconObject != (UnityEngine.Object) null)
      this.iconObject.sprite = this.icon;
    if ((UnityEngine.Object) this.altIconObject != (UnityEngine.Object) null)
      this.altIconObject.sprite = this.icon;
    if ((UnityEngine.Object) this.textObject != (UnityEngine.Object) null)
      this.UpdateText(this.textObject);
    if ((UnityEngine.Object) this.altTextObject != (UnityEngine.Object) null)
      this.UpdateText(this.altTextObject);
    if (!((UnityEngine.Object) this.eventSource != (UnityEngine.Object) null))
      return;
    this.eventSource.value = this.currentValue;
  }

  private void UpdateText(TextMeshProUGUI txt)
  {
    if (this.addSuffix)
      txt.text = this.currentValue.ToString("F" + this.decimals.ToString()) + this.suffix;
    else
      txt.text = this.currentValue.ToString("F" + this.decimals.ToString());
    if (!this.addPrefix)
      return;
    txt.text = this.prefix + txt.text;
  }

  public void Initialize()
  {
    if (Application.isPlaying && this.onValueChanged.GetPersistentEventCount() != 0)
    {
      if ((UnityEngine.Object) this.eventSource == (UnityEngine.Object) null)
        this.eventSource = this.gameObject.AddComponent(typeof (Slider)) as Slider;
      this.eventSource.transition = Selectable.Transition.None;
      this.eventSource.minValue = 0.0f;
      this.eventSource.maxValue = this.timerValue;
      this.eventSource.onValueChanged.AddListener(new UnityAction<float>(((UnityEvent<float>) this.onValueChanged).Invoke));
    }
    this.SetBarDirection();
  }

  public void Play(bool value) => this.canPlay = value;

  public void SetTimer(float value) => this.currentValue = value;

  private void SetBarDirection()
  {
    if (!((UnityEngine.Object) this.barImage != (UnityEngine.Object) null))
      return;
    this.barImage.type = Image.Type.Filled;
    if (this.barDirection == TimerBar.BarDirection.Left)
    {
      this.barImage.fillMethod = Image.FillMethod.Horizontal;
      this.barImage.fillOrigin = 0;
    }
    else if (this.barDirection == TimerBar.BarDirection.Right)
    {
      this.barImage.fillMethod = Image.FillMethod.Horizontal;
      this.barImage.fillOrigin = 1;
    }
    else if (this.barDirection == TimerBar.BarDirection.Top)
    {
      this.barImage.fillMethod = Image.FillMethod.Vertical;
      this.barImage.fillOrigin = 1;
    }
    else
    {
      if (this.barDirection != TimerBar.BarDirection.Bottom)
        return;
      this.barImage.fillMethod = Image.FillMethod.Vertical;
      this.barImage.fillOrigin = 0;
    }
  }

  public void ClearEvents() => this.eventSource.onValueChanged.RemoveAllListeners();

  public void SetValue(float newValue)
  {
    this.currentValue = newValue;
    this.UpdateUI();
  }

  [Serializable]
  public class OnValueChanged : UnityEvent<float>
  {
  }

  public enum BarDirection
  {
    Left,
    Right,
    Top,
    Bottom,
  }

  public enum TimeMode
  {
    DeltaTime,
    UnscaledDeltaTime,
  }
}
