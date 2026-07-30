// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ScrollbarInputHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Scrollbar))]
public class ScrollbarInputHandler : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Scrollbar scrollbarObject;
  [SerializeField]
  private GameObject indicator;
  [Header("Settings")]
  [SerializeField]
  private ScrollbarInputHandler.ScrollbarDirection direction = ScrollbarInputHandler.ScrollbarDirection.Vertical;
  [Range(0.1f, 50f)]
  public float scrollSpeed = 3f;
  [SerializeField]
  [Range(0.01f, 1f)]
  private float deadzone = 0.1f;
  [SerializeField]
  private bool optimizeUpdates = true;
  public bool allowInputs = true;
  [SerializeField]
  private bool reversePosition;
  private float divideValue = 1000f;

  private void OnEnable()
  {
    if ((Object) this.scrollbarObject == (Object) null)
      this.scrollbarObject = this.gameObject.GetComponent<Scrollbar>();
    if ((Object) ControllerManager.instance == (Object) null)
      Object.Destroy((Object) this);
    if ((Object) this.indicator == (Object) null)
    {
      this.indicator = new GameObject();
      this.indicator.name = "[Generated Indicator]";
      this.indicator.transform.SetParent(this.transform);
    }
    this.indicator.SetActive(false);
  }

  private void Update()
  {
    if (Gamepad.current == null || (Object) ControllerManager.instance == (Object) null || !this.allowInputs)
      this.indicator.SetActive(false);
    else if (this.optimizeUpdates && (Object) ControllerManager.instance != (Object) null && !ControllerManager.instance.gamepadEnabled)
    {
      this.indicator.SetActive(false);
    }
    else
    {
      this.indicator.SetActive(true);
      if (this.direction == ScrollbarInputHandler.ScrollbarDirection.Vertical)
      {
        if (this.reversePosition && (double) ControllerManager.instance.vAxis >= 0.10000000149011612)
          this.scrollbarObject.value -= this.scrollSpeed / this.divideValue * ControllerManager.instance.vAxis;
        else if (!this.reversePosition && (double) ControllerManager.instance.vAxis >= 0.10000000149011612)
          this.scrollbarObject.value += this.scrollSpeed / this.divideValue * ControllerManager.instance.vAxis;
        else if (this.reversePosition && (double) ControllerManager.instance.vAxis <= -0.10000000149011612)
        {
          this.scrollbarObject.value += this.scrollSpeed / this.divideValue * Mathf.Abs(ControllerManager.instance.vAxis);
        }
        else
        {
          if (this.reversePosition || (double) ControllerManager.instance.vAxis > -0.10000000149011612)
            return;
          this.scrollbarObject.value -= this.scrollSpeed / this.divideValue * Mathf.Abs(ControllerManager.instance.vAxis);
        }
      }
      else
      {
        if (this.direction != ScrollbarInputHandler.ScrollbarDirection.Horizontal)
          return;
        if (this.reversePosition && (double) ControllerManager.instance.hAxis >= (double) this.deadzone)
          this.scrollbarObject.value -= this.scrollSpeed / this.divideValue * ControllerManager.instance.hAxis;
        else if (!this.reversePosition && (double) ControllerManager.instance.hAxis >= (double) this.deadzone)
          this.scrollbarObject.value += this.scrollSpeed / this.divideValue * ControllerManager.instance.hAxis;
        else if (this.reversePosition && (double) ControllerManager.instance.hAxis <= -(double) this.deadzone)
        {
          this.scrollbarObject.value += this.scrollSpeed / this.divideValue * Mathf.Abs(ControllerManager.instance.hAxis);
        }
        else
        {
          if (this.reversePosition || (double) ControllerManager.instance.hAxis > -(double) this.deadzone)
            return;
          this.scrollbarObject.value -= this.scrollSpeed / this.divideValue * Mathf.Abs(ControllerManager.instance.hAxis);
        }
      }
    }
  }

  public enum ScrollbarDirection
  {
    Horizontal,
    Vertical,
  }
}
