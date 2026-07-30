// Decompiled with JetBrains decompiler
// Type: SuperScrollView.StaggeredGridItemGroup
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SuperScrollView;

public class StaggeredGridItemGroup
{
  private LoopStaggeredGridView mParentGridView;
  private ListItemArrangeType mArrangeType;
  private List<LoopStaggeredGridViewItem> mItemList = new List<LoopStaggeredGridViewItem>();
  private RectTransform mContainerTrans;
  private ScrollRect mScrollRect;
  public int mGroupIndex;
  private GameObject mGameObject;
  private List<int> mItemIndexMap = new List<int>();
  private RectTransform mScrollRectTransform;
  private RectTransform mViewPortRectTransform;
  private float mItemDefaultWithPaddingSize;
  private int mItemTotalCount;
  private bool mIsVertList;
  private Func<int, int, LoopStaggeredGridViewItem> mOnGetItemByIndex;
  private Vector3[] mItemWorldCorners = new Vector3[4];
  private Vector3[] mViewPortRectLocalCorners = new Vector3[4];
  private int mCurReadyMinItemIndex;
  private int mCurReadyMaxItemIndex;
  private bool mNeedCheckNextMinItem = true;
  private bool mNeedCheckNextMaxItem = true;
  private ItemPosMgr mItemPosMgr;
  private bool mSupportScrollBar = true;
  private int mLastItemIndex;
  private float mLastItemPadding;
  private Vector3 mLastFrameContainerPos = Vector3.zero;
  private int mListUpdateCheckFrameCount;

  public void Init(
    LoopStaggeredGridView parent,
    int itemTotalCount,
    int groupIndex,
    Func<int, int, LoopStaggeredGridViewItem> onGetItemByIndex)
  {
    this.mGroupIndex = groupIndex;
    this.mParentGridView = parent;
    this.mArrangeType = this.mParentGridView.ArrangeType;
    this.mGameObject = this.mParentGridView.gameObject;
    this.mScrollRect = this.mGameObject.GetComponent<ScrollRect>();
    this.mItemPosMgr = new ItemPosMgr(this.mItemDefaultWithPaddingSize);
    this.mScrollRectTransform = this.mScrollRect.GetComponent<RectTransform>();
    this.mContainerTrans = this.mScrollRect.content;
    this.mViewPortRectTransform = this.mScrollRect.viewport;
    if ((UnityEngine.Object) this.mViewPortRectTransform == (UnityEngine.Object) null)
      this.mViewPortRectTransform = this.mScrollRectTransform;
    this.mIsVertList = this.mArrangeType == ListItemArrangeType.TopToBottom || this.mArrangeType == ListItemArrangeType.BottomToTop;
    this.mOnGetItemByIndex = onGetItemByIndex;
    this.mItemTotalCount = itemTotalCount;
    this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
    if (this.mItemTotalCount < 0)
      this.mSupportScrollBar = false;
    if (this.mSupportScrollBar)
      this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
    else
      this.mItemPosMgr.SetItemMaxCount(0);
    this.mCurReadyMaxItemIndex = 0;
    this.mCurReadyMinItemIndex = 0;
    this.mNeedCheckNextMaxItem = true;
    this.mNeedCheckNextMinItem = true;
  }

  public List<int> ItemIndexMap => this.mItemIndexMap;

  public void ResetListView()
  {
    this.mViewPortRectTransform.GetLocalCorners(this.mViewPortRectLocalCorners);
  }

  public LoopStaggeredGridViewItem GetShownItemByItemIndex(int itemIndex)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return (LoopStaggeredGridViewItem) null;
    if (itemIndex < this.mItemList[0].ItemIndex || itemIndex > this.mItemList[count - 1].ItemIndex)
      return (LoopStaggeredGridViewItem) null;
    for (int index = 0; index < count; ++index)
    {
      LoopStaggeredGridViewItem mItem = this.mItemList[index];
      if (mItem.ItemIndex == itemIndex)
        return mItem;
    }
    return (LoopStaggeredGridViewItem) null;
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

  private bool IsDraging => this.mParentGridView.IsDraging;

