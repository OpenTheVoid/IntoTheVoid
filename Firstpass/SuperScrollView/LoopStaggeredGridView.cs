// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopStaggeredGridView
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

public class LoopStaggeredGridView : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  private Dictionary<string, StaggeredGridItemPool> mItemPoolDict = new Dictionary<string, StaggeredGridItemPool>();
  private List<StaggeredGridItemPool> mItemPoolList = new List<StaggeredGridItemPool>();
  [SerializeField]
  private List<StaggeredGridItemPrefabConfData> mItemPrefabDataList = new List<StaggeredGridItemPrefabConfData>();
  [SerializeField]
  private ListItemArrangeType mArrangeType;
  private RectTransform mContainerTrans;
  private ScrollRect mScrollRect;
  private int mGroupCount;
  private List<StaggeredGridItemGroup> mItemGroupList = new List<StaggeredGridItemGroup>();
  private List<ItemIndexData> mItemIndexDataList = new List<ItemIndexData>();
  private RectTransform mScrollRectTransform;
  private RectTransform mViewPortRectTransform;
  private float mItemDefaultWithPaddingSize = 20f;
  private int mItemTotalCount;
  private bool mIsVertList;
  private Func<LoopStaggeredGridView, int, LoopStaggeredGridViewItem> mOnGetItemByItemIndex;
  private Vector3[] mItemWorldCorners = new Vector3[4];
  private Vector3[] mViewPortRectLocalCorners = new Vector3[4];
  private float mDistanceForRecycle0 = 300f;
  private float mDistanceForNew0 = 200f;
  private float mDistanceForRecycle1 = 300f;
  private float mDistanceForNew1 = 200f;
  private bool mIsDraging;
  private PointerEventData mPointerEventData;
  public Action mOnBeginDragAction;
  public Action mOnDragingAction;
  public Action mOnEndDragAction;
  private Vector3 mLastFrameContainerPos = Vector3.zero;
  private bool mListViewInited;
  private int mListUpdateCheckFrameCount;
  private GridViewLayoutParam mLayoutParam;

  public ListItemArrangeType ArrangeType
  {
    get => this.mArrangeType;
    set => this.mArrangeType = value;
  }

  public List<StaggeredGridItemPrefabConfData> ItemPrefabDataList => this.mItemPrefabDataList;

  public int ListUpdateCheckFrameCount => this.mListUpdateCheckFrameCount;

  public bool IsVertList => this.mIsVertList;

  public int ItemTotalCount => this.mItemTotalCount;

  public RectTransform ContainerTrans => this.mContainerTrans;

  public ScrollRect ScrollRect => this.mScrollRect;

  public bool IsDraging => this.mIsDraging;

  public GridViewLayoutParam LayoutParam => this.mLayoutParam;

  public bool IsInited => this.mListViewInited;

  public StaggeredGridItemGroup GetItemGroupByIndex(int index)
  {
    int count = this.mItemGroupList.Count;
    return index < 0 || index >= count ? (StaggeredGridItemGroup) null : this.mItemGroupList[index];
  }

  public StaggeredGridItemPrefabConfData GetItemPrefabConfData(string prefabName)
  {
    foreach (StaggeredGridItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
    {
      if ((UnityEngine.Object) mItemPrefabData.mItemPrefab == (UnityEngine.Object) null)
        Debug.LogError((object) "A item prefab is null ");
      else if (prefabName == mItemPrefabData.mItemPrefab.name)
        return mItemPrefabData;
    }
    return (StaggeredGridItemPrefabConfData) null;
  }

  public void InitListView(
    int itemTotalCount,
    GridViewLayoutParam layoutParam,
    Func<LoopStaggeredGridView, int, LoopStaggeredGridViewItem> onGetItemByItemIndex,
    StaggeredGridViewInitParam initParam = null)
  {
    this.mLayoutParam = layoutParam;
    if (this.mLayoutParam == null)
    {
      Debug.LogError((object) "layoutParam can not be null!");
    }
    else
    {
      if (!this.mLayoutParam.CheckParam())
        return;
      if (initParam != null)
      {
        this.mDistanceForRecycle0 = initParam.mDistanceForRecycle0;
        this.mDistanceForNew0 = initParam.mDistanceForNew0;
        this.mDistanceForRecycle1 = initParam.mDistanceForRecycle1;
        this.mDistanceForNew1 = initParam.mDistanceForNew1;
        this.mItemDefaultWithPaddingSize = initParam.mItemDefaultWithPaddingSize;
      }
      this.mScrollRect = this.gameObject.GetComponent<ScrollRect>();
      if ((UnityEngine.Object) this.mScrollRect == (UnityEngine.Object) null)
      {
        Debug.LogError((object) "LoopStaggeredGridView Init Failed! ScrollRect component not found!");
      }
      else
      {
        if ((double) this.mDistanceForRecycle0 <= (double) this.mDistanceForNew0)
          Debug.LogError((object) "mDistanceForRecycle0 should be bigger than mDistanceForNew0");
        if ((double) this.mDistanceForRecycle1 <= (double) this.mDistanceForNew1)
          Debug.LogError((object) "mDistanceForRecycle1 should be bigger than mDistanceForNew1");
        this.mScrollRectTransform = this.mScrollRect.GetComponent<RectTransform>();
        this.mContainerTrans = this.mScrollRect.content;
        this.mViewPortRectTransform = this.mScrollRect.viewport;
        this.mGroupCount = this.mLayoutParam.mColumnOrRowCount;
        if ((UnityEngine.Object) this.mViewPortRectTransform == (UnityEngine.Object) null)
          this.mViewPortRectTransform = this.mScrollRectTransform;
        if (this.mScrollRect.horizontalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.horizontalScrollbar != (UnityEngine.Object) null)
          Debug.LogError((object) "ScrollRect.horizontalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
        if (this.mScrollRect.verticalScrollbarVisibility == ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport && (UnityEngine.Object) this.mScrollRect.verticalScrollbar != (UnityEngine.Object) null)
          Debug.LogError((object) "ScrollRect.verticalScrollbarVisibility cannot be set to AutoHideAndExpandViewport");
        this.mIsVertList = this.mArrangeType == ListItemArrangeType.TopToBottom || this.mArrangeType == ListItemArrangeType.BottomToTop;
        this.mScrollRect.horizontal = !this.mIsVertList;
        this.mScrollRect.vertical = this.mIsVertList;
        this.AdjustPivot(this.mViewPortRectTransform);
        this.AdjustAnchor(this.mContainerTrans);
        this.AdjustContainerPivot(this.mContainerTrans);
        this.InitItemPool();
        this.mOnGetItemByItemIndex = onGetItemByItemIndex;
        if (this.mListViewInited)
          Debug.LogError((object) "LoopStaggeredGridView.InitListView method can be called only once.");
        this.mListViewInited = true;
        this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
        this.mContainerTrans.anchoredPosition3D = Vector3.zero;
        this.mItemTotalCount = itemTotalCount;
        this.UpdateLayoutParamAutoValue();
        this.mItemGroupList.Clear();
        for (int groupIndex = 0; groupIndex < this.mGroupCount; ++groupIndex)
        {
          StaggeredGridItemGroup staggeredGridItemGroup = new StaggeredGridItemGroup();
          staggeredGridItemGroup.Init(this, this.mItemTotalCount, groupIndex, new Func<int, int, LoopStaggeredGridViewItem>(this.GetNewItemByGroupAndIndex));
          this.mItemGroupList.Add(staggeredGridItemGroup);
        }
        this.UpdateContentSize();
      }
    }
  }

  public void ResetGridViewLayoutParam(int itemTotalCount, GridViewLayoutParam layoutParam)
  {
    if (!this.mListViewInited)
    {
      Debug.LogError((object) "ResetLayoutParam can not use before LoopStaggeredGridView.InitListView are called!");
    }
    else
    {
      this.mScrollRect.StopMovement();
      this.SetListItemCount(0);
      this.RecycleAllItem();
      this.ClearAllTmpRecycledItem();
      this.mLayoutParam = layoutParam;
      if (this.mLayoutParam == null)
      {
        Debug.LogError((object) "layoutParam can not be null!");
      }
      else
      {
        if (!this.mLayoutParam.CheckParam())
          return;
        this.mGroupCount = this.mLayoutParam.mColumnOrRowCount;
        this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
        this.mContainerTrans.anchoredPosition3D = Vector3.zero;
        this.mItemTotalCount = itemTotalCount;
        this.UpdateLayoutParamAutoValue();
        this.mItemGroupList.Clear();
        for (int groupIndex = 0; groupIndex < this.mGroupCount; ++groupIndex)
        {
          StaggeredGridItemGroup staggeredGridItemGroup = new StaggeredGridItemGroup();
          staggeredGridItemGroup.Init(this, this.mItemTotalCount, groupIndex, new Func<int, int, LoopStaggeredGridViewItem>(this.GetNewItemByGroupAndIndex));
          this.mItemGroupList.Add(staggeredGridItemGroup);
        }
        this.UpdateContentSize();
      }
    }
  }

  private void UpdateLayoutParamAutoValue()
  {
    if (this.mLayoutParam.mCustomColumnOrRowOffsetArray != null)
      return;
    this.mLayoutParam.mCustomColumnOrRowOffsetArray = new float[this.mGroupCount];
    float num1 = this.mLayoutParam.mItemWidthOrHeight * (float) this.mGroupCount;
    float num2 = !this.IsVertList ? (this.ViewPortHeight - this.mLayoutParam.mPadding1 - this.mLayoutParam.mPadding2 - num1) / (float) (this.mGroupCount - 1) : (this.ViewPortWidth - this.mLayoutParam.mPadding1 - this.mLayoutParam.mPadding2 - num1) / (float) (this.mGroupCount - 1);
    float num3 = this.mLayoutParam.mPadding1;
    for (int index = 0; index < this.mGroupCount; ++index)
    {
      this.mLayoutParam.mCustomColumnOrRowOffsetArray[index] = !this.IsVertList ? -num3 : num3;
      num3 = num3 + this.mLayoutParam.mItemWidthOrHeight + num2;
    }
  }

  public LoopStaggeredGridViewItem NewListViewItem(string itemPrefabName)
  {
    StaggeredGridItemPool staggeredGridItemPool = (StaggeredGridItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(itemPrefabName, out staggeredGridItemPool))
      return (LoopStaggeredGridViewItem) null;
    LoopStaggeredGridViewItem staggeredGridViewItem = staggeredGridItemPool.GetItem();
    RectTransform component = staggeredGridViewItem.GetComponent<RectTransform>();
    component.SetParent((Transform) this.mContainerTrans);
    component.localScale = Vector3.one;
    component.anchoredPosition3D = Vector3.zero;
    component.localEulerAngles = Vector3.zero;
    staggeredGridViewItem.ParentListView = this;
    return staggeredGridViewItem;
  }

  public void SetListItemCount(int itemCount, bool resetPos = true)
  {
    if (itemCount == this.mItemTotalCount)
      return;
    int count1 = this.mItemGroupList.Count;
    this.mItemTotalCount = itemCount;
    for (int index = 0; index < count1; ++index)
      this.mItemGroupList[index].SetListItemCount(this.mItemTotalCount);
    this.UpdateContentSize();
    if (this.mItemTotalCount == 0)
    {
      this.mItemIndexDataList.Clear();
      this.ClearAllTmpRecycledItem();
    }
    else
    {
      int count2 = this.mItemIndexDataList.Count;
      if (count2 > this.mItemTotalCount)
        this.mItemIndexDataList.RemoveRange(this.mItemTotalCount, count2 - this.mItemTotalCount);
      if (resetPos)
      {
        this.MovePanelToItemIndex(0, 0.0f);
      }
      else
      {
        if (count2 <= this.mItemTotalCount)
          return;
        this.MovePanelToItemIndex(this.mItemTotalCount - 1, 0.0f);
      }
    }
  }

  public void MovePanelToItemIndex(int itemIndex, float offset)
  {
    this.mScrollRect.StopMovement();
    if (this.mItemTotalCount == 0 || itemIndex < 0)
      return;
    this.CheckAllGroupIfNeedUpdateItemPos();
    this.UpdateContentSize();
    float viewPortSize = this.ViewPortSize;
    float contentSize1 = this.GetContentSize();
    if ((double) contentSize1 <= (double) viewPortSize)
    {
      if (this.IsVertList)
        this.SetAnchoredPositionY(this.mContainerTrans, 0.0f);
      else
        this.SetAnchoredPositionX(this.mContainerTrans, 0.0f);
    }
    else
    {
      if (itemIndex >= this.mItemTotalCount)
        itemIndex = this.mItemTotalCount - 1;
      float absPosByItemIndex = this.GetItemAbsPosByItemIndex(itemIndex);
      if ((double) absPosByItemIndex < 0.0)
        return;
      if (this.IsVertList)
      {
        float num1 = this.mArrangeType == ListItemArrangeType.TopToBottom ? 1f : -1f;
        float num2 = absPosByItemIndex + offset;
        if ((double) num2 < 0.0)
          num2 = 0.0f;
        if ((double) contentSize1 - (double) num2 >= (double) viewPortSize)
        {
          this.SetAnchoredPositionY(this.mContainerTrans, num1 * num2);
        }
        else
        {
          this.SetAnchoredPositionY(this.mContainerTrans, num1 * (contentSize1 - viewPortSize));
          this.UpdateListView(viewPortSize + 100f, viewPortSize + 100f, viewPortSize, viewPortSize);
          this.ClearAllTmpRecycledItem();
          this.UpdateContentSize();
          float contentSize2 = this.GetContentSize();
          if ((double) contentSize2 - (double) num2 >= (double) viewPortSize)
            this.SetAnchoredPositionY(this.mContainerTrans, num1 * num2);
          else
            this.SetAnchoredPositionY(this.mContainerTrans, num1 * (contentSize2 - viewPortSize));
        }
      }
      else
      {
        float num3 = this.mArrangeType == ListItemArrangeType.RightToLeft ? 1f : -1f;
        float num4 = absPosByItemIndex + offset;
        if ((double) num4 < 0.0)
          num4 = 0.0f;
        if ((double) contentSize1 - (double) num4 >= (double) viewPortSize)
        {
          this.SetAnchoredPositionX(this.mContainerTrans, num3 * num4);
        }
        else
        {
          this.SetAnchoredPositionX(this.mContainerTrans, num3 * (contentSize1 - viewPortSize));
          this.UpdateListView(viewPortSize + 100f, viewPortSize + 100f, viewPortSize, viewPortSize);
          this.ClearAllTmpRecycledItem();
          this.UpdateContentSize();
          float contentSize3 = this.GetContentSize();
          if ((double) contentSize3 - (double) num4 >= (double) viewPortSize)
            this.SetAnchoredPositionX(this.mContainerTrans, num3 * num4);
          else
            this.SetAnchoredPositionX(this.mContainerTrans, num3 * (contentSize3 - viewPortSize));
        }
      }
    }
  }

  public LoopStaggeredGridViewItem GetShownItemByItemIndex(int itemIndex)
  {
    ItemIndexData itemIndexData = this.GetItemIndexData(itemIndex);
    return itemIndexData == null ? (LoopStaggeredGridViewItem) null : this.GetItemGroupByIndex(itemIndexData.mGroupIndex).GetShownItemByIndexInGroup(itemIndexData.mIndexInGroup);
  }

  public void RefreshAllShownItem()
  {
    int count = this.mItemGroupList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemGroupList[index].RefreshAllShownItem();
  }

  public void OnItemSizeChanged(int itemIndex)
  {
    ItemIndexData itemIndexData = this.GetItemIndexData(itemIndex);
    if (itemIndexData == null)
      return;
    this.GetItemGroupByIndex(itemIndexData.mGroupIndex).OnItemSizeChanged(itemIndexData.mIndexInGroup);
  }

  public void RefreshItemByItemIndex(int itemIndex)
  {
    ItemIndexData itemIndexData = this.GetItemIndexData(itemIndex);
    if (itemIndexData == null)
      return;
    this.GetItemGroupByIndex(itemIndexData.mGroupIndex).RefreshItemByIndexInGroup(itemIndexData.mIndexInGroup);
  }

  public void ResetListView(bool resetPos = true)
  {
    this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
    if (!resetPos)
      return;
    this.mContainerTrans.anchoredPosition3D = Vector3.zero;
  }

  public float ViewPortSize
  {
    get
    {
      return this.mIsVertList ? this.mViewPortRectTransform.rect.height : this.mViewPortRectTransform.rect.width;
    }
  }

  public float ViewPortWidth => this.mViewPortRectTransform.rect.width;

  public float ViewPortHeight => this.mViewPortRectTransform.rect.height;

  public void RecycleAllItem()
  {
    int count = this.mItemGroupList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemGroupList[index].RecycleAllItem();
  }

  public void RecycleItemTmp(LoopStaggeredGridViewItem item)
  {
    if ((UnityEngine.Object) item == (UnityEngine.Object) null || string.IsNullOrEmpty(item.ItemPrefabName))
      return;
    StaggeredGridItemPool staggeredGridItemPool = (StaggeredGridItemPool) null;
    if (!this.mItemPoolDict.TryGetValue(item.ItemPrefabName, out staggeredGridItemPool))
      return;
    staggeredGridItemPool.RecycleItem(item);
  }

  public void ClearAllTmpRecycledItem()
  {
    int count = this.mItemPoolList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemPoolList[index].ClearTmpRecycledItem();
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
    foreach (StaggeredGridItemPrefabConfData mItemPrefabData in this.mItemPrefabDataList)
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
            if ((UnityEngine.Object) mItemPrefabData.mItemPrefab.GetComponent<LoopStaggeredGridViewItem>() == (UnityEngine.Object) null)
              mItemPrefabData.mItemPrefab.AddComponent<LoopStaggeredGridViewItem>();
            StaggeredGridItemPool staggeredGridItemPool = new StaggeredGridItemPool();
            staggeredGridItemPool.Init(mItemPrefabData.mItemPrefab, mItemPrefabData.mPadding, mItemPrefabData.mInitCreateCount, this.mContainerTrans);
            this.mItemPoolDict.Add(name, staggeredGridItemPool);
            this.mItemPoolList.Add(staggeredGridItemPool);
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
    if (this.mOnEndDragAction == null)
      return;
    this.mOnEndDragAction();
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

  public int CurMaxCreatedItemIndexCount => this.mItemIndexDataList.Count;

  private void SetAnchoredPositionX(RectTransform rtf, float x)
  {
    Vector3 anchoredPosition3D = rtf.anchoredPosition3D with
    {
      x = x
    };
    rtf.anchoredPosition3D = anchoredPosition3D;
  }

  private void SetAnchoredPositionY(RectTransform rtf, float y)
  {
    Vector3 anchoredPosition3D = rtf.anchoredPosition3D with
    {
      y = y
    };
    rtf.anchoredPosition3D = anchoredPosition3D;
  }

  public ItemIndexData GetItemIndexData(int itemIndex)
  {
    int count = this.mItemIndexDataList.Count;
    return itemIndex < 0 || itemIndex >= count ? (ItemIndexData) null : this.mItemIndexDataList[itemIndex];
  }

  public void UpdateAllGroupShownItemsPos()
  {
    int count = this.mItemGroupList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemGroupList[index].UpdateAllShownItemsPos();
  }

  private void CheckAllGroupIfNeedUpdateItemPos()
  {
    int count = this.mItemGroupList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemGroupList[index].CheckIfNeedUpdateItemPos();
  }

  public float GetItemAbsPosByItemIndex(int itemIndex)
  {
    if (itemIndex < 0 || itemIndex >= this.mItemIndexDataList.Count)
      return -1f;
    ItemIndexData mItemIndexData = this.mItemIndexDataList[itemIndex];
    return this.mItemGroupList[mItemIndexData.mGroupIndex].GetItemPos(mItemIndexData.mIndexInGroup);
  }

  public LoopStaggeredGridViewItem GetNewItemByGroupAndIndex(int groupIndex, int indexInGroup)
  {
    if (indexInGroup < 0)
      return (LoopStaggeredGridViewItem) null;
    if (this.mItemTotalCount == 0)
      return (LoopStaggeredGridViewItem) null;
    List<int> itemIndexMap = this.mItemGroupList[groupIndex].ItemIndexMap;
    int count1 = itemIndexMap.Count;
    if (count1 > indexInGroup)
    {
      int num = itemIndexMap[indexInGroup];
      LoopStaggeredGridViewItem itemByGroupAndIndex = this.mOnGetItemByItemIndex(this, num);
      if ((UnityEngine.Object) itemByGroupAndIndex == (UnityEngine.Object) null)
        return (LoopStaggeredGridViewItem) null;
      itemByGroupAndIndex.StartPosOffset = this.mLayoutParam.mCustomColumnOrRowOffsetArray[groupIndex];
      itemByGroupAndIndex.ItemIndexInGroup = indexInGroup;
      itemByGroupAndIndex.ItemIndex = num;
      itemByGroupAndIndex.ItemCreatedCheckFrameCount = this.mListUpdateCheckFrameCount;
      return itemByGroupAndIndex;
    }
    if (count1 != indexInGroup)
      return (LoopStaggeredGridViewItem) null;
    int count2 = this.mItemIndexDataList.Count;
    if (count2 >= this.mItemTotalCount)
      return (LoopStaggeredGridViewItem) null;
    int num1 = count2;
    LoopStaggeredGridViewItem itemByGroupAndIndex1 = this.mOnGetItemByItemIndex(this, num1);
    if ((UnityEngine.Object) itemByGroupAndIndex1 == (UnityEngine.Object) null)
      return (LoopStaggeredGridViewItem) null;
    itemIndexMap.Add(num1);
    this.mItemIndexDataList.Add(new ItemIndexData()
    {
      mGroupIndex = groupIndex,
      mIndexInGroup = indexInGroup
    });
    itemByGroupAndIndex1.StartPosOffset = this.mLayoutParam.mCustomColumnOrRowOffsetArray[groupIndex];
    itemByGroupAndIndex1.ItemIndexInGroup = indexInGroup;
    itemByGroupAndIndex1.ItemIndex = num1;
    itemByGroupAndIndex1.ItemCreatedCheckFrameCount = this.mListUpdateCheckFrameCount;
    return itemByGroupAndIndex1;
  }

  private int GetCurShouldAddNewItemGroupIndex()
  {
    float num = float.MaxValue;
    int count = this.mItemGroupList.Count;
    int newItemGroupIndex = 0;
    for (int index = 0; index < count; ++index)
    {
      float shownItemPosMaxValue = this.mItemGroupList[index].GetShownItemPosMaxValue();
      if ((double) shownItemPosMaxValue < (double) num)
      {
        num = shownItemPosMaxValue;
        newItemGroupIndex = index;
      }
    }
    return newItemGroupIndex;
  }

  public void UpdateListViewWithDefault()
  {
    this.UpdateListView(this.mDistanceForRecycle0, this.mDistanceForRecycle1, this.mDistanceForNew0, this.mDistanceForNew1);
    this.UpdateContentSize();
  }

  private void Update()
  {
    if (!this.mListViewInited)
      return;
    this.UpdateListViewWithDefault();
    this.ClearAllTmpRecycledItem();
    this.mLastFrameContainerPos = this.mContainerTrans.anchoredPosition3D;
  }

  public void UpdateListView(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    ++this.mListUpdateCheckFrameCount;
    bool flag = true;
    int num1 = 0;
    int num2 = 9999;
    int count = this.mItemGroupList.Count;
    for (int index = 0; index < count; ++index)
      this.mItemGroupList[index].UpdateListViewPart1(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1);
    for (; flag; flag = this.mItemGroupList[this.GetCurShouldAddNewItemGroupIndex()].UpdateListViewPart2(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1))
    {
      ++num1;
      if (num1 >= num2)
      {
        Debug.LogError((object) $"UpdateListView while loop {num1.ToString()} times! something is wrong!");
        break;
      }
    }
  }

  public float GetContentSize()
  {
    return this.mIsVertList ? this.mContainerTrans.rect.height : this.mContainerTrans.rect.width;
  }

  public void UpdateContentSize()
  {
    int count = this.mItemGroupList.Count;
    float size = 0.0f;
    for (int index = 0; index < count; ++index)
    {
      float contentPanelSize = this.mItemGroupList[index].GetContentPanelSize();
      if ((double) contentPanelSize > (double) size)
        size = contentPanelSize;
    }
    if (this.mIsVertList)
    {
      if ((double) this.mContainerTrans.rect.height == (double) size)
        return;
      this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
    }
    else
    {
      if ((double) this.mContainerTrans.rect.width == (double) size)
        return;
      this.mContainerTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
    }
  }
}
