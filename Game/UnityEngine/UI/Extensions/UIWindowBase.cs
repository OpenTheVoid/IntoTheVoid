// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIWindowBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/UI Window Base")]
public class UIWindowBase : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IDragHandler,
  IEndDragHandler
{
  private bool _isDragging;
  public static bool ResetCoords;
  private Vector3 m_originalCoods = Vector3.zero;
  private Canvas m_canvas;
  private RectTransform m_canvasRectTransform;
  [Tooltip("Number of pixels of the window that must stay inside the canvas view.")]
  public int KeepWindowInCanvas = 5;
  [Tooltip("The transform that is moved when dragging, can be left empty in which case its own transform is used.")]
  public RectTransform RootTransform;

  private void Start()
  {
    if ((UnityEngine.Object) this.RootTransform == (UnityEngine.Object) null)
      this.RootTransform = this.GetComponent<RectTransform>();
    this.m_originalCoods = this.RootTransform.position;
    this.m_canvas = this.GetComponentInParent<Canvas>();
    this.m_canvasRectTransform = this.m_canvas.GetComponent<RectTransform>();
  }

  private void Update()
  {
    if (!UIWindowBase.ResetCoords)
      return;
    this.resetCoordinatePosition();
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this._isDragging)
      return;
    Vector3 vector3 = this.ScreenToCanvas((Vector3) eventData.position) - this.ScreenToCanvas((Vector3) (eventData.position - eventData.delta));
    RectTransform rootTransform = this.RootTransform;
    rootTransform.localPosition = rootTransform.localPosition + vector3;
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    if ((UnityEngine.Object) eventData.pointerCurrentRaycast.gameObject == (UnityEngine.Object) null || !(eventData.pointerCurrentRaycast.gameObject.name == this.name))
      return;
    this._isDragging = true;
  }

  public void OnEndDrag(PointerEventData eventData) => this._isDragging = false;

  private void resetCoordinatePosition()
  {
    this.RootTransform.position = this.m_originalCoods;
    UIWindowBase.ResetCoords = false;
  }

  private Vector3 ScreenToCanvas(Vector3 screenPosition)
  {
    Vector2 sizeDelta = this.m_canvasRectTransform.sizeDelta;
    Vector3 canvas;
    Vector2 vector2_1;
    Vector2 vector2_2;
    if (this.m_canvas.renderMode == RenderMode.ScreenSpaceOverlay || this.m_canvas.renderMode == RenderMode.ScreenSpaceCamera && (UnityEngine.Object) this.m_canvas.worldCamera == (UnityEngine.Object) null)
    {
      canvas = screenPosition;
      vector2_1 = Vector2.zero;
      vector2_2 = sizeDelta;
    }
    else
    {
      Ray ray = this.m_canvas.worldCamera.ScreenPointToRay(screenPosition);
      float enter;
      if (!new Plane(this.m_canvasRectTransform.forward, this.m_canvasRectTransform.position).Raycast(ray, out enter))
        throw new Exception("Is it practically possible?");
      canvas = this.m_canvasRectTransform.InverseTransformPoint(ray.origin + ray.direction * enter);
      vector2_1 = -Vector2.Scale(sizeDelta, this.m_canvasRectTransform.pivot);
      vector2_2 = Vector2.Scale(sizeDelta, Vector2.one - this.m_canvasRectTransform.pivot);
    }
    canvas.x = Mathf.Clamp(canvas.x, vector2_1.x + (float) this.KeepWindowInCanvas, vector2_2.x - (float) this.KeepWindowInCanvas);
    canvas.y = Mathf.Clamp(canvas.y, vector2_1.y + (float) this.KeepWindowInCanvas, vector2_2.y - (float) this.KeepWindowInCanvas);
    return canvas;
  }
}
