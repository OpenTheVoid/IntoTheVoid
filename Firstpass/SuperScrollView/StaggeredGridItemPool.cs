// Decompiled with JetBrains decompiler
// Type: SuperScrollView.StaggeredGridItemPool
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class StaggeredGridItemPool
{
  private GameObject mPrefabObj;
  private string mPrefabName;
  private int mInitCreateCount = 1;
  private float mPadding;
  private List<LoopStaggeredGridViewItem> mTmpPooledItemList = new List<LoopStaggeredGridViewItem>();
  private List<LoopStaggeredGridViewItem> mPooledItemList = new List<LoopStaggeredGridViewItem>();
  private static int mCurItemIdCount;
  private RectTransform mItemParent;

  public void Init(GameObject prefabObj, float padding, int createCount, RectTransform parent)
  {
    this.mPrefabObj = prefabObj;
    this.mPrefabName = this.mPrefabObj.name;
    this.mInitCreateCount = createCount;
    this.mPadding = padding;
    this.mItemParent = parent;
    this.mPrefabObj.SetActive(false);
    for (int index = 0; index < this.mInitCreateCount; ++index)
      this.RecycleItemReal(this.CreateItem());
  }

  public LoopStaggeredGridViewItem GetItem()
  {
    ++StaggeredGridItemPool.mCurItemIdCount;
    LoopStaggeredGridViewItem staggeredGridViewItem;
    if (this.mTmpPooledItemList.Count > 0)
    {
      int count = this.mTmpPooledItemList.Count;
      staggeredGridViewItem = this.mTmpPooledItemList[count - 1];
      this.mTmpPooledItemList.RemoveAt(count - 1);
      staggeredGridViewItem.gameObject.SetActive(true);
    }
    else
    {
      int count = this.mPooledItemList.Count;
      if (count == 0)
      {
        staggeredGridViewItem = this.CreateItem();
      }
      else
      {
        staggeredGridViewItem = this.mPooledItemList[count - 1];
        this.mPooledItemList.RemoveAt(count - 1);
        staggeredGridViewItem.gameObject.SetActive(true);
      }
    }
    staggeredGridViewItem.Padding = this.mPadding;
    staggeredGridViewItem.ItemId = StaggeredGridItemPool.mCurItemIdCount;
    return staggeredGridViewItem;
  }

  public void DestroyAllItem()
  {
    this.ClearTmpRecycledItem();
    int count = this.mPooledItemList.Count;
    for (int index = 0; index < count; ++index)
      Object.DestroyImmediate((Object) this.mPooledItemList[index].gameObject);
    this.mPooledItemList.Clear();
  }

  public LoopStaggeredGridViewItem CreateItem()
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.mPrefabObj, Vector3.zero, Quaternion.identity, (Transform) this.mItemParent);
    gameObject.SetActive(true);
    RectTransform component1 = gameObject.GetComponent<RectTransform>();
    component1.localScale = Vector3.one;
    component1.anchoredPosition3D = Vector3.zero;
    component1.localEulerAngles = Vector3.zero;
    LoopStaggeredGridViewItem component2 = gameObject.GetComponent<LoopStaggeredGridViewItem>();
    component2.ItemPrefabName = this.mPrefabName;
    component2.StartPosOffset = 0.0f;
    return component2;
  }

  private void RecycleItemReal(LoopStaggeredGridViewItem item)
  {
    item.gameObject.SetActive(false);
    this.mPooledItemList.Add(item);
  }

  public void RecycleItem(LoopStaggeredGridViewItem item) => this.mTmpPooledItemList.Add(item);

  public void ClearTmpRecycledItem()
  {
    int count = this.mTmpPooledItemList.Count;
    if (count == 0)
      return;
    for (int index = 0; index < count; ++index)
      this.RecycleItemReal(this.mTmpPooledItemList[index]);
    this.mTmpPooledItemList.Clear();
  }
}
