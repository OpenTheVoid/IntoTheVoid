// Decompiled with JetBrains decompiler
// Type: ObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ObjectPool<T> where T : new()
{
  private readonly Stack<T> pool = new Stack<T>();
  private readonly Func<T> creator;
  private readonly int maxSize;

  public ObjectPool(Func<T> creator, int maxSize)
  {
    this.creator = creator;
    this.maxSize = maxSize;
  }

  public T GetObject() => this.pool.Count > 0 ? this.pool.Pop() : this.creator();

  public void PutObject(T obj)
  {
    if (this.pool.Count >= this.maxSize)
      return;
    this.pool.Push(obj);
  }
}
