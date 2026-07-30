// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.BaseCharacterManager`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public abstract class BaseCharacterManager<TRequest, TData>
  where TRequest : class
  where TData : class
{
  private const float CleanupInterval = 10f;
  private const float CacheExpireTime = 60f;
  private readonly HashSet<int> _currentlyDisplayed = new HashSet<int>();
  protected readonly Dictionary<int, TData> DataPool = new Dictionary<int, TData>();
  protected readonly Dictionary<int, int> ReferenceCount = new Dictionary<int, int>();
  protected readonly Dictionary<int, float> LastAccessTime = new Dictionary<int, float>();

  protected BaseCharacterManager() => GameEntry.Base.StartCoroutine(this.PeriodicCleanup());

  private IEnumerator PeriodicCleanup()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(10f);
      this.CleanupExpiredCache();
    }
  }

  public void MarkCharacterAsDisplayed(int resID)
  {
    this._currentlyDisplayed.Add(resID);
    if (!this.LastAccessTime.ContainsKey(resID))
      return;
    this.LastAccessTime[resID] = Time.time;
  }

  public void UnmarkCharacterAsDisplayed(int resID) => this._currentlyDisplayed.Remove(resID);

  private void CleanupExpiredCache()
  {
    float time = Time.time;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, float> keyValuePair in this.LastAccessTime)
    {
      int key = keyValuePair.Key;
      float num = keyValuePair.Value;
      if ((double) time - (double) num > 60.0 && !this._currentlyDisplayed.Contains(key) && CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.ReferenceCount, key, 0) <= 0)
        intList.Add(key);
    }
    foreach (int num in intList)
    {
      TData data;
      if (this.DataPool.TryGetValue(num, out data))
      {
        this.ReleaseData(num, data);
        this.DataPool.Remove(num);
        this.LastAccessTime.Remove(num);
        this.ReferenceCount.Remove(num);
        this._currentlyDisplayed.Remove(num);
      }
    }
    int count = intList.Count;
  }

  public void ManualCleanupExpiredCache() => this.CleanupExpiredCache();

  public virtual void ClearAll()
  {
    foreach (KeyValuePair<int, TData> keyValuePair in this.DataPool)
      this.ReleaseData(keyValuePair.Key, keyValuePair.Value);
    this.DataPool.Clear();
    this.ReferenceCount.Clear();
    this.LastAccessTime.Clear();
    this._currentlyDisplayed.Clear();
  }

  protected abstract TData GetOrCreateData(TRequest request);

  protected abstract void ReleaseData(int resID, TData data);
}
