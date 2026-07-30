// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollSnap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/Scroll Snap")]
public class ScrollSnap : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler,
  IScrollSnap
{
  private ScrollRect _scroll_rect;
  private RectTransform _scrollRectTransform;
  private Transform _listContainerTransform;
  private int _pages;
  private int _startingPage;
  private Vector3[] _pageAnchorPositions;
  private Vector3 _lerpTarget;
  private bool _lerp;
  private float _listContainerMinPosition;
  private float _listContainerMaxPosition;
  private float _listContainerSize;
  private RectTransform _listContainerRectTransform;
  private Vector2 _listContainerCachedSize;
  private float _itemSize;
  private int _itemsCount;
  private bool _startDrag = true;
  private Vector3 _positionOnDragStart;
  private int _pageOnDragStart;
  private bool _fastSwipeTimer;
  private int _fastSwipeCounter;
  private int _fastSwipeTarget = 10;
  [Tooltip("Button to go to the next page. (optional)")]
  public Button NextButton;
  [Tooltip("Button to go to the previous page. (optional)")]
  public Button PrevButton;
  [Tooltip("Number of items visible in one page of scroll frame.")]
  [Range(1f, 100f)]
  public int ItemsVisibleAtOnce = 1;
  [Tooltip("Sets minimum width of list items to 1/itemsVisibleAtOnce.")]
  public bool AutoLayoutItems = true;
  [Tooltip("If you wish to update scrollbar numberOfSteps to number of active children on list.")]
  public bool LinkScrolbarSteps;
  [Tooltip("If you wish to update scrollrect sensitivity to size of list element.")]
  public bool LinkScrolrectScrollSensitivity;
  public bool UseFastSwipe = true;
  public int FastSwipeThreshold = 100;
  public ScrollSnap.ScrollDirection direction;
  private bool fastSwipe;

  public event ScrollSnap.PageSnapChange onPageChange;

  private void Start()
  {
    this._lerp = false;
    this._scroll_rect = this.gameObject.GetComponent<ScrollRect>();
    this._scrollRectTransform = this.gameObject.GetComponent<RectTransform>();
    this._listContainerTransform = (Transform) this._scroll_rect.content;
    this._listContainerRectTransform = this._listContainerTransform.GetComponent<RectTransform>();
    this.UpdateListItemsSize();
    this.UpdateListItemPositions();
    this.PageChanged(this.CurrentPage());
    if ((bool) (UnityEngine.Object) this.NextButton)
      this.NextButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.NextScreen()));
    if ((bool) (UnityEngine.Object) this.PrevButton)
      this.PrevButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.PreviousScreen()));
    if ((UnityEngine.Object) this._scroll_rect.horizontalScrollbar != (UnityEngine.Object) null && this._scroll_rect.horizontal)
      this._scroll_rect.horizontalScrollbar.gameObject.GetOrAddComponent<ScrollSnapScrollbarHelper>().ss = (IScrollSnap) this;
    if (!((UnityEngine.Object) this._scroll_rect.verticalScrollbar != (UnityEngine.Object) null) || !this._scroll_rect.vertical)
      return;
    this._scroll_rect.verticalScrollbar.gameObject.GetOrAddComponent<ScrollSnapScrollbarHelper>().ss = (IScrollSnap) this;
  }

  public void UpdateListItemsSize()
  {
    float num1;
    float num2;
    if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
    {
      num1 = this._scrollRectTransform.rect.width / (float) this.ItemsVisibleAtOnce;
      num2 = this._listContainerRectTransform.rect.width / (float) this._itemsCount;
    }
    else
    {
      num1 = this._scrollRectTransform.rect.height / (float) this.ItemsVisibleAtOnce;
      num2 = this._listContainerRectTransform.rect.height / (float) this._itemsCount;
    }
    this._itemSize = num1;
    if (this.LinkScrolrectScrollSensitivity)
      this._scroll_rect.scrollSensitivity = this._itemSize;
    if (!this.AutoLayoutItems || (double) num2 == (double) num1 || this._itemsCount <= 0)
      return;
    if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
    {
      foreach (Component component in this._listContainerTransform)
      {
        GameObject gameObject = component.gameObject;
        if (gameObject.activeInHierarchy)
        {
          LayoutElement layoutElement = gameObject.GetComponent<LayoutElement>();
          if ((UnityEngine.Object) layoutElement == (UnityEngine.Object) null)
            layoutElement = gameObject.AddComponent<LayoutElement>();
          layoutElement.minWidth = this._itemSize;
        }
      }
    }
    else
    {
      foreach (Component component in this._listContainerTransform)
      {
        GameObject gameObject = component.gameObject;
        if (gameObject.activeInHierarchy)
        {
          LayoutElement layoutElement = gameObject.GetComponent<LayoutElement>();
          if ((UnityEngine.Object) layoutElement == (UnityEngine.Object) null)
            layoutElement = gameObject.AddComponent<LayoutElement>();
          layoutElement.minHeight = this._itemSize;
        }
      }
    }
  }

  public void UpdateListItemPositions()
  {
    if (this._listContainerRectTransform.rect.size.Equals(this._listContainerCachedSize))
      return;
    int newSize = 0;
    foreach (Component component in this._listContainerTransform)
    {
      if (component.gameObject.activeInHierarchy)
        ++newSize;
    }
    this._itemsCount = 0;
    Array.Resize<Vector3>(ref this._pageAnchorPositions, newSize);
    if (newSize > 0)
    {
      this._pages = Mathf.Max(newSize - this.ItemsVisibleAtOnce + 1, 1);
      if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
      {
        this._scroll_rect.horizontalNormalizedPosition = 0.0f;
        this._listContainerMaxPosition = this._listContainerTransform.localPosition.x;
        this._scroll_rect.horizontalNormalizedPosition = 1f;
        this._listContainerMinPosition = this._listContainerTransform.localPosition.x;
        this._listContainerSize = this._listContainerMaxPosition - this._listContainerMinPosition;
        for (int index = 0; index < this._pages; ++index)
          this._pageAnchorPositions[index] = new Vector3(this._listContainerMaxPosition - this._itemSize * (float) index, this._listContainerTransform.localPosition.y, this._listContainerTransform.localPosition.z);
      }
      else
      {
        this._scroll_rect.verticalNormalizedPosition = 1f;
        this._listContainerMinPosition = this._listContainerTransform.localPosition.y;
        this._scroll_rect.verticalNormalizedPosition = 0.0f;
        this._listContainerMaxPosition = this._listContainerTransform.localPosition.y;
        this._listContainerSize = this._listContainerMaxPosition - this._listContainerMinPosition;
        for (int index = 0; index < this._pages; ++index)
          this._pageAnchorPositions[index] = new Vector3(this._listContainerTransform.localPosition.x, this._listContainerMinPosition + this._itemSize * (float) index, this._listContainerTransform.localPosition.z);
      }
      this.UpdateScrollbar(this.LinkScrolbarSteps);
      this._startingPage = Mathf.Min(this._startingPage, this._pages);
      this.ResetPage();
    }
    if (this._itemsCount != newSize)
      this.PageChanged(this.CurrentPage());
    this._itemsCount = newSize;
    this._listContainerCachedSize.Set(this._listContainerRectTransform.rect.size.x, this._listContainerRectTransform.rect.size.y);
  }

  public void ResetPage()
  {
    if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
      this._scroll_rect.horizontalNormalizedPosition = this._pages > 1 ? (float) this._startingPage / (float) (this._pages - 1) : 0.0f;
    else
      this._scroll_rect.verticalNormalizedPosition = this._pages > 1 ? (float) (this._pages - this._startingPage - 1) / (float) (this._pages - 1) : 0.0f;
  }

  private void UpdateScrollbar(bool linkSteps)
  {
    if (linkSteps)
    {
      if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
      {
        if (!((UnityEngine.Object) this._scroll_rect.horizontalScrollbar != (UnityEngine.Object) null))
          return;
        this._scroll_rect.horizontalScrollbar.numberOfSteps = this._pages;
      }
      else
      {
        if (!((UnityEngine.Object) this._scroll_rect.verticalScrollbar != (UnityEngine.Object) null))
          return;
        this._scroll_rect.verticalScrollbar.numberOfSteps = this._pages;
      }
    }
    else if (this.direction == ScrollSnap.ScrollDirection.Horizontal)
    {
      if (!((UnityEngine.Object) this._scroll_rect.horizontalScrollbar != (UnityEngine.Object) null))
        return;
      this._scroll_rect.horizontalScrollbar.numberOfSteps = 0;
    }
    else
    {
      if (!((UnityEngine.Object) this._scroll_rect.verticalScrollbar != (UnityEngine.Object) null))
        return;
      this._scroll_rect.verticalScrollbar.numberOfSteps = 0;
    }
  }

  private void LateUpdate()
  {
    this.UpdateListItemsSize();
    this.UpdateListItemPositions();
    if (this._lerp)
    {
      this.UpdateScrollbar(false);
      this._listContainerTransform.localPosition = Vector3.Lerp(this._listContainerTransform.localPosition, this._lerpTarget, 7.5f * Time.deltaTime);
      if ((double) Vector3.Distance(this._listContainerTransform.localPosition, this._lerpTarget) < 1.0 / 1000.0)
      {
        this._listContainerTransform.localPosition = this._lerpTarget;
        this._lerp = false;
        this.UpdateScrollbar(this.LinkScrolbarSteps);
      }
      if ((double) Vector3.Distance(this._listContainerTransform.localPosition, this._lerpTarget) < 10.0)
        this.PageChanged(this.CurrentPage());
    }
    if (!this._fastSwipeTimer)
      return;
    ++this._fastSwipeCounter;
  }

  public void NextScreen()
  {
    this.UpdateListItemPositions();
    if (this.CurrentPage() >= this._pages - 1)
      return;
    this._lerp = true;
    this._lerpTarget = this._pageAnchorPositions[this.CurrentPage() + 1];
    this.PageChanged(this.CurrentPage() + 1);
  }

  public void PreviousScreen()
  {
    this.UpdateListItemPositions();
    if (this.CurrentPage() <= 0)
      return;
    this._lerp = true;
    this._lerpTarget = this._pageAnchorPositions[this.CurrentPage() - 1];
    this.PageChanged(this.CurrentPage() - 1);
  }

  private void NextScreenCommand()
  {
    if (this._pageOnDragStart >= this._pages - 1)
      return;
    int currentPage = Mathf.Min(this._pages - 1, this._pageOnDragStart + this.ItemsVisibleAtOnce);
    this._lerp = true;
    this._lerpTarget = this._pageAnchorPositions[currentPage];
    this.PageChanged(currentPage);
  }

  private void PrevScreenCommand()
  {
    if (this._pageOnDragStart <= 0)
      return;
    int currentPage = Mathf.Max(0, this._pageOnDragStart - this.ItemsVisibleAtOnce);
    this._lerp = true;
    this._lerpTarget = this._pageAnchorPositions[currentPage];
    this.PageChanged(currentPage);
  }

  public int CurrentPage()
  {
    return Mathf.Clamp(Mathf.RoundToInt((this.direction != ScrollSnap.ScrollDirection.Horizontal ? Mathf.Clamp(this._listContainerTransform.localPosition.y - this._listContainerMinPosition, 0.0f, this._listContainerSize) : Mathf.Clamp(this._listContainerMaxPosition - this._listContainerTransform.localPosition.x, 0.0f, this._listContainerSize)) / this._itemSize), 0, this._pages);
  }

  public void SetLerp(bool value) => this._lerp = value;

  public void ChangePage(int page)
  {
    if (0 > page || page >= this._pages)
      return;
    this._lerp = true;
    this._lerpTarget = this._pageAnchorPositions[page];
    this.PageChanged(page);
  }

  private void PageChanged(int currentPage)
  {
    this._startingPage = currentPage;
    if ((bool) (UnityEngine.Object) this.NextButton)
      this.NextButton.interactable = currentPage < this._pages - 1;
    if ((bool) (UnityEngine.Object) this.PrevButton)
      this.PrevButton.interactable = currentPage > 0;
    if (this.onPageChange == null)
      return;
    this.onPageChange(currentPage);
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    this.UpdateScrollbar(false);
    this._fastSwipeCounter = 0;
    this._fastSwipeTimer = true;
    this._positionOnDragStart = (Vector3) eventData.position;
    this._pageOnDragStart = this.CurrentPage();
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    this._startDrag = true;
    float num = this.direction != ScrollSnap.ScrollDirection.Horizontal ? -this._positionOnDragStart.y + eventData.position.y : this._positionOnDragStart.x - eventData.position.x;
    if (this.UseFastSwipe)
    {
      this.fastSwipe = false;
      this._fastSwipeTimer = false;
      if (this._fastSwipeCounter <= this._fastSwipeTarget && (double) Math.Abs(num) > (double) this.FastSwipeThreshold)
        this.fastSwipe = true;
      if (this.fastSwipe)
      {
        if ((double) num > 0.0)
          this.NextScreenCommand();
        else
          this.PrevScreenCommand();
      }
      else
      {
        this._lerp = true;
        this._lerpTarget = this._pageAnchorPositions[this.CurrentPage()];
      }
    }
    else
    {
      this._lerp = true;
      this._lerpTarget = this._pageAnchorPositions[this.CurrentPage()];
    }
  }

  public void OnDrag(PointerEventData eventData)
  {
    this._lerp = false;
    if (!this._startDrag)
      return;
    this.OnBeginDrag(eventData);
    this._startDrag = false;
  }

  public void StartScreenChange()
  {
  }

  public enum ScrollDirection
  {
    Horizontal,
    Vertical,
  }

  public delegate void PageSnapChange(int page);
}
