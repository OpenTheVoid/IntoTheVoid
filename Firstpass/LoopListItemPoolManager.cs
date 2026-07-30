// Decompiled with JetBrains decompiler
// Type: LoopListItemPoolManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Sirenix.Utilities;
using SuperScrollView;
using System;
using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class LoopListItemPoolManager : MonoBehaviour
{
  private List<ItemPool> usingPools;
  private List<ItemPool> recyclePools;
  private const int MaxCacheItemCount = 30;
  private const int MaxTimeInRecyclePool = 50;
  private const int UpdateInterval = 3;
  public float lastUpdateTime;
  private Transform root;
  private static LoopListItemPoolManager m_instance;

  public static LoopListItemPoolManager instance
  {
    get
    {
      if ((UnityEngine.Object) LoopListItemPoolManager.m_instance == (UnityEngine.Object) null)
      {
        LoopListItemPoolManager.m_instance = UnityEngine.Object.FindObjectOfType<LoopListItemPoolManager>();
        if ((UnityEngine.Object) LoopListItemPoolManager.m_instance == (UnityEngine.Object) null)
          LoopListItemPoolManager.m_instance = new GameObject("[LoopListItemPoolManager]").AddComponent<LoopListItemPoolManager>();
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) LoopListItemPoolManager.m_instance);
        LoopListItemPoolManager.m_instance.Init();
      }
      return LoopListItemPoolManager.m_instance;
    }
  }

  private void Init()
  {
    this.usingPools = new List<ItemPool>();
    this.recyclePools = new List<ItemPool>();
    this.root = new GameObject("[LoopListPool]").transform;
    this.root.SetParent(LoopListItemPoolManager.m_instance.transform);
    this.root.gameObject.SetActive(false);
  }

  public void OnAwake()
  {
  }

  public ItemPool GetItemPool(
    GameObject prefabObj,
    LoopListView2 linkList,
    float padding,
    float startPosOffset,
    int createCount,
    RectTransform parent)
  {
    if (!(bool) (UnityEngine.Object) linkList)
    {
      Debug.LogError((object) "[LoopListItemPoolManager]=>linkList==null");
      return (ItemPool) null;
    }
    if (!(bool) (UnityEngine.Object) prefabObj)
    {
      Debug.LogError((object) ("[LoopListItemPoolManager]=>prefabObj==null ,loopListView2=" + linkList.name));
      return (ItemPool) null;
    }
    ItemPool itemPool = (ItemPool) null;
    int index = this.recyclePools.FindIndex((Predicate<ItemPool>) (x => (UnityEngine.Object) x?.PrefabObj == (UnityEngine.Object) prefabObj));
    if (index > 0)
    {
      itemPool = this.recyclePools[index];
      this.recyclePools.RemoveAt(index);
      itemPool.ResetPool(linkList, padding, startPosOffset, createCount, parent);
    }
    if (itemPool == null)
    {
      itemPool = new ItemPool();
      itemPool.Init(prefabObj, linkList, padding, startPosOffset, createCount, parent);
    }
    this.usingPools.Add(itemPool);
    return itemPool;
  }

  public void RecycleItemPool(ItemPool itemPool)
  {
    if (itemPool == null)
      return;
    int num = (bool) (UnityEngine.Object) itemPool.PrefabObj ? 1 : 0;
    UniTaskExtensions.Forget(itemPool.DestroyAllItem());
  }

  public void Clear()
  {
    this.recyclePools?.ForEach((Action<ItemPool>) (x => UniTaskExtensions.Forget(x.DestroyAllItem())));
    this.recyclePools?.Clear();
  }

  private void Update()
  {
    float time = Time.time;
    if ((double) time - (double) this.lastUpdateTime < 3.0)
      return;
    this.lastUpdateTime = time;
    if (LinqExtensions.IsNullOrEmpty<ItemPool>((IList<ItemPool>) this.recyclePools))
      return;
    int num = 0;
    for (int index = this.recyclePools.Count - 1; index >= 0; --index)
    {
      ItemPool recyclePool = this.recyclePools[index];
      recyclePool.InRecyclePoolTime += 3;
      if (!(bool) (UnityEngine.Object) recyclePool.PrefabObj || !(bool) (UnityEngine.Object) recyclePool.linkListView || recyclePool.InRecyclePoolTime >= 50)
      {
        UniTaskExtensions.Forget(recyclePool.DestroyAllItem());
        this.recyclePools.RemoveAt(index);
      }
      else
        num += recyclePool.pooledItemCount;
    }
    if (num <= 30)
      return;
    for (int index = this.recyclePools.Count - 1; index >= 0; --index)
    {
      ItemPool recyclePool = this.recyclePools[index];
      if (recyclePool != null)
        UniTaskExtensions.Forget(recyclePool.DestroyAllItem());
    }
    this.recyclePools?.Clear();
  }
}
