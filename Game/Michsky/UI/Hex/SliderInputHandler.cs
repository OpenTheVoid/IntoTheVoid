// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SliderInputHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class SliderInputHandler : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Slider sliderObject;
  [SerializeField]
  private GameObject indicator;
  [Header("Settings")]
  [Range(0.1f, 50f)]
  public float valueMultiplier = 1f;
  [SerializeField]
  [Range(0.01f, 1f)]
  private float deadzone = 0.1f;
  [SerializeField]
  private bool optimizeUpdates = true;
  public bool requireSelecting = true;
  [SerializeField]
  private bool reversePosition;
  [SerializeField]
  private bool divideByMaxValue;
  private float divideValue = 1000f;

  private void OnEnable()
  {
    if ((Object) ControllerManager.instance == (Object) null || (Object) this.sliderObject == (Object) null)
      Object.Destroy((Object) this);
    if ((Object) this.indicator == (Object) null)
    {
      this.indicator = new GameObject();
      this.indicator.name = "[Generated Indicator]";
      this.indicator.transform.SetParent(this.transform);
    }
    this.indicator.SetActive(false);
    if (!this.divideByMaxValue)
      return;
    this.divideValue = this.sliderObject.maxValue;
  }

  private void Update()
  {
    if (Gamepad.current == null || (Object) ControllerManager.instance == (Object) null)
      this.indicator.SetActive(false);
    else if (this.requireSelecting && (Object) EventSystem.current.currentSelectedGameObject != (Object) this.gameObject)
      this.indicator.SetActive(false);
    else if (this.optimizeUpdates && (Object) ControllerManager.instance != (Object) null && !ControllerManager.instance.gamepadEnabled)
    {
      this.indicator.SetActive(false);
    }
    else
    {
      this.indicator.SetActive(true);
      if (this.reversePosition && (double) ControllerManager.instance.hAxis >= (double) this.deadzone)
        this.sliderObject.value -= this.valueMultiplier / this.divideValue * ControllerManager.instance.hAxis;
      else if (!this.reversePosition && (double) ControllerManager.instance.hAxis >= (double) this.deadzone)
        this.sliderObject.value += this.valueMultiplier / this.divideValue * ControllerManager.instance.hAxis;
      else if (this.reversePosition && (double) ControllerManager.instance.hAxis <= -(double) this.deadzone)
      {
        this.sliderObject.value += this.valueMultiplier / this.divideValue * Mathf.Abs(ControllerManager.instance.hAxis);
      }
      else
      {
        if (this.reversePosition || (double) ControllerManager.instance.hAxis > -(double) this.deadzone)
          return;
        this.sliderObject.value -= this.valueMultiplier / this.divideValue * Mathf.Abs(ControllerManager.instance.hAxis);
      }
    }
  }
}
