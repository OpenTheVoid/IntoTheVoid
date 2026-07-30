// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SliderInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (TMP_InputField))]
public class SliderInput : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private SliderManager sliderManager;
  [SerializeField]
  private TMP_InputField inputField;
  [Header("Settings")]
  [SerializeField]
  private bool multiplyValue;
  [Range(1f, 10f)]
  public int maxChar = 5;
  [Range(0.0f, 4f)]
  public int decimals = 1;
  [Header("Events")]
  public UnityEvent onSubmit;

  private void Awake()
  {
    if ((Object) this.sliderManager == (Object) null)
    {
      Debug.LogWarning((object) "'Slider Manager' is missing!");
    }
    else
    {
      if ((Object) this.inputField == (Object) null)
        this.inputField = this.GetComponent<TMP_InputField>();
      if (this.sliderManager.mainSlider.wholeNumbers)
        this.inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
      else if (this.sliderManager.mainSlider.wholeNumbers)
      {
        this.inputField.contentType = TMP_InputField.ContentType.DecimalNumber;
        this.decimals = 0;
      }
      this.inputField.characterLimit = this.maxChar;
      this.inputField.selectionColor = new Color(this.inputField.textComponent.color.r, this.inputField.textComponent.color.g, this.inputField.textComponent.color.b, this.inputField.selectionColor.a);
      this.inputField.onDeselect.AddListener((UnityAction<string>) (_param1 => this.SetText(this.sliderManager.mainSlider.value)));
      this.onSubmit.AddListener(new UnityAction(this.SetValue));
      this.sliderManager.mainSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetText));
      this.sliderManager.mainSlider.onValueChanged.Invoke(this.sliderManager.mainSlider.value);
    }
  }

  private void Update()
  {
    if (string.IsNullOrEmpty(this.inputField.text) || (Object) EventSystem.current.currentSelectedGameObject != (Object) this.inputField.gameObject || !Keyboard.current.enterKey.wasPressedThisFrame)
      return;
    this.onSubmit.Invoke();
  }

  private void SetText(float value)
  {
    if (this.multiplyValue)
      value *= 100f;
    if (this.decimals == 0)
      this.inputField.text = value.ToString("F0");
    else if (this.decimals == 1)
      this.inputField.text = value.ToString("F1");
    else if (this.decimals == 2)
      this.inputField.text = value.ToString("F2");
    else if (this.decimals == 3)
    {
      this.inputField.text = value.ToString("F3");
    }
    else
    {
      if (this.decimals != 4)
        return;
      this.inputField.text = value.ToString("F4");
    }
  }

  private void SetValue()
  {
    this.sliderManager.mainSlider.value = !this.sliderManager.mainSlider.wholeNumbers ? (!this.multiplyValue ? float.Parse(this.inputField.text) : float.Parse(this.inputField.text) / 100f) : (float) int.Parse(this.inputField.text);
    if (!this.multiplyValue && (double) float.Parse(this.inputField.text) > (double) this.sliderManager.mainSlider.maxValue)
    {
      this.sliderManager.mainSlider.value = this.sliderManager.mainSlider.maxValue;
    }
    else
    {
      if (!this.multiplyValue || (double) float.Parse(this.inputField.text) / 100.0 <= (double) this.sliderManager.mainSlider.maxValue)
        return;
      this.sliderManager.mainSlider.value = this.sliderManager.mainSlider.maxValue;
    }
  }
}
