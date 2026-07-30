// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopGridView
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace SuperScrollView;

public class LoopGridView : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  private Dictionary<string, GridItemPool> mItemPoolDict = new Dictionary<string, GridItemPool>();
  private List<GridItemPool> mItemPoolList = new List<GridItemPool>();
  [SerializeField]
  private List<GridViewItemPrefabConfData> mItemPrefabDataList = new List<GridViewItemPrefabConfData>();
  [SerializeField]
  private GridItemArrangeType mArrangeType;
  private RectTransform mContainerTrans;
  private ScrollRect mScrollRect;
  private RectTransform mScrollRectTransform;
  private RectTransform mViewPortRectTransform;
  private int mItemTotalCount;
  [SerializeField]
  private int mFixedRowOrColumnCount;
  [SerializeField]
  private RectOffset mPadding = new RectOffset();
  [SerializeField]
  private Vector2 mItemPadding = Vector2.zero;
  [SerializeField]
  private Vector2 mItemSize = Vector2.zero;
  [SerializeField]
  private Vector2 mItemRecycleDistance = new Vector2(50f, 50f);
  private Vector2 mItemSizeWithPadding = Vector2.zero;
  private Vector2 mStartPadding;
  private Vector2 mEndPadding;
  private Func<LoopGridView, int, int, int, LoopGridViewItem> mOnGetItemByRowColumn;
  private List<GridItemGroup> mItemGroupObjPool = new List<GridItemGroup>();
  private List<GridItemGroup> mItemGroupList = new List<GridItemGroup>();
  private bool mIsDraging;
  private int mRowCount;
  private int mColumnCount;
  public Action<PointerEventData> mOnBeginDragAction;
  public Action<PointerEventData> mOnDragingAction;
  public Action<PointerEventData> mOnEndDragAction;
  private float mSmoothDumpVel;
  private float mSmoothDumpRate = 0.3f;
  private float mSnapFinishThreshold = 0.1f;
  private float mSnapVecThreshold = 145f;
  [SerializeField]
  private bool mItemSnapEnable;
  [SerializeField]
  private GridFixedType mGridFixedType;
  public Action<LoopGridView, LoopGridViewItem> mOnSnapItemFinished;
  public Action<LoopGridView> mOnSnapNearestChanged;
  private int mLeftSnapUpdateExtraCount = 1;
  [SerializeField]
  private Vector2 mViewPortSnapPivot = Vector2.zero;
  [SerializeField]
  private Vector2 mItemSnapPivot = Vector2.zero;
  private LoopGridView.SnapData mCurSnapData = new LoopGridView.SnapData();
  private Vector3 mLastSnapCheckPos = Vector3.zero;
  private bool mListViewInited;
  private int mListUpdateCheckFrameCount;
  private LoopGridView.ItemRangeData mCurFrameItemRangeData = new LoopGridView.ItemRangeData();
  private int mNeedCheckContentPosLeftCount = 1;
  private ClickEventListener mScrollBarClickEventListener1;
  private ClickEventListener mScrollBarClickEventListener2;
  private RowColumnPair mCurSnapNearestItemRowColumn;

  public GridItemArrangeType ArrangeType
  {
    get => this.mArrangeType;
    set => this.mArrangeType = value;
  }

  public List<GridViewItemPrefabConfData> ItemPrefabDataList => this.mItemPrefabDataList;

  public int ItemTotalCount => this.mItemTotalCount;

  public RectTransform ContainerTrans => this.mContainerTrans;

  public float ViewPortWidth => this.mViewPortRectTransform.rect.width;

  public float ViewPortHeight => this.mViewPortRectTransform.rect.height;

  public ScrollRect ScrollRect => this.mScrollRect;

  public bool IsDraging => this.mIsDraging;

  public bool ItemSnapEnable
  {
    get => this.mItemSnapEnable;
    set => this.mItemSnapEnable = value;
  }

  public Vector2 ItemSize
  {
    get => this.mItemSize;
    set => this.SetItemSize(value);
  }

  public Vector2 ItemPadding
  {
    get => this.mItemPadding;
    set => this.SetItemPadding(value);
  }

  public Vector2 ItemSizeWithPadding => this.mItemSizeWithPadding;

  public RectOffset Padding
  {
    get => this.mPadding;
    set => this.SetPadding(value);
  }

  public GridViewItemPrefabConfData GetItemPrefabConfData(string prefabName)
  {
    foreach (GridViewItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
    {
      if ((UnityEngine.Object) mItemPrefabData.mItemPrefab == (UnityEngine.Object) null)
        Debug.LogError((object) "A item prefab is null ");
      else if (prefabName == mItemPrefabData.mItemPrefab.name)
        return mItemPrefabData;
    }
    return (GridViewItemPrefabConfData) null;
  }

  public void InitGridView(
    int itemTotalCount,
    Func<LoopGridView, int, int, int, LoopGridViewItem> onGetItemByRowColumn,
    LoopGridViewSettingParam settingParam = null,
    LoopGridViewInitParam initParam = null)
  {
    if (this.mListViewInited)
    {
      Debug.LogError((object) "LoopGridView.InitListView method can be called only once.");
    }
    else
    {
      this.mListViewInited = true;
      if (itemTotalCount < 0)
      {
        Debug.LogError((object) "itemTotalCount is  < 0");
        itemTotalCount = 0;
      }
      if (settingParam != null)
        this.UpdateFromSettingParam(settingParam);
      if (initParam != null)
      {
        this.mSmoothDumpRate = initParam.mSmoothDumpRate;
        this.mSnapFinishThreshold = initParam.mSnapFinishThreshold;
        this.mSnapVecThreshold = initParam.mSnapVecThreshold;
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
        this.SetScrollbarListener();
        this.AdjustViewPortPivot();
        this.AdjustContainerAnchorAndPivot();
        this.InitItemPool();
        this.mOnGetItemByRowColumn = onGetItemByRowColumn;
        this.mNeedCheckContentPosLeftCount = 4;
        this.mCurSnapData.Clear();
        this.mItemTotalCount = itemTotalCount;
        this.UpdateAllGridSetting();
      }
    }
  }

  public void SetListItemCount(int itemCount, bool resetPos = true)
  {
    if (itemCount < 0 || itemCount == this.mItemTotalCount)
      return;
    this.mCurSnapData.Clear();
    this.mItemTotalCount = itemCount;
    this.UpdateColumnRowCount();
    this.UpdateContentSize();
    this.ForceToCheckContentPos();
    if (this.mItemTotalCount == 0)
    {
      this.RecycleAllItem();
      this.ClearAllTmpRecycledItem();
    }
    else
    {
      this.VaildAndSetContainerPos();
      this.UpdateGridViewContent();
      this.ClearAllTmpRecycledItem();
      if (!resetPos)
        return;
      this.MovePanelToItemByRowColumn(0, 0);
    }
  }

  public LoopGridViewItem NewListViewItem(string itemPrefabName)
  {
    GridItemPool gridItemPool = (GridItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(itemPrefabName, out gridItemPool))
      return (LoopGridViewItem) null;
    LoopGridViewItem loopGridViewItem = gridItemPool.GetItem();
    RectTransform component = loopGridViewItem.GetComponent<RectTransform>();
    component.SetParent((Transform) this.mContainerTrans);
    component.localScale = Vector3.one;
    component.anchoredPosition3D = Vector3.zero;
    component.localEulerAngles = Vector3.zero;
    loopGridViewItem.ParentGridView = this;
    return loopGridViewItem;
  }

  public void RefreshItemByItemIndex(int itemIndex)
  {
    if (itemIndex < 0 || itemIndex >= this.ItemTotalCount || this.mItemGroupList.Count == 0)
      return;
    RowColumnPair columnByItemIndex = this.GetRowColumnByItemIndex(itemIndex);
    this.RefreshItemByRowColumn(columnByItemIndex.mRow, columnByItemIndex.mColumn);
  }

  public void RefreshItemByRowColumn(int row, int column)
  {
    if (this.mItemGroupList.Count == 0)
      return;
    if (this.mGridFixedType == GridFixedType.ColumnCountFixed)
    {
      GridItemGroup shownGroup = this.GetShownGroup(row);
      if (shownGroup == null)
        return;
      LoopGridViewItem itemByColumn = shownGroup.GetItemByColumn(column);
      if ((UnityEngine.Object) itemByColumn == (UnityEngine.Object) null)
        return;
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(row, column);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        return;
      Vector3 anchoredPosition3D = itemByColumn.CachedRectTransform.anchoredPosition3D;
      shownGroup.ReplaceItem(itemByColumn, newItemByRowColumn);
      this.RecycleItemTmp(itemByColumn);
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
      this.ClearAllTmpRecycledItem();
    }
    else
    {
      GridItemGroup shownGroup = this.GetShownGroup(column);
      if (shownGroup == null)
        return;
      LoopGridViewItem itemByRow = shownGroup.GetItemByRow(row);
      if ((UnityEngine.Object) itemByRow == (UnityEngine.Object) null)
        return;
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(row, column);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        return;
      Vector3 anchoredPosition3D = itemByRow.CachedRectTransform.anchoredPosition3D;
      shownGroup.ReplaceItem(itemByRow, newItemByRowColumn);
      this.RecycleItemTmp(itemByRow);
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
      this.ClearAllTmpRecycledItem();
    }
  }

  public void ClearSnapData() => this.mCurSnapData.Clear();

  public void SetSnapTargetItemRowColumn(int row, int column)
  {
    if (row < 0)
      row = 0;
    if (column < 0)
      column = 0;
    this.mCurSnapData.mSnapTarget.mRow = row;
    this.mCurSnapData.mSnapTarget.mColumn = column;
    this.mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
    this.mCurSnapData.mIsForceSnapTo = true;
  }

  public RowColumnPair CurSnapNearestItemRowColumn => this.mCurSnapNearestItemRowColumn;

  public void ForceSnapUpdateCheck()
  {
    if (this.mLeftSnapUpdateExtraCount > 0)
      return;
    this.mLeftSnapUpdateExtraCount = 1;
  }

  public void ForceToCheckContentPos()
  {
    if (this.mNeedCheckContentPosLeftCount > 0)
      return;
    this.mNeedCheckContentPosLeftCount = 1;
  }

  public void MovePanelToItemByIndex(int itemIndex, float offsetX = 0.0f, float offsetY = 0.0f)
  {
    if (this.ItemTotalCount == 0)
      return;
    if (itemIndex >= this.ItemTotalCount)
      itemIndex = this.ItemTotalCount - 1;
    if (itemIndex < 0)
      itemIndex = 0;
    RowColumnPair columnByItemIndex = this.GetRowColumnByItemIndex(itemIndex);
    this.MovePanelToItemByRowColumn(columnByItemIndex.mRow, columnByItemIndex.mColumn, offsetX, offsetY);
  }

  public void MovePanelToItemByRowColumn(int row, int column, float offsetX = 0.0f, float offsetY = 0.0f)
  {
    this.mScrollRect.StopMovement();
    this.mCurSnapData.Clear();
    if (this.mItemTotalCount == 0)
      return;
    Vector2 itemPos = this.GetItemPos(row, column);
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    if (this.mScrollRect.horizontal)
    {
      float b = Mathf.Max(this.ContainerTrans.rect.width - this.ViewPortWidth, 0.0f);
      if ((double) b > 0.0)
      {
        float f = -itemPos.x + offsetX;
        float num = Mathf.Min(Mathf.Abs(f), b) * Mathf.Sign(f);
        anchoredPosition3D.x = num;
      }
    }
    if (this.mScrollRect.vertical)
    {
      float b = Mathf.Max(this.ContainerTrans.rect.height - this.ViewPortHeight, 0.0f);
      if ((double) b > 0.0)
      {
        float f = -itemPos.y + offsetY;
        float num = Mathf.Min(Mathf.Abs(f), b) * Mathf.Sign(f);
        anchoredPosition3D.y = num;
      }
    }
    if (anchoredPosition3D != this.mContainerTrans.anchoredPosition3D)
      this.mContainerTrans.anchoredPosition3D = anchoredPosition3D;
    this.VaildAndSetContainerPos();
    this.ForceToCheckContentPos();
  }

  public void RefreshAllShownItem()
  {
    if (this.mItemGroupList.Count == 0)
      return;
    this.ForceToCheckContentPos();
    this.RecycleAllItem();
    this.UpdateGridViewContent();
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.mCurSnapData.Clear();
    this.mIsDraging = true;
    if (this.mOnBeginDragAction == null)
      return;
    this.mOnBeginDragAction(eventData);
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.mIsDraging = false;
    this.ForceSnapUpdateCheck();
    if (this.mOnEndDragAction == null)
      return;
    this.mOnEndDragAction(eventData);
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left || this.mOnDragingAction == null)
      return;
    this.mOnDragingAction(eventData);
  }

  public int GetItemIndexByRowColumn(int row, int column)
  {
    return this.mGridFixedType == GridFixedType.ColumnCountFixed ? row * this.mFixedRowOrColumnCount + column : column * this.mFixedRowOrColumnCount + row;
  }

  public RowColumnPair GetRowColumnByItemIndex(int itemIndex)
  {
    if (itemIndex < 0)
      itemIndex = 0;
    if (this.mGridFixedType == GridFixedType.ColumnCountFixed)
      return new RowColumnPair(itemIndex / this.mFixedRowOrColumnCount, itemIndex % this.mFixedRowOrColumnCount);
    int column1 = itemIndex / this.mFixedRowOrColumnCount;
    return new RowColumnPair(itemIndex % this.mFixedRowOrColumnCount, column1);
  }

  public Vector2 GetItemAbsPos(int row, int column)
  {
    return new Vector2(this.mStartPadding.x + (float) column * this.mItemSizeWithPadding.x, this.mStartPadding.y + (float) row * this.mItemSizeWithPadding.y);
  }

  public Vector2 GetItemPos(int row, int column)
  {
    Vector2 itemAbsPos = this.GetItemAbsPos(row, column);
    float x = itemAbsPos.x;
    float y = itemAbsPos.y;
    if (this.ArrangeType == GridItemArrangeType.TopLeftToBottomRight)
      return new Vector2(x, -y);
    if (this.ArrangeType == GridItemArrangeType.BottomLeftToTopRight)
      return new Vector2(x, y);
    if (this.ArrangeType == GridItemArrangeType.TopRightToBottomLeft)
      return new Vector2(-x, -y);
    return this.ArrangeType == GridItemArrangeType.BottomRightToTopLeft ? new Vector2(-x, y) : Vector2.zero;
  }

  public LoopGridViewItem GetShownItemByItemIndex(int itemIndex)
  {
    if (itemIndex < 0 || itemIndex >= this.ItemTotalCount)
      return (LoopGridViewItem) null;
    if (this.mItemGroupList.Count == 0)
      return (LoopGridViewItem) null;
    RowColumnPair columnByItemIndex = this.GetRowColumnByItemIndex(itemIndex);
    return this.GetShownItemByRowColumn(columnByItemIndex.mRow, columnByItemIndex.mColumn);
  }

  public LoopGridViewItem GetShownItemByRowColumn(int row, int column)
  {
    if (this.mItemGroupList.Count == 0)
      return (LoopGridViewItem) null;
    return this.mGridFixedType == GridFixedType.ColumnCountFixed ? this.GetShownGroup(row)?.GetItemByColumn(column) : this.GetShownGroup(column)?.GetItemByRow(row);
  }

  public void UpdateAllGridSetting()
  {
    this.UpdateStartEndPadding();
    this.UpdateItemSize();
    this.UpdateColumnRowCount();
    this.UpdateContentSize();
    this.ForceSnapUpdateCheck();
    this.ForceToCheckContentPos();
  }

  public void SetGridFixedGroupCount(GridFixedType fixedType, int count)
  {
    if (this.mGridFixedType == fixedType && this.mFixedRowOrColumnCount == count)
      return;
    this.mGridFixedType = fixedType;
    this.mFixedRowOrColumnCount = count;
    this.UpdateColumnRowCount();
    this.UpdateContentSize();
    if (this.mItemGroupList.Count == 0)
      return;
    this.RecycleAllItem();
    this.ForceSnapUpdateCheck();
    this.ForceToCheckContentPos();
  }

  public void SetItemSize(Vector2 newSize)
  {
    if (newSize == this.mItemSize)
      return;
    this.mItemSize = newSize;
    this.UpdateItemSize();
    this.UpdateContentSize();
    if (this.mItemGroupList.Count == 0)
      return;
    this.RecycleAllItem();
    this.ForceSnapUpdateCheck();
    this.ForceToCheckContentPos();
  }

  public void SetItemPadding(Vector2 newPadding)
  {
    if (newPadding == this.mItemPadding)
      return;
    this.mItemPadding = newPadding;
    this.UpdateItemSize();
    this.UpdateContentSize();
    if (this.mItemGroupList.Count == 0)
      return;
    this.RecycleAllItem();
    this.ForceSnapUpdateCheck();
    this.ForceToCheckContentPos();
  }

  public void SetPadding(RectOffset newPadding)
  {
    if (newPadding == this.mPadding)
      return;
    this.mPadding = newPadding;
    this.UpdateStartEndPadding();
    this.UpdateContentSize();
    if (this.mItemGroupList.Count == 0)
      return;
    this.RecycleAllItem();
    this.ForceSnapUpdateCheck();
    this.ForceToCheckContentPos();
  }

  public void UpdateContentSize()
  {
    float size1 = this.mStartPadding.x + (float) this.mColumnCount * this.mItemSizeWithPadding.x - this.mItemPadding.x + this.mEndPadding.x;
    float size2 = this.mStartPadding.y + (float) this.mRowCount * this.mItemSizeWithPadding.y - this.mItemPadding.y + this.mEndPadding.y;
    if ((double) this.mContainerTrans.rect.height != (double) size2)
      this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
    if ((double) this.mContainerTrans.rect.width == (double) size1)
      return;
    this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size1);
  }

  public void VaildAndSetContainerPos()
  {
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    this.mContainerTrans.anchoredPosition3D = (Vector3) this.GetContainerVaildPos(anchoredPosition3D.x, anchoredPosition3D.y);
  }

  public void ClearAllTmpRecycledItem()
  {
    int count = this.mItemPoolList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemPoolList[index].ClearTmpRecycledItem();
  }

  public void RecycleAllItem()
  {
    foreach (GridItemGroup mItemGroup in this.mItemGroupList)
      this.RecycleItemGroupTmp(mItemGroup);
    this.mItemGroupList.Clear();
  }

  public void UpdateGridViewContent()
  {
    ++this.mListUpdateCheckFrameCount;
    if (this.mItemTotalCount == 0)
    {
      if (this.mItemGroupList.Count <= 0)
        return;
      this.RecycleAllItem();
    }
    else
    {
      this.UpdateCurFrameItemRangeData();
      if (this.mGridFixedType == GridFixedType.ColumnCountFixed)
      {
        int count1 = this.mItemGroupList.Count;
        int mMinRow = this.mCurFrameItemRangeData.mMinRow;
        int mMaxRow = this.mCurFrameItemRangeData.mMaxRow;
        for (int index = count1 - 1; index >= 0; --index)
        {
          GridItemGroup mItemGroup = this.mItemGroupList[index];
          if (mItemGroup.GroupIndex < mMinRow || mItemGroup.GroupIndex > mMaxRow)
          {
            this.RecycleItemGroupTmp(mItemGroup);
            this.mItemGroupList.RemoveAt(index);
          }
        }
        if (this.mItemGroupList.Count == 0)
          this.mItemGroupList.Add(this.CreateItemGroup(mMinRow));
        while (this.mItemGroupList[0].GroupIndex > mMinRow)
          this.mItemGroupList.Insert(0, this.CreateItemGroup(this.mItemGroupList[0].GroupIndex - 1));
        while (this.mItemGroupList[this.mItemGroupList.Count - 1].GroupIndex < mMaxRow)
          this.mItemGroupList.Add(this.CreateItemGroup(this.mItemGroupList[this.mItemGroupList.Count - 1].GroupIndex + 1));
        int count2 = this.mItemGroupList.Count;
        for (int index = 0; index < count2; ++index)
          this.UpdateRowItemGroupForRecycleAndNew(this.mItemGroupList[index]);
      }
      else
      {
        int count3 = this.mItemGroupList.Count;
        int mMinColumn = this.mCurFrameItemRangeData.mMinColumn;
        int mMaxColumn = this.mCurFrameItemRangeData.mMaxColumn;
        for (int index = count3 - 1; index >= 0; --index)
        {
          GridItemGroup mItemGroup = this.mItemGroupList[index];
          if (mItemGroup.GroupIndex < mMinColumn || mItemGroup.GroupIndex > mMaxColumn)
          {
            this.RecycleItemGroupTmp(mItemGroup);
            this.mItemGroupList.RemoveAt(index);
          }
        }
        if (this.mItemGroupList.Count == 0)
          this.mItemGroupList.Add(this.CreateItemGroup(mMinColumn));
        while (this.mItemGroupList[0].GroupIndex > mMinColumn)
          this.mItemGroupList.Insert(0, this.CreateItemGroup(this.mItemGroupList[0].GroupIndex - 1));
        while (this.mItemGroupList[this.mItemGroupList.Count - 1].GroupIndex < mMaxColumn)
          this.mItemGroupList.Add(this.CreateItemGroup(this.mItemGroupList[this.mItemGroupList.Count - 1].GroupIndex + 1));
        int count4 = this.mItemGroupList.Count;
        for (int index = 0; index < count4; ++index)
          this.UpdateColumnItemGroupForRecycleAndNew(this.mItemGroupList[index]);
      }
    }
  }

  public void UpdateStartEndPadding()
  {
    if (this.ArrangeType == GridItemArrangeType.TopLeftToBottomRight)
    {
      this.mStartPadding.x = (float) this.mPadding.left;
      this.mStartPadding.y = (float) this.mPadding.top;
      this.mEndPadding.x = (float) this.mPadding.right;
      this.mEndPadding.y = (float) this.mPadding.bottom;
    }
    else if (this.ArrangeType == GridItemArrangeType.BottomLeftToTopRight)
    {
      this.mStartPadding.x = (float) this.mPadding.left;
      this.mStartPadding.y = (float) this.mPadding.bottom;
      this.mEndPadding.x = (float) this.mPadding.right;
      this.mEndPadding.y = (float) this.mPadding.top;
    }
    else if (this.ArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      this.mStartPadding.x = (float) this.mPadding.right;
      this.mStartPadding.y = (float) this.mPadding.top;
      this.mEndPadding.x = (float) this.mPadding.left;
      this.mEndPadding.y = (float) this.mPadding.bottom;
    }
    else
    {
      if (this.ArrangeType != GridItemArrangeType.BottomRightToTopLeft)
        return;
      this.mStartPadding.x = (float) this.mPadding.right;
      this.mStartPadding.y = (float) this.mPadding.bottom;
      this.mEndPadding.x = (float) this.mPadding.left;
      this.mEndPadding.y = (float) this.mPadding.top;
    }
  }

  public void UpdateItemSize()
  {
    if ((double) this.mItemSize.x > 0.0 && (double) this.mItemSize.y > 0.0)
    {
      this.mItemSizeWithPadding = this.mItemSize + this.mItemPadding;
    }
    else
    {
      if (this.mItemPrefabDataList.Count != 0)
      {
        GameObject mItemPrefab = this.mItemPrefabDataList[0].mItemPrefab;
        if (!((UnityEngine.Object) mItemPrefab == (UnityEngine.Object) null))
        {
          RectTransform component = mItemPrefab.GetComponent<RectTransform>();
          if (!((UnityEngine.Object) component == (UnityEngine.Object) null))
          {
            this.mItemSize = component.rect.size;
            this.mItemSizeWithPadding = this.mItemSize + this.mItemPadding;
          }
        }
      }
      if ((double) this.mItemSize.x > 0.0 && (double) this.mItemSize.y > 0.0)
        return;
      Debug.LogError((object) "Error, ItemSize is invaild.");
    }
  }

  public void UpdateColumnRowCount()
  {
    if (this.mGridFixedType == GridFixedType.ColumnCountFixed)
    {
      this.mColumnCount = this.mFixedRowOrColumnCount;
      this.mRowCount = this.mItemTotalCount / this.mColumnCount;
      if (this.mItemTotalCount % this.mColumnCount > 0)
        ++this.mRowCount;
      if (this.mItemTotalCount > this.mColumnCount)
        return;
      this.mColumnCount = this.mItemTotalCount;
    }
    else
    {
      this.mRowCount = this.mFixedRowOrColumnCount;
      this.mColumnCount = this.mItemTotalCount / this.mRowCount;
      if (this.mItemTotalCount % this.mRowCount > 0)
        ++this.mColumnCount;
      if (this.mItemTotalCount > this.mRowCount)
        return;
      this.mRowCount = this.mItemTotalCount;
    }
  }

  private bool IsContainerTransCanMove()
  {
    if (this.mItemTotalCount == 0)
      return false;
    Rect rect;
    if (this.mScrollRect.horizontal)
    {
      rect = this.ContainerTrans.rect;
      if ((double) rect.width > (double) this.ViewPortWidth)
        return true;
    }
    if (this.mScrollRect.vertical)
    {
      rect = this.ContainerTrans.rect;
      if ((double) rect.height > (double) this.ViewPortHeight)
        return true;
    }
    return false;
  }

  private void RecycleItemGroupTmp(GridItemGroup group)
  {
    if (group == null)
      return;
    while ((UnityEngine.Object) group.First != (UnityEngine.Object) null)
      this.RecycleItemTmp(group.RemoveFirst());
    group.Clear();
    this.RecycleOneItemGroupObj(group);
  }

  private void RecycleItemTmp(LoopGridViewItem item)
  {
    if ((UnityEngine.Object) item == (UnityEngine.Object) null || string.IsNullOrEmpty(item.ItemPrefabName))
      return;
    GridItemPool gridItemPool = (GridItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(item.ItemPrefabName, out gridItemPool))
      return;
    gridItemPool.RecycleItem(item);
  }

  private void AdjustViewPortPivot()
  {
    RectTransform portRectTransform = this.mViewPortRectTransform;
    if (this.ArrangeType == GridItemArrangeType.TopLeftToBottomRight)
      portRectTransform.pivot = new Vector2(0.0f, 1f);
    else if (this.ArrangeType == GridItemArrangeType.BottomLeftToTopRight)
      portRectTransform.pivot = new Vector2(0.0f, 0.0f);
    else if (this.ArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      portRectTransform.pivot = new Vector2(1f, 1f);
    }
    else
    {
      if (this.ArrangeType != GridItemArrangeType.BottomRightToTopLeft)
        return;
      portRectTransform.pivot = new Vector2(1f, 0.0f);
    }
  }

  private void AdjustContainerAnchorAndPivot()
  {
    RectTransform containerTrans = this.ContainerTrans;
    if (this.ArrangeType == GridItemArrangeType.TopLeftToBottomRight)
    {
      containerTrans.anchorMin = new Vector2(0.0f, 1f);
      containerTrans.anchorMax = new Vector2(0.0f, 1f);
      containerTrans.pivot = new Vector2(0.0f, 1f);
    }
    else if (this.ArrangeType == GridItemArrangeType.BottomLeftToTopRight)
    {
      containerTrans.anchorMin = new Vector2(0.0f, 0.0f);
      containerTrans.anchorMax = new Vector2(0.0f, 0.0f);
      containerTrans.pivot = new Vector2(0.0f, 0.0f);
    }
    else if (this.ArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      containerTrans.anchorMin = new Vector2(1f, 1f);
      containerTrans.anchorMax = new Vector2(1f, 1f);
      containerTrans.pivot = new Vector2(1f, 1f);
    }
    else
    {
      if (this.ArrangeType != GridItemArrangeType.BottomRightToTopLeft)
        return;
      containerTrans.anchorMin = new Vector2(1f, 0.0f);
      containerTrans.anchorMax = new Vector2(1f, 0.0f);
      containerTrans.pivot = new Vector2(1f, 0.0f);
    }
  }

  private void AdjustItemAnchorAndPivot(RectTransform rtf)
  {
    if (this.ArrangeType == GridItemArrangeType.TopLeftToBottomRight)
    {
      rtf.anchorMin = new Vector2(0.0f, 1f);
      rtf.anchorMax = new Vector2(0.0f, 1f);
      rtf.pivot = new Vector2(0.0f, 1f);
    }
    else if (this.ArrangeType == GridItemArrangeType.BottomLeftToTopRight)
    {
      rtf.anchorMin = new Vector2(0.0f, 0.0f);
      rtf.anchorMax = new Vector2(0.0f, 0.0f);
      rtf.pivot = new Vector2(0.0f, 0.0f);
    }
    else if (this.ArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      rtf.anchorMin = new Vector2(1f, 1f);
      rtf.anchorMax = new Vector2(1f, 1f);
      rtf.pivot = new Vector2(1f, 1f);
    }
    else
    {
      if (this.ArrangeType != GridItemArrangeType.BottomRightToTopLeft)
        return;
      rtf.anchorMin = new Vector2(1f, 0.0f);
      rtf.anchorMax = new Vector2(1f, 0.0f);
      rtf.pivot = new Vector2(1f, 0.0f);
    }
  }

  private void InitItemPool()
  {
    foreach (GridViewItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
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
            this.AdjustItemAnchorAndPivot(component);
            if ((UnityEngine.Object) mItemPrefabData.mItemPrefab.GetComponent<LoopGridViewItem>() == (UnityEngine.Object) null)
              mItemPrefabData.mItemPrefab.AddComponent<LoopGridViewItem>();
            GridItemPool gridItemPool = new GridItemPool();
            gridItemPool.Init(mItemPrefabData.mItemPrefab, mItemPrefabData.mInitCreateCount, this.mContainerTrans);
            this.mItemPoolDict.Add(name, gridItemPool);
            this.mItemPoolList.Add(gridItemPool);
          }
        }
      }
    }
  }

  private LoopGridViewItem GetNewItemByRowColumn(int row, int column)
  {
    int indexByRowColumn = this.GetItemIndexByRowColumn(row, column);
    if (indexByRowColumn < 0 || indexByRowColumn >= this.ItemTotalCount)
      return (LoopGridViewItem) null;
    LoopGridViewItem newItemByRowColumn = this.mOnGetItemByRowColumn(this, indexByRowColumn, row, column);
    if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
      return (LoopGridViewItem) null;
    newItemByRowColumn.NextItem = (LoopGridViewItem) null;
    newItemByRowColumn.PrevItem = (LoopGridViewItem) null;
    newItemByRowColumn.Row = row;
    newItemByRowColumn.Column = column;
    newItemByRowColumn.ItemIndex = indexByRowColumn;
    newItemByRowColumn.ItemCreatedCheckFrameCount = this.mListUpdateCheckFrameCount;
    return newItemByRowColumn;
  }

  private RowColumnPair GetCeilItemRowColumnAtGivenAbsPos(float ax, float ay)
  {
    ax = Mathf.Abs(ax);
    ay = Mathf.Abs(ay);
    int row1 = Mathf.CeilToInt((ay - this.mStartPadding.y) / this.mItemSizeWithPadding.y) - 1;
    int column1 = Mathf.CeilToInt((ax - this.mStartPadding.x) / this.mItemSizeWithPadding.x) - 1;
    if (row1 < 0)
      row1 = 0;
    if (row1 >= this.mRowCount)
      row1 = this.mRowCount - 1;
    if (column1 < 0)
      column1 = 0;
    if (column1 >= this.mColumnCount)
      column1 = this.mColumnCount - 1;
    return new RowColumnPair(row1, column1);
  }

  private void Update()
  {
    if (!this.mListViewInited)
      return;
    this.UpdateSnapMove();
    this.UpdateGridViewContent();
    this.ClearAllTmpRecycledItem();
  }

  private GridItemGroup CreateItemGroup(int groupIndex)
  {
    GridItemGroup oneItemGroupObj = this.GetOneItemGroupObj();
    oneItemGroupObj.GroupIndex = groupIndex;
    return oneItemGroupObj;
  }

  private Vector2 GetContainerMovedDistance()
  {
    Vector2 containerVaildPos = this.GetContainerVaildPos(this.ContainerTrans.anchoredPosition3D.x, this.ContainerTrans.anchoredPosition3D.y);
    return new Vector2(Mathf.Abs(containerVaildPos.x), Mathf.Abs(containerVaildPos.y));
  }

  private Vector2 GetContainerVaildPos(float curX, float curY)
  {
    float max1 = Mathf.Max(this.ContainerTrans.rect.width - this.ViewPortWidth, 0.0f);
    float max2 = Mathf.Max(this.ContainerTrans.rect.height - this.ViewPortHeight, 0.0f);
    if (this.mArrangeType == GridItemArrangeType.TopLeftToBottomRight)
    {
      curX = Mathf.Clamp(curX, -max1, 0.0f);
      curY = Mathf.Clamp(curY, 0.0f, max2);
    }
    else if (this.mArrangeType == GridItemArrangeType.BottomLeftToTopRight)
    {
      curX = Mathf.Clamp(curX, -max1, 0.0f);
      curY = Mathf.Clamp(curY, -max2, 0.0f);
    }
    else if (this.mArrangeType == GridItemArrangeType.BottomRightToTopLeft)
    {
      curX = Mathf.Clamp(curX, 0.0f, max1);
      curY = Mathf.Clamp(curY, -max2, 0.0f);
    }
    else if (this.mArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      curX = Mathf.Clamp(curX, 0.0f, max1);
      curY = Mathf.Clamp(curY, 0.0f, max2);
    }
    return new Vector2(curX, curY);
  }

  private void UpdateCurFrameItemRangeData()
  {
    Vector2 containerMovedDistance = this.GetContainerMovedDistance();
    if (this.mNeedCheckContentPosLeftCount <= 0 && this.mCurFrameItemRangeData.mCheckedPosition == containerMovedDistance)
      return;
    if (this.mNeedCheckContentPosLeftCount > 0)
      --this.mNeedCheckContentPosLeftCount;
    float ax = containerMovedDistance.x - this.mItemRecycleDistance.x;
    float ay = containerMovedDistance.y - this.mItemRecycleDistance.y;
    if ((double) ax < 0.0)
      ax = 0.0f;
    if ((double) ay < 0.0)
      ay = 0.0f;
    RowColumnPair columnAtGivenAbsPos1 = this.GetCeilItemRowColumnAtGivenAbsPos(ax, ay);
    this.mCurFrameItemRangeData.mMinColumn = columnAtGivenAbsPos1.mColumn;
    this.mCurFrameItemRangeData.mMinRow = columnAtGivenAbsPos1.mRow;
    RowColumnPair columnAtGivenAbsPos2 = this.GetCeilItemRowColumnAtGivenAbsPos(containerMovedDistance.x + this.mItemRecycleDistance.x + this.ViewPortWidth, containerMovedDistance.y + this.mItemRecycleDistance.y + this.ViewPortHeight);
    this.mCurFrameItemRangeData.mMaxColumn = columnAtGivenAbsPos2.mColumn;
    this.mCurFrameItemRangeData.mMaxRow = columnAtGivenAbsPos2.mRow;
    this.mCurFrameItemRangeData.mCheckedPosition = containerMovedDistance;
  }

  private void UpdateRowItemGroupForRecycleAndNew(GridItemGroup group)
  {
    int mMinColumn = this.mCurFrameItemRangeData.mMinColumn;
    int mMaxColumn = this.mCurFrameItemRangeData.mMaxColumn;
    int groupIndex = group.GroupIndex;
    while ((UnityEngine.Object) group.First != (UnityEngine.Object) null && group.First.Column < mMinColumn)
      this.RecycleItemTmp(group.RemoveFirst());
    while ((UnityEngine.Object) group.Last != (UnityEngine.Object) null && (group.Last.Column > mMaxColumn || group.Last.ItemIndex >= this.ItemTotalCount))
      this.RecycleItemTmp(group.RemoveLast());
    if ((UnityEngine.Object) group.First == (UnityEngine.Object) null)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(groupIndex, mMinColumn);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        return;
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
      group.AddFirst(newItemByRowColumn);
    }
    while (group.First.Column > mMinColumn)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(groupIndex, group.First.Column - 1);
      if (!((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null))
      {
        newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
        group.AddFirst(newItemByRowColumn);
      }
      else
        break;
    }
    while (group.Last.Column < mMaxColumn)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(groupIndex, group.Last.Column + 1);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        break;
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
      group.AddLast(newItemByRowColumn);
    }
  }

  private void UpdateColumnItemGroupForRecycleAndNew(GridItemGroup group)
  {
    int mMinRow = this.mCurFrameItemRangeData.mMinRow;
    int mMaxRow = this.mCurFrameItemRangeData.mMaxRow;
    int groupIndex = group.GroupIndex;
    while ((UnityEngine.Object) group.First != (UnityEngine.Object) null && group.First.Row < mMinRow)
      this.RecycleItemTmp(group.RemoveFirst());
    while ((UnityEngine.Object) group.Last != (UnityEngine.Object) null && (group.Last.Row > mMaxRow || group.Last.ItemIndex >= this.ItemTotalCount))
      this.RecycleItemTmp(group.RemoveLast());
    if ((UnityEngine.Object) group.First == (UnityEngine.Object) null)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(mMinRow, groupIndex);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        return;
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
      group.AddFirst(newItemByRowColumn);
    }
    while (group.First.Row > mMinRow)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(group.First.Row - 1, groupIndex);
      if (!((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null))
      {
        newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
        group.AddFirst(newItemByRowColumn);
      }
      else
        break;
    }
    while (group.Last.Row < mMaxRow)
    {
      LoopGridViewItem newItemByRowColumn = this.GetNewItemByRowColumn(group.Last.Row + 1, groupIndex);
      if ((UnityEngine.Object) newItemByRowColumn == (UnityEngine.Object) null)
        break;
      newItemByRowColumn.CachedRectTransform.anchoredPosition3D = (Vector3) this.GetItemPos(newItemByRowColumn.Row, newItemByRowColumn.Column);
      group.AddLast(newItemByRowColumn);
    }
  }

  private void SetScrollbarListener()
  {
    if (!this.ItemSnapEnable)
      return;
    this.mScrollBarClickEventListener1 = (ClickEventListener) null;
    this.mScrollBarClickEventListener2 = (ClickEventListener) null;
    Scrollbar scrollbar1 = (Scrollbar) null;
    Scrollbar scrollbar2 = (Scrollbar) null;
    if (this.mScrollRect.vertical && (UnityEngine.Object) this.mScrollRect.verticalScrollbar != (UnityEngine.Object) null)
      scrollbar1 = this.mScrollRect.verticalScrollbar;
    if (this.mScrollRect.horizontal && (UnityEngine.Object) this.mScrollRect.horizontalScrollbar != (UnityEngine.Object) null)
      scrollbar2 = this.mScrollRect.horizontalScrollbar;
    if ((UnityEngine.Object) scrollbar1 != (UnityEngine.Object) null)
    {
      ClickEventListener clickEventListener = ClickEventListener.Get(scrollbar1.gameObject);
      this.mScrollBarClickEventListener1 = clickEventListener;
      clickEventListener.SetPointerUpHandler(new Action<GameObject>(this.OnPointerUpInScrollBar));
      clickEventListener.SetPointerDownHandler(new Action<GameObject>(this.OnPointerDownInScrollBar));
    }
    if (!((UnityEngine.Object) scrollbar2 != (UnityEngine.Object) null))
      return;
    ClickEventListener clickEventListener1 = ClickEventListener.Get(scrollbar2.gameObject);
    this.mScrollBarClickEventListener2 = clickEventListener1;
    clickEventListener1.SetPointerUpHandler(new Action<GameObject>(this.OnPointerUpInScrollBar));
    clickEventListener1.SetPointerDownHandler(new Action<GameObject>(this.OnPointerDownInScrollBar));
  }

  private void OnPointerDownInScrollBar(GameObject obj) => this.mCurSnapData.Clear();

  private void OnPointerUpInScrollBar(GameObject obj) => this.ForceSnapUpdateCheck();

  private RowColumnPair FindNearestItemWithLocalPos(float x, float y)
  {
    Vector2 vector2 = new Vector2(x, y);
    RowColumnPair columnAtGivenAbsPos = this.GetCeilItemRowColumnAtGivenAbsPos(vector2.x, vector2.y);
    int mRow = columnAtGivenAbsPos.mRow;
    int mColumn = columnAtGivenAbsPos.mColumn;
    RowColumnPair itemWithLocalPos = new RowColumnPair(-1, -1);
    Vector2 zero = Vector2.zero;
    float num = float.MaxValue;
    for (int row = mRow - 1; row <= mRow + 1; ++row)
    {
      for (int column = mColumn - 1; column <= mColumn + 1; ++column)
      {
        if (row >= 0 && row < this.mRowCount && column >= 0 && column < this.mColumnCount)
        {
          float sqrMagnitude = (this.GetItemSnapPivotLocalPos(row, column) - vector2).sqrMagnitude;
          if ((double) sqrMagnitude < (double) num)
          {
            num = sqrMagnitude;
            itemWithLocalPos.mRow = row;
            itemWithLocalPos.mColumn = column;
          }
        }
      }
    }
    return itemWithLocalPos;
  }

  private Vector2 GetItemSnapPivotLocalPos(int row, int column)
  {
    Vector2 itemAbsPos = this.GetItemAbsPos(row, column);
    if (this.mArrangeType == GridItemArrangeType.TopLeftToBottomRight)
      return new Vector2(itemAbsPos.x + this.mItemSize.x * this.mItemSnapPivot.x, (float) (-(double) itemAbsPos.y - (double) this.mItemSize.y * (1.0 - (double) this.mItemSnapPivot.y)));
    if (this.mArrangeType == GridItemArrangeType.BottomLeftToTopRight)
      return new Vector2(itemAbsPos.x + this.mItemSize.x * this.mItemSnapPivot.x, itemAbsPos.y + this.mItemSize.y * this.mItemSnapPivot.y);
    if (this.mArrangeType == GridItemArrangeType.TopRightToBottomLeft)
      return new Vector2((float) (-(double) itemAbsPos.x - (double) this.mItemSize.x * (1.0 - (double) this.mItemSnapPivot.x)), (float) (-(double) itemAbsPos.y - (double) this.mItemSize.y * (1.0 - (double) this.mItemSnapPivot.y)));
    return this.mArrangeType == GridItemArrangeType.BottomRightToTopLeft ? new Vector2((float) (-(double) itemAbsPos.x - (double) this.mItemSize.x * (1.0 - (double) this.mItemSnapPivot.x)), itemAbsPos.y + this.mItemSize.y * this.mItemSnapPivot.y) : Vector2.zero;
  }

  private Vector2 GetViewPortSnapPivotLocalPos(Vector2 pos)
  {
    float x = 0.0f;
    float y = 0.0f;
    if (this.mArrangeType == GridItemArrangeType.TopLeftToBottomRight)
    {
      x = (float) (-(double) pos.x + (double) this.ViewPortWidth * (double) this.mViewPortSnapPivot.x);
      y = (float) (-(double) pos.y - (double) this.ViewPortHeight * (1.0 - (double) this.mViewPortSnapPivot.y));
    }
    else if (this.mArrangeType == GridItemArrangeType.BottomLeftToTopRight)
    {
      x = (float) (-(double) pos.x + (double) this.ViewPortWidth * (double) this.mViewPortSnapPivot.x);
      y = (float) (-(double) pos.y + (double) this.ViewPortHeight * (double) this.mViewPortSnapPivot.y);
    }
    else if (this.mArrangeType == GridItemArrangeType.TopRightToBottomLeft)
    {
      x = (float) (-(double) pos.x - (double) this.ViewPortWidth * (1.0 - (double) this.mViewPortSnapPivot.x));
      y = (float) (-(double) pos.y - (double) this.ViewPortHeight * (1.0 - (double) this.mViewPortSnapPivot.y));
    }
    else if (this.mArrangeType == GridItemArrangeType.BottomRightToTopLeft)
    {
      x = (float) (-(double) pos.x - (double) this.ViewPortWidth * (1.0 - (double) this.mViewPortSnapPivot.x));
      y = (float) (-(double) pos.y + (double) this.ViewPortHeight * (double) this.mViewPortSnapPivot.y);
    }
    return new Vector2(x, y);
  }

  private void UpdateNearestSnapItem(bool forceSendEvent)
  {
    if (!this.mItemSnapEnable || this.mItemGroupList.Count == 0 || !this.IsContainerTransCanMove())
      return;
    Vector2 containerVaildPos = this.GetContainerVaildPos(this.ContainerTrans.anchoredPosition3D.x, this.ContainerTrans.anchoredPosition3D.y);
    bool flag = (double) containerVaildPos.y != (double) this.mLastSnapCheckPos.y || (double) containerVaildPos.x != (double) this.mLastSnapCheckPos.x;
    this.mLastSnapCheckPos = (Vector3) containerVaildPos;
    if (!flag && this.mLeftSnapUpdateExtraCount > 0)
    {
      --this.mLeftSnapUpdateExtraCount;
      flag = true;
    }
    if (!flag)
      return;
    RowColumnPair rowColumnPair = new RowColumnPair(-1, -1);
    Vector2 snapPivotLocalPos = this.GetViewPortSnapPivotLocalPos(containerVaildPos);
    RowColumnPair itemWithLocalPos = this.FindNearestItemWithLocalPos(snapPivotLocalPos.x, snapPivotLocalPos.y);
    if (itemWithLocalPos.mRow >= 0)
    {
      RowColumnPair nearestItemRowColumn = this.mCurSnapNearestItemRowColumn;
      this.mCurSnapNearestItemRowColumn = itemWithLocalPos;
      if (!forceSendEvent && !(nearestItemRowColumn != this.mCurSnapNearestItemRowColumn) || this.mOnSnapNearestChanged == null)
        return;
      this.mOnSnapNearestChanged(this);
    }
    else
    {
      this.mCurSnapNearestItemRowColumn.mRow = -1;
      this.mCurSnapNearestItemRowColumn.mColumn = -1;
    }
  }

  private void UpdateFromSettingParam(LoopGridViewSettingParam param)
  {
    if (param == null)
      return;
    if (param.mItemSize != null)
      this.mItemSize = (Vector2) param.mItemSize;
    if (param.mItemPadding != null)
      this.mItemPadding = (Vector2) param.mItemPadding;
    if (param.mPadding != null)
      this.mPadding = (RectOffset) param.mPadding;
    if (param.mGridFixedType != null)
      this.mGridFixedType = (GridFixedType) param.mGridFixedType;
    if (param.mFixedRowOrColumnCount == null)
      return;
    this.mFixedRowOrColumnCount = (int) param.mFixedRowOrColumnCount;
  }

  public void FinishSnapImmediately() => this.UpdateSnapMove(true);

  private void UpdateSnapMove(bool immediate = false, bool forceSendEvent = false)
  {
    if (!this.mItemSnapEnable)
      return;
    this.UpdateNearestSnapItem(false);
    Vector2 anchoredPosition3D = (Vector2) this.mContainerTrans.anchoredPosition3D;
    if (!this.CanSnap())
    {
      this.ClearSnapData();
    }
    else
    {
      this.UpdateCurSnapData();
      if (this.mCurSnapData.mSnapStatus != SnapStatus.SnapMoving)
        return;
      if ((double) Mathf.Abs(this.mScrollRect.velocity.x) + (double) Mathf.Abs(this.mScrollRect.velocity.y) > 0.0)
        this.mScrollRect.StopMovement();
      float mCurSnapVal = this.mCurSnapData.mCurSnapVal;
      this.mCurSnapData.mCurSnapVal = Mathf.SmoothDamp(this.mCurSnapData.mCurSnapVal, this.mCurSnapData.mTargetSnapVal, ref this.mSmoothDumpVel, this.mSmoothDumpRate);
      float num = this.mCurSnapData.mCurSnapVal - mCurSnapVal;
      Vector2 vector2;
      if (immediate || (double) Mathf.Abs(this.mCurSnapData.mTargetSnapVal - this.mCurSnapData.mCurSnapVal) < (double) this.mSnapFinishThreshold)
      {
        vector2 = anchoredPosition3D + (this.mCurSnapData.mTargetSnapVal - mCurSnapVal) * this.mCurSnapData.mSnapNeedMoveDir;
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoveFinish;
        if (this.mOnSnapItemFinished != null)
        {
          LoopGridViewItem shownItemByRowColumn = this.GetShownItemByRowColumn(this.mCurSnapNearestItemRowColumn.mRow, this.mCurSnapNearestItemRowColumn.mColumn);
          if ((UnityEngine.Object) shownItemByRowColumn != (UnityEngine.Object) null)
            this.mOnSnapItemFinished(this, shownItemByRowColumn);
        }
      }
      else
        vector2 = anchoredPosition3D + num * this.mCurSnapData.mSnapNeedMoveDir;
      this.mContainerTrans.anchoredPosition3D = (Vector3) this.GetContainerVaildPos(vector2.x, vector2.y);
    }
  }

  private GridItemGroup GetShownGroup(int groupIndex)
  {
    if (groupIndex < 0)
      return (GridItemGroup) null;
    int count = this.mItemGroupList.Count;
    if (count == 0)
      return (GridItemGroup) null;
    return groupIndex < this.mItemGroupList[0].GroupIndex || groupIndex > this.mItemGroupList[count - 1].GroupIndex ? (GridItemGroup) null : this.mItemGroupList[groupIndex - this.mItemGroupList[0].GroupIndex];
  }

  private void FillCurSnapData(int row, int column)
  {
    Vector2 snapPivotLocalPos = this.GetItemSnapPivotLocalPos(row, column);
    Vector2 vector2 = this.GetViewPortSnapPivotLocalPos(this.GetContainerVaildPos(this.ContainerTrans.anchoredPosition3D.x, this.ContainerTrans.anchoredPosition3D.y)) - snapPivotLocalPos;
    if (!this.mScrollRect.horizontal)
      vector2.x = 0.0f;
    if (!this.mScrollRect.vertical)
      vector2.y = 0.0f;
    this.mCurSnapData.mTargetSnapVal = vector2.magnitude;
    this.mCurSnapData.mCurSnapVal = 0.0f;
    this.mCurSnapData.mSnapNeedMoveDir = vector2.normalized;
  }

  private void UpdateCurSnapData()
  {
    if (this.mItemGroupList.Count == 0)
    {
      this.mCurSnapData.Clear();
    }
    else
    {
      if (this.mCurSnapData.mSnapStatus == SnapStatus.SnapMoveFinish)
      {
        if (this.mCurSnapData.mSnapTarget == this.mCurSnapNearestItemRowColumn)
          return;
        this.mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
      }
      if (this.mCurSnapData.mSnapStatus == SnapStatus.SnapMoving)
      {
        if (this.mCurSnapData.mSnapTarget == this.mCurSnapNearestItemRowColumn || this.mCurSnapData.mIsForceSnapTo)
          return;
        this.mCurSnapData.mSnapStatus = SnapStatus.NoTargetSet;
      }
      if (this.mCurSnapData.mSnapStatus == SnapStatus.NoTargetSet)
      {
        if ((UnityEngine.Object) this.GetShownItemByRowColumn(this.mCurSnapNearestItemRowColumn.mRow, this.mCurSnapNearestItemRowColumn.mColumn) == (UnityEngine.Object) null)
          return;
        this.mCurSnapData.mSnapTarget = this.mCurSnapNearestItemRowColumn;
        this.mCurSnapData.mSnapStatus = SnapStatus.TargetHasSet;
        this.mCurSnapData.mIsForceSnapTo = false;
      }
      if (this.mCurSnapData.mSnapStatus != SnapStatus.TargetHasSet)
        return;
      LoopGridViewItem shownItemByRowColumn = this.GetShownItemByRowColumn(this.mCurSnapData.mSnapTarget.mRow, this.mCurSnapData.mSnapTarget.mColumn);
      if ((UnityEngine.Object) shownItemByRowColumn == (UnityEngine.Object) null)
      {
        this.mCurSnapData.Clear();
      }
      else
      {
        this.FillCurSnapData(shownItemByRowColumn.Row, shownItemByRowColumn.Column);
        this.mCurSnapData.mSnapStatus = SnapStatus.SnapMoving;
      }
    }
  }

  private bool CanSnap()
  {
    if (this.mIsDraging || (UnityEngine.Object) this.mScrollBarClickEventListener1 != (UnityEngine.Object) null && this.mScrollBarClickEventListener1.IsPressd || (UnityEngine.Object) this.mScrollBarClickEventListener2 != (UnityEngine.Object) null && this.mScrollBarClickEventListener2.IsPressd || !this.IsContainerTransCanMove() || (double) Mathf.Abs(this.mScrollRect.velocity.x) > (double) this.mSnapVecThreshold || (double) Mathf.Abs(this.mScrollRect.velocity.y) > (double) this.mSnapVecThreshold)
      return false;
    Vector3 anchoredPosition3D = this.mContainerTrans.anchoredPosition3D;
    Vector2 containerVaildPos = this.GetContainerVaildPos(anchoredPosition3D.x, anchoredPosition3D.y);
    return (double) Mathf.Abs(anchoredPosition3D.x - containerVaildPos.x) <= 3.0 && (double) Mathf.Abs(anchoredPosition3D.y - containerVaildPos.y) <= 3.0;
  }

  private GridItemGroup GetOneItemGroupObj()
  {
    int count = this.mItemGroupObjPool.Count;
    if (count == 0)
      return new GridItemGroup();
    GridItemGroup oneItemGroupObj = this.mItemGroupObjPool[count - 1];
    this.mItemGroupObjPool.RemoveAt(count - 1);
    return oneItemGroupObj;
  }

  private void RecycleOneItemGroupObj(GridItemGroup obj) => this.mItemGroupObjPool.Add(obj);

  private class SnapData
  {
    public SnapStatus mSnapStatus;
    public RowColumnPair mSnapTarget;
    public Vector2 mSnapNeedMoveDir;
    public float mTargetSnapVal;
    public float mCurSnapVal;
    public bool mIsForceSnapTo;

    public void Clear()
    {
      this.mSnapStatus = SnapStatus.NoTargetSet;
      this.mIsForceSnapTo = false;
    }
  }

  private class ItemRangeData
  {
    public int mMaxRow;
    public int mMinRow;
    public int mMaxColumn;
    public int mMinColumn;
    public Vector2 mCheckedPosition;
  }
}
