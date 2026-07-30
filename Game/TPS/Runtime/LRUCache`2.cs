// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LRUCache`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class LRUCache<TKey, TValue> where TValue : class
{
  private readonly int capacity;
  protected readonly Dictionary<TKey, LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem>> cacheMap;
  protected readonly LinkedList<LRUCache<TKey, TValue>.LRUCacheItem> lruList;
  private readonly object syncLock = new object();

  public LRUCache(int capacity)
  {
    this.capacity = capacity;
    this.cacheMap = new Dictionary<TKey, LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem>>(capacity);
    this.lruList = new LinkedList<LRUCache<TKey, TValue>.LRUCacheItem>();
  }

  public TValue Get(TKey key)
  {
    if ((object) key == null || this.cacheMap == null || this.lruList == null)
      return default (TValue);
    lock (this.syncLock)
    {
      LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> node;
      if (!this.cacheMap.TryGetValue(key, out node))
        return default (TValue);
      this.lruList.Remove(node);
      this.lruList.AddFirst(node);
      return node.Value.Value;
    }
  }

  public void Add(TKey key, TValue value)
  {
    if ((object) key == null || (object) value == null || this.cacheMap == null || this.lruList == null)
      return;
    lock (this.syncLock)
    {
      LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> node1;
      if (this.cacheMap.TryGetValue(key, out node1))
      {
        this.lruList.Remove(node1);
        node1.Value.Value = value;
        this.lruList.AddFirst(node1);
      }
      else
      {
        if (this.cacheMap.Count >= this.capacity)
          this.RemoveLRU();
        LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> node2 = new LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem>(new LRUCache<TKey, TValue>.LRUCacheItem()
        {
          Key = key,
          Value = value
        });
        this.lruList.AddFirst(node2);
        this.cacheMap.Add(key, node2);
      }
    }
  }

  protected void Remove(TKey key)
  {
    if ((object) key == null || this.cacheMap == null || this.lruList == null)
      return;
    lock (this.syncLock)
    {
      try
      {
        LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> node;
        if (!this.cacheMap.TryGetValue(key, out node))
          return;
        this.ReleaseItem(node.Value);
        this.lruList.Remove(node);
        this.cacheMap.Remove(key);
      }
      catch (Exception ex)
      {
        LogManager.LogError("LRUCache Remove Exception: " + ex.Message);
      }
    }
  }

  private void RemoveLRU()
  {
    try
    {
      LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> last = this.lruList.Last;
      if (last == null)
        return;
      this.ReleaseItem(last.Value);
      this.lruList.RemoveLast();
      this.cacheMap.Remove(last.Value.Key);
    }
    catch (Exception ex)
    {
      LogManager.LogError("LRUCache Remove Exception: " + ex.Message);
    }
  }

  private void ReleaseItem(LRUCache<TKey, TValue>.LRUCacheItem item)
  {
    if (!(item.Value is ILruRelease lruRelease))
      return;
    lruRelease.Release();
  }

  public void Clear()
  {
    if (this.cacheMap == null)
      return;
    lock (this.syncLock)
    {
      foreach (KeyValuePair<TKey, LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem>> cache in this.cacheMap)
        this.ReleaseItem(cache.Value?.Value);
      this.cacheMap?.Clear();
      this.lruList?.Clear();
    }
  }

  public class LRUCacheItem
  {
    public TKey Key { get; set; }

    public TValue Value { get; set; }
  }
}
