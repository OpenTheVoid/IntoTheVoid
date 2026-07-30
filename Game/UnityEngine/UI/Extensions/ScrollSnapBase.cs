// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollSnapBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class ScrollSnapBase : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IDragHandler,
  IEndDragHandler,
  IScrollSnap,
  IPointerClickHandler
{
  internal Rect panelDimensions;
  internal RectTransform _screensContainer;
  internal bool _isVertical;
  internal int _screens = 1;
  internal float _scrollStartPosition;
  internal float _childSize;
  private float _childPos;
  private float _maskSize;
  internal Vector2 _childAnchorPoint;
  internal ScrollRect _scroll_rect;
  internal Vector3 _lerp_target;
  internal bool _lerp;
  internal bool _pointerDown;
  internal bool _settled = true;
  internal Vector3 _startPosition;
  [Tooltip("The currently active page")]
  internal int _currentPage;
  internal int _previousPage;
  internal int _halfNoVisibleItems;
  internal bool _isInfinite;
  internal int _infiniteWindow;
  internal float _infiniteOffset;
  private int _bottomItem;
  private int _topItem;
  internal bool _startEventCalled;
  internal bool _endEventCalled;
  internal bool _suspendEvents;
  [Tooltip("The screen / page to start the control on\n*Note, this is a 0 indexed array")]
  [SerializeField]
  public int StartingScreen;
  [Tooltip("The distance between two pages based on page height, by default pages are next to each other")]
  [SerializeField]
  [Range(0.0f, 8f)]
  public float PageStep = 1f;
  [Tooltip("The gameobject that contains toggles which suggest pagination. (optional)")]
  public GameObject Pagination;
  [Tooltip("Button to go to the previous page. (optional)")]
  public GameObject PrevButton;
  [Tooltip("Button to go to the next page. (optional)")]
  public GameObject NextButton;
  [Tooltip("Transition speed between pages. (optional)")]
  public float transitionSpeed = 7.5f;
  [Tooltip("Hard Swipe forces to swiping to the next / previous page (optional)")]
  public bool UseHardSwipe;
  [Tooltip("Fast Swipe makes swiping page next / previous (optional)")]
  public bool UseFastSwipe;
  [Tooltip("Swipe Delta Threshold looks at the speed of input to decide if a swipe will be initiated (optional)")]
  public bool UseSwipeDeltaThreshold;
  [Tooltip("Offset for how far a swipe has to travel to initiate a page change (optional)")]
  public int FastSwipeThreshold = 100;
  [Tooltip("Speed at which the ScrollRect will keep scrolling before slowing down and stopping (optional)")]
  public int SwipeVelocityThreshold = 100;
  [Tooltip("Threshold for swipe speed to initiate a swipe, below threshold will return to closest page (optional)")]
  public float SwipeDeltaThreshold = 5f;
  [Tooltip("Use time scale instead of unscaled time (optional)")]
  public bool UseTimeScale = true;
  [Tooltip("The visible bounds area, controls which items are visible/enabled. *Note Should use a RectMask. (optional)")]
  public RectTransform MaskArea;
  [Tooltip("Pixel size to buffer around Mask Area. (optional)")]
  public float MaskBuffer = 1f;
  [Tooltip("By default the container will lerp to the start when enabled in the scene, this option overrides this and forces it to simply jump without lerping")]
  public bool JumpOnEnable;
  [Tooltip("By default the container will return to the original starting page when enabled, this option overrides this behaviour and stays on the current selection")]
  public bool RestartOnEnable;
  [Tooltip("(Experimental)\nBy default, child array objects will use the parent transform\nHowever you can disable this for some interesting effects")]
  public bool UseParentTransform = true;
  [Tooltip("Scroll Snap children. (optional)\nEither place objects in the scene as children OR\nPrefabs in this array, NOT BOTH")]
  public GameObject[] ChildObjects;
  [SerializeField]
  [Tooltip("Event fires when a user starts to change the selection")]
  private ScrollSnapBase.SelectionChangeStartEvent m_OnSelectionChangeStartEvent = new ScrollSnapBase.SelectionChangeStartEvent();
  [SerializeField]
  [Tooltip("Event fires as the page changes, while dragging or jumping")]
  private ScrollSnapBase.SelectionPageChangedEvent m_OnSelectionPageChangedEvent = new ScrollSnapBase.SelectionPageChangedEvent();
  [SerializeField]
  [Tooltip("Event fires when the page settles after a user has dragged")]
  private ScrollSnapBase.SelectionChangeEndEvent m_OnSelectionChangeEndEvent = new ScrollSnapBase.SelectionChangeEndEvent();

  public int CurrentPage
  {
    get => this._currentPage;
    internal set
    {
      if (this._isInfinite)
      {
        float d = (float) value / (float) this._screensContainer.childCount;
        this._infiniteWindow = (double) d >= 0.0 ? value / this._screensContainer.childCount : (int) Math.Floor((double) d);
        this._infiniteWindow = value < 0 ? -this._infiniteWindow : this._infiniteWindow;
        value %= this._screensContainer.childCount;
        if (value < 0)
          value = this._screensContainer.childCount + value;
        else if (value > this._screensContainer.childCount - 1)
          value -= this._screensContainer.childCount;
      }
      if ((value == this._currentPage || value < 0 || value >= this._screensContainer.childCount) && (value != 0 || this._screensContainer.childCount != 0))
        return;
      this._previousPage = this._currentPage;
      this._currentPage = value;
      if ((bool) (UnityEngine.Object) this.MaskArea)
        this.UpdateVisible();
      if (!this._lerp)
        this.ScreenChange();
      this.OnCurrentScreenChange(this._currentPage);
    }
  }

  public ScrollSnapBase.SelectionChangeStartEvent OnSelectionChangeStartEvent
  {
    get => this.m_OnSelectionChangeStartEvent;
    set => this.m_OnSelectionChangeStartEvent = value;
  }

  public ScrollSnapBase.SelectionPageChangedEvent OnSelectionPageChangedEvent
  {
    get => this.m_OnSelectionPageChangedEvent;
    set => this.m_OnSelectionPageChangedEvent = value;
  }

  public ScrollSnapBase.SelectionChangeEndEvent OnSelectionChangeEndEvent
  {
    get => this.m_OnSelectionChangeEndEvent;
    set => this.m_OnSelectionChangeEndEvent = value;
  }

  private void Awake()
  {
    if ((UnityEngine.Object) this._scroll_rect == (UnityEngine.Object) null)
      this._scroll_rect = this.gameObject.GetComponent<ScrollRect>();
    if ((bool) (UnityEngine.Object) this._scroll_rect.horizontalScrollbar && this._scroll_rect.horizontal)
      this._scroll_rect.horizontalScrollbar.gameObject.AddComponent<ScrollSnapScrollbarHelper>().ss = (IScrollSnap) this;
    if ((bool) (UnityEngine.Object) this._scroll_rect.verticalScrollbar && this._scroll_rect.vertical)
      this._scroll_rect.verticalScrollbar.gameObject.AddComponent<ScrollSnapScrollbarHelper>().ss = (IScrollSnap) this;
    this.panelDimensions = this.gameObject.GetComponent<RectTransform>().rect;
    if (this.StartingScreen < 0)
      this.StartingScreen = 0;
    this._screensContainer = this._scroll_rect.content;
    this.InitialiseChildObjects();
    if ((bool) (UnityEngine.Object) this.NextButton)
      this.NextButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.NextScreen()));
    if ((bool) (UnityEngine.Object) this.PrevButton)
      this.PrevButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.PreviousScreen()));
    this._isInfinite = (UnityEngine.Object) this.GetComponent<UI_InfiniteScroll>() != (UnityEngine.Object) null;
  }

  internal void InitialiseChildObjects()
  {
    if (this.ChildObjects != null && this.ChildObjects.Length != 0)
    {
      if (this._screensContainer.transform.childCount > 0)
      {
        Debug.LogError((object) "ScrollRect Content has children, this is not supported when using managed Child Objects\n Either remove the ScrollRect Content children or clear the ChildObjects array");
      }
      else
      {
        this.InitialiseChildObjectsFromArray();
        if (!((UnityEngine.Object) this.GetComponent<UI_InfiniteScroll>() != (UnityEngine.Object) null))
          return;
        this.GetComponent<UI_InfiniteScroll>().Init();
      }
    }
    else
      this.InitialiseChildObjectsFromScene();
  }

  internal void InitialiseChildObjectsFromScene()
  {
    int childCount = this._screensContainer.childCount;
    this.ChildObjects = new GameObject[childCount];
    for (int index = 0; index < childCount; ++index)
    {
      this.ChildObjects[index] = this._screensContainer.transform.GetChild(index).gameObject;
      if ((bool) (UnityEngine.Object) this.MaskArea && this.ChildObjects[index].activeSelf)
        this.ChildObjects[index].SetActive(false);
    }
  }

  internal void InitialiseChildObjectsFromArray()
  {
    int length = this.ChildObjects.Length;
    for (int index = 0; index < length; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ChildObjects[index]);
      if (this.UseParentTransform)
      {
        RectTransform component = gameObject.GetComponent<RectTransform>();
        component.SetPositionAndRotation(this._screensContainer.position, this._screensContainer.rotation);
        component.localScale = this._screensContainer.localScale;
      }
      gameObject.transform.SetParent(this._screensContainer.transform);
      this.ChildObjects[index] = gameObject;
      if ((bool) (UnityEngine.Object) this.MaskArea && this.ChildObjects[index].activeSelf)
        this.ChildObjects[index].SetActive(false);
    }
  }

  internal void UpdateVisible()
  {
    if (!(bool) (UnityEngine.Object) this.MaskArea || this.ChildObjects == null || this.ChildObjects.Length < 1 || this._screensContainer.childCount < 1)
      return;
    this._maskSize = this._isVertical ? this.MaskArea.rect.height : this.MaskArea.rect.width;
    this._halfNoVisibleItems = (int) Math.Round((double) this._maskSize / ((double) this._childSize * (double) this.MaskBuffer), MidpointRounding.AwayFromZero) / 2;
    this._bottomItem = this._topItem = 0;
    for (int index = this._halfNoVisibleItems + 1; index > 0; --index)
    {
      this._bottomItem = this._currentPage - index < 0 ? 0 : index;
      if (this._bottomItem > 0)
        break;
    }
    for (int index = this._halfNoVisibleItems + 1; index > 0; --index)
    {
      this._topItem = this._screensContainer.childCount - this._currentPage - index < 0 ? 0 : index;
      if (this._topItem > 0)
        break;
    }
    for (int index = this.CurrentPage - this._bottomItem; index < this.CurrentPage + this._topItem; ++index)
    {
      try
      {
        this.ChildObjects[index].SetActive(true);
      }
      catch
      {
        Debug.Log((object) $"Failed to setactive child [{index.ToString()}]");
      }
    }
    if (this._currentPage > this._halfNoVisibleItems)
      this.ChildObjects[this.CurrentPage - this._bottomItem].SetActive(false);
    if (this._screensContainer.childCount - this._currentPage <= this._topItem)
      return;
    this.ChildObjects[this.CurrentPage + this._topItem].SetActive(false);
  }

  public void NextScreen()
  {
    if (this._currentPage >= this._screens - 1 && !this._isInfinite)
      return;
    if (!this._lerp)
      this.StartScreenChange();
    this._lerp = true;
    this.CurrentPage = !this._isInfinite ? this._currentPage + 1 : this.GetPageforPosition((Vector3) this._screensContainer.anchoredPosition) + 1;
    this.GetPositionforPage(this._currentPage, ref this._lerp_target);
    this.ScreenChange();
  }

  public void PreviousScreen()
  {
    if (this._currentPage <= 0 && !this._isInfinite)
      return;
    if (!this._lerp)
      this.StartScreenChange();
    this._lerp = true;
    this.CurrentPage = !this._isInfinite ? this._currentPage - 1 : this.GetPageforPosition((Vector3) this._screensContainer.anchoredPosition) - 1;
    this.GetPositionforPage(this._currentPage, ref this._lerp_target);
    this.ScreenChange();
  }

  public void GoToScreen(int screenIndex)
  {
    if (screenIndex > this._screens - 1 || screenIndex < 0)
      return;
    if (!this._lerp)
      this.StartScreenChange();
    this._lerp = true;
    this.CurrentPage = screenIndex;
    this.GetPositionforPage(this._currentPage, ref this._lerp_target);
    this.ScreenChange();
  }

  internal int GetPageforPosition(Vector3 pos)
  {
    return !this._isVertical ? (int) Math.Round(((double) this._scrollStartPosition - (double) pos.x) / (double) this._childSize) : (int) Math.Round(((double) this._scrollStartPosition - (double) pos.y) / (double) this._childSize);
  }

  internal bool IsRectSettledOnaPage(Vector3 pos)
  {
    return !this._isVertical ? -(((double) pos.x - (double) this._scrollStartPosition) / (double) this._childSize) == (double) -(int) Math.Round(((double) pos.x - (double) this._scrollStartPosition) / (double) this._childSize) : -(((double) pos.y - (double) this._scrollStartPosition) / (double) this._childSize) == (double) -(int) Math.Round(((double) pos.y - (double) this._scrollStartPosition) / (double) this._childSize);
  }

  internal void GetPositionforPage(int page, ref Vector3 target)
  {
    this._childPos = -this._childSize * (float) page;
    if (this._isVertical)
    {
      this._infiniteOffset = (double) this._screensContainer.anchoredPosition.y < 0.0 ? -this._screensContainer.sizeDelta.y * (float) this._infiniteWindow : this._screensContainer.sizeDelta.y * (float) this._infiniteWindow;
      this._infiniteOffset = (double) this._infiniteOffset == 0.0 ? 0.0f : ((double) this._infiniteOffset < 0.0 ? this._infiniteOffset - this._childSize * (float) this._infiniteWindow : this._infiniteOffset + this._childSize * (float) this._infiniteWindow);
      target.y = this._childPos + this._scrollStartPosition + this._infiniteOffset;
    }
    else
    {
      this._infiniteOffset = (double) this._screensContainer.anchoredPosition.x < 0.0 ? -this._screensContainer.sizeDelta.x * (float) this._infiniteWindow : this._screensContainer.sizeDelta.x * (float) this._infiniteWindow;
      this._infiniteOffset = (double) this._infiniteOffset == 0.0 ? 0.0f : ((double) this._infiniteOffset < 0.0 ? this._infiniteOffset - this._childSize * (float) this._infiniteWindow : this._infiniteOffset + this._childSize * (float) this._infiniteWindow);
      target.x = this._childPos + this._scrollStartPosition + this._infiniteOffset;
    }
  }

  internal void ScrollToClosestElement()
  {
    this._lerp = true;
    this.CurrentPage = this.GetPageforPosition((Vector3) this._screensContainer.anchoredPosition);
    this.GetPositionforPage(this._currentPage, ref this._lerp_target);
    this.OnCurrentScreenChange(this._currentPage);
  }

  internal void OnCurrentScreenChange(int currentScreen)
  {
    this.ChangeBulletsInfo(currentScreen);
    this.ToggleNavigationButtons(currentScreen);
  }

  private void ChangeBulletsInfo(int targetScreen)
  {
    if (!(bool) (UnityEngine.Object) this.Pagination)
      return;
    for (int index = 0; index < this.Pagination.transform.childCount; ++index)
      this.Pagination.transform.GetChild(index).GetComponent<Toggle>().isOn = targetScreen == index;
  }

  private void ToggleNavigationButtons(int targetScreen)
  {
    if (this._isInfinite)
      return;
    if ((bool) (UnityEngine.Object) this.PrevButton)
      this.PrevButton.GetComponent<Button>().interactable = targetScreen > 0;
    if (!(bool) (UnityEngine.Object) this.NextButton)
      return;
    this.NextButton.GetComponent<Button>().interactable = targetScreen < this._screensContainer.transform.childCount - 1;
  }

  private void OnValidate()
  {
    if ((UnityEngine.Object) this._scroll_rect == (UnityEngine.Object) null)
      this._scroll_rect = this.GetComponent<ScrollRect>();
    if (!this._scroll_rect.horizontal && !this._scroll_rect.vertical)
      Debug.LogError((object) "ScrollRect has to have a direction, please select either Horizontal OR Vertical with the appropriate control.");
    if (this._scroll_rect.horizontal && this._scroll_rect.vertical)
      Debug.LogError((object) "ScrollRect has to be unidirectional, only use either Horizontal or Vertical on the ScrollRect, NOT both.");
    RectTransform content = this.gameObject.GetComponent<ScrollRect>().content;
    if ((UnityEngine.Object) content != (UnityEngine.Object) null)
    {
      int childCount = content.childCount;
      if (childCount != 0 || this.ChildObjects != null)
      {
        int num = this.ChildObjects == null || this.ChildObjects.Length == 0 ? childCount : this.ChildObjects.Length;
        if (this.StartingScreen > num - 1)
          this.StartingScreen = num - 1;
        if (this.StartingScreen < 0)
          this.StartingScreen = 0;
      }
    }
    if ((double) this.MaskBuffer <= 0.0)
      this.MaskBuffer = 1f;
    if ((double) this.PageStep < 0.0)
      this.PageStep = 0.0f;
    if ((double) this.PageStep > 8.0)
      this.PageStep = 9f;
    UI_InfiniteScroll component = this.GetComponent<UI_InfiniteScroll>();
    if (this.ChildObjects == null || this.ChildObjects.Length == 0 || !((UnityEngine.Object) component != (UnityEngine.Object) null) || component.InitByUser)
      return;
    Debug.LogError((object) $"[{this.gameObject.name}]When using procedural children with a ScrollSnap (Adding Prefab ChildObjects) and the Infinite Scroll component\nYou must set the 'InitByUser' option to true, to enable late initialising");
  }

  public void StartScreenChange()
  {
    if (this._startEventCalled)
      return;
    this._suspendEvents = true;
    this._startEventCalled = true;
    this._endEventCalled = false;
    this.OnSelectionChangeStartEvent.Invoke();
  }

  internal void ScreenChange() => this.OnSelectionPageChangedEvent.Invoke(this._currentPage);

  internal void EndScreenChange()
  {
    if (this._endEventCalled)
      return;
    this._suspendEvents = false;
    this._endEventCalled = true;
    this._startEventCalled = false;
    this._settled = true;
    this.OnSelectionChangeEndEvent.Invoke(this._currentPage);
  }

  public Transform CurrentPageObject() => this._screensContainer.GetChild(this.CurrentPage);

  public void CurrentPageObject(out Transform returnObject)
  {
    returnObject = this._screensContainer.GetChild(this.CurrentPage);
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    this._pointerDown = true;
    this._settled = false;
    this.StartScreenChange();
    this._startPosition = (Vector3) this._screensContainer.anchoredPosition;
  }

  public void OnDrag(PointerEventData eventData) => this._lerp = false;

  public virtual void OnEndDrag(PointerEventData eventData)
  {
  }

  int IScrollSnap.CurrentPage()
  {
    return this.CurrentPage = this.GetPageforPosition((Vector3) this._screensContainer.anchoredPosition);
  }

  public void SetLerp(bool value) => this._lerp = value;

  public void ChangePage(int page) => this.GoToScreen(page);

  public void OnPointerClick(PointerEventData eventData)
  {
    Vector2 anchoredPosition = this._screensContainer.anchoredPosition;
  }

  [Serializable]
  public class SelectionChangeStartEvent : UnityEvent
  {
  }

  [Serializable]
  public class SelectionPageChangedEvent : UnityEvent<int>
  {
  }

  [Serializable]
  public class SelectionChangeEndEvent : UnityEvent<int>
  {
  }
}
