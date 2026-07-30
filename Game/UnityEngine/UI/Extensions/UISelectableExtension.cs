// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UISelectableExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Selectable Extension")]
[RequireComponent(typeof (Selectable))]
public class UISelectableExtension : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  [Tooltip("Event that fires when a button is initially pressed down")]
  public UISelectableExtension.UIButtonEvent OnButtonPress;
  [Tooltip("Event that fires when a button is released")]
  public UISelectableExtension.UIButtonEvent OnButtonRelease;
  [Tooltip("Event that continually fires while a button is held down")]
  public UISelectableExtension.UIButtonEvent OnButtonHeld;
  private bool _pressed;
  private PointerEventData _heldEventData;

  void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
  {
    if (this.OnButtonPress != null)
      this.OnButtonPress.Invoke(eventData.button);
    this._pressed = true;
    this._heldEventData = eventData;
  }

  void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
  {
    if (this.OnButtonRelease != null)
      this.OnButtonRelease.Invoke(eventData.button);
    this._pressed = false;
    this._heldEventData = (PointerEventData) null;
  }

  private void Update()
  {
    if (!this._pressed || this.OnButtonHeld == null)
      return;
    this.OnButtonHeld.Invoke(this._heldEventData.button);
  }

  public void TestClicked()
  {
  }

  public void TestPressed()
  {
  }

  public void TestReleased()
  {
  }

  public void TestHold()
  {
  }

  private void OnDisable() => this._pressed = false;

  [Serializable]
  public class UIButtonEvent : UnityEvent<PointerEventData.InputButton>
  {
  }
}
