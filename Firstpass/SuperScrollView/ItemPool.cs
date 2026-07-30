// Decompiled with JetBrains decompiler
// Type: SuperScrollView.ItemPool
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class ItemPool
{
  private GameObject mPrefabObj;
  private string mPrefabName;
  private int mInitCreateCount = 1;
  private float mPadding;
  private float mStartPosOffset;
  private List<LoopListViewItem2> mTmpPooledItemList = new List<LoopListViewItem2>();
  private List<LoopListViewItem2> mPooledItemList = new List<LoopListViewItem2>();
  private static int mCurItemIdCount;
  private RectTransform mItemParent;
  private LoopListView2 mloopListView;
  private LoopListViewItem2 mPrefabViewItem2;

  public int pooledItemCount => this.mPooledItemList.Count;

  public int InRecyclePoolTime { get; set; }

  public GameObject PrefabObj => this.mPrefabObj;

  public LoopListView2 linkListView => this.mloopListView;

  public void Init(
    GameObject prefabObj,
    LoopListView2 linkList,
    float padding,
    float startPosOffset,
    int createCount,
    RectTransform parent)
  {
    this.InRecyclePoolTime = 0;
    this.mPrefabObj = prefabObj;
    this.mPrefabViewItem2 = prefabObj.GetComponent<LoopListViewItem2>();
    if ((UnityEngine.Object) this.mPrefabViewItem2 == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) $"LoopListItem={prefabObj.name} 没有挂载 LoopListViewItem2");
      this.mPrefabViewItem2 = prefabObj.AddComponent<LoopListViewItem2>();
    }
    this.mPrefabName = this.mPrefabObj.name;
    this.mInitCreateCount = createCount;
    this.mPadding = padding;
    this.mStartPosOffset = startPosOffset;
    this.mItemParent = parent;
    this.mloopListView = linkList;
    this.mPrefabViewItem2.ParentListView = this.mloopListView;
    this.mPrefabViewItem2.Initial();
    this.mPrefabObj.gameObject.CustomActive(false);
    for (int index = 0; index < this.mInitCreateCount; ++index)
      this.RecycleItemReal(this.CreateItem());
  }

  public void ResetPool(
    LoopListView2 linkList,
    float padding,
    float startPosOffset,
    int createCount,
    RectTransform parent)
  {
    this.InRecyclePoolTime = 0;
    this.mPadding = padding;
    this.mStartPosOffset = startPosOffset;
    this.mloopListView = linkList;
    this.mItemParent = parent;
    this.mInitCreateCount = createCount;
    for (int index = 0; index < createCount - this.pooledItemCount; ++index)
      this.RecycleItemReal(this.CreateItem(false));
  }

  public LoopListViewItem2 GetItem(out bool GetFromCache)
  {
    ++ItemPool.mCurItemIdCount;
    GetFromCache = true;
    LoopListViewItem2 loopListViewItem2;
    if (this.mTmpPooledItemList.Count > 0)
    {
      int count = this.mTmpPooledItemList.Count;
      loopListViewItem2 = this.mTmpPooledItemList[count - 1];
      this.mTmpPooledItemList.RemoveAt(count - 1);
      loopListViewItem2.SetSelfActive(true);
    }
    else
    {
      GetFromCache = false;
      int count = this.mPooledItemList.Count;
      if (count == 0)
      {
        loopListViewItem2 = this.CreateItem();
      }
      else
      {
        loopListViewItem2 = this.mPooledItemList[count - 1];
        this.mPooledItemList.RemoveAt(count - 1);
        loopListViewItem2.SetSelfActive(true);
      }
    }
    loopListViewItem2.Padding = this.mPadding;
    loopListViewItem2.ItemId = ItemPool.mCurItemIdCount;
    return loopListViewItem2;
  }

  public void RecycleAllItem(Transform recycleRoot)
  {
    this.ClearTmpRecycledItem();
    int count = this.mPooledItemList.Count;
    for (int index = 0; index < count; ++index)
    {
      Transform transform = this.mPooledItemList[index].transform;
      transform.SetParent(recycleRoot);
      transform.transform.localScale = Vector3.zero;
    }
    this.InRecyclePoolTime = 0;
    ItemPool.mCurItemIdCount = 0;
  }

  public async UniTask DestroyAllItem()
  {
    this.ClearTmpRecycledItem();
    LoopListViewItem2[] copyArray = (LoopListViewItem2[]) null;
    if (!LinqExtensions.IsNullOrEmpty<LoopListViewItem2>((IList<LoopListViewItem2>) this.mPooledItemList))
      copyArray = this.mPooledItemList.ToArray();
    this.mPooledItemList?.Clear();
    this.mloopListView = (LoopListView2) null;
    this.mPrefabObj = (GameObject) null;
    this.mItemParent = (RectTransform) null;
    this.InRecyclePoolTime = 0;
    if (copyArray == null)
    {
      copyArray = (LoopListViewItem2[]) null;
    }
    else
    {
      int count = copyArray.Length;
      for (int i = 0; i < count; ++i)
      {
        if ((UnityEngine.Object) copyArray[i] != (UnityEngine.Object) null)
        {
          UnityEngine.Object.Destroy((UnityEngine.Object) copyArray[i].gameObject);
          int num = await UniTask.DelayFrame(0);
        }
      }
      copyArray = (LoopListViewItem2[]) null;
      copyArray = (LoopListViewItem2[]) null;
    }
  }

  public LoopListViewItem2 CreateItem(bool isShow = true)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.mPrefabObj, Vector3.zero, Quaternion.identity, (Transform) this.mItemParent);
    LoopListViewItem2 cachedComponent1 = GameObjectExtensions.GetCachedComponent<LoopListViewItem2>(gameObject);
    gameObject.CustomActive(true);
    cachedComponent1.SetSelfActive(true);
    RectTransform cachedComponent2 = GameObjectExtensions.GetCachedComponent<RectTransform>(gameObject);
    cachedComponent2.anchoredPosition3D = Vector3.zero;
    cachedComponent2.localEulerAngles = Vector3.zero;
    cachedComponent1.ItemPrefabName = this.mPrefabName;
    cachedComponent1.StartPosOffset = this.mStartPosOffset;
    return cachedComponent1;
  }

  private void RecycleItemReal(LoopListViewItem2 item)
  {
    if (!(bool) (UnityEngine.Object) item)
      return;
    item.SetSelfActive(false);
    this.mPooledItemList.Add(item);
  }

  public void RecycleItem(LoopListViewItem2 item) => this.mTmpPooledItemList.Add(item);

  public void ClearTmpRecycledItem()
  {
    List<LoopListViewItem2> tmpPooledItemList = this.mTmpPooledItemList;
    // ISSUE: explicit non-virtual call
    int count = tmpPooledItemList?.Count ?? 0;
    if (count == 0)
      return;
    for (int index = 0; index < count; ++index)
      this.RecycleItemReal(this.mTmpPooledItemList[index]);
    this.mTmpPooledItemList?.Clear();
  }

  public int GetItemShowCount()
  {
    return !(bool) (UnityEngine.Object) this.mPrefabViewItem2 ? 0 : this.mPrefabViewItem2.CompositeReallyCount;
  }

  public void ForceRefreshCompositeItemPos()
  {
    if ((bool) (UnityEngine.Object) this.mPrefabViewItem2)
      this.mPrefabViewItem2.ForceUpdateCompositeItemPos();
    this.mPooledItemList?.ForEach((Action<LoopListViewItem2>) (x =>
    {
      if (!(bool) (UnityEngine.Object) x)
        return;
      x.ForceUpdateCompositeItemPos();
    }));
    this.mTmpPooledItemList?.ForEach((Action<LoopListViewItem2>) (x =>
    {
      if (!(bool) (UnityEngine.Object) x)
        return;
      x.ForceUpdateCompositeItemPos();
    }));
  }
}
