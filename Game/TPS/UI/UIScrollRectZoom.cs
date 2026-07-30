// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIScrollRectZoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TPS.UI;

[RequireComponent(typeof (ScrollRect))]
public class UIScrollRectZoom : MonoBehaviour
{
  [Header("缩放设置")]
  public float minScale = 0.5f;
  public float maxScale = 3f;
  public float zoomSpeed = 0.1f;
  public float mobileZoomSensitivity = 0.01f;
  [Header("滚动控制")]
  [SerializeField]
  private float scrollRestoreDelay = 0.1f;
  [Header("组件引用")]
  private ScrollRect _scrollRect;
  private RectTransform _content;
  private RectTransform _viewport;
  private static readonly List<RaycastResult> RaycastResults = new List<RaycastResult>();
  private bool _isZooming;
  private bool _originalVerticalEnabled;
  private bool _originalHorizontalEnabled;
  private Coroutine _restoreScrollCoroutine;

  private void Start()
  {
    this._scrollRect = this.GetComponent<ScrollRect>();
    if ((Object) this._scrollRect == (Object) null)
      return;
    this._content = this._scrollRect.content;
    if ((Object) this._content == (Object) null)
      return;
    this._viewport = this._scrollRect.viewport;
    if ((Object) this._viewport == (Object) null)
      this._viewport = this.GetComponent<RectTransform>();
    this._originalVerticalEnabled = this._scrollRect.vertical;
    this._originalHorizontalEnabled = this._scrollRect.horizontal;
    this._scrollRect.vertical = true;
    this._scrollRect.horizontal = false;
  }

  private void Update()
  {
    if (!(bool) (Object) this._content || !this.IsPointerOverUI())
      return;
    float axis = Input.GetAxis("Mouse ScrollWheel");
    if ((double) Mathf.Abs(axis) <= 0.0099999997764825821)
      return;
    this.ApplyZoom(axis);
  }

  private bool IsPointerOverUI()
  {
    return UIScrollRectZoom.IsPointerOverGameObject((Vector2) Input.mousePosition);
  }

  private static bool IsPointerOverGameObject(Vector2 pos)
  {
    if (!Input.GetKey(KeyCode.LeftControl) || !(bool) (Object) EventSystem.current)
      return false;
    EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
    {
      pressPosition = pos,
      position = pos
    }, UIScrollRectZoom.RaycastResults);
    return UIScrollRectZoom.RaycastResults.Any<RaycastResult>();
  }

  private float GetMobileZoomInput()
  {
    if (Input.touchCount != 2)
      return 0.0f;
    Touch touch1 = Input.GetTouch(0);
    Touch touch2 = Input.GetTouch(1);
    float magnitude = (touch1.position - touch1.deltaPosition - (touch2.position - touch2.deltaPosition)).magnitude;
    return ((touch1.position - touch2.position).magnitude - magnitude) * this.mobileZoomSensitivity;
  }

  private void ApplyZoom(float zoomDelta)
  {
    this.StartZooming();
    float x = this._content.localScale.x;
    float num = Mathf.Clamp(x + zoomDelta * this.zoomSpeed, this.minScale, this.maxScale);
    if (Mathf.Approximately(num, x))
    {
      this.StopZooming();
    }
    else
    {
      Vector2 zoomCenter = this.GetZoomCenter();
      this.ApplyZoomWithCenter(num, zoomCenter);
      this.StopZooming();
    }
  }

  public void SetZoom(float scale)
  {
    if (!(bool) (Object) this._content)
      return;
    this.StartZooming();
    scale = Mathf.Clamp(scale, this.minScale, this.maxScale);
    this._content.localScale = new Vector3(scale, scale, 1f);
    this.StopZooming();
  }

  public void ResetZoom()
  {
    if ((bool) (Object) this._content)
    {
      this._content.localScale = Vector3.one;
      this.ResetContentPosition();
    }
    if ((bool) (Object) this._scrollRect)
    {
      this._scrollRect.vertical = this._originalVerticalEnabled;
      this._scrollRect.horizontal = this._originalHorizontalEnabled;
    }
    this._isZooming = false;
    if (this._restoreScrollCoroutine == null)
      return;
    this.StopCoroutine(this._restoreScrollCoroutine);
    this._restoreScrollCoroutine = (Coroutine) null;
  }

  private void StartZooming()
  {
    if (this._isZooming)
      return;
    this._isZooming = true;
    this._scrollRect.vertical = false;
    this._scrollRect.horizontal = false;
    if (this._restoreScrollCoroutine == null)
      return;
    this.StopCoroutine(this._restoreScrollCoroutine);
    this._restoreScrollCoroutine = (Coroutine) null;
  }

  private void StopZooming()
  {
    if (this._restoreScrollCoroutine != null)
      this.StopCoroutine(this._restoreScrollCoroutine);
    this._restoreScrollCoroutine = this.StartCoroutine(this.RestoreScrollAfterDelay());
  }

  private IEnumerator RestoreScrollAfterDelay()
  {
    yield return (object) new WaitForSeconds(this.scrollRestoreDelay);
    this._isZooming = false;
    float x = this._content.localScale.x;
    this._scrollRect.vertical = this._originalVerticalEnabled;
    this._scrollRect.horizontal = (double) x - 1.0 > 0.05000000074505806 || this._originalHorizontalEnabled;
    this._restoreScrollCoroutine = (Coroutine) null;
  }

  private void ResetContentPosition()
  {
    if (!(bool) (Object) this._viewport || !(bool) (Object) this._content || !(bool) (Object) this._scrollRect)
      return;
    this._scrollRect.normalizedPosition = new Vector2(0.5f, 1f);
  }

  private Vector2 GetZoomCenter() => (Vector2) Input.mousePosition;

  private void ApplyZoomWithCenter(float newScale, Vector2 screenZoomCenter)
  {
    if (!(bool) (Object) this._viewport || !(bool) (Object) this._content || !(bool) (Object) this._scrollRect)
      return;
    this._content.localScale = new Vector3(newScale, newScale, 1f);
    if ((double) newScale < 1.0)
      return;
    Vector2 localPoint;
    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this._viewport, screenZoomCenter, Singleton<UICameraManager>.instance.uiCamera, out localPoint))
      localPoint = Vector2.zero;
    float x = this._content.localScale.x;
    Vector2 anchoredPosition = this._content.anchoredPosition;
    double num = (double) (localPoint / x).x / (double) this._content.rect.width;
  }

  private void OnDestroy()
  {
    if (this._restoreScrollCoroutine == null)
      return;
    this.StopCoroutine(this._restoreScrollCoroutine);
  }
}
