// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.SizeDragBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace JahroConsole.View;

internal class SizeDragBehaviour : MonoBehaviour
{
  public const float MIN_WIDTH = 375f;
  public const float MIN_HEIGHT = 260f;
  private Vector2 _dragOffset;
  private bool _dragging;
  private RectTransform _canvasTransform;
  private RectTransform _windowTransform;

  public event Action<Rect> OnWindowRectChanged;

  private void Awake()
  {
    EventTrigger component = this.gameObject.GetComponent<EventTrigger>();
    component.triggers[0].callback.AddListener(new UnityAction<BaseEventData>(this.OnSizeDragPointerDown));
    component.triggers[1].callback.AddListener(new UnityAction<BaseEventData>(this.OnSizeDrag));
    component.triggers[2].callback.AddListener(new UnityAction<BaseEventData>(this.OnSizePointerUp));
  }

  public void Init(RectTransform canvasTransform, RectTransform windowTransform)
  {
    this._canvasTransform = canvasTransform;
    this._windowTransform = windowTransform;
    Action<Rect> windowRectChanged = this.OnWindowRectChanged;
    if (windowRectChanged == null)
      return;
    windowRectChanged(this._windowTransform.rect);
  }

  private void OnSizeDragPointerDown(BaseEventData eventData)
  {
    PointerEventData pointerEventData = (PointerEventData) eventData;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._windowTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    this._dragOffset.x = this._windowTransform.rect.xMax - localPoint.x;
    this._dragOffset.y = this._windowTransform.rect.yMin - localPoint.y;
    this._dragging = true;
  }

  private void OnSizeDrag(BaseEventData eventData)
  {
    if (!this._dragging)
      return;
    PointerEventData pointerEventData = (PointerEventData) eventData;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._windowTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    float num1 = localPoint.x + this._dragOffset.x;
    float num2 = 0.0f - localPoint.y - this._dragOffset.y;
    float size1 = Mathf.Clamp(num1, 375f, this._canvasTransform.rect.width - this._windowTransform.anchoredPosition.x);
    float size2 = Mathf.Clamp(num2, 260f, this._canvasTransform.rect.height + this._windowTransform.anchoredPosition.y);
    this._windowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, this._windowTransform.anchoredPosition.x, size1);
    this._windowTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, -this._windowTransform.anchoredPosition.y, size2);
    Action<Rect> windowRectChanged = this.OnWindowRectChanged;
    if (windowRectChanged == null)
      return;
    windowRectChanged(this._windowTransform.rect);
  }

  private void OnSizePointerUp(BaseEventData eventData) => this._dragging = false;
}
