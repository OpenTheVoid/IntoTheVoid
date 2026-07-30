// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class ObjectPool<T> where T : class
{
  private readonly Stack<T> _pool;
  private readonly Func<T> _createFunc;
  private readonly Func<T, T> _resetFunc;
  private readonly Action<T> _destroyFunc;
  private readonly int _maxSize;

  public ObjectPool(
    Func<T> createFunc,
    Func<T, T> resetFunc = null,
    Action<T> destroyFunc = null,
    int initialSize = 0,
    int maxSize = 100)
  {
    this._pool = new Stack<T>(initialSize > 0 ? initialSize : 8);
    this._createFunc = createFunc ?? throw new ArgumentNullException(nameof (createFunc));
    this._resetFunc = resetFunc;
    this._destroyFunc = destroyFunc;
    this._maxSize = maxSize;
    for (int index = 0; index < initialSize; ++index)
      this._pool.Push(createFunc());
  }

  public T Spawn()
  {
    T obj = this._pool.Count <= 0 ? this._createFunc() : this._pool.Pop();
    return this._resetFunc == null ? obj : this._resetFunc(obj);
  }

  public void Release(T item)
  {
    if ((object) item == null)
      return;
    if (this._pool.Count < this._maxSize)
    {
      this._pool.Push(item);
    }
    else
    {
      Action<T> destroyFunc = this._destroyFunc;
      if (destroyFunc == null)
        return;
      destroyFunc(item);
    }
  }

  public void Clear()
  {
    if (this._destroyFunc != null)
    {
      while (this._pool.Count > 0)
        this._destroyFunc(this._pool.Pop());
    }
    else
      this._pool.Clear();
  }

  public int Count => this._pool.Count;
}
