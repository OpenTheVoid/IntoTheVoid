// Decompiled with JetBrains decompiler
// Type: ShaderPropertyIDCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ShaderPropertyIDCache
{
  private static ShaderPropertyIDCache _instance;
  private static readonly object _lock = new object();
  private readonly Dictionary<string, int> _propertyIDCache;
  private readonly object _cacheLock;

  public static ShaderPropertyIDCache Instance
  {
    get
    {
      if (ShaderPropertyIDCache._instance == null)
      {
        lock (ShaderPropertyIDCache._lock)
        {
          if (ShaderPropertyIDCache._instance == null)
            ShaderPropertyIDCache._instance = new ShaderPropertyIDCache();
        }
      }
      return ShaderPropertyIDCache._instance;
    }
  }

  private ShaderPropertyIDCache()
  {
    this._propertyIDCache = new Dictionary<string, int>();
    this._cacheLock = new object();
  }

  public int GetPropertyID(string propertyName)
  {
    if (string.IsNullOrEmpty(propertyName))
    {
      Debug.LogWarning((object) "[ShaderPropertyIDCache] Property name is null or empty!");
      return -1;
    }
    int propertyId;
    if (this._propertyIDCache.TryGetValue(propertyName, out propertyId))
      return propertyId;
    lock (this._cacheLock)
    {
      if (this._propertyIDCache.TryGetValue(propertyName, out propertyId))
        return propertyId;
      int id = Shader.PropertyToID(propertyName);
      this._propertyIDCache[propertyName] = id;
      return id;
    }
  }

  public int[] GetPropertyIDs(params string[] propertyNames)
  {
    if (propertyNames == null || propertyNames.Length == 0)
      return new int[0];
    int[] propertyIds = new int[propertyNames.Length];
    for (int index = 0; index < propertyNames.Length; ++index)
      propertyIds[index] = this.GetPropertyID(propertyNames[index]);
    return propertyIds;
  }

  public void PreCacheProperties(params string[] propertyNames)
  {
    if (propertyNames == null || propertyNames.Length == 0)
      return;
    foreach (string propertyName in propertyNames)
      this.GetPropertyID(propertyName);
  }

  public bool IsPropertyCached(string propertyName)
  {
    return !string.IsNullOrEmpty(propertyName) && this._propertyIDCache.ContainsKey(propertyName);
  }

  public int GetCacheCount() => this._propertyIDCache.Count;

  public void ClearCache()
  {
    lock (this._cacheLock)
      this._propertyIDCache.Clear();
  }

  public bool RemoveProperty(string propertyName)
  {
    if (string.IsNullOrEmpty(propertyName))
      return false;
    lock (this._cacheLock)
      return this._propertyIDCache.Remove(propertyName);
  }

  public string[] GetCachedPropertyNames()
  {
    lock (this._cacheLock)
    {
      string[] array = new string[this._propertyIDCache.Count];
      this._propertyIDCache.Keys.CopyTo(array, 0);
      return array;
    }
  }

  public static int GetID(string propertyName)
  {
    return ShaderPropertyIDCache.Instance.GetPropertyID(propertyName);
  }

  public static int[] GetIDs(params string[] propertyNames)
  {
    return ShaderPropertyIDCache.Instance.GetPropertyIDs(propertyNames);
  }

  public static void PreCache(params string[] propertyNames)
  {
    ShaderPropertyIDCache.Instance.PreCacheProperties(propertyNames);
  }
}
