// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopListView2
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UniRx.Async;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace SuperScrollView;

[RequireComponent(typeof (Canvas))]
[RequireComponent(typeof (GraphicRaycaster))]
public class LoopListView2 : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  private Dictionary<string, ItemPool> mItemPoolDict = new Dictionary<string, ItemPool>();
  private List<ItemPool> mItemPoolList = new List<ItemPool>();
  [SerializeField]
  private List<ItemPrefabConfData> mItemPrefabDataList = new List<ItemPrefabConfData>();
  [SerializeField]
  private ListItemArrangeType mArrangeType;
  private List<LoopListViewItem2> mItemList = new List<LoopListViewItem2>();
  private RectTransform mContainerTrans;
  private ScrollRect mScrollRect;
  private RectTransform mScrollRectTransform;
  private RectTransform mViewPortRectTransform;
  private float mItemDefaultWithPaddingSize = 20f;
  private int mItemTotalCount;
  private bool mIsVertList;
  private Func<LoopListView2, int, LoopListViewItem2> mOnGetItemByIndex;
  private Vector3[] mItemWorldCorners = new Vector3[4];
  private Vector3[] mViewPortRectLocalCorners = new Vector3[4];
  private int mCurReadyMinItemIndex;
  private int mCurReadyMaxItemIndex;
  private bool mNeedCheckNextMinItem = true;
  private bool mNeedCheckNextMaxItem = true;
  private ItemPosMgr mItemPosMgr;
  private float mDistanceForRecycle0 = 300f;
  private float mDistanceForNew0 = 200f;
  private float mDistanceForRecycle1 = 300f;
  private float mDistanceForNew1 = 200f;
  [SerializeField]
  private bool mSupportScrollBar = true;
  [SerializeField]
  private bool mNotRecycleItemInDraging;
  [SerializeField]
  private float mBottomSpace;
  [SerializeField]
  private float mTopPadding;
  private bool mIsDraging;
  private PointerEventData mPointerEventData;
  public Action mOnBeginDragAction;
  public Action mOnDragingAction;
  public Action mOnEndDragAction;
  private int mLastItemIndex;
  private float mLastItemPadding;
  private float mSmoothDumpVel;
  private float mSmoothDumpRate = 0.1f;
  private float mSnapFinishThreshold = 1f;
  private float mSnapVecThreshold = 145f;
  private float mSnapMoveDefaultMaxAbsVec = 3400f;
  [SerializeField]
  private bool mItemSnapEnable;
  private Vector3 mLastFrameContainerPos = Vector3.zero;
  public Action<LoopListView2, LoopListViewItem2> mOnSnapItemFinished;
  public Action<LoopListView2, LoopListViewItem2> mOnSnapNearestChanged;
  private int mCurSnapNearestItemIndex = -1;
  private Vector2 mAdjustedVec;
  private bool mNeedAdjustVec;
  private int mLeftSnapUpdateExtraCount = 1;
  [SerializeField]
  private Vector2 mViewPortSnapPivot = Vector2.zero;
  [SerializeField]
  private Vector2 mItemSnapPivot = Vector2.zero;
  private ClickEventListener mScrollBarClickEventListener;
  private LoopListView2.SnapData mCurSnapData = new LoopListView2.SnapData();
  private Vector3 mLastSnapCheckPos = Vector3.zero;
  private bool mListViewInited;
  private int mListUpdateCheckFrameCount;
  public Action<LoopListView2> OnListViewStart;
  private bool mUseBetterType;
  private Func<int, string> mOnGetItemNameByIndex;
  private Action<int, LoopListViewItem2> mOnRefreshItem;
  private Func<int, bool> mIsCreateItem;

  public ListItemArrangeType ArrangeType
  {
    get => this.mArrangeType;
    set => this.mArrangeType = value;
  }

  public float TopPadding
  {
    get => this.mTopPadding;
    set
    {
      if ((double) this.mTopPadding == (double) value)
        return;
      this.mTopPadding = value;
      this.UpdateContentSize();
      this.UpdateAllShownItemsPos();
    }
  }

  public List<ItemPrefabConfData> ItemPrefabDataList => this.mItemPrefabDataList;

  public List<LoopListViewItem2> ItemList => this.mItemList;

  public int ItemShowCount
  {
    get
    {
      List<LoopListViewItem2> mItemList = this.mItemList;
      return mItemList?.Count ?? 0;
    }
  }

  public bool IsVertList => this.mIsVertList;

  public int ItemTotalCount => this.mItemTotalCount;

  public RectTransform ContainerTrans => this.mContainerTrans;

  public ScrollRect ScrollRect => this.mScrollRect;

  public bool IsDraging => this.mIsDraging;

  public bool ItemSnapEnable
  {
    get => this.mItemSnapEnable;
    set => this.mItemSnapEnable = value;
  }

  public bool SupportScrollBar
  {
    get => this.mSupportScrollBar;
    set => this.mSupportScrollBar = value;
  }

  public float SnapMoveDefaultMaxAbsVec
  {
    get => this.mSnapMoveDefaultMaxAbsVec;
    set => this.mSnapMoveDefaultMaxAbsVec = value;
  }

  public ItemPrefabConfData GetItemPrefabConfData(string prefabName)
  {
    foreach (ItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
    {
      if ((UnityEngine.Object) mItemPrefabData.mItemPrefab == (UnityEngine.Object) null)
        Debug.LogError((object) "A item prefab is null ");
      else if (prefabName == mItemPrefabData.mItemPrefab.name)
        return mItemPrefabData;
    }
    return (ItemPrefabConfData) null;
  }

  public ItemPrefabConfData GetFirstItemPrefab()
  {
    if (!LinqExtensions.IsNullOrEmpty<ItemPrefabConfData>((IList<ItemPrefabConfData>) this.mItemPrefabDataList))
      return this.mItemPrefabDataList[0];
    Debug.LogError((object) "[LoopListView2]=>mItemPrefabDataList==null");
    return (ItemPrefabConfData) null;
  }

  public void OnItemPrefabChanged(string prefabName)
  {
    ItemPrefabConfData itemPrefabConfData = this.GetItemPrefabConfData(prefabName);
    if (itemPrefabConfData == null)
      return;
    ItemPool itemPool = (ItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(prefabName, out itemPool))
      return;
    int firstItemIndex = -1;
    Vector3 pos = Vector3.zero;
    if (this.mItemList.Count > 0)
    {
      firstItemIndex = this.mItemList[0].ItemIndex;
      pos = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
    }
    this.RecycleAllItem();
    this.ClearAllTmpRecycledItem();
    UniTaskExtensions.Forget(itemPool.DestroyAllItem());
    itemPool.Init(itemPrefabConfData.mItemPrefab, this, itemPrefabConfData.mPadding, itemPrefabConfData.mStartPosOffset, itemPrefabConfData.mInitCreateCount, this.mContainerTrans);
    if (firstItemIndex < 0)
      return;
    this.RefreshAllShownItemWithFirstIndexAndPos(firstItemIndex, pos);
  }

  public void UpdateCompositeItemCount()
  {
    if (LinqExtensions.IsNullOrEmpty<ItemPrefabConfData>((IList<ItemPrefabConfData>) this.mItemPrefabDataList))
      return;
    this.mViewPortRectTransform.ForceUpdateRectTransforms();
    for (int index = 0; index < this.mItemPrefabDataList.Count; ++index)
    {
      ItemPrefabConfData mItemPrefabData = this.mItemPrefabDataList[index];
      if (mItemPrefabData == null)
        return;
      GameObject mItemPrefab = mItemPrefabData.mItemPrefab;
      LoopListViewItem2 loopListViewItem2 = mItemPrefab.GetComponent<LoopListViewItem2>();
      if ((UnityEngine.Object) loopListViewItem2 == (UnityEngine.Object) null)
        loopListViewItem2 = mItemPrefab.AddComponent<LoopListViewItem2>();
      loopListViewItem2.UpdateCompositeItemCount();
    }
    this.RecycleAllItem();
    Dictionary<string, ItemPool> mItemPoolDict = this.mItemPoolDict;
    if (mItemPoolDict != null)
      LinqExtensions.ForEach<KeyValuePair<string, ItemPool>>((IEnumerable<KeyValuePair<string, ItemPool>>) mItemPoolDict, (Action<KeyValuePair<string, ItemPool>>) (x => x.Value?.ForceRefreshCompositeItemPos()));
    this.RefreshAllShownItem();
  }

  private void SetLoopListViewDefaultParam()
  {
    if (LinqExtensions.IsNullOrEmpty<ItemPrefabConfData>((IList<ItemPrefabConfData>) this.mItemPrefabDataList))
      return;
    float num1 = 0.0f;
    for (int index = 0; index < this.mItemPrefabDataList.Count; ++index)
    {
      GameObject mItemPrefab = this.mItemPrefabDataList[index].mItemPrefab;
      Rect rect;
      double num2;
      if (!this.mIsVertList)
      {
        rect = mItemPrefab.GetComponent<RectTransform>().rect;
        num2 = (double) rect.width;
      }
      else
      {
        rect = mItemPrefab.GetComponent<RectTransform>().rect;
        num2 = (double) rect.height;
      }
      double mPadding = (double) this.mItemPrefabDataList[index].mPadding;
      float num3 = (float) (num2 + mPadding);
      if ((double) num3 > (double) num1)
        num1 = num3;
    }
    if ((double) num1 <= 0.0)
      return;
    this.mItemDefaultWithPaddingSize = num1;
    this.mDistanceForRecycle0 = num1 + 20f;
    this.mDistanceForNew0 = num1;
    this.mDistanceForRecycle1 = num1 + 20f;
    this.mDistanceForNew1 = num1;
  }

  public void InitListView(
    int itemTotalCount,
    Func<LoopListView2, int, LoopListViewItem2> onGetItemByIndex,
    LoopListViewInitParam initParam = null)
  {
    this.mUseBetterType = false;
    if (initParam != null)
    {
      this.mDistanceForRecycle0 = initParam.mDistanceForRecycle0;
      this.mDistanceForNew0 = initParam.mDistanceForNew0;
      this.mDistanceForRecycle1 = initParam.mDistanceForRecycle1;
      this.mDistanceForNew1 = initParam.mDistanceForNew1;
      this.mSmoothDumpRate = initParam.mSmoothDumpRate;
      this.mSnapFinishThreshold = initParam.mSnapFinishThreshold;
      this.mSnapVecThreshold = initParam.mSnapVecThreshold;
      this.mItemDefaultWithPaddingSize = initParam.mItemDefaultWithPaddingSize;
    }
    this.mScrollRect = this.gameObject.GetComponent<ScrollRect>();
    if ((UnityEngine.Object) this.mScrollRect == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "ListView Init Failed! ScrollRect component not found!");
    }
    else
    {
      this.mCurSnapData.Clear();
      this.mScrollRectTransform = this.mScrollRect.GetComponent<RectTransform>();
      this.mContainerTrans = this.mScrollRect.content;
      this.mViewPortRectTransform = this.mScrollRect.viewport;
      if ((UnityEngine.Object) this.mViewPortRectTransform == (UnityEngine.Object) null)
        this.mViewPortRectTransform = this.mScrollRectTransform;
      if (this.mScrollRect.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.horizontalScrollbar != (UnityEngine.Object) null)
        Debug.LogError((object) "ScrollRect.horizontalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
      if (this.mScrollRect.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.verticalScrollbar != (UnityEngine.Object) null)
        Debug.LogError((object) "ScrollRect.verticalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
      this.mIsVertList = this.mArrangeType == ListItemArrangeType.TopToBottom || this.mArrangeType == ListItemArrangeType.BottomToTop;
      this.mScrollRect.horizontal = !this.mIsVertList;
      this.mScrollRect.vertical = this.mIsVertList;
      if (initParam == null || (double) initParam.mItemDefaultWithPaddingSize == 0.0)
        this.SetLoopListViewDefaultParam();
      if ((double) this.mDistanceForRecycle0 <= (double) this.mDistanceForNew0)
        Debug.LogError((object) "mDistanceForRecycle0 should be bigger than mDistanceForNew0");
      if ((double) this.mDistanceForRecycle1 <= (double) this.mDistanceForNew1)
        Debug.LogError((object) "mDistanceForRecycle1 should be bigger than mDistanceForNew1");
      this.mItemPosMgr = new ItemPosMgr(this.mItemDefaultWithPaddingSize);
      this.SetScrollbarListener();
      this.AdjustPivot(this.mViewPortRectTransform);
      this.AdjustAnchor(this.mContainerTrans);
      this.AdjustContainerPivot(this.mContainerTrans);
      this.InitItemPool();
      this.mOnGetItemByIndex = onGetItemByIndex;
      if (this.mListViewInited)
        Debug.LogError((object) "LoopListView2.InitListView method can be called only once.");
      this.mListViewInited = true;
      this.ResetListView();
      this.mCurSnapData.Clear();
      this.mItemTotalCount = itemTotalCount;
      if (this.mItemTotalCount < 0)
        this.mSupportScrollBar = false;
      if (this.mSupportScrollBar)
        this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
      else
        this.mItemPosMgr.SetItemMaxCount(0);
      this.mCurReadyMaxItemIndex = 0;
      this.mCurReadyMinItemIndex = 0;
      this.mLeftSnapUpdateExtraCount = 1;
      this.mNeedCheckNextMaxItem = true;
      this.mNeedCheckNextMinItem = true;
      this.UpdateContentSize();
      this.UpdateAllShownItemsPos();
    }
  }

  public void InitListView2(
    int itemTotalCount,
    Action<int, LoopListViewItem2> onRefreshFun,
    Func<int, bool> isCreateItemFun,
    Func<int, string> onGetItemNameFun = null,
    LoopListViewInitParam initParam = null)
  {
    if (initParam != null)
    {
      this.mDistanceForRecycle0 = initParam.mDistanceForRecycle0;
      this.mDistanceForNew0 = initParam.mDistanceForNew0;
      this.mDistanceForRecycle1 = initParam.mDistanceForRecycle1;
      this.mDistanceForNew1 = initParam.mDistanceForNew1;
      this.mSmoothDumpRate = initParam.mSmoothDumpRate;
      this.mSnapFinishThreshold = initParam.mSnapFinishThreshold;
      this.mSnapVecThreshold = initParam.mSnapVecThreshold;
      this.mItemDefaultWithPaddingSize = initParam.mItemDefaultWithPaddingSize;
    }
    this.mScrollRect = this.gameObject.GetComponent<ScrollRect>();
    if ((UnityEngine.Object) this.mScrollRect == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "ListView Init Failed! ScrollRect component not found!");
    }
    else
    {
      this.mUseBetterType = true;
      this.mCurSnapData.Clear();
      this.mScrollRectTransform = this.mScrollRect.GetComponent<RectTransform>();
      this.mContainerTrans = this.mScrollRect.content;
      this.mViewPortRectTransform = this.mScrollRect.viewport;
      if ((UnityEngine.Object) this.mViewPortRectTransform == (UnityEngine.Object) null)
        this.mViewPortRectTransform = this.mScrollRectTransform;
      if (this.mScrollRect.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.horizontalScrollbar != (UnityEngine.Object) null)
        Debug.LogError((object) "ScrollRect.horizontalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
      if (this.mScrollRect.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.verticalScrollbar != (UnityEngine.Object) null)
        Debug.LogError((object) "ScrollRect.verticalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
      this.mIsVertList = this.mArrangeType == ListItemArrangeType.TopToBottom || this.mArrangeType == ListItemArrangeType.BottomToTop;
      this.mScrollRect.horizontal = !this.mIsVertList;
      this.mScrollRect.vertical = this.mIsVertList;
      if (initParam == null || (double) initParam.mItemDefaultWithPaddingSize == 0.0)
        this.SetLoopListViewDefaultParam();
      if ((double) this.mDistanceForRecycle0 <= (double) this.mDistanceForNew0)
        Debug.LogError((object) "mDistanceForRecycle0 should be bigger than mDistanceForNew0");
      if ((double) this.mDistanceForRecycle1 <= (double) this.mDistanceForNew1)
        Debug.LogError((object) "mDistanceForRecycle1 should be bigger than mDistanceForNew1");
      this.mItemPosMgr = new ItemPosMgr(this.mItemDefaultWithPaddingSize);
      this.SetScrollbarListener();
      this.AdjustPivot(this.mViewPortRectTransform);
      this.AdjustAnchor(this.mContainerTrans);
      this.AdjustContainerPivot(this.mContainerTrans);
      this.InitItemPool();
      this.mIsCreateItem = isCreateItemFun;
      this.mOnRefreshItem = onRefreshFun;
      this.mOnGetItemNameByIndex = onGetItemNameFun;
      if (this.mListViewInited)
        Debug.LogError((object) "LoopListView2.InitListView method can be called only once.");
      this.mListViewInited = true;
      this.ResetListView();
      this.mCurSnapData.Clear();
      this.mItemTotalCount = itemTotalCount;
      if (this.mItemTotalCount < 0)
        this.mSupportScrollBar = false;
      if (this.mSupportScrollBar)
        this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
      else
        this.mItemPosMgr.SetItemMaxCount(0);
      this.mCurReadyMaxItemIndex = 0;
      this.mCurReadyMinItemIndex = 0;
      this.mLeftSnapUpdateExtraCount = 1;
      this.mNeedCheckNextMaxItem = true;
      this.mNeedCheckNextMinItem = true;
      this.UpdateContentSize();
      this.UpdateAllShownItemsPos();
    }
  }

  private void Start()
  {
    if (this.OnListViewStart == null)
      return;
    this.OnListViewStart(this);
  }

  private void SetScrollbarListener()
  {
    this.mScrollBarClickEventListener = (ClickEventListener) null;
    Scrollbar scrollbar = (Scrollbar) null;
    if (this.mIsVertList && (UnityEngine.Object) this.mScrollRect.verticalScrollbar != (UnityEngine.Object) null)
      scrollbar = this.mScrollRect.verticalScrollbar;
    if (!this.mIsVertList && (UnityEngine.Object) this.mScrollRect.horizontalScrollbar != (UnityEngine.Object) null)
      scrollbar = this.mScrollRect.horizontalScrollbar;
    if ((UnityEngine.Object) scrollbar == (UnityEngine.Object) null)
      return;
    ClickEventListener clickEventListener = ClickEventListener.Get(scrollbar.gameObject);
    this.mScrollBarClickEventListener = clickEventListener;
    clickEventListener.SetPointerUpHandler(new Action<GameObject>(this.OnPointerUpInScrollBar));
    clickEventListener.SetPointerDownHandler(new Action<GameObject>(this.OnPointerDownInScrollBar));
  }

  private void OnPointerDownInScrollBar(GameObject obj) => this.mCurSnapData.Clear();

  private void OnPointerUpInScrollBar(GameObject obj) => this.ForceSnapUpdateCheck();

  public void ResetListView(bool resetPos = true)
  {
    this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
    if (resetPos)
      this.mContainerTrans.anchoredPosition3D = Vector3.zero;
    this.ForceSnapUpdateCheck();
  }

  public void SetListItemCount(int itemCount, bool resetPos = false)
  {
    if (itemCount == this.mItemTotalCount)
      return;
    this.mCurSnapData.Clear();
    this.mItemTotalCount = itemCount;
    if (this.mItemTotalCount < 0)
      this.mSupportScrollBar = false;
    if (this.mSupportScrollBar)
      this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
    else
      this.mItemPosMgr.SetItemMaxCount(0);
    if (this.mItemTotalCount == 0)
    {
      this.mCurReadyMaxItemIndex = 0;
      this.mCurReadyMinItemIndex = 0;
      this.mNeedCheckNextMaxItem = false;
      this.mNeedCheckNextMinItem = false;
      this.RecycleAllItem();
      this.ClearAllTmpRecycledItem();
      this.UpdateContentSize();
    }
    else
    {
      if (this.mCurReadyMaxItemIndex >= this.mItemTotalCount)
        this.mCurReadyMaxItemIndex = this.mItemTotalCount - 1;
      this.mLeftSnapUpdateExtraCount = 1;
      this.mNeedCheckNextMaxItem = true;
      this.mNeedCheckNextMinItem = true;
      if (resetPos)
        this.MovePanelToItemIndex(0);
      else if (this.mItemList.Count == 0)
      {
        this.UpdateContentSize();
        this.UpdateAllShownItemsPos();
      }
      else
      {
        int itemIndex = this.mItemTotalCount - 1;
        if (this.mItemList[this.mItemList.Count - 1].ItemIndex <= itemIndex)
        {
          this.UpdateContentSize();
          this.UpdateAllShownItemsPos();
        }
        else
          this.MovePanelToItemIndex(itemIndex);
      }
    }
  }

  public LoopListViewItem2 GetShownItemByItemIndex(int itemIndex)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return (LoopListViewItem2) null;
    return itemIndex < this.mItemList[0].ItemIndex || itemIndex > this.mItemList[count - 1].ItemIndex ? (LoopListViewItem2) null : this.mItemList[itemIndex - this.mItemList[0].ItemIndex];
  }

  public LoopListViewItem2 GetShownItemNearestItemIndex(int itemIndex)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return (LoopListViewItem2) null;
    if (itemIndex < this.mItemList[0].ItemIndex)
      return this.mItemList[0];
    return itemIndex > this.mItemList[count - 1].ItemIndex ? this.mItemList[count - 1] : this.mItemList[itemIndex - this.mItemList[0].ItemIndex];
  }

  public int ShownItemCount => this.mItemList.Count;

  public float ViewPortSize
  {
    get
    {
      return this.mIsVertList ? this.mViewPortRectTransform.rect.height : this.mViewPortRectTransform.rect.width;
    }
  }

  public float ViewPortWidth => this.mViewPortRectTransform.rect.width;

  public float ViewPortHeight => this.mViewPortRectTransform.rect.height;

  public LoopListViewItem2 GetShownItemByIndex(int index)
  {
    int count = this.mItemList.Count;
    return index < 0 || index >= count ? (LoopListViewItem2) null : this.mItemList[index];
  }

  public LoopListViewItem2 GetShownItemByIndexWithoutCheck(int index) => this.mItemList[index];

  public int GetIndexInShownItemList(LoopListViewItem2 item)
  {
    if ((UnityEngine.Object) item == (UnityEngine.Object) null)
      return -1;
    int count = this.mItemList.Count;
    if (count == 0)
      return -1;
    for (int index = 0; index < count; ++index)
    {
      if ((UnityEngine.Object) this.mItemList[index] == (UnityEngine.Object) item)
        return index;
    }
    return -1;
  }

  public void DoActionForEachShownItem(Action<LoopListViewItem2, object> action, object param)
  {
    if (action == null)
      return;
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    for (int index = 0; index < count; ++index)
      action(this.mItemList[index], param);
  }

  public int GetPrefabShowCount(string prefabName)
  {
    if (this.GetItemPrefabConfData(prefabName) == null)
      return 0;
    ItemPool itemPool = (ItemPool) null;
    return !this.mItemPoolDict.TryGetValue(prefabName, out itemPool) ? 0 : itemPool.GetItemShowCount();
  }

  public LoopListViewItem2 NewListViewItem(string itemPrefabName = "")
  {
    if (string.IsNullOrEmpty(itemPrefabName))
    {
      if (this.mItemPoolDict.Count > 1)
      {
        Debug.LogError((object) "循环池子Item数量有多个,参数不可为空");
        return (LoopListViewItem2) null;
      }
      itemPrefabName = this.mItemPoolDict.First<KeyValuePair<string, ItemPool>>().Key;
    }
    ItemPool itemPool = (ItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(itemPrefabName, out itemPool))
      return (LoopListViewItem2) null;
    bool GetFromCache;
    LoopListViewItem2 loopListViewItem2 = itemPool.GetItem(out GetFromCache);
    RectTransform cachedRectTransform = loopListViewItem2.CachedRectTransform;
    if (!GetFromCache)
      cachedRectTransform.SetParent((Transform) this.mContainerTrans);
    cachedRectTransform.localScale = Vector3.one;
    cachedRectTransform.anchoredPosition3D = Vector3.zero;
    cachedRectTransform.localEulerAngles = Vector3.zero;
    loopListViewItem2.ParentListView = this;
    return loopListViewItem2;
  }

  public void OnItemSizeChanged(int itemIndex)
  {
    LoopListViewItem2 shownItemByItemIndex = this.GetShownItemByItemIndex(itemIndex);
    if ((UnityEngine.Object) shownItemByItemIndex == (UnityEngine.Object) null)
      return;
    if (this.mSupportScrollBar)
    {
      if (this.mIsVertList)
        this.SetItemSize(itemIndex, shownItemByItemIndex.CachedRectTransform.rect.height, shownItemByItemIndex.Padding);
      else
        this.SetItemSize(itemIndex, shownItemByItemIndex.CachedRectTransform.rect.width, shownItemByItemIndex.Padding);
    }
    this.UpdateContentSize();
    this.UpdateAllShownItemsPos();
  }

  public void RefreshItemByItemIndex(int itemIndex)
  {
    int count = this.mItemList.Count;
    if (count == 0 || itemIndex < this.mItemList[0].ItemIndex || itemIndex > this.mItemList[count - 1].ItemIndex)
      return;
    int itemIndex1 = this.mItemList[0].ItemIndex;
    int index = itemIndex - itemIndex1;
    LoopListViewItem2 mItem = this.mItemList[index];
    Vector3 anchoredPosition3D = mItem.CachedRectTransform.anchoredPosition3D;
    this.RecycleItemTmp(mItem);
    LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(itemIndex);
    if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
    {
      this.RefreshAllShownItemWithFirstIndex(itemIndex1);
    }
    else
    {
      this.mItemList[index] = newItemByIndex;
      if (this.mIsVertList)
      {
        anchoredPosition3D.x = newItemByIndex.StartPosOffset;
        if (this.mArrangeType == ListItemArrangeType.TopToBottom && itemIndex == 0)
          anchoredPosition3D.y += Mathf.Max(this.mTopPadding, 0.0f);
      }
      else
        anchoredPosition3D.y = newItemByIndex.StartPosOffset;
      newItemByIndex.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
      this.OnItemSizeChanged(itemIndex);
      this.ClearAllTmpRecycledItem();
    }
  }

  public void FinishSnapImmediately() => this.UpdateSnapMove(true);

  public void MovePanelToItemIndex(int itemIndex, float offset = 0.0f, bool ignoreDistanceClamp = true)
  {
    this.mScrollRect.StopMovement();
    this.mCurSnapData.Clear();
    if (this.mItemTotalCount == 0 || itemIndex < 0 && this.mItemTotalCount > 0)
      return;
    if (this.mIsVertList)
    {
      if ((double) this.mContainerTrans.rect.height <= (double) this.ViewPortHeight)
        return;
    }
    else if ((double) this.mContainerTrans.rect.width <= (double) this.ViewPortWidth)
      return;
    if (this.mItemTotalCount > 0 && itemIndex >= this.mItemTotalCount)
      itemIndex = this.mItemTotalCount - 1;
    if ((double) offset < 0.0)
      offset = 0.0f;
    Vector3 zero = Vector3.zero;
    float viewPortSize = this.ViewPortSize;
    if ((double) offset > (double) viewPortSize)
      offset = viewPortSize;
    Vector3 anchoredPosition3D1 = this.mContainerTrans.anchoredPosition3D;
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      if (this.mSupportScrollBar)
      {
        float itemPos = this.GetItemPos(itemIndex);
        zero.y = -itemPos;
        Vector3 anchoredPosition3D2 = this.mContainerTrans.anchoredPosition3D with
        {
          y = itemPos - offset - this.mTopPadding
        };
        if (!ignoreDistanceClamp)
        {
          float contentPanelSize = this.GetContentPanelSize();
          float viewPortHeight = this.ViewPortHeight;
          if ((double) contentPanelSize > (double) viewPortHeight)
          {
            float num = contentPanelSize - viewPortHeight;
            if ((double) anchoredPosition3D2.y > (double) num)
              anchoredPosition3D2.y = num;
            if ((double) anchoredPosition3D2.y < 0.0)
              anchoredPosition3D2.y = 0.0f;
          }
        }
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D2;
      }
      else
      {
        float num = this.mContainerTrans.anchoredPosition3D.y;
        if ((double) num < 0.0)
          num = 0.0f;
        zero.y = -num - offset;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      float num = this.mContainerTrans.anchoredPosition3D.y;
      if ((double) num > 0.0)
        num = 0.0f;
      zero.y = -num + offset;
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      float num = this.mContainerTrans.anchoredPosition3D.x;
      if ((double) num > 0.0)
        num = 0.0f;
      zero.x = -num + offset;
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      float num = this.mContainerTrans.anchoredPosition3D.x;
      if ((double) num < 0.0)
        num = 0.0f;
      zero.x = -num - offset;
    }
    if (!ignoreDistanceClamp)
    {
      Vector3 anchoredPosition3D3 = this.mContainerTrans.anchoredPosition3D;
      float num = !this.mIsVertList ? Mathf.Abs(anchoredPosition3D1.x - anchoredPosition3D3.x) : Mathf.Abs(anchoredPosition3D1.y - anchoredPosition3D3.y);
      if (this.mItemList.Count > 0 && (double) num < (double) this.ViewPortSize)
      {
        this.UpdateContentSize();
        this.UpdateListView(this.mDistanceForRecycle0, this.mDistanceForRecycle1, this.mDistanceForNew0, this.mDistanceForNew1);
        this.AdjustPanelPos();
        this.ClearAllTmpRecycledItem();
        this.ForceSnapUpdateCheck();
        this.UpdateSnapMove(forceSendEvent: true);
        return;
      }
    }
    this.RecycleAllItem();
    LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(itemIndex);
    if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
    {
      this.ClearAllTmpRecycledItem();
    }
    else
    {
      if (this.mIsVertList)
        zero.x = newItemByIndex.StartPosOffset;
      else
        zero.y = newItemByIndex.StartPosOffset;
      newItemByIndex.CachedRectTransform.anchoredPosition3D = zero;
      if (this.mSupportScrollBar)
      {
        if (this.mIsVertList)
          this.SetItemSize(itemIndex, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
        else
          this.SetItemSize(itemIndex, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
      }
      this.mItemList.Add(newItemByIndex);
      this.UpdateContentSize();
      this.UpdateListView(this.mDistanceForRecycle0, this.mDistanceForRecycle1, this.mDistanceForNew0, this.mDistanceForNew1);
      this.AdjustPanelPos();
      this.ClearAllTmpRecycledItem();
      this.ForceSnapUpdateCheck();
      this.UpdateSnapMove(forceSendEvent: true);
    }
  }

  public void RefreshAllShownItem()
  {
    if (this.mItemList.Count == 0)
      return;
    this.RefreshAllShownItemWithFirstIndex(this.mItemList[0].ItemIndex);
  }

  public void RefreshAllShownItemWithFirstIndex(int firstItemIndex)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
    this.RecycleAllItem();
    for (int index1 = 0; index1 < count; ++index1)
    {
      int index2 = firstItemIndex + index1;
      LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(index2);
      if (!((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null))
      {
        if (this.mIsVertList)
          anchoredPosition3D.x = newItemByIndex.StartPosOffset;
        else
          anchoredPosition3D.y = newItemByIndex.StartPosOffset;
        newItemByIndex.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
        Rect rect;
        if (this.mSupportScrollBar)
        {
          if (this.mIsVertList)
          {
            int itemIndex = index2;
            rect = newItemByIndex.CachedRectTransform.rect;
            double height = (double) rect.height;
            double padding = (double) newItemByIndex.Padding;
            this.SetItemSize(itemIndex, (float) height, (float) padding);
          }
          else
          {
            int itemIndex = index2;
            rect = newItemByIndex.CachedRectTransform.rect;
            double width = (double) rect.width;
            double padding = (double) newItemByIndex.Padding;
            this.SetItemSize(itemIndex, (float) width, (float) padding);
          }
        }
        this.mItemList.Add(newItemByIndex);
      }
      else
        break;
    }
    this.UpdateContentSize();
    this.UpdateAllShownItemsPos();
    this.ClearAllTmpRecycledItem();
  }

  public void RefreshAllShownItemWithFirstIndexAndPos(int firstItemIndex, Vector3 pos)
  {
    this.RecycleAllItem();
    LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(firstItemIndex);
    if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
      return;
    if (this.mIsVertList)
      pos.x = newItemByIndex.StartPosOffset;
    else
      pos.y = newItemByIndex.StartPosOffset;
    newItemByIndex.CachedRectTransform.anchoredPosition3D = pos;
    if (this.mSupportScrollBar)
    {
      if (this.mIsVertList)
        this.SetItemSize(firstItemIndex, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
      else
        this.SetItemSize(firstItemIndex, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
    }
    this.mItemList.Add(newItemByIndex);
    this.UpdateContentSize();
    this.UpdateAllShownItemsPos();
    this.UpdateListView(this.mDistanceForRecycle0, this.mDistanceForRecycle1, this.mDistanceForNew0, this.mDistanceForNew1);
    this.ClearAllTmpRecycledItem();
  }

  private void RecycleItemTmp(LoopListViewItem2 item)
  {
    if ((UnityEngine.Object) item == (UnityEngine.Object) null || string.IsNullOrEmpty(item.ItemPrefabName))
      return;
    ItemPool itemPool = (ItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(item.ItemPrefabName, out itemPool))
      return;
    itemPool.RecycleItem(item);
  }

  private void ClearAllTmpRecycledItem()
  {
    int count = this.mItemPoolList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemPoolList[index].ClearTmpRecycledItem();
  }

  private void RecycleAllItem()
  {
    for (int index = this.mItemList.Count - 1; index >= 0; --index)
      this.RecycleItemTmp(this.mItemList[index]);
    this.mItemList.Clear();
  }

  private void AdjustContainerPivot(RectTransform rtf)
  {
    Vector2 pivot = rtf.pivot;
    if (this.mArrangeType == ListItemArrangeType.BottomToTop)
      pivot.y = 0.0f;
    else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      pivot.y = 1f;
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
      pivot.x = 0.0f;
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
      pivot.x = 1f;
    rtf.pivot = pivot;
  }

  private void AdjustPivot(RectTransform rtf)
  {
    Vector2 pivot = rtf.pivot;
    if (this.mArrangeType == ListItemArrangeType.BottomToTop)
      pivot.y = 0.0f;
    else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      pivot.y = 1f;
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
      pivot.x = 0.0f;
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
      pivot.x = 1f;
    rtf.pivot = pivot;
  }

  private void AdjustContainerAnchor(RectTransform rtf)
  {
    Vector2 anchorMin = rtf.anchorMin;
    Vector2 anchorMax = rtf.anchorMax;
    if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      anchorMin.y = 0.0f;
      anchorMax.y = 0.0f;
    }
    else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      anchorMin.y = 1f;
      anchorMax.y = 1f;
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      anchorMin.x = 0.0f;
      anchorMax.x = 0.0f;
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      anchorMin.x = 1f;
      anchorMax.x = 1f;
    }
    rtf.anchorMin = anchorMin;
    rtf.anchorMax = anchorMax;
  }

  private void AdjustAnchor(RectTransform rtf)
  {
    Vector2 anchorMin = rtf.anchorMin;
    Vector2 anchorMax = rtf.anchorMax;
    if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      anchorMin.y = 0.0f;
      anchorMax.y = 0.0f;
    }
    else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      anchorMin.y = 1f;
      anchorMax.y = 1f;
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      anchorMin.x = 0.0f;
      anchorMax.x = 0.0f;
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      anchorMin.x = 1f;
      anchorMax.x = 1f;
    }
    rtf.anchorMin = anchorMin;
    rtf.anchorMax = anchorMax;
  }

  private void InitItemPool()
  {
    foreach (ItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
    {
      if ((UnityEngine.Object) mItemPrefabData.mItemPrefab == (UnityEngine.Object) null)
      {
        Debug.LogError((object) "A item prefab is null ");
      }
      else
      {
        string name = mItemPrefabData.mItemPrefab.name;
        if (this.mItemPoolDict.ContainsKey(name))
        {
          Debug.LogError((object) $"A item prefab with name {name} has existed!");
        }
        else
        {
          RectTransform component = mItemPrefabData.mItemPrefab.GetComponent<RectTransform>();
          if ((UnityEngine.Object) component == (UnityEngine.Object) null)
          {
            Debug.LogError((object) ("RectTransform component is not found in the prefab " + name));
          }
          else
          {
            this.AdjustAnchor(component);
            this.AdjustPivot(component);
            if ((UnityEngine.Object) mItemPrefabData.mItemPrefab.GetComponent<LoopListViewItem2>() == (UnityEngine.Object) null)
              mItemPrefabData.mItemPrefab.AddComponent<LoopListViewItem2>();
            ItemPool itemPool = LoopListItemPoolManager.instance.GetItemPool(mItemPrefabData.mItemPrefab, this, mItemPrefabData.mPadding, mItemPrefabData.mStartPosOffset, mItemPrefabData.mInitCreateCount, this.mContainerTrans);
            if (itemPool == null)
            {
              Debug.LogError((object) "[LoopListView2]=>Cant Get pool");
              break;
            }
            this.mItemPoolDict.Add(name, itemPool);
            this.mItemPoolList.Add(itemPool);
          }
        }
      }
    }
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.mIsDraging = true;
    this.CacheDragPointerEventData(eventData);
    this.mCurSnapData.Clear();
    if (this.mOnBeginDragAction == null)
      return;
    this.mOnBeginDragAction();
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.mIsDraging = false;
    this.mPointerEventData = (PointerEventData) null;
    if (this.mOnEndDragAction != null)
      this.mOnEndDragAction();
    this.ForceSnapUpdateCheck();
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.CacheDragPointerEventData(eventData);
    if (this.mOnDragingAction == null)
      return;
    this.mOnDragingAction();
  }

  private void CacheDragPointerEventData(PointerEventData eventData)
  {
    if (this.mPointerEventData == null)
      this.mPointerEventData = new PointerEventData(EventSystem.current);
    this.mPointerEventData.button = eventData.button;
    this.mPointerEventData.position = eventData.position;
    this.mPointerEventData.pointerPressRaycast = eventData.pointerPressRaycast;
    this.mPointerEventData.pointerCurrentRaycast = eventData.pointerCurrentRaycast;
  }

  private LoopListViewItem2 GetNewItemByIndex(int index)
  {
    if (this.mSupportScrollBar && index < 0)
      return (LoopListViewItem2) null;
    if (this.mItemTotalCount > 0 && index >= this.mItemTotalCount)
      return (LoopListViewItem2) null;
    if (this.mUseBetterType)
    {
      if (!this.mIsCreateItem(index))
        return (LoopListViewItem2) null;
      LoopListViewItem2 newItemByIndex;
      if (this.mItemPrefabDataList.Count == 1)
      {
        string name = this.GetFirstItemPrefab().mItemPrefab.name;
        newItemByIndex = this.NewListViewItem();
        if (!(bool) (UnityEngine.Object) newItemByIndex)
        {
          Debug.LogError((object) ("Cant Find Prefab : " + name));
          return (LoopListViewItem2) null;
        }
      }
      else
      {
        Func<int, string> getItemNameByIndex = this.mOnGetItemNameByIndex;
        string itemPrefabName = getItemNameByIndex != null ? getItemNameByIndex(index) : (string) null;
        if (string.IsNullOrEmpty(itemPrefabName))
        {
          Debug.LogError((object) ("PrefabName Is Empty : " + itemPrefabName));
          return (LoopListViewItem2) null;
        }
        newItemByIndex = this.NewListViewItem(itemPrefabName);
        if (!(bool) (UnityEngine.Object) newItemByIndex)
        {
          Debug.LogError((object) ("Cant Find Prefab : " + itemPrefabName));
          return (LoopListViewItem2) null;
        }
      }
      newItemByIndex.ItemIndex = index;
      newItemByIndex.ItemCreatedCheckFrameCount = this.mListUpdateCheckFrameCount;
      Action<int, LoopListViewItem2> mOnRefreshItem = this.mOnRefreshItem;
      if (mOnRefreshItem != null)
        mOnRefreshItem(index, newItemByIndex);
      return newItemByIndex;
    }
    LoopListViewItem2 newItemByIndex1 = this.mOnGetItemByIndex(this, index);
    if ((UnityEngine.Object) newItemByIndex1 == (UnityEngine.Object) null)
      return (LoopListViewItem2) null;
    newItemByIndex1.ItemIndex = index;
    newItemByIndex1.ItemCreatedCheckFrameCount = this.mListUpdateCheckFrameCount;
    return newItemByIndex1;
  }

  private void SetItemSize(int itemIndex, float itemSize, float padding)
  {
    this.mItemPosMgr.SetItemSize(itemIndex, itemSize + padding);
    if (itemIndex < this.mLastItemIndex)
      return;
    this.mLastItemIndex = itemIndex;
    this.mLastItemPadding = padding;
  }

  private bool GetPlusItemIndexAndPosAtGivenPos(float pos, ref int index, ref float itemPos)
  {
    float pos1 = pos;
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      pos1 = pos - Mathf.Max(this.mTopPadding, 0.0f);
      if ((double) pos1 < 0.0)
      {
        index = 0;
        itemPos = Mathf.Max(this.mTopPadding, 0.0f);
        return true;
      }
    }
    int num = this.mItemPosMgr.GetItemIndexAndPosAtGivenPos(pos1, ref index, ref itemPos) ? 1 : 0;
    if (num == 0)
      return num != 0;
    if (this.mArrangeType != ListItemArrangeType.TopToBottom)
      return num != 0;
    itemPos += Mathf.Max(this.mTopPadding, 0.0f);
    return num != 0;
  }

  private float GetItemPos(int itemIndex)
  {
    float itemPos = this.mItemPosMgr.GetItemPos(itemIndex);
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      itemPos += Mathf.Max(this.mTopPadding, 0.0f);
    return itemPos;
  }

  public Vector3 GetItemCornerPosInViewPort(LoopListViewItem2 item, ItemCornerEnum corner = ItemCornerEnum.LeftBottom)
  {
    item.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
    return this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[(int) corner]);
  }

  private void AdjustPanelPos()
  {
    if (this.mItemList.Count == 0)
      return;
    this.UpdateAllShownItemsPos();
    float viewPortSize = this.ViewPortSize;
    float contentPanelSize = this.GetContentPanelSize();
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      if ((double) contentPanelSize <= (double) viewPortSize)
      {
        this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
        {
          y = 0.0f
        };
        this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(this.mItemList[0].StartPosOffset, Mathf.Max(this.mTopPadding, 0.0f), 0.0f);
        this.UpdateAllShownItemsPos();
      }
      else
      {
        this.mItemList[0].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
        if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).y < (double) this.mViewPortRectLocalCorners[1].y)
        {
          this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
          {
            y = 0.0f
          };
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(this.mItemList[0].StartPosOffset, Mathf.Max(this.mTopPadding, 0.0f), 0.0f);
          this.UpdateAllShownItemsPos();
        }
        else
        {
          this.mItemList[this.mItemList.Count - 1].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
          float num = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]).y - this.mViewPortRectLocalCorners[0].y;
          if ((double) num <= 0.0)
            return;
          Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
          anchoredPosition3D.y -= num;
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
          this.UpdateAllShownItemsPos();
        }
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      if ((double) contentPanelSize <= (double) viewPortSize)
      {
        this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
        {
          y = 0.0f
        };
        this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(this.mItemList[0].StartPosOffset, 0.0f, 0.0f);
        this.UpdateAllShownItemsPos();
      }
      else
      {
        this.mItemList[0].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
        if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]).y > (double) this.mViewPortRectLocalCorners[0].y)
        {
          this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
          {
            y = 0.0f
          };
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(this.mItemList[0].StartPosOffset, 0.0f, 0.0f);
          this.UpdateAllShownItemsPos();
        }
        else
        {
          this.mItemList[this.mItemList.Count - 1].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
          float num = this.mViewPortRectLocalCorners[1].y - this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).y;
          if ((double) num <= 0.0)
            return;
          Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
          anchoredPosition3D.y += num;
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
          this.UpdateAllShownItemsPos();
        }
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      if ((double) contentPanelSize <= (double) viewPortSize)
      {
        this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
        {
          x = 0.0f
        };
        this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(0.0f, this.mItemList[0].StartPosOffset, 0.0f);
        this.UpdateAllShownItemsPos();
      }
      else
      {
        this.mItemList[0].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
        if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).x > (double) this.mViewPortRectLocalCorners[1].x)
        {
          this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
          {
            x = 0.0f
          };
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(0.0f, this.mItemList[0].StartPosOffset, 0.0f);
          this.UpdateAllShownItemsPos();
        }
        else
        {
          this.mItemList[this.mItemList.Count - 1].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
          float num = this.mViewPortRectLocalCorners[2].x - this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]).x;
          if ((double) num <= 0.0)
            return;
          Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
          anchoredPosition3D.x += num;
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
          this.UpdateAllShownItemsPos();
        }
      }
    }
    else
    {
      if (this.mArrangeType != ListItemArrangeType.RightToLeft)
        return;
      if ((double) contentPanelSize <= (double) viewPortSize)
      {
        this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
        {
          x = 0.0f
        };
        this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(0.0f, this.mItemList[0].StartPosOffset, 0.0f);
        this.UpdateAllShownItemsPos();
      }
      else
      {
        this.mItemList[0].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
        if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]).x < (double) this.mViewPortRectLocalCorners[2].x)
        {
          this.mContainerTrans.anchoredPosition3D = this.mContainerTrans.anchoredPosition3D with
          {
            x = 0.0f
          };
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = new Vector3(0.0f, this.mItemList[0].StartPosOffset, 0.0f);
          this.UpdateAllShownItemsPos();
        }
        else
        {
          this.mItemList[this.mItemList.Count - 1].CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
          float num = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).x - this.mViewPortRectLocalCorners[1].x;
          if ((double) num <= 0.0)
            return;
          Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
          anchoredPosition3D.x -= num;
          this.mItemList[0].CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
          this.UpdateAllShownItemsPos();
        }
      }
    }
  }

  private void Update()
  {
    if (!this.mListViewInited)
      return;
    if (this.mNeedAdjustVec)
    {
      this.mNeedAdjustVec = false;
      if (this.mIsVertList)
      {
        if ((double) this.mScrollRect.velocity.y * (double) this.mAdjustedVec.y > 0.0)
          this.mScrollRect.velocity = this.mAdjustedVec;
      }
      else if ((double) this.mScrollRect.velocity.x * (double) this.mAdjustedVec.x > 0.0)
        this.mScrollRect.velocity = this.mAdjustedVec;
    }
    if (this.mSupportScrollBar)
      this.mItemPosMgr.Update(false);
    this.UpdateSnapMove();
    this.UpdateListView(this.mDistanceForRecycle0, this.mDistanceForRecycle1, this.mDistanceForNew0, this.mDistanceForNew1);
    this.ClearAllTmpRecycledItem();
    this.mLastFrameContainerPos = this.mContainerTrans.anchoredPosition3D;
  }

  public void ForceUpdateWithCount(int count, bool resetListView = true)
  {
    this.SetListItemCount(count);
    this.ResetListView();
  }

  private void UpdateSnapMove(bool immediate = false, bool forceSendEvent = false)
  {
    if (!this.mItemSnapEnable)
      return;
    if (this.mIsVertList)
      this.UpdateSnapVertical(immediate, forceSendEvent);
    else
      this.UpdateSnapHorizontal(immediate, forceSendEvent);
  }

  public void UpdateAllShownItemSnapData()
  {
    if (!this.mItemSnapEnable)
      return;
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    LoopListViewItem2 mItem = this.mItemList[0];
    mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      float num1 = (float) -(1.0 - (double) this.mViewPortSnapPivot.y) * this.mViewPortRectTransform.rect.height;
      float y = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).y;
      float num2 = y - mItem.ItemSizeWithPadding;
      float num3 = y - mItem.ItemSize * (1f - this.mItemSnapPivot.y);
      for (int index = 0; index < count; ++index)
      {
        this.mItemList[index].DistanceWithViewPortSnapCenter = num1 - num3;
        if (index + 1 < count)
        {
          float num4 = num2;
          num2 -= this.mItemList[index + 1].ItemSizeWithPadding;
          num3 = num4 - this.mItemList[index + 1].ItemSize * (1f - this.mItemSnapPivot.y);
        }
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      float num5 = this.mViewPortSnapPivot.y * this.mViewPortRectTransform.rect.height;
      float y = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]).y;
      float num6 = y + mItem.ItemSizeWithPadding;
      float num7 = y + mItem.ItemSize * this.mItemSnapPivot.y;
      for (int index = 0; index < count; ++index)
      {
        this.mItemList[index].DistanceWithViewPortSnapCenter = num5 - num7;
        if (index + 1 < count)
        {
          float num8 = num6;
          num6 += this.mItemList[index + 1].ItemSizeWithPadding;
          num7 = num8 + this.mItemList[index + 1].ItemSize * this.mItemSnapPivot.y;
        }
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      float num9 = (float) -(1.0 - (double) this.mViewPortSnapPivot.x) * this.mViewPortRectTransform.rect.width;
      float x = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]).x;
      float num10 = x - mItem.ItemSizeWithPadding;
      float num11 = x - mItem.ItemSize * (1f - this.mItemSnapPivot.x);
      for (int index = 0; index < count; ++index)
      {
        this.mItemList[index].DistanceWithViewPortSnapCenter = num9 - num11;
        if (index + 1 < count)
        {
          float num12 = num10;
          num10 -= this.mItemList[index + 1].ItemSizeWithPadding;
          num11 = num12 - this.mItemList[index + 1].ItemSize * (1f - this.mItemSnapPivot.x);
        }
      }
    }
    else
    {
      if (this.mArrangeType != ListItemArrangeType.LeftToRight)
        return;
      float num13 = this.mViewPortSnapPivot.x * this.mViewPortRectTransform.rect.width;
      float x = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).x;
      float num14 = x + mItem.ItemSizeWithPadding;
      float num15 = x + mItem.ItemSize * this.mItemSnapPivot.x;
      for (int index = 0; index < count; ++index)
      {
        this.mItemList[index].DistanceWithViewPortSnapCenter = num13 - num15;
        if (index + 1 < count)
        {
          float num16 = num14;
          num14 += this.mItemList[index + 1].ItemSizeWithPadding;
          num15 = num16 + this.mItemList[index + 1].ItemSize * this.mItemSnapPivot.x;
        }
      }
    }
  }

  private void UpdateSnapVertical(bool immediate = false, bool forceSendEvent = false)
  {
    if (!this.mItemSnapEnable)
      return;
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    bool flag = (double) anchoredPosition3D.y != (double) this.mLastSnapCheckPos.y;
    this.mLastSnapCheckPos = anchoredPosition3D;
    if (!flag && this.mLeftSnapUpdateExtraCount > 0)
    {
      --this.mLeftSnapUpdateExtraCount;
      flag = true;
    }
    Rect rect;
    if (flag)
    {
      LoopListViewItem2 mItem = this.mItemList[0];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      int index1 = -1;
      float num1 = float.MaxValue;
      if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      {
        double num2 = -(1.0 - (double) this.mViewPortSnapPivot.y);
        rect = this.mViewPortRectTransform.rect;
        double height = (double) rect.height;
        float num3 = (float) (num2 * height);
        float y = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).y;
        float num4 = y - mItem.ItemSizeWithPadding;
        float num5 = y - mItem.ItemSize * (1f - this.mItemSnapPivot.y);
        for (int index2 = 0; index2 < count; ++index2)
        {
          float num6 = Mathf.Abs(num3 - num5);
          if ((double) num6 < (double) num1)
          {
            num1 = num6;
            index1 = index2;
            if (index2 + 1 < count)
            {
              float num7 = num4;
              num4 -= this.mItemList[index2 + 1].ItemSizeWithPadding;
              num5 = num7 - this.mItemList[index2 + 1].ItemSize * (1f - this.mItemSnapPivot.y);
            }
          }
          else
            break;
        }
      }
      else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
      {
        double y1 = (double) this.mViewPortSnapPivot.y;
        rect = this.mViewPortRectTransform.rect;
        double height = (double) rect.height;
        float num8 = (float) (y1 * height);
        float y2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]).y;
        float num9 = y2 + mItem.ItemSizeWithPadding;
        float num10 = y2 + mItem.ItemSize * this.mItemSnapPivot.y;
        for (int index3 = 0; index3 < count; ++index3)
        {
          float num11 = Mathf.Abs(num8 - num10);
          if ((double) num11 < (double) num1)
          {
            num1 = num11;
            index1 = index3;
            if (index3 + 1 < count)
            {
              float num12 = num9;
              num9 += this.mItemList[index3 + 1].ItemSizeWithPadding;
              num10 = num12 + this.mItemList[index3 + 1].ItemSize * this.mItemSnapPivot.y;
            }
          }
          else
            break;
        }
      }
      if (index1 >= 0)
      {
        int nearestItemIndex = this.mCurSnapNearestItemIndex;
        this.mCurSnapNearestItemIndex = this.mItemList[index1].ItemIndex;
        if ((forceSendEvent || this.mItemList[index1].ItemIndex != nearestItemIndex) && this.mOnSnapNearestChanged != null)
          this.mOnSnapNearestChanged(this, this.mItemList[index1]);
      }
      else
        this.mCurSnapNearestItemIndex = -1;
    }
    if (!this.CanSnap())
    {
      this.ClearSnapData();
    }
    else
    {
      float num13 = Mathf.Abs(this.mScrollRect.velocity.y);
      this.UpdateCurSnapData();
      if (this.mCurSnapData.mSnapStatus != SnapStatus.SnapMoving)
        return;
      if ((double) num13 > 0.0)
        this.mScrollRect.StopMovement();
      float mCurSnapVal = this.mCurSnapData.mCurSnapVal;
      if (!this.mCurSnapData.mIsTempTarget)
      {
        if ((double) this.mSmoothDumpVel * (double) this.mCurSnapData.mTargetSnapVal < 0.0)
          this.mSmoothDumpVel = 0.0f;
        this.mCurSnapData.mCurSnapVal = Mathf.SmoothDamp(this.mCurSnapData.mCurSnapVal, this.mCurSnapData.mTargetSnapVal, ref this.mSmoothDumpVel, this.mSmoothDumpRate);
      }
      else
      {
        float num14 = this.mCurSnapData.mMoveMaxAbsVec;
        if ((double) num14 <= 0.0)
          num14 = this.mSnapMoveDefaultMaxAbsVec;
        this.mSmoothDumpVel = num14 * Mathf.Sign(this.mCurSnapData.mTargetSnapVal);
        this.mCurSnapData.mCurSnapVal = Mathf.MoveTowards(this.mCurSnapData.mCurSnapVal, this.mCurSnapData.mTargetSnapVal, num14 * Time.deltaTime);
      }
      float num15 = this.mCurSnapData.mCurSnapVal - mCurSnapVal;
      if (immediate || (double) Mathf.Abs(this.mCurSnapData.mTargetSnapVal - this.mCurSnapData.mCurSnapVal) < (double) this.mSnapFinishThreshold)
      {
        anchoredPosition3D.y = anchoredPosition3D.y + this.mCurSnapData.mTargetSnapVal - mCurSnapVal;
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoveFinish;
        if (this.mOnSnapItemFinished != null)
        {
          LoopListViewItem2 shownItemByItemIndex = this.GetShownItemByItemIndex(this.mCurSnapNearestItemIndex);
          if ((UnityEngine.Object) shownItemByItemIndex != (UnityEngine.Object) null)
            this.mOnSnapItemFinished(this, shownItemByItemIndex);
        }
      }
      else
        anchoredPosition3D.y += num15;
      if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      {
        double y = (double) this.mViewPortRectLocalCorners[0].y;
        rect = this.mContainerTrans.rect;
        double height = (double) rect.height;
        float max = (float) (y + height);
        anchoredPosition3D.y = Mathf.Clamp(anchoredPosition3D.y, 0.0f, max);
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
      else
      {
        if (this.mArrangeType != ListItemArrangeType.BottomToTop)
          return;
        double y = (double) this.mViewPortRectLocalCorners[1].y;
        rect = this.mContainerTrans.rect;
        double height = (double) rect.height;
        float min = (float) (y - height);
        anchoredPosition3D.y = Mathf.Clamp(anchoredPosition3D.y, min, 0.0f);
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
    }
  }

  private void UpdateCurSnapData()
  {
    if (this.mItemList.Count == 0)
    {
      this.mCurSnapData.Clear();
    }
    else
    {
      if (this.mCurSnapData.mSnapStatus == SnapStatus.SnapMoveFinish)
      {
        if (this.mCurSnapData.mSnapTargetIndex == this.mCurSnapNearestItemIndex)
          return;
        this.mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
      }
      if (this.mCurSnapData.mSnapStatus == SnapStatus.SnapMoving)
      {
        if (this.mCurSnapData.mIsForceSnapTo)
        {
          if (!this.mCurSnapData.mIsTempTarget)
            return;
          LoopListViewItem2 nearestItemIndex = this.GetShownItemNearestItemIndex(this.mCurSnapData.mSnapTargetIndex);
          if ((UnityEngine.Object) nearestItemIndex == (UnityEngine.Object) null)
          {
            this.mCurSnapData.Clear();
            return;
          }
          if (nearestItemIndex.ItemIndex == this.mCurSnapData.mSnapTargetIndex)
          {
            this.UpdateAllShownItemSnapData();
            this.mCurSnapData.mTargetSnapVal = nearestItemIndex.DistanceWithViewPortSnapCenter;
            this.mCurSnapData.mCurSnapVal = 0.0f;
            this.mCurSnapData.mIsTempTarget = false;
            this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
            return;
          }
          if (this.mCurSnapData.mTempTargetIndex == nearestItemIndex.ItemIndex)
            return;
          this.UpdateAllShownItemSnapData();
          this.mCurSnapData.mTargetSnapVal = nearestItemIndex.DistanceWithViewPortSnapCenter;
          this.mCurSnapData.mCurSnapVal = 0.0f;
          this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
          this.mCurSnapData.mIsTempTarget = true;
          this.mCurSnapData.mTempTargetIndex = nearestItemIndex.ItemIndex;
          return;
        }
        if (this.mCurSnapData.mSnapTargetIndex == this.mCurSnapNearestItemIndex)
          return;
        this.mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
      }
      if (this.mCurSnapData.mSnapStatus == SnapStatus.NoTargetSet)
      {
        if ((UnityEngine.Object) this.GetShownItemByItemIndex(this.mCurSnapNearestItemIndex) == (UnityEngine.Object) null)
          return;
        this.mCurSnapData.mSnapTargetIndex = this.mCurSnapNearestItemIndex;
        this.mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
        this.mCurSnapData.mIsForceSnapTo = false;
      }
      if (this.mCurSnapData.mSnapStatus != SnapStatus.TargetHasSet)
        return;
      LoopListViewItem2 nearestItemIndex1 = this.GetShownItemNearestItemIndex(this.mCurSnapData.mSnapTargetIndex);
      if ((UnityEngine.Object) nearestItemIndex1 == (UnityEngine.Object) null)
        this.mCurSnapData.Clear();
      else if (nearestItemIndex1.ItemIndex == this.mCurSnapData.mSnapTargetIndex)
      {
        this.UpdateAllShownItemSnapData();
        this.mCurSnapData.mTargetSnapVal = nearestItemIndex1.DistanceWithViewPortSnapCenter;
        this.mCurSnapData.mCurSnapVal = 0.0f;
        this.mCurSnapData.mIsTempTarget = false;
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
      }
      else
      {
        this.UpdateAllShownItemSnapData();
        this.mCurSnapData.mTargetSnapVal = nearestItemIndex1.DistanceWithViewPortSnapCenter;
        this.mCurSnapData.mCurSnapVal = 0.0f;
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
        this.mCurSnapData.mIsTempTarget = true;
        this.mCurSnapData.mTempTargetIndex = nearestItemIndex1.ItemIndex;
      }
    }
  }

  public void ClearSnapData() => this.mCurSnapData.Clear();

  public void SetSnapTargetItemIndex(int itemIndex, float moveMaxAbsVec = -1f)
  {
    if (this.mItemTotalCount > 0)
    {
      if (itemIndex >= this.mItemTotalCount)
        itemIndex = this.mItemTotalCount - 1;
      if (itemIndex < 0)
        itemIndex = 0;
    }
    this.mScrollRect.StopMovement();
    this.mCurSnapData.mSnapTargetIndex = itemIndex;
    this.mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
    this.mCurSnapData.mIsForceSnapTo = true;
    this.mCurSnapData.mMoveMaxAbsVec = moveMaxAbsVec;
  }

  public int CurSnapNearestItemIndex => this.mCurSnapNearestItemIndex;

  public void ForceSnapUpdateCheck()
  {
    if (this.mLeftSnapUpdateExtraCount > 0)
      return;
    this.mLeftSnapUpdateExtraCount = 1;
  }

  private void UpdateSnapHorizontal(bool immediate = false, bool forceSendEvent = false)
  {
    if (!this.mItemSnapEnable)
      return;
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    bool flag = (double) anchoredPosition3D.x != (double) this.mLastSnapCheckPos.x;
    this.mLastSnapCheckPos = anchoredPosition3D;
    if (!flag && this.mLeftSnapUpdateExtraCount > 0)
    {
      --this.mLeftSnapUpdateExtraCount;
      flag = true;
    }
    Rect rect;
    if (flag)
    {
      LoopListViewItem2 mItem = this.mItemList[0];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      int index1 = -1;
      float num1 = float.MaxValue;
      if (this.mArrangeType == ListItemArrangeType.RightToLeft)
      {
        double num2 = -(1.0 - (double) this.mViewPortSnapPivot.x);
        rect = this.mViewPortRectTransform.rect;
        double width = (double) rect.width;
        float num3 = (float) (num2 * width);
        float x = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]).x;
        float num4 = x - mItem.ItemSizeWithPadding;
        float num5 = x - mItem.ItemSize * (1f - this.mItemSnapPivot.x);
        for (int index2 = 0; index2 < count; ++index2)
        {
          float num6 = Mathf.Abs(num3 - num5);
          if ((double) num6 < (double) num1)
          {
            num1 = num6;
            index1 = index2;
            if (index2 + 1 < count)
            {
              float num7 = num4;
              num4 -= this.mItemList[index2 + 1].ItemSizeWithPadding;
              num5 = num7 - this.mItemList[index2 + 1].ItemSize * (1f - this.mItemSnapPivot.x);
            }
          }
          else
            break;
        }
      }
      else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
      {
        double x1 = (double) this.mViewPortSnapPivot.x;
        rect = this.mViewPortRectTransform.rect;
        double width = (double) rect.width;
        float num8 = (float) (x1 * width);
        float x2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).x;
        float num9 = x2 + mItem.ItemSizeWithPadding;
        float num10 = x2 + mItem.ItemSize * this.mItemSnapPivot.x;
        for (int index3 = 0; index3 < count; ++index3)
        {
          float num11 = Mathf.Abs(num8 - num10);
          if ((double) num11 < (double) num1)
          {
            num1 = num11;
            index1 = index3;
            if (index3 + 1 < count)
            {
              float num12 = num9;
              num9 += this.mItemList[index3 + 1].ItemSizeWithPadding;
              num10 = num12 + this.mItemList[index3 + 1].ItemSize * this.mItemSnapPivot.x;
            }
          }
          else
            break;
        }
      }
      if (index1 >= 0)
      {
        int nearestItemIndex = this.mCurSnapNearestItemIndex;
        this.mCurSnapNearestItemIndex = this.mItemList[index1].ItemIndex;
        if ((forceSendEvent || this.mItemList[index1].ItemIndex != nearestItemIndex) && this.mOnSnapNearestChanged != null)
          this.mOnSnapNearestChanged(this, this.mItemList[index1]);
      }
      else
        this.mCurSnapNearestItemIndex = -1;
    }
    if (!this.CanSnap())
    {
      this.ClearSnapData();
    }
    else
    {
      float num13 = Mathf.Abs(this.mScrollRect.velocity.x);
      this.UpdateCurSnapData();
      if (this.mCurSnapData.mSnapStatus != SnapStatus.SnapMoving)
        return;
      if ((double) num13 > 0.0)
        this.mScrollRect.StopMovement();
      float mCurSnapVal = this.mCurSnapData.mCurSnapVal;
      if (!this.mCurSnapData.mIsTempTarget)
      {
        if ((double) this.mSmoothDumpVel * (double) this.mCurSnapData.mTargetSnapVal < 0.0)
          this.mSmoothDumpVel = 0.0f;
        this.mCurSnapData.mCurSnapVal = Mathf.SmoothDamp(this.mCurSnapData.mCurSnapVal, this.mCurSnapData.mTargetSnapVal, ref this.mSmoothDumpVel, this.mSmoothDumpRate);
      }
      else
      {
        float num14 = this.mCurSnapData.mMoveMaxAbsVec;
        if ((double) num14 <= 0.0)
          num14 = this.mSnapMoveDefaultMaxAbsVec;
        this.mSmoothDumpVel = num14 * Mathf.Sign(this.mCurSnapData.mTargetSnapVal);
        this.mCurSnapData.mCurSnapVal = Mathf.MoveTowards(this.mCurSnapData.mCurSnapVal, this.mCurSnapData.mTargetSnapVal, num14 * Time.deltaTime);
      }
      float num15 = this.mCurSnapData.mCurSnapVal - mCurSnapVal;
      if (immediate || (double) Mathf.Abs(this.mCurSnapData.mTargetSnapVal - this.mCurSnapData.mCurSnapVal) < (double) this.mSnapFinishThreshold)
      {
        anchoredPosition3D.x = anchoredPosition3D.x + this.mCurSnapData.mTargetSnapVal - mCurSnapVal;
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoveFinish;
        if (this.mOnSnapItemFinished != null)
        {
          LoopListViewItem2 shownItemByItemIndex = this.GetShownItemByItemIndex(this.mCurSnapNearestItemIndex);
          if ((UnityEngine.Object) shownItemByItemIndex != (UnityEngine.Object) null)
            this.mOnSnapItemFinished(this, shownItemByItemIndex);
        }
      }
      else
        anchoredPosition3D.x += num15;
      if (this.mArrangeType == ListItemArrangeType.LeftToRight)
      {
        double x = (double) this.mViewPortRectLocalCorners[2].x;
        rect = this.mContainerTrans.rect;
        double width = (double) rect.width;
        float min = (float) (x - width);
        anchoredPosition3D.x = Mathf.Clamp(anchoredPosition3D.x, min, 0.0f);
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
      else
      {
        if (this.mArrangeType != ListItemArrangeType.RightToLeft)
          return;
        double x = (double) this.mViewPortRectLocalCorners[1].x;
        rect = this.mContainerTrans.rect;
        double width = (double) rect.width;
        float max = (float) (x + width);
        anchoredPosition3D.x = Mathf.Clamp(anchoredPosition3D.x, 0.0f, max);
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
    }
  }

  private bool CanSnap()
  {
    if (this.mIsDraging || (UnityEngine.Object) this.mScrollBarClickEventListener != (UnityEngine.Object) null && this.mScrollBarClickEventListener.IsPressd)
      return false;
    Rect rect;
    if (this.mIsVertList)
    {
      rect = this.mContainerTrans.rect;
      if ((double) rect.height <= (double) this.ViewPortHeight)
        return false;
    }
    else
    {
      rect = this.mContainerTrans.rect;
      if ((double) rect.width <= (double) this.ViewPortWidth)
        return false;
    }
    if ((!this.mIsVertList ? (double) Mathf.Abs(this.mScrollRect.velocity.x) : (double) Mathf.Abs(this.mScrollRect.velocity.y)) > (double) this.mSnapVecThreshold)
      return false;
    float num1 = 3f;
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      double x = (double) this.mViewPortRectLocalCorners[2].x;
      rect = this.mContainerTrans.rect;
      double width = (double) rect.width;
      float num2 = (float) (x - width);
      if ((double) anchoredPosition3D.x < (double) num2 - (double) num1 || (double) anchoredPosition3D.x > (double) num1)
        return false;
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      double x = (double) this.mViewPortRectLocalCorners[1].x;
      rect = this.mContainerTrans.rect;
      double width = (double) rect.width;
      float num3 = (float) (x + width);
      if ((double) anchoredPosition3D.x > (double) num3 + (double) num1 || (double) anchoredPosition3D.x < -(double) num1)
        return false;
    }
    else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      double y = (double) this.mViewPortRectLocalCorners[0].y;
      rect = this.mContainerTrans.rect;
      double height = (double) rect.height;
      float num4 = (float) (y + height);
      if ((double) anchoredPosition3D.y > (double) num4 + (double) num1 || (double) anchoredPosition3D.y < -(double) num1)
        return false;
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      double y = (double) this.mViewPortRectLocalCorners[1].y;
      rect = this.mContainerTrans.rect;
      double height = (double) rect.height;
      float num5 = (float) (y - height);
      if ((double) anchoredPosition3D.y < (double) num5 - (double) num1 || (double) anchoredPosition3D.y > (double) num1)
        return false;
    }
    return true;
  }

  public void UpdateListView(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    ++this.mListUpdateCheckFrameCount;
    if (this.mIsVertList)
    {
      bool flag = true;
      int num1 = 0;
      int num2 = 9999;
      for (; flag; flag = this.UpdateForVertList(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1))
      {
        ++num1;
        if (num1 >= num2)
        {
          Debug.LogError((object) $"UpdateListView Vertical while loop {num1.ToString()} times! something is wrong!");
          break;
        }
      }
    }
    else
    {
      bool flag = true;
      int num3 = 0;
      int num4 = 9999;
      for (; flag; flag = this.UpdateForHorizontalList(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1))
      {
        ++num3;
        if (num3 >= num4)
        {
          Debug.LogError((object) $"UpdateListView  Horizontal while loop {num3.ToString()} times! something is wrong!");
          break;
        }
      }
    }
  }

  private bool UpdateForVertList(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    if (this.mItemTotalCount == 0)
    {
      if (this.mItemList.Count > 0)
        this.RecycleAllItem();
      return false;
    }
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      if (this.mItemList.Count == 0)
      {
        float pos = this.mContainerTrans.anchoredPosition3D.y;
        if ((double) pos < 0.0)
          pos = 0.0f;
        int index = 0;
        float itemPos = -pos;
        if (this.mSupportScrollBar)
        {
          if (!this.GetPlusItemIndexAndPosAtGivenPos(pos, ref index, ref itemPos))
            return false;
          itemPos = -itemPos;
        }
        else if (this.mArrangeType == ListItemArrangeType.TopToBottom)
          itemPos -= Mathf.Max(this.mTopPadding, 0.0f);
        LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(index);
        if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
        this.mItemList.Add(newItemByIndex);
        newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, itemPos, 0.0f);
        this.UpdateContentSize();
        return true;
      }
      LoopListViewItem2 mItem1 = this.mItemList[0];
      mItem1.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_1 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem1.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_2.y - (double) this.mViewPortRectLocalCorners[1].y > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem1);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      LoopListViewItem2 mItem2 = this.mItemList[this.mItemList.Count - 1];
      mItem2.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_3 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_4 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem2.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[0].y - (double) vector3_3.y > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem2);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      if ((double) this.mViewPortRectLocalCorners[0].y - (double) vector3_4.y < (double) distanceForNew1)
      {
        if (mItem2.ItemIndex > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndex;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem2.ItemIndex + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem2.ItemIndex;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdataItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
            this.mItemList.Add(newItemByIndex);
            float y = mItem2.CachedRectTransform.anchoredPosition3D.y - mItem2.CachedRectTransform.rect.height - mItem2.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, y, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
            return true;
          }
        }
      }
      if ((double) vector3_1.y - (double) this.mViewPortRectLocalCorners[1].y < (double) distanceForNew0)
      {
        if (mItem1.ItemIndex < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem1.ItemIndex;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem1.ItemIndex - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem1.ItemIndex;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
            this.mItemList.Insert(0, newItemByIndex);
            float y = mItem1.CachedRectTransform.anchoredPosition3D.y + newItemByIndex.CachedRectTransform.rect.height + newItemByIndex.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, y, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
    }
    else
    {
      if (this.mItemList.Count == 0)
      {
        float num = this.mContainerTrans.anchoredPosition3D.y;
        if ((double) num > 0.0)
          num = 0.0f;
        int index = 0;
        float itemPos = -num;
        if (this.mSupportScrollBar && !this.GetPlusItemIndexAndPosAtGivenPos(-num, ref index, ref itemPos))
          return false;
        LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(index);
        if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
        this.mItemList.Add(newItemByIndex);
        newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, itemPos, 0.0f);
        this.UpdateContentSize();
        return true;
      }
      LoopListViewItem2 mItem3 = this.mItemList[0];
      mItem3.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_5 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_6 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem3.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[0].y - (double) vector3_5.y > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem3);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      LoopListViewItem2 mItem4 = this.mItemList[this.mItemList.Count - 1];
      mItem4.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_7 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_8 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem4.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_8.y - (double) this.mViewPortRectLocalCorners[1].y > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem4);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      if ((double) vector3_7.y - (double) this.mViewPortRectLocalCorners[1].y < (double) distanceForNew1)
      {
        if (mItem4.ItemIndex > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndex;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem4.ItemIndex + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdataItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
            this.mItemList.Add(newItemByIndex);
            float y = mItem4.CachedRectTransform.anchoredPosition3D.y + mItem4.CachedRectTransform.rect.height + mItem4.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, y, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
            return true;
          }
        }
      }
      if ((double) this.mViewPortRectLocalCorners[0].y - (double) vector3_6.y < (double) distanceForNew0)
      {
        if (mItem3.ItemIndex < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem3.ItemIndex;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem3.ItemIndex - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mNeedCheckNextMinItem = false;
            return false;
          }
          if (this.mSupportScrollBar)
            this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.height, newItemByIndex.Padding);
          this.mItemList.Insert(0, newItemByIndex);
          float y = mItem3.CachedRectTransform.anchoredPosition3D.y - newItemByIndex.CachedRectTransform.rect.height - newItemByIndex.Padding;
          newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(newItemByIndex.StartPosOffset, y, 0.0f);
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
          if (num < this.mCurReadyMinItemIndex)
            this.mCurReadyMinItemIndex = num;
          return true;
        }
      }
    }
    return false;
  }

  private bool UpdateForHorizontalList(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    if (this.mItemTotalCount == 0)
    {
      if (this.mItemList.Count > 0)
        this.RecycleAllItem();
      return false;
    }
    if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      if (this.mItemList.Count == 0)
      {
        float num = this.mContainerTrans.anchoredPosition3D.x;
        if ((double) num > 0.0)
          num = 0.0f;
        int index = 0;
        float itemPos = -num;
        if (this.mSupportScrollBar && !this.GetPlusItemIndexAndPosAtGivenPos(-num, ref index, ref itemPos))
          return false;
        LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(index);
        if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
        this.mItemList.Add(newItemByIndex);
        newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, newItemByIndex.StartPosOffset, 0.0f);
        this.UpdateContentSize();
        return true;
      }
      LoopListViewItem2 mItem1 = this.mItemList[0];
      mItem1.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_1 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem1.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[1].x - (double) vector3_2.x > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem1);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      LoopListViewItem2 mItem2 = this.mItemList[this.mItemList.Count - 1];
      mItem2.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_3 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_4 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem2.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_3.x - (double) this.mViewPortRectLocalCorners[2].x > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem2);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      if ((double) vector3_4.x - (double) this.mViewPortRectLocalCorners[2].x < (double) distanceForNew1)
      {
        if (mItem2.ItemIndex > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndex;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem2.ItemIndex + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem2.ItemIndex;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdataItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
            this.mItemList.Add(newItemByIndex);
            float x = mItem2.CachedRectTransform.anchoredPosition3D.x + mItem2.CachedRectTransform.rect.width + mItem2.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(x, newItemByIndex.StartPosOffset, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
            return true;
          }
        }
      }
      if ((double) this.mViewPortRectLocalCorners[1].x - (double) vector3_1.x < (double) distanceForNew0)
      {
        if (mItem1.ItemIndex < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem1.ItemIndex;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem1.ItemIndex - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem1.ItemIndex;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
            this.mItemList.Insert(0, newItemByIndex);
            float x = mItem1.CachedRectTransform.anchoredPosition3D.x - newItemByIndex.CachedRectTransform.rect.width - newItemByIndex.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(x, newItemByIndex.StartPosOffset, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
    }
    else
    {
      if (this.mItemList.Count == 0)
      {
        float pos = this.mContainerTrans.anchoredPosition3D.x;
        if ((double) pos < 0.0)
          pos = 0.0f;
        int index = 0;
        float itemPos = -pos;
        if (this.mSupportScrollBar)
        {
          if (!this.GetPlusItemIndexAndPosAtGivenPos(pos, ref index, ref itemPos))
            return false;
          itemPos = -itemPos;
        }
        LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(index);
        if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
        this.mItemList.Add(newItemByIndex);
        newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, newItemByIndex.StartPosOffset, 0.0f);
        this.UpdateContentSize();
        return true;
      }
      LoopListViewItem2 mItem3 = this.mItemList[0];
      mItem3.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_5 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_6 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem3.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_5.x - (double) this.mViewPortRectLocalCorners[2].x > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem3);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      LoopListViewItem2 mItem4 = this.mItemList[this.mItemList.Count - 1];
      mItem4.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_7 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_8 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if ((!this.mIsDraging || !this.mNotRecycleItemInDraging) && mItem4.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[1].x - (double) vector3_8.x > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem4);
        if (!this.mSupportScrollBar)
        {
          this.UpdateContentSize();
          this.CheckIfNeedUpdataItemPos();
        }
        return true;
      }
      if ((double) this.mViewPortRectLocalCorners[1].x - (double) vector3_7.x < (double) distanceForNew1)
      {
        if (mItem4.ItemIndex > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndex;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem4.ItemIndex + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem4.ItemIndex;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdataItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
            this.mItemList.Add(newItemByIndex);
            float x = mItem4.CachedRectTransform.anchoredPosition3D.x - mItem4.CachedRectTransform.rect.width - mItem4.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(x, newItemByIndex.StartPosOffset, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
            return true;
          }
        }
      }
      if ((double) vector3_6.x - (double) this.mViewPortRectLocalCorners[2].x < (double) distanceForNew0)
      {
        if (mItem3.ItemIndex < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem3.ItemIndex;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem3.ItemIndex - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopListViewItem2 newItemByIndex = this.GetNewItemByIndex(num);
          if ((UnityEngine.Object) newItemByIndex == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem3.ItemIndex;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, newItemByIndex.CachedRectTransform.rect.width, newItemByIndex.Padding);
            this.mItemList.Insert(0, newItemByIndex);
            float x = mItem3.CachedRectTransform.anchoredPosition3D.x + newItemByIndex.CachedRectTransform.rect.width + newItemByIndex.Padding;
            newItemByIndex.CachedRectTransform.anchoredPosition3D = new Vector3(x, newItemByIndex.StartPosOffset, 0.0f);
            this.UpdateContentSize();
            this.CheckIfNeedUpdataItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
    }
    return false;
  }

  private float GetContentPanelSize()
  {
    if (this.mSupportScrollBar)
    {
      float num1 = (double) this.mItemPosMgr.mTotalSize > 0.0 ? this.mItemPosMgr.mTotalSize - this.mLastItemPadding : 0.0f;
      if ((double) num1 < 0.0)
        num1 = 0.0f;
      float num2 = 0.0f;
      if (this.mArrangeType == ListItemArrangeType.TopToBottom)
        num2 = Mathf.Max(this.mTopPadding, 0.0f);
      return num1 + Mathf.Max(this.mBottomSpace, 0.0f) + num2;
    }
    int count = this.mItemList.Count;
    switch (count)
    {
      case 0:
        return 0.0f;
      case 1:
        float itemSize = this.mItemList[0].ItemSize;
        if (this.mArrangeType == ListItemArrangeType.TopToBottom)
          itemSize += Mathf.Max(this.mTopPadding, 0.0f);
        return itemSize;
      case 2:
        float contentPanelSize1 = this.mItemList[0].ItemSizeWithPadding + this.mItemList[1].ItemSize;
        if (this.mArrangeType == ListItemArrangeType.TopToBottom)
          contentPanelSize1 += Mathf.Max(this.mTopPadding, 0.0f);
        return contentPanelSize1;
      default:
        float num = 0.0f;
        for (int index = 0; index < count - 1; ++index)
          num += this.mItemList[index].ItemSizeWithPadding;
        float contentPanelSize2 = num + this.mItemList[count - 1].ItemSize + Mathf.Max(this.mBottomSpace, 0.0f);
        if (this.mArrangeType == ListItemArrangeType.TopToBottom)
          contentPanelSize2 += Mathf.Max(this.mTopPadding, 0.0f);
        return contentPanelSize2;
    }
  }

  private void CheckIfNeedUpdataItemPos()
  {
    if (this.mItemList.Count == 0)
      return;
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      LoopListViewItem2 mItem1 = this.mItemList[0];
      LoopListViewItem2 mItem2 = this.mItemList[this.mItemList.Count - 1];
      float contentPanelSize = this.GetContentPanelSize();
      if ((double) mItem1.TopY > 0.0 || mItem1.ItemIndex == this.mCurReadyMinItemIndex && (double) mItem1.TopY != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        if (-(double) mItem2.BottomY <= (double) contentPanelSize && (mItem2.ItemIndex != this.mCurReadyMaxItemIndex || -(double) mItem2.BottomY == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      LoopListViewItem2 mItem3 = this.mItemList[0];
      LoopListViewItem2 mItem4 = this.mItemList[this.mItemList.Count - 1];
      float contentPanelSize = this.GetContentPanelSize();
      if ((double) mItem3.BottomY < 0.0 || mItem3.ItemIndex == this.mCurReadyMinItemIndex && (double) mItem3.BottomY != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        if ((double) mItem4.TopY <= (double) contentPanelSize && (mItem4.ItemIndex != this.mCurReadyMaxItemIndex || (double) mItem4.TopY == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      LoopListViewItem2 mItem5 = this.mItemList[0];
      LoopListViewItem2 mItem6 = this.mItemList[this.mItemList.Count - 1];
      float contentPanelSize = this.GetContentPanelSize();
      if ((double) mItem5.LeftX < 0.0 || mItem5.ItemIndex == this.mCurReadyMinItemIndex && (double) mItem5.LeftX != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        if ((double) mItem6.RightX <= (double) contentPanelSize && (mItem6.ItemIndex != this.mCurReadyMaxItemIndex || (double) mItem6.RightX == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else
    {
      if (this.mArrangeType != ListItemArrangeType.RightToLeft)
        return;
      LoopListViewItem2 mItem7 = this.mItemList[0];
      LoopListViewItem2 mItem8 = this.mItemList[this.mItemList.Count - 1];
      float contentPanelSize = this.GetContentPanelSize();
      if ((double) mItem7.RightX > 0.0 || mItem7.ItemIndex == this.mCurReadyMinItemIndex && (double) mItem7.RightX != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        if (-(double) mItem8.LeftX <= (double) contentPanelSize && (mItem8.ItemIndex != this.mCurReadyMaxItemIndex || -(double) mItem8.LeftX == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
  }

  private void UpdateAllShownItemsPos()
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    this.mAdjustedVec = (Vector2) ((this.mContainerTrans.anchoredPosition3D - this.mLastFrameContainerPos) / Time.deltaTime);
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      float num = !this.mSupportScrollBar ? -Mathf.Max(this.mTopPadding, 0.0f) : -this.GetItemPos(this.mItemList[0].ItemIndex);
      float y1 = this.mItemList[0].CachedRectTransform.anchoredPosition3D.y;
      float f = num - y1;
      if ((double) Mathf.Abs(f) < 1.0 / 1000.0)
      {
        num = y1;
        f = 0.0f;
      }
      float y2 = num;
      for (int index = 0; index < count; ++index)
      {
        LoopListViewItem2 mItem = this.mItemList[index];
        Vector3 anchoredPosition3D = mItem.CachedRectTransform.anchoredPosition3D;
        Vector3 vector3_1 = new Vector3(mItem.StartPosOffset, y2, 0.0f);
        Vector3 vector3_2 = vector3_1;
        if ((double) Vector3.SqrMagnitude(anchoredPosition3D - vector3_2) > 9.9999999747524271E-07)
          mItem.CachedRectTransform.anchoredPosition3D = vector3_1;
        y2 = y2 - mItem.CachedRectTransform.rect.height - mItem.Padding;
      }
      if ((double) f != 0.0 && this.mSupportScrollBar && this.mItemList[0].ItemIndex != 0)
      {
        Vector2 anchoredPosition3D = (Vector2) this.mContainerTrans.anchoredPosition3D;
        anchoredPosition3D.y -= f;
        this.mContainerTrans.anchoredPosition3D = (Vector3) anchoredPosition3D;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      float num1 = 0.0f;
      if (this.mSupportScrollBar)
        num1 = this.GetItemPos(this.mItemList[0].ItemIndex);
      float y3 = this.mItemList[0].CachedRectTransform.anchoredPosition3D.y;
      float num2 = num1 - y3;
      float y4 = num1;
      for (int index = 0; index < count; ++index)
      {
        LoopListViewItem2 mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(mItem.StartPosOffset, y4, 0.0f);
        y4 = y4 + mItem.CachedRectTransform.rect.height + mItem.Padding;
      }
      if ((double) num2 != 0.0)
      {
        Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
        anchoredPosition3D.y -= num2;
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      float num3 = 0.0f;
      if (this.mSupportScrollBar)
        num3 = this.GetItemPos(this.mItemList[0].ItemIndex);
      float x1 = this.mItemList[0].CachedRectTransform.anchoredPosition3D.x;
      float num4 = num3 - x1;
      float x2 = num3;
      for (int index = 0; index < count; ++index)
      {
        LoopListViewItem2 mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(x2, mItem.StartPosOffset, 0.0f);
        x2 = x2 + mItem.CachedRectTransform.rect.width + mItem.Padding;
      }
      if ((double) num4 != 0.0)
      {
        Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
        anchoredPosition3D.x -= num4;
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.RightToLeft)
    {
      float num5 = 0.0f;
      if (this.mSupportScrollBar)
        num5 = -this.GetItemPos(this.mItemList[0].ItemIndex);
      float x3 = this.mItemList[0].CachedRectTransform.anchoredPosition3D.x;
      float num6 = num5 - x3;
      float x4 = num5;
      for (int index = 0; index < count; ++index)
      {
        LoopListViewItem2 mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(x4, mItem.StartPosOffset, 0.0f);
        x4 = x4 - mItem.CachedRectTransform.rect.width - mItem.Padding;
      }
      if ((double) num6 != 0.0)
      {
        Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
        anchoredPosition3D.x -= num6;
        this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
      }
    }
    if (!this.mIsDraging)
      return;
    this.mScrollRect.OnBeginDrag(this.mPointerEventData);
    this.mScrollRect.Rebuild(CanvasUpdate.PostLayout);
    this.mScrollRect.velocity = this.mAdjustedVec;
    this.mNeedAdjustVec = true;
  }

  private void UpdateContentSize()
  {
    float contentPanelSize = this.GetContentPanelSize();
    if (this.mIsVertList)
    {
      if ((double) this.mContainerTrans.rect.height == (double) contentPanelSize)
        return;
      this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentPanelSize);
    }
    else
    {
      if ((double) this.mContainerTrans.rect.width == (double) contentPanelSize)
        return;
      this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentPanelSize);
    }
  }

  public void OnClose()
  {
    try
    {
      this.SetListItemCount(0);
      Dictionary<string, ItemPool> mItemPoolDict = this.mItemPoolDict;
      // ISSUE: explicit non-virtual call
      if ((mItemPoolDict != null ? ((mItemPoolDict.Count) > 0 ? 1 : 0) : 0) == 0)
        return;
      foreach (KeyValuePair<string, ItemPool> keyValuePair in this.mItemPoolDict)
        LoopListItemPoolManager.instance.RecycleItemPool(keyValuePair.Value);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("LoopListError:" + ex.Message));
    }
    finally
    {
      this.mItemPoolDict?.Clear();
      this.mItemPoolList?.Clear();
      this.mOnGetItemByIndex = (Func<LoopListView2, int, LoopListViewItem2>) null;
      this.mOnSnapItemFinished = (Action<LoopListView2, LoopListViewItem2>) null;
      this.mOnGetItemNameByIndex = (Func<int, string>) null;
      this.mOnRefreshItem = (Action<int, LoopListViewItem2>) null;
      this.mListViewInited = false;
      this.mIsCreateItem = (Func<int, bool>) null;
      this.mOnRefreshItem = (Action<int, LoopListViewItem2>) null;
      this.mOnGetItemNameByIndex = (Func<int, string>) null;
    }
  }

  private class SnapData
  {
    public SnapStatus mSnapStatus;
    public int mSnapTargetIndex;
    public float mTargetSnapVal;
    public float mCurSnapVal;
    public bool mIsForceSnapTo;
    public bool mIsTempTarget;
    public int mTempTargetIndex = -1;
    public float mMoveMaxAbsVec = -1f;

    public void Clear()
    {
      this.mSnapStatus = SnapStatus.NoTargetSet;
      this.mTempTargetIndex = -1;
      this.mIsForceSnapTo = false;
      this.mMoveMaxAbsVec = -1f;
    }
  }
}
