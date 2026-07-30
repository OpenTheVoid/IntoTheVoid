// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UI_MagneticInfiniteScroll
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Magnetic Infinite Scroll")]
[RequireComponent(typeof (ScrollRect))]
public class UI_MagneticInfiniteScroll : 
  UI_InfiniteScroll,
  IDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IScrollHandler
{
  [Tooltip("The pointer to the pivot, the visual element for centering objects.")]
  [SerializeField]
  private RectTransform pivot;
  [Tooltip("The maximum speed that allows you to activate the magnet to center on the pivot")]
  [SerializeField]
  private float maxSpeedForMagnetic = 10f;
  [SerializeField]
  [Tooltip("The index of the object which must be initially centered")]
  private int indexStart;
  [SerializeField]
  [Tooltip("The time to decelerate and aim to the pivot")]
  private float timeForDeceleration = 0.05f;
  private float _pastPositionMouseSpeed;
  private float _initMovementDirection;
  private float _pastPosition;
  private float _currentSpeed;
  private float _stopValue;
  private readonly float _waitForContentSet = 0.1f;
  private float _currentTime;
  private int _nearestIndex;
  private bool _useMagnetic = true;
  private bool _isStopping;
  private bool _isMovement;

  public event Action<GameObject> OnNewSelect;

  public List<RectTransform> Items { get; }

  protected override void Awake()
  {
    base.Awake();
    this.StartCoroutine(this.SetInitContent());
  }

  private void Update()
  {
    if ((UnityEngine.Object) this._scrollRect == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) this._scrollRect.content || !(bool) (UnityEngine.Object) this.pivot || !this._useMagnetic || !this._isMovement || this.items == null)
      return;
    float rightAxis = this.GetRightAxis(this._scrollRect.content.anchoredPosition);
    this._currentSpeed = Mathf.Abs(rightAxis - this._pastPosition);
    this._pastPosition = rightAxis;
    if ((double) Mathf.Abs(this._currentSpeed) > (double) this.maxSpeedForMagnetic)
      return;
    if (this._isStopping)
    {
      Vector2 anchoredPosition = this._scrollRect.content.anchoredPosition;
      this._currentTime += Time.deltaTime;
      float t = this._currentTime / this.timeForDeceleration;
      float num = Mathf.Lerp(this.GetRightAxis(anchoredPosition), this._stopValue, t);
      this._scrollRect.content.anchoredPosition = this._isVertical ? new Vector2(anchoredPosition.x, num) : new Vector2(num, anchoredPosition.y);
      if ((double) num != (double) this.GetRightAxis(anchoredPosition) || this._nearestIndex <= 0 || this._nearestIndex >= this.items.Count)
        return;
      this._isStopping = false;
      this._isMovement = false;
      RectTransform rectTransform = this.items[this._nearestIndex];
      if (!((UnityEngine.Object) rectTransform != (UnityEngine.Object) null) || this.OnNewSelect == null)
        return;
      this.OnNewSelect(rectTransform.gameObject);
    }
    else
    {
      float num1 = (float) (double.PositiveInfinity * -(double) this._initMovementDirection);
      for (int index = 0; index < this.items.Count; ++index)
      {
        RectTransform rectTransform = this.items[index];
        if (!((UnityEngine.Object) rectTransform == (UnityEngine.Object) null))
        {
          float num2 = this.GetRightAxis((Vector2) rectTransform.position) - this.GetRightAxis((Vector2) this.pivot.position);
          if ((double) this._initMovementDirection <= 0.0 && (double) num2 < (double) num1 && (double) num2 > 0.0 || (double) this._initMovementDirection > 0.0 && (double) num2 > (double) num1 && (double) num2 < 0.0)
          {
            num1 = num2;
            this._nearestIndex = index;
          }
        }
      }
      this._isStopping = true;
      this._stopValue = this.GetAnchoredPositionForPivot(this._nearestIndex);
      this._scrollRect.StopMovement();
    }
  }

  public override void SetNewItems(ref List<Transform> newItems)
  {
    foreach (Component component1 in newItems)
    {
      RectTransform component2 = component1.GetComponent<RectTransform>();
      if ((bool) (UnityEngine.Object) component2 && (bool) (UnityEngine.Object) this.pivot)
        component2.sizeDelta = this.pivot.sizeDelta;
    }
    base.SetNewItems(ref newItems);
  }

  public void SetContentInPivot(int index)
  {
    float positionForPivot = this.GetAnchoredPositionForPivot(index);
    Vector2 anchoredPosition = this._scrollRect.content.anchoredPosition;
    if (!(bool) (UnityEngine.Object) this._scrollRect.content)
      return;
    this._scrollRect.content.anchoredPosition = this._isVertical ? new Vector2(anchoredPosition.x, positionForPivot) : new Vector2(positionForPivot, anchoredPosition.y);
    this._pastPosition = this.GetRightAxis(this._scrollRect.content.anchoredPosition);
  }

  private IEnumerator SetInitContent()
  {
    yield return (object) new WaitForSeconds(this._waitForContentSet);
    this.SetContentInPivot(this.indexStart);
  }

  private float GetAnchoredPositionForPivot(int index)
  {
    if (!(bool) (UnityEngine.Object) this.pivot || this.items == null || this.items.Count < 0)
      return 0.0f;
    index = Mathf.Clamp(index, 0, this.items.Count - 1);
    float rightAxis = this.GetRightAxis(this.items[index].anchoredPosition);
    return this.GetRightAxis(this.pivot.anchoredPosition) - rightAxis;
  }

  private void FinishPrepareMovement()
  {
    this._isMovement = true;
    this._useMagnetic = true;
    this._isStopping = false;
    this._currentTime = 0.0f;
  }

  private float GetRightAxis(Vector2 vector) => !this._isVertical ? vector.x : vector.y;

  public void OnDrag(PointerEventData eventData)
  {
    float rightAxis = this.GetRightAxis((Vector2) UIExtensionsInputManager.MousePosition);
    this._initMovementDirection = Mathf.Sign(rightAxis - this._pastPositionMouseSpeed);
    this._pastPositionMouseSpeed = rightAxis;
    this._useMagnetic = false;
    this._isStopping = false;
  }

  public void OnEndDrag(PointerEventData eventData) => this.FinishPrepareMovement();

  public void OnScroll(PointerEventData eventData)
  {
    this._initMovementDirection = -UIExtensionsInputManager.MouseScrollDelta.y;
    this.FinishPrepareMovement();
  }
}
