// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ProgressBar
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
public class ProgressBar : MonoBehaviour
{
  public Sprite icon;
  public float currentValue;
  public float minValue;
  public float maxValue = 100f;
  public float minValueLimit;
  public float maxValueLimit = 100f;
  public Image barImage;
  [SerializeField]
  private Image iconObject;
  [SerializeField]
  private Image altIconObject;
  [SerializeField]
  private TextMeshProUGUI textObject;
  [SerializeField]
  private TextMeshProUGUI altTextObject;
  public bool addPrefix;
  public bool addSuffix;
  [Range(0.0f, 5f)]
  public int decimals;
  public string prefix = "";
  public string suffix = "%";
  public ProgressBar.BarDirection barDirection;
  public ProgressBar.OnValueChanged onValueChanged;
  [HideInInspector]
  public Slider eventSource;

  private void Start()
  {
    this.Initialize();
    this.UpdateUI();
  }

  public void UpdateUI()
  {
    if ((UnityEngine.Object) this.barImage != (UnityEngine.Object) null)
      this.barImage.fillAmount = this.currentValue / this.maxValue;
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
        this.eventSource = this.gameObject.SafeAddComponent<Slider>();
      this.eventSource.transition = Selectable.Transition.None;
      this.eventSource.minValue = this.minValue;
      this.eventSource.maxValue = this.maxValue;
      this.eventSource.onValueChanged.AddListener(new UnityAction<float>(((UnityEvent<float>) this.onValueChanged).Invoke));
    }
    this.SetBarDirection();
  }

  private void SetBarDirection()
  {
    if (!((UnityEngine.Object) this.barImage != (UnityEngine.Object) null))
      return;
    this.barImage.type = Image.Type.Filled;
    if (this.barDirection == ProgressBar.BarDirection.Left)
    {
      this.barImage.fillMethod = Image.FillMethod.Horizontal;
      this.barImage.fillOrigin = 0;
    }
    else if (this.barDirection == ProgressBar.BarDirection.Right)
    {
      this.barImage.fillMethod = Image.FillMethod.Horizontal;
      this.barImage.fillOrigin = 1;
    }
    else if (this.barDirection == ProgressBar.BarDirection.Top)
    {
      this.barImage.fillMethod = Image.FillMethod.Vertical;
      this.barImage.fillOrigin = 1;
    }
    else
    {
      if (this.barDirection != ProgressBar.BarDirection.Bottom)
        return;
      this.barImage.fillMethod = Image.FillMethod.Vertical;
      this.barImage.fillOrigin = 0;
    }
  }

  private void OnDestroy() => this.ClearEvents();

  public void ClearEvents()
  {
    if (!((UnityEngine.Object) this.eventSource != (UnityEngine.Object) null))
      return;
    this.eventSource.onValueChanged.RemoveAllListeners();
  }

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
}
