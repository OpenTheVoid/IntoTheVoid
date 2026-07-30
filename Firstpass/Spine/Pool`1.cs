// Decompiled with JetBrains decompiler
// Type: Spine.Pool`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

public class Pool<T> where T : class, new()
{
  public readonly int max;
  private readonly Stack<T> freeObjects;

  public int Count => this.freeObjects.Count;

  public int Peak { get; private set; }

  public Pool(int initialCapacity = 16 /*0x10*/, int max = 2147483647 /*0x7FFFFFFF*/)
  {
    this.freeObjects = new Stack<T>(initialCapacity);
    this.max = max;
  }

  public T Obtain() => this.freeObjects.Count != 0 ? this.freeObjects.Pop() : new T();

  public void Free(T obj)
  {
    if ((object) obj == null)
      throw new ArgumentNullException(nameof (obj), "obj cannot be null");
    if (this.freeObjects.Count < this.max)
    {
      this.freeObjects.Push(obj);
      this.Peak = Math.Max(this.Peak, this.freeObjects.Count);
    }
    this.Reset(obj);
  }

  public void Clear() => this.freeObjects.Clear();

  protected void Reset(T obj)
  {
    if (!(obj is Pool<T>.IPoolable poolable))
      return;
    poolable.Reset();
  }

  public interface IPoolable
  {
    void Reset();
  }
}
