// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIButtonKeyTrigger
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
[RequireComponent(typeof (Selectable))]
public class UIButtonKeyTrigger : MonoBehaviour
{
  [Tooltip("Trigger the selectable when this key is pressed.")]
  public KeyCode key;
  [Tooltip("Trigger the selectable when this input button is pressed.")]
  public string buttonName = string.Empty;
  [Tooltip("Trigger if any key, input button, or mouse button is pressed.")]
  public bool anyKeyOrButton;
  [Tooltip("Ignore trigger key/button if UI button is being clicked Event System's Submit input. Prevents unintentional double clicks.")]
  public bool skipIfBeingClickedBySubmit = true;
  [Tooltip("Visually show UI Button in pressed state when triggered.")]
  public bool simulateButtonClick = true;
  [Tooltip("Show pressed state for this duration in seconds.")]
  public float simulateButtonDownDuration = 0.1f;
  private Selectable m_selectable;
  public static bool monitorInput = true;

  private void Awake()
  {
    this.m_selectable = this.GetComponent<Selectable>();
    if (!((Object) this.m_selectable == (Object) null))
      return;
    this.enabled = false;
  }

  private void Update()
  {
    if (!UIButtonKeyTrigger.monitorInput || !InputDeviceManager.IsKeyDown(this.key) && (string.IsNullOrEmpty(this.buttonName) || !InputDeviceManager.IsButtonDown(this.buttonName)) && (!this.anyKeyOrButton || !InputDeviceManager.IsAnyKeyDown()) || this.skipIfBeingClickedBySubmit && this.IsBeingClickedBySubmit())
      return;
    if (this.simulateButtonClick)
      this.StartCoroutine(this.SimulateButtonClick());
    else
      ExecuteEvents.Execute<ISubmitHandler>(this.m_selectable.gameObject, (BaseEventData) new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
  }

  private bool IsBeingClickedBySubmit()
  {
    return (Object) EventSystem.current != (Object) null && (Object) EventSystem.current.currentSelectedGameObject != (Object) this.m_selectable.gameObject && (Object) InputDeviceManager.instance != (Object) null && InputDeviceManager.IsButtonDown(InputDeviceManager.instance.submitButton);
  }

  private IEnumerator SimulateButtonClick()
  {
    this.m_selectable.OnPointerDown(new PointerEventData(EventSystem.current));
    yield return (object) new WaitForSeconds(this.simulateButtonDownDuration);
    this.m_selectable.OnDeselect((BaseEventData) null);
    ExecuteEvents.Execute<ISubmitHandler>(this.m_selectable.gameObject, (BaseEventData) new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
  }
}
