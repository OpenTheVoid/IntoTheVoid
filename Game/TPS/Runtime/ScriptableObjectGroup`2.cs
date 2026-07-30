// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ScriptableObjectGroup`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ScriptableObjectGroup<T1, T2> : IUpdatable, IUnloadable where T2 : ScriptableObject
{
  public Dictionary<T1, T2> _cachedEntityData = new Dictionary<T1, T2>();
  public Dictionary<T1, int> _referenceCount = new Dictionary<T1, int>();
  private Dictionary<T1, float> _lastAccessTime = new Dictionary<T1, float>();
  private HashSet<T1> _preloadedItems = new HashSet<T1>();
  public ScriptableObjectGroup<T1, T2>.LoadDataSync LoadDataSyncDelegate;
  public ScriptableObjectGroup<T1, T2>.LoadDataAsync LoadDataAsyncDelegate;
  private const float AUTO_CLEANUP_INTERVAL = 60f;
  private float _lastCleanupTime;
  private const float PRELOAD_PROTECTION_TIME = 300f;

  public void Init(
    ScriptableObjectGroup<T1, T2>.LoadDataSync loadDataSync,
    ScriptableObjectGroup<T1, T2>.LoadDataAsync loadDataAsync = null)
  {
    this.LoadDataSyncDelegate = loadDataSync;
    this.LoadDataAsyncDelegate = loadDataAsync;
  }

  public bool TryGetCached(T1 id, out T2 data) => this._cachedEntityData.TryGetValue(id, out data);

  void IUpdatable.Update() => this.Update();

  public void Update()
  {
    if ((double) Time.time - (double) this._lastCleanupTime <= 60.0)
      return;
    this.CleanupUnusedResources();
    this._lastCleanupTime = Time.time;
  }

  public async UniTask<bool> PreloadAsync(T1 id)
  {
    if (this._cachedEntityData.TryGetValue(id, out T2 _))
    {
      this.AddPreload(id);
      return true;
    }
    T2 data = default (T2);
    if (this.LoadDataAsyncDelegate != null)
      data = await this.LoadDataAsyncDelegate(id);
    else if (this.LoadDataSyncDelegate != null)
      data = this.LoadDataSyncDelegate(id);
    if (!((Object) data != (Object) null))
      return false;
    this.AddData(id, data);
    this.AddPreload(id);
    return true;
  }

  public async UniTask<int> PreloadBatchAsync(IEnumerable<T1> ids)
  {
    List<UniTask<bool>> tasks = new List<UniTask<bool>>();
    foreach (T1 id in ids)
      tasks.Add(this.PreloadAsync(id));
    bool[] flagArray = await UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>) tasks);
    int num = 0;
    foreach (bool flag in flagArray)
    {
      if (flag)
        ++num;
    }
    return num;
  }

  private void CleanupUnusedResources()
  {
    List<T1> objList = new List<T1>();
    foreach (KeyValuePair<T1, int> keyValuePair in this._referenceCount)
    {
      T1 key = keyValuePair.Key;
      int num1 = keyValuePair.Value;
      float num2 = Time.time - CollectionExtensions.GetValueOrDefault<T1, float>((IReadOnlyDictionary<T1, float>) this._lastAccessTime, key, 0.0f);
      if (this._preloadedItems.Contains(key))
      {
        if (num1 == 1 && (double) num2 > 300.0)
          objList.Add(key);
      }
      else if (num1 <= 0 && (double) num2 > 60.0)
        objList.Add(key);
    }
    foreach (T1 entityId in objList)
      this.RemoveFromCache(entityId);
  }

  private void RemoveFromCache(T1 entityId)
  {
    T2 asset;
    if (!this._cachedEntityData.Remove(entityId, out asset))
      return;
    if ((Object) asset != (Object) null)
      ResourceManager.UnloadAsset((object) asset);
    this._referenceCount.Remove(entityId);
    this._lastAccessTime.Remove(entityId);
    this._preloadedItems.Remove(entityId);
  }

  public bool SyncLoadData(T1 excelID, out T2 data)
  {
    data = default (T2);
    if (this.LoadDataSyncDelegate == null)
      return false;
    ref T2 local = ref data;
    ScriptableObjectGroup<T1, T2>.LoadDataSync dataSyncDelegate = this.LoadDataSyncDelegate;
    T2 obj = dataSyncDelegate != null ? dataSyncDelegate(excelID) : default (T2);
    local = obj;
    return true;
  }

  public T2 GetData(T1 id)
  {
    T2 data1;
    if (!this._cachedEntityData.TryGetValue(id, out data1))
    {
      T2 data2;
      if (!this.SyncLoadData(id, out data2))
        return default (T2);
      this.AddData(id, data2);
      return data2;
    }
    this._lastAccessTime[id] = Time.time;
    return data1;
  }

  public async UniTask<T2> GetDataAsync(T1 id)
  {
    T2 dataAsync1;
    if (this._cachedEntityData.TryGetValue(id, out dataAsync1))
    {
      this._lastAccessTime[id] = Time.time;
      return dataAsync1;
    }
    if (await this.PreloadAsync(id))
    {
      T2 dataAsync2;
      this._cachedEntityData.TryGetValue(id, out dataAsync2);
      return dataAsync2;
    }
    if (this.LoadDataSyncDelegate != null)
    {
      T2 data = this.LoadDataSyncDelegate(id);
      if ((Object) data != (Object) null)
      {
        this.AddData(id, data);
        return data;
      }
    }
    return default (T2);
  }

  public void AddPreload(T1 id)
  {
    this._preloadedItems.Add(id);
    this._lastAccessTime[id] = Time.time;
  }

  public void AddData(T1 id, T2 data)
  {
    if (!this._referenceCount.TryAdd(id, 1))
      this._referenceCount[id]++;
    this._lastAccessTime[id] = Time.time;
    this._cachedEntityData[id] = data;
  }

  void IUnloadable.Unload() => this.Unload();

  public void Unload()
  {
    if (this._cachedEntityData == null)
      return;
    foreach (KeyValuePair<T1, T2> keyValuePair in this._cachedEntityData)
    {
      if ((Object) keyValuePair.Value != (Object) null)
        ResourceManager.UnloadAsset((object) keyValuePair.Value);
    }
    this._cachedEntityData.Clear();
    this._referenceCount.Clear();
    this._preloadedItems.Clear();
    this._lastAccessTime.Clear();
  }

  public delegate T2 LoadDataSync(T1 data);

  public delegate UniTask<T2> LoadDataAsync(T1 data);
}
