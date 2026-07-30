// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DataObjectPool<T> : IDataObjectPool<T> where T : class, IPoolable, new()
{
  private readonly Stack<T> _pool;
  private readonly HashSet<T> _active;
  private readonly int _maxSize;

  public int Count => this._pool.Count;

  public int CountActive => this._active.Count;

  public DataObjectPool(int initialSize = 10, int maxSize = 100)
  {
    this._maxSize = maxSize;
    this._pool = new Stack<T>(initialSize);
    this._active = new HashSet<T>();
    for (int index = 0; index < initialSize; ++index)
      this._pool.Push(new T());
  }

  public T Get()
  {
    T obj = this._pool.Count <= 0 ? new T() : this._pool.Pop();
    this._active.Add(obj);
    obj.IsInPool = false;
    obj.OnSpawn();
    return obj;
  }

  public void Release(T obj)
  {
    if ((object) obj == null)
      return;
    if (!this._active.Remove(obj))
    {
      Debug.LogWarning((object) $"尝试释放未激活的对象: {obj}");
    }
    else
    {
      obj.OnDespawn();
      obj.IsInPool = true;
      if (this._maxSize > 0 && this._pool.Count >= this._maxSize)
        obj.OnDestroy();
      else
        this._pool.Push(obj);
    }
  }

  public void OnDestroy()
  {
    while (this._pool.Count > 0)
      this._pool.Pop().OnDestroy();
  }
}
