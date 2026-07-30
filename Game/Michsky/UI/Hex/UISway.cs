// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UISway
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

public class UISway : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
  [Header("Resources")]
  [SerializeField]
  private Canvas mainCanvas;
  [SerializeField]
  private Camera mainCamera;
  [SerializeField]
  private RectTransform swayObject;
  [Header("Settings")]
  [SerializeField]
  [Range(1f, 20f)]
  private float smoothness = 10f;
  [SerializeField]
  private UISway.InputType inputType;
  private bool allowSway;
  private Vector3 cursorPos;
  private Vector2 defaultPos;

  private void Start()
  {
    this.defaultPos = this.swayObject.anchoredPosition;
    if ((Object) this.mainCamera == (Object) null)
      this.mainCamera = Camera.main;
    if ((Object) this.mainCanvas == (Object) null)
      this.mainCanvas = this.GetComponentInParent<Canvas>();
    if (!((Object) this.swayObject == (Object) null))
      return;
    this.swayObject = this.GetComponent<RectTransform>();
  }

  private void Update()
  {
    if (this.allowSway && this.inputType == UISway.InputType.Mouse)
      this.cursorPos = (Vector3) Mouse.current.position.ReadValue();
    else if (this.allowSway && this.inputType == UISway.InputType.Touchscreen)
      this.cursorPos = (Vector3) Touchscreen.current.position.ReadValue();
    if (this.mainCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
    {
      this.ProcessOverlay();
    }
    else
    {
      if (this.mainCanvas.renderMode != RenderMode.ScreenSpaceCamera)
        return;
      this.ProcessSSC();
    }
  }

  private void ProcessOverlay()
  {
    if (this.allowSway)
      this.swayObject.position = (Vector3) Vector2.Lerp((Vector2) this.swayObject.position, (Vector2) this.cursorPos, Time.unscaledDeltaTime * this.smoothness);
    else
      this.swayObject.localPosition = (Vector3) Vector2.Lerp((Vector2) this.swayObject.localPosition, this.defaultPos, Time.unscaledDeltaTime * this.smoothness);
  }

  private void ProcessSSC()
  {
    if (this.allowSway)
      this.swayObject.position = (Vector3) Vector2.Lerp((Vector2) this.swayObject.position, (Vector2) this.mainCamera.ScreenToWorldPoint(this.cursorPos), Time.unscaledDeltaTime * this.smoothness);
    else
      this.swayObject.localPosition = (Vector3) Vector2.Lerp((Vector2) this.swayObject.localPosition, this.defaultPos, Time.unscaledDeltaTime * this.smoothness);
  }

  public void OnPointerEnter(PointerEventData data) => this.allowSway = true;

  public void OnPointerExit(PointerEventData data) => this.allowSway = false;

  public enum InputType
  {
    Mouse,
    Touchscreen,
  }
}