  public LoopStaggeredGridViewItem GetShownItemByIndexInGroup(int indexInGroup)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return (LoopStaggeredGridViewItem) null;
    return indexInGroup < this.mItemList[0].ItemIndexInGroup || indexInGroup > this.mItemList[count - 1].ItemIndexInGroup ? (LoopStaggeredGridViewItem) null : this.mItemList[indexInGroup - this.mItemList[0].ItemIndexInGroup];
  }

  public int GetIndexInShownItemList(LoopStaggeredGridViewItem item)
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

  public void RefreshAllShownItem()
  {
    if (this.mItemList.Count == 0)
      return;
    this.RefreshAllShownItemWithFirstIndexInGroup(this.mItemList[0].ItemIndexInGroup);
  }

  public void OnItemSizeChanged(int indexInGroup)
  {
    LoopStaggeredGridViewItem itemByIndexInGroup = this.GetShownItemByIndexInGroup(indexInGroup);
    if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
      return;
    if (this.mSupportScrollBar)
    {
      if (this.mIsVertList)
        this.SetItemSize(indexInGroup, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
      else
        this.SetItemSize(indexInGroup, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
    }
    this.UpdateAllShownItemsPos();
  }

  public void RefreshItemByIndexInGroup(int indexInGroup)
  {
    int count = this.mItemList.Count;
    if (count == 0 || indexInGroup < this.mItemList[0].ItemIndexInGroup || indexInGroup > this.mItemList[count - 1].ItemIndexInGroup)
      return;
    int itemIndexInGroup = this.mItemList[0].ItemIndexInGroup;
    int index = indexInGroup - itemIndexInGroup;
    LoopStaggeredGridViewItem mItem = this.mItemList[index];
    Vector3 anchoredPosition3D = mItem.CachedRectTransform.anchoredPosition3D;
    this.RecycleItemTmp(mItem);
    LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(indexInGroup);
    if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
    {
      this.RefreshAllShownItemWithFirstIndexInGroup(itemIndexInGroup);
    }
    else
    {
      this.mItemList[index] = itemByIndexInGroup;
      if (this.mIsVertList)
        anchoredPosition3D.x = itemByIndexInGroup.StartPosOffset;
      else
        anchoredPosition3D.y = itemByIndexInGroup.StartPosOffset;
      itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
      this.OnItemSizeChanged(indexInGroup);
      this.ClearAllTmpRecycledItem();
    }
  }

  public void RefreshAllShownItemWithFirstIndexInGroup(int firstItemIndexInGroup)
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    Vector3 anchoredPosition3D = this.mItemList[0].CachedRectTransform.anchoredPosition3D;
    this.RecycleAllItem();
    for (int index = 0; index < count; ++index)
    {
      int indexInGroup = firstItemIndexInGroup + index;
      LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(indexInGroup);
      if (!((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null))
      {
        if (this.mIsVertList)
          anchoredPosition3D.x = itemByIndexInGroup.StartPosOffset;
        else
          anchoredPosition3D.y = itemByIndexInGroup.StartPosOffset;
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = anchoredPosition3D;
        Rect rect;
        if (this.mSupportScrollBar)
        {
          if (this.mIsVertList)
          {
            int itemIndex = indexInGroup;
            rect = itemByIndexInGroup.CachedRectTransform.rect;
            double height = (double) rect.height;
            double padding = (double) itemByIndexInGroup.Padding;
            this.SetItemSize(itemIndex, (float) height, (float) padding);
          }
          else
          {
            int itemIndex = indexInGroup;
            rect = itemByIndexInGroup.CachedRectTransform.rect;
            double width = (double) rect.width;
            double padding = (double) itemByIndexInGroup.Padding;
            this.SetItemSize(itemIndex, (float) width, (float) padding);
          }
        }
        this.mItemList.Add(itemByIndexInGroup);
      }
      else
        break;
    }
    this.UpdateAllShownItemsPos();
    this.ClearAllTmpRecycledItem();
  }

  public void RefreshAllShownItemWithFirstIndexAndPos(int firstItemIndexInGroup, Vector3 pos)
  {
    this.RecycleAllItem();
    LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(firstItemIndexInGroup);
    if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
      return;
    if (this.mIsVertList)
      pos.x = itemByIndexInGroup.StartPosOffset;
    else
      pos.y = itemByIndexInGroup.StartPosOffset;
    itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = pos;
    if (this.mSupportScrollBar)
    {
      if (this.mIsVertList)
        this.SetItemSize(firstItemIndexInGroup, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
      else
        this.SetItemSize(firstItemIndexInGroup, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
    }
    this.mItemList.Add(itemByIndexInGroup);
    this.UpdateAllShownItemsPos();
    this.mParentGridView.UpdateListViewWithDefault();
    this.ClearAllTmpRecycledItem();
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
    return this.mItemPosMgr.GetItemIndexAndPosAtGivenPos(pos, ref index, ref itemPos);
  }

  public float GetItemPos(int itemIndex) => this.mItemPosMgr.GetItemPos(itemIndex);

  public Vector3 GetItemCornerPosInViewPort(LoopStaggeredGridViewItem item, ItemCornerEnum corner = ItemCornerEnum.LeftBottom)
  {
    item.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
    return this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[(int) corner]);
  }

  public void RecycleItemTmp(LoopStaggeredGridViewItem item)
  {
    this.mParentGridView.RecycleItemTmp(item);
  }

  public void RecycleAllItem()
  {
    foreach (LoopStaggeredGridViewItem mItem in this.mItemList)
      this.RecycleItemTmp(mItem);
    this.mItemList.Clear();
  }

  public void ClearAllTmpRecycledItem() => this.mParentGridView.ClearAllTmpRecycledItem();

  private LoopStaggeredGridViewItem GetNewItemByIndexInGroup(int indexInGroup)
  {
    return this.mParentGridView.GetNewItemByGroupAndIndex(this.mGroupIndex, indexInGroup);
  }

  public int HadCreatedItemCount => this.mItemIndexMap.Count;

  public void SetListItemCount(int itemCount)
  {
    if (itemCount == this.mItemTotalCount)
      return;
    int mItemTotalCount = this.mItemTotalCount;
    this.mItemTotalCount = itemCount;
    this.UpdateItemIndexMap(mItemTotalCount);
    if (mItemTotalCount < this.mItemTotalCount)
    {
      this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
    }
    else
    {
      this.mItemPosMgr.SetItemMaxCount(this.HadCreatedItemCount);
      this.mItemPosMgr.SetItemMaxCount(this.mItemTotalCount);
    }
    this.RecycleAllItem();
    if (this.mItemTotalCount == 0)
    {
      this.mCurReadyMaxItemIndex = 0;
      this.mCurReadyMinItemIndex = 0;
      this.mNeedCheckNextMaxItem = false;
      this.mNeedCheckNextMinItem = false;
      this.mItemIndexMap.Clear();
    }
    else
    {
      if (this.mCurReadyMaxItemIndex >= this.mItemTotalCount)
        this.mCurReadyMaxItemIndex = this.mItemTotalCount - 1;
      this.mNeedCheckNextMaxItem = true;
      this.mNeedCheckNextMinItem = true;
    }
  }

  private void UpdateItemIndexMap(int oldItemTotalCount)
  {
    int count = this.mItemIndexMap.Count;
    if (count == 0)
      return;
    if (this.mItemTotalCount == 0)
    {
      this.mItemIndexMap.Clear();
    }
    else
    {
      if (this.mItemTotalCount >= oldItemTotalCount)
        return;
      int itemTotalCount = this.mParentGridView.ItemTotalCount;
      if (this.mItemIndexMap[count - 1] < itemTotalCount)
        return;
      int num1 = 0;
      int num2 = count - 1;
      int num3 = 0;
      while (num1 <= num2)
      {
        int index = (num1 + num2) / 2;
        int mItemIndex = this.mItemIndexMap[index];
        if (mItemIndex == itemTotalCount)
        {
          num3 = index;
          break;
        }
        if (mItemIndex < itemTotalCount)
        {
          num1 = index + 1;
          num3 = num1;
        }
        else
          break;
      }
      int index1 = 0;
      for (int index2 = num3; index2 < count; ++index2)
      {
        if (this.mItemIndexMap[index2] >= itemTotalCount)
        {
          index1 = index2;
          break;
        }
      }
      this.mItemIndexMap.RemoveRange(index1, count - index1);
    }
  }

  public void UpdateListViewPart1(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    if (this.mSupportScrollBar)
      this.mItemPosMgr.Update(false);
    this.mListUpdateCheckFrameCount = this.mParentGridView.ListUpdateCheckFrameCount;
    bool flag = true;
    int num1 = 0;
    int num2 = 9999;
    for (; flag; flag = !this.mIsVertList ? this.UpdateForHorizontalListPart1(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1) : this.UpdateForVertListPart1(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1))
    {
      ++num1;
      if (num1 >= num2)
      {
        Debug.LogError((object) $"UpdateListViewPart1 while loop {num1.ToString()} times! something is wrong!");
        break;
      }
    }
    this.mLastFrameContainerPos = this.mContainerTrans.anchoredPosition3D;
  }

  public bool UpdateListViewPart2(
    float distanceForRecycle0,
    float distanceForRecycle1,
    float distanceForNew0,
    float distanceForNew1)
  {
    return this.mIsVertList ? this.UpdateForVertListPart2(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1) : this.UpdateForHorizontalListPart2(distanceForRecycle0, distanceForRecycle1, distanceForNew0, distanceForNew1);
  }

  public bool UpdateForVertListPart1(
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, itemPos, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem1 = this.mItemList[0];
      mItem1.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_1 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if (!this.IsDraging && mItem1.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_2.y - (double) this.mViewPortRectLocalCorners[1].y > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem1);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      LoopStaggeredGridViewItem mItem2 = this.mItemList[this.mItemList.Count - 1];
      mItem2.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_3 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_4 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if (!this.IsDraging && mItem2.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[0].y - (double) vector3_3.y > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem2);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      if ((double) vector3_1.y - (double) this.mViewPortRectLocalCorners[1].y < (double) distanceForNew0)
      {
        if (mItem1.ItemIndexInGroup < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem1.ItemIndexInGroup;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem1.ItemIndexInGroup - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem1.ItemIndexInGroup;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
            this.mItemList.Insert(0, itemByIndexInGroup);
            float y = mItem1.CachedRectTransform.anchoredPosition3D.y + itemByIndexInGroup.CachedRectTransform.rect.height + itemByIndexInGroup.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
      if ((double) this.mViewPortRectLocalCorners[0].y - (double) vector3_4.y < (double) distanceForNew1)
      {
        if (mItem2.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem2.ItemIndexInGroup + 1;
        if (num >= this.mItemIndexMap.Count || num > this.mCurReadyMaxItemIndex && !this.mNeedCheckNextMaxItem)
          return false;
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = false;
          this.CheckIfNeedUpdateItemPos();
          return false;
        }
        if (this.mSupportScrollBar)
          this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        float y = mItem2.CachedRectTransform.anchoredPosition3D.y - mItem2.CachedRectTransform.rect.height - mItem2.Padding;
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
        this.CheckIfNeedUpdateItemPos();
        if (num > this.mCurReadyMaxItemIndex)
          this.mCurReadyMaxItemIndex = num;
        return true;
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, itemPos, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem3 = this.mItemList[0];
      mItem3.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_5 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_6 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if (!this.IsDraging && mItem3.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[0].y - (double) vector3_5.y > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem3);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      LoopStaggeredGridViewItem mItem4 = this.mItemList[this.mItemList.Count - 1];
      mItem4.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_7 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_8 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]);
      if (!this.IsDraging && mItem4.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_8.y - (double) this.mViewPortRectLocalCorners[1].y > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem4);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      if ((double) this.mViewPortRectLocalCorners[0].y - (double) vector3_6.y < (double) distanceForNew0)
      {
        if (mItem3.ItemIndexInGroup < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem3.ItemIndexInGroup;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem3.ItemIndexInGroup - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem3.ItemIndexInGroup;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
            this.mItemList.Insert(0, itemByIndexInGroup);
            float y = mItem3.CachedRectTransform.anchoredPosition3D.y - itemByIndexInGroup.CachedRectTransform.rect.height - itemByIndexInGroup.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
      if ((double) vector3_7.y - (double) this.mViewPortRectLocalCorners[1].y < (double) distanceForNew1)
      {
        if (mItem4.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem4.ItemIndexInGroup + 1;
        if (num >= this.mItemIndexMap.Count || num > this.mCurReadyMaxItemIndex && !this.mNeedCheckNextMaxItem)
          return false;
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = false;
          this.CheckIfNeedUpdateItemPos();
          return false;
        }
        if (this.mSupportScrollBar)
          this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        float y = mItem4.CachedRectTransform.anchoredPosition3D.y + mItem4.CachedRectTransform.rect.height + mItem4.Padding;
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
        this.CheckIfNeedUpdateItemPos();
        if (num > this.mCurReadyMaxItemIndex)
          this.mCurReadyMaxItemIndex = num;
        return true;
      }
    }
    return false;
  }

  public bool UpdateForVertListPart2(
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, itemPos, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem = this.mItemList[this.mItemList.Count - 1];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      if ((double) this.mViewPortRectLocalCorners[0].y - (double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[0]).y < (double) distanceForNew1)
      {
        if (mItem.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem.ItemIndexInGroup + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdateItemPos();
            return false;
          }
          if (this.mSupportScrollBar)
            this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
          this.mItemList.Add(itemByIndexInGroup);
          float y = mItem.CachedRectTransform.anchoredPosition3D.y - mItem.CachedRectTransform.rect.height - mItem.Padding;
          itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
          this.CheckIfNeedUpdateItemPos();
          if (num > this.mCurReadyMaxItemIndex)
            this.mCurReadyMaxItemIndex = num;
          return true;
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, itemPos, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem = this.mItemList[this.mItemList.Count - 1];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).y - (double) this.mViewPortRectLocalCorners[1].y < (double) distanceForNew1)
      {
        if (mItem.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem.ItemIndexInGroup + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdateItemPos();
            return false;
          }
          if (this.mSupportScrollBar)
            this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.height, itemByIndexInGroup.Padding);
          this.mItemList.Add(itemByIndexInGroup);
          float y = mItem.CachedRectTransform.anchoredPosition3D.y + mItem.CachedRectTransform.rect.height + mItem.Padding;
          itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemByIndexInGroup.StartPosOffset, y, 0.0f);
          this.CheckIfNeedUpdateItemPos();
          if (num > this.mCurReadyMaxItemIndex)
            this.mCurReadyMaxItemIndex = num;
          return true;
        }
      }
    }
    return false;
  }

  public bool UpdateForHorizontalListPart1(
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, itemByIndexInGroup.StartPosOffset, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem1 = this.mItemList[0];
      mItem1.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_1 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_2 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if (!this.IsDraging && mItem1.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[1].x - (double) vector3_2.x > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem1);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      LoopStaggeredGridViewItem mItem2 = this.mItemList[this.mItemList.Count - 1];
      mItem2.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_3 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_4 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if (!this.IsDraging && mItem2.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_3.x - (double) this.mViewPortRectLocalCorners[2].x > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem2);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      if ((double) this.mViewPortRectLocalCorners[1].x - (double) vector3_1.x < (double) distanceForNew0)
      {
        if (mItem1.ItemIndexInGroup < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem1.ItemIndexInGroup;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem1.ItemIndexInGroup - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem1.ItemIndexInGroup;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
            this.mItemList.Insert(0, itemByIndexInGroup);
            float x = mItem1.CachedRectTransform.anchoredPosition3D.x - itemByIndexInGroup.CachedRectTransform.rect.width - itemByIndexInGroup.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
      if ((double) vector3_4.x - (double) this.mViewPortRectLocalCorners[2].x < (double) distanceForNew1)
      {
        if (mItem2.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem2.ItemIndexInGroup + 1;
        if (num >= this.mItemIndexMap.Count || num > this.mCurReadyMaxItemIndex && !this.mNeedCheckNextMaxItem)
          return false;
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
        {
          this.mCurReadyMaxItemIndex = mItem2.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = false;
          this.CheckIfNeedUpdateItemPos();
        }
        else
        {
          if (this.mSupportScrollBar)
            this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
          this.mItemList.Add(itemByIndexInGroup);
          float x = mItem2.CachedRectTransform.anchoredPosition3D.x + mItem2.CachedRectTransform.rect.width + mItem2.Padding;
          itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
          this.CheckIfNeedUpdateItemPos();
          if (num > this.mCurReadyMaxItemIndex)
            this.mCurReadyMaxItemIndex = num;
          return true;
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, itemByIndexInGroup.StartPosOffset, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem3 = this.mItemList[0];
      mItem3.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_5 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_6 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if (!this.IsDraging && mItem3.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) vector3_5.x - (double) this.mViewPortRectLocalCorners[2].x > (double) distanceForRecycle0)
      {
        this.mItemList.RemoveAt(0);
        this.RecycleItemTmp(mItem3);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      LoopStaggeredGridViewItem mItem4 = this.mItemList[this.mItemList.Count - 1];
      mItem4.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      Vector3 vector3_7 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]);
      Vector3 vector3_8 = this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]);
      if (!this.IsDraging && mItem4.ItemCreatedCheckFrameCount != this.mListUpdateCheckFrameCount && (double) this.mViewPortRectLocalCorners[1].x - (double) vector3_8.x > (double) distanceForRecycle1)
      {
        this.mItemList.RemoveAt(this.mItemList.Count - 1);
        this.RecycleItemTmp(mItem4);
        if (!this.mSupportScrollBar)
          this.CheckIfNeedUpdateItemPos();
        return true;
      }
      if ((double) vector3_6.x - (double) this.mViewPortRectLocalCorners[2].x < (double) distanceForNew0)
      {
        if (mItem3.ItemIndexInGroup < this.mCurReadyMinItemIndex)
        {
          this.mCurReadyMinItemIndex = mItem3.ItemIndexInGroup;
          this.mNeedCheckNextMinItem = true;
        }
        int num = mItem3.ItemIndexInGroup - 1;
        if (num >= this.mCurReadyMinItemIndex || this.mNeedCheckNextMinItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMinItemIndex = mItem3.ItemIndexInGroup;
            this.mNeedCheckNextMinItem = false;
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
            this.mItemList.Insert(0, itemByIndexInGroup);
            float x = mItem3.CachedRectTransform.anchoredPosition3D.x + itemByIndexInGroup.CachedRectTransform.rect.width + itemByIndexInGroup.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num < this.mCurReadyMinItemIndex)
              this.mCurReadyMinItemIndex = num;
            return true;
          }
        }
      }
      if ((double) this.mViewPortRectLocalCorners[1].x - (double) vector3_7.x < (double) distanceForNew1)
      {
        if (mItem4.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem4.ItemIndexInGroup + 1;
        if (num >= this.mItemIndexMap.Count || num > this.mCurReadyMaxItemIndex && !this.mNeedCheckNextMaxItem)
          return false;
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
        {
          this.mCurReadyMaxItemIndex = mItem4.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = false;
          this.CheckIfNeedUpdateItemPos();
        }
        else
        {
          if (this.mSupportScrollBar)
            this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
          this.mItemList.Add(itemByIndexInGroup);
          float x = mItem4.CachedRectTransform.anchoredPosition3D.x - mItem4.CachedRectTransform.rect.width - mItem4.Padding;
          itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
          this.CheckIfNeedUpdateItemPos();
          if (num > this.mCurReadyMaxItemIndex)
            this.mCurReadyMaxItemIndex = num;
          return true;
        }
      }
    }
    return false;
  }

  public bool UpdateForHorizontalListPart2(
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, itemByIndexInGroup.StartPosOffset, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem = this.mItemList[this.mItemList.Count - 1];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      if ((double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[2]).x - (double) this.mViewPortRectLocalCorners[2].x < (double) distanceForNew1)
      {
        if (mItem.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem.ItemIndexInGroup + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdateItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
            this.mItemList.Add(itemByIndexInGroup);
            float x = mItem.CachedRectTransform.anchoredPosition3D.x + mItem.CachedRectTransform.rect.width + mItem.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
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
        LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(index);
        if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          return false;
        if (this.mSupportScrollBar)
          this.SetItemSize(index, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
        this.mItemList.Add(itemByIndexInGroup);
        itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(itemPos, itemByIndexInGroup.StartPosOffset, 0.0f);
        return true;
      }
      LoopStaggeredGridViewItem mItem = this.mItemList[this.mItemList.Count - 1];
      mItem.CachedRectTransform.GetWorldCorners(this.mItemWorldCorners);
      if ((double) this.mViewPortRectLocalCorners[1].x - (double) this.mViewPortRectTransform.InverseTransformPoint(this.mItemWorldCorners[1]).x < (double) distanceForNew1)
      {
        if (mItem.ItemIndexInGroup > this.mCurReadyMaxItemIndex)
        {
          this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
          this.mNeedCheckNextMaxItem = true;
        }
        int num = mItem.ItemIndexInGroup + 1;
        if (num <= this.mCurReadyMaxItemIndex || this.mNeedCheckNextMaxItem)
        {
          LoopStaggeredGridViewItem itemByIndexInGroup = this.GetNewItemByIndexInGroup(num);
          if ((UnityEngine.Object) itemByIndexInGroup == (UnityEngine.Object) null)
          {
            this.mCurReadyMaxItemIndex = mItem.ItemIndexInGroup;
            this.mNeedCheckNextMaxItem = false;
            this.CheckIfNeedUpdateItemPos();
          }
          else
          {
            if (this.mSupportScrollBar)
              this.SetItemSize(num, itemByIndexInGroup.CachedRectTransform.rect.width, itemByIndexInGroup.Padding);
            this.mItemList.Add(itemByIndexInGroup);
            float x = mItem.CachedRectTransform.anchoredPosition3D.x - mItem.CachedRectTransform.rect.width - mItem.Padding;
            itemByIndexInGroup.CachedRectTransform.anchoredPosition3D = new Vector3(x, itemByIndexInGroup.StartPosOffset, 0.0f);
            this.CheckIfNeedUpdateItemPos();
            if (num > this.mCurReadyMaxItemIndex)
              this.mCurReadyMaxItemIndex = num;
            return true;
          }
        }
      }
    }
    return false;
  }

  public float GetContentPanelSize()
  {
    float contentPanelSize = (double) this.mItemPosMgr.mTotalSize > 0.0 ? this.mItemPosMgr.mTotalSize - this.mLastItemPadding : 0.0f;
    if ((double) contentPanelSize < 0.0)
      contentPanelSize = 0.0f;
    return contentPanelSize;
  }

  public float GetShownItemPosMaxValue()
  {
    if (this.mItemList.Count == 0)
      return 0.0f;
    LoopStaggeredGridViewItem mItem = this.mItemList[this.mItemList.Count - 1];
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
      return Mathf.Abs(mItem.BottomY);
    if (this.mArrangeType == ListItemArrangeType.BottomToTop)
      return Mathf.Abs(mItem.TopY);
    if (this.mArrangeType == ListItemArrangeType.LeftToRight)
      return Mathf.Abs(mItem.RightX);
    return this.mArrangeType == ListItemArrangeType.RightToLeft ? Mathf.Abs(mItem.LeftX) : 0.0f;
  }

  public void CheckIfNeedUpdateItemPos()
  {
    if (this.mItemList.Count == 0)
      return;
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      LoopStaggeredGridViewItem mItem1 = this.mItemList[0];
      LoopStaggeredGridViewItem mItem2 = this.mItemList[this.mItemList.Count - 1];
      if ((double) mItem1.TopY > 0.0 || mItem1.ItemIndexInGroup == this.mCurReadyMinItemIndex && (double) mItem1.TopY != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        float contentPanelSize = this.GetContentPanelSize();
        if (-(double) mItem2.BottomY <= (double) contentPanelSize && (mItem2.ItemIndexInGroup != this.mCurReadyMaxItemIndex || -(double) mItem2.BottomY == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      LoopStaggeredGridViewItem mItem3 = this.mItemList[0];
      LoopStaggeredGridViewItem mItem4 = this.mItemList[this.mItemList.Count - 1];
      if ((double) mItem3.BottomY < 0.0 || mItem3.ItemIndexInGroup == this.mCurReadyMinItemIndex && (double) mItem3.BottomY != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        float contentPanelSize = this.GetContentPanelSize();
        if ((double) mItem4.TopY <= (double) contentPanelSize && (mItem4.ItemIndexInGroup != this.mCurReadyMaxItemIndex || (double) mItem4.TopY == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      LoopStaggeredGridViewItem mItem5 = this.mItemList[0];
      LoopStaggeredGridViewItem mItem6 = this.mItemList[this.mItemList.Count - 1];
      if ((double) mItem5.LeftX < 0.0 || mItem5.ItemIndexInGroup == this.mCurReadyMinItemIndex && (double) mItem5.LeftX != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        float contentPanelSize = this.GetContentPanelSize();
        if ((double) mItem6.RightX <= (double) contentPanelSize && (mItem6.ItemIndexInGroup != this.mCurReadyMaxItemIndex || (double) mItem6.RightX == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
    else
    {
      if (this.mArrangeType != ListItemArrangeType.RightToLeft)
        return;
      LoopStaggeredGridViewItem mItem7 = this.mItemList[0];
      LoopStaggeredGridViewItem mItem8 = this.mItemList[this.mItemList.Count - 1];
      if ((double) mItem7.RightX > 0.0 || mItem7.ItemIndexInGroup == this.mCurReadyMinItemIndex && (double) mItem7.RightX != 0.0)
      {
        this.UpdateAllShownItemsPos();
      }
      else
      {
        float contentPanelSize = this.GetContentPanelSize();
        if (-(double) mItem8.LeftX <= (double) contentPanelSize && (mItem8.ItemIndexInGroup != this.mCurReadyMaxItemIndex || -(double) mItem8.LeftX == (double) contentPanelSize))
          return;
        this.UpdateAllShownItemsPos();
      }
    }
  }

  public void UpdateAllShownItemsPos()
  {
    int count = this.mItemList.Count;
    if (count == 0)
      return;
    if (this.mArrangeType == ListItemArrangeType.TopToBottom)
    {
      float num = 0.0f;
      if (this.mSupportScrollBar)
        num = -this.GetItemPos(this.mItemList[0].ItemIndexInGroup);
      float y = num;
      for (int index = 0; index < count; ++index)
      {
        LoopStaggeredGridViewItem mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(mItem.StartPosOffset, y, 0.0f);
        y = y - mItem.CachedRectTransform.rect.height - mItem.Padding;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.BottomToTop)
    {
      float num = 0.0f;
      if (this.mSupportScrollBar)
        num = this.GetItemPos(this.mItemList[0].ItemIndexInGroup);
      float y = num;
      for (int index = 0; index < count; ++index)
      {
        LoopStaggeredGridViewItem mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(mItem.StartPosOffset, y, 0.0f);
        y = y + mItem.CachedRectTransform.rect.height + mItem.Padding;
      }
    }
    else if (this.mArrangeType == ListItemArrangeType.LeftToRight)
    {
      float num = 0.0f;
      if (this.mSupportScrollBar)
        num = this.GetItemPos(this.mItemList[0].ItemIndexInGroup);
      float x = num;
      for (int index = 0; index < count; ++index)
      {
        LoopStaggeredGridViewItem mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(x, mItem.StartPosOffset, 0.0f);
        x = x + mItem.CachedRectTransform.rect.width + mItem.Padding;
      }
    }
    else
    {
      if (this.mArrangeType != ListItemArrangeType.RightToLeft)
        return;
      float num = 0.0f;
      if (this.mSupportScrollBar)
        num = -this.GetItemPos(this.mItemList[0].ItemIndexInGroup);
      float x = num;
      for (int index = 0; index < count; ++index)
      {
        LoopStaggeredGridViewItem mItem = this.mItemList[index];
        mItem.CachedRectTransform.anchoredPosition3D = new Vector3(x, mItem.StartPosOffset, 0.0f);
        x = x - mItem.CachedRectTransform.rect.width - mItem.Padding;
      }
    }
  }
}
