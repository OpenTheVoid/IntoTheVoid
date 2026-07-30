// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TimeLRUCache`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class TimeLRUCache<TKey, TValue>(int capacity) : LRUCache<TKey, TValue>(capacity) where TValue : class, ITimerCal, ILruRelease
{
  public void RmvTimeOutItem()
  {
    if (this.cacheMap == null)
      return;
    List<TKey> list = IPool<TKey>.Get();
    foreach (KeyValuePair<TKey, LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem>> cache in this.cacheMap)
    {
      LinkedListNode<LRUCache<TKey, TValue>.LRUCacheItem> linkedListNode = cache.Value;
      bool? nullable;
      if (linkedListNode == null)
      {
        nullable = new bool?();
      }
      else
      {
        LRUCache<TKey, TValue>.LRUCacheItem lruCacheItem = linkedListNode.Value;
        nullable = lruCacheItem != null ? lruCacheItem.Value?.IsTimeOut() : new bool?();
      }
      if (nullable ?? default)
        list.Add(cache.Key);
    }
    foreach (TKey key in list)
      this.Remove(key);
    IPool<TKey>.Release(list);
  }
}
