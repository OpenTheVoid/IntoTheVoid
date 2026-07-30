// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.BaseDisplayManager`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public abstract class BaseDisplayManager<TData, TKey> where TData : class
{
  protected readonly Dictionary<TKey, TData> DataPool = new Dictionary<TKey, TData>();
  protected readonly Dictionary<TKey, int> ReferenceCount = new Dictionary<TKey, int>();
  protected readonly Dictionary<TKey, float> LastAccessTime = new Dictionary<TKey, float>();
  protected readonly HashSet<TKey> CurrentlyDisplayedItems = new HashSet<TKey>();
  protected readonly Queue<BaseDisplayManager<TData, TKey>.LoadRequestByID> LoadQueue = new Queue<BaseDisplayManager<TData, TKey>.LoadRequestByID>();
  protected bool IsProcessingQueue;
  protected bool IsInitialized;

  protected virtual float CacheExpireTime => 60f;

  protected virtual float CleanupInterval => 10f;

  protected virtual int MaxCacheCount => 10;

  public BaseDisplayManager() => this.Initialize();

  protected virtual void Initialize()
  {
    if (this.IsInitialized)
      return;
    this.IsInitialized = true;
    GameEntry.Base.StartCoroutine(this.PeriodicCleanup());
  }

  private IEnumerator PeriodicCleanup()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(this.CleanupInterval);
      this.CleanupExpiredCache();
    }
  }

  protected abstract UniTask ProcessLoadQueue();

  protected abstract TData CreateData(TKey key);

  protected abstract void ClearData(TData data);

  public virtual void MarkAsDisplayed(TKey key)
  {
    this.CurrentlyDisplayedItems.Add(key);
    if (!this.LastAccessTime.ContainsKey(key))
      return;
    this.LastAccessTime[key] = Time.time;
  }

  public virtual void UnmarkAsDisplayed(TKey key) => this.CurrentlyDisplayedItems.Remove(key);

  public virtual void ReleaseReference(TKey key)
  {
    if (!this.ReferenceCount.ContainsKey(key))
      return;
    this.ReferenceCount[key] = Math.Max(0, this.ReferenceCount[key] - 1);
  }

  protected virtual void CleanupExpiredCache()
  {
    float time = Time.time;
    List<TKey> keyList = new List<TKey>();
    foreach (KeyValuePair<TKey, float> keyValuePair in this.LastAccessTime)
    {
      TKey key = keyValuePair.Key;
      float num = keyValuePair.Value;
      if ((double) time - (double) num > (double) this.CacheExpireTime && !this.CurrentlyDisplayedItems.Contains(key) && CollectionExtensions.GetValueOrDefault<TKey, int>((IReadOnlyDictionary<TKey, int>) this.ReferenceCount, key, 0) <= 0)
        keyList.Add(key);
    }
    if (this.DataPool.Count > this.MaxCacheCount)
    {
      List<KeyValuePair<TKey, float>> keyValuePairList = new List<KeyValuePair<TKey, float>>();
      foreach (KeyValuePair<TKey, float> keyValuePair in this.LastAccessTime)
      {
        if (!this.CurrentlyDisplayedItems.Contains(keyValuePair.Key) && CollectionExtensions.GetValueOrDefault<TKey, int>((IReadOnlyDictionary<TKey, int>) this.ReferenceCount, keyValuePair.Key, 0) <= 0)
          keyValuePairList.Add(keyValuePair);
      }
      keyValuePairList.Sort((Comparison<KeyValuePair<TKey, float>>) ((a, b) => a.Value.CompareTo(b.Value)));
      int val1 = this.DataPool.Count - this.MaxCacheCount;
      for (int index = 0; index < Math.Min(val1, keyValuePairList.Count); ++index)
      {
        if (!keyList.Contains(keyValuePairList[index].Key))
          keyList.Add(keyValuePairList[index].Key);
      }
    }
    foreach (TKey key in keyList)
    {
      TData data;
      if (this.DataPool.TryGetValue(key, out data))
      {
        this.ClearData(data);
        this.DataPool.Remove(key);
        this.LastAccessTime.Remove(key);
        this.ReferenceCount.Remove(key);
        this.CurrentlyDisplayedItems.Remove(key);
      }
    }
    int count = keyList.Count;
  }

  public virtual void ManualCleanupExpiredCache() => this.CleanupExpiredCache();

  public virtual void ClearAll()
  {
    foreach (TData data in this.DataPool.Values)
    {
      if ((object) data != null)
        this.ClearData(data);
    }
    this.DataPool.Clear();
    this.ReferenceCount.Clear();
    this.LastAccessTime.Clear();
    this.CurrentlyDisplayedItems.Clear();
  }

  public class LoadRequestByID
  {
    public TKey Key;
    public TData Data;
    public string ResPath;
    public Vector3? Position;
    public Vector3? Rotation;
    public Action OnLoadedBefore;
    public Action<TData> OnLoaded;
    public Action<string> OnError;
    public Action<GameObject> CallBack;
  }
}
