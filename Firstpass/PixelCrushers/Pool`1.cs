// Decompiled with JetBrains decompiler
// Type: PixelCrushers.Pool`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class Pool<T> where T : new()
{
  private List<T> m_free = new List<T>();
  private List<T> m_used = new List<T>();

  public T Get()
  {
    lock (this.m_free)
    {
      if (this.m_free.Count > 0)
      {
        T obj = this.m_free[0];
        this.m_used.Add(obj);
        this.m_free.RemoveAt(0);
        return obj;
      }
      T obj1 = new T();
      this.m_used.Add(obj1);
      return obj1;
    }
  }

  public void Release(T item)
  {
    lock (this.m_free)
    {
      this.m_free.Add(item);
      this.m_used.Remove(item);
    }
  }

  public void Allocate(int initialSize)
  {
    while (this.m_free.Count < initialSize)
      this.m_free.Add(new T());
  }

  public void Trim(int max) => this.m_free.RemoveRange(0, Mathf.Min(this.m_free.Count, max));
}
