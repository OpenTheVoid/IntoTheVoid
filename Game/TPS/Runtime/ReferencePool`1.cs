// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ReferencePool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class ReferencePool<T> where T : class, IReference, new()
{
  private readonly Stack<T> m_Cache = new Stack<T>();

  public T Acquire() => this.m_Cache.Count > 0 ? this.m_Cache.Pop() : ReferencePool.Acquire<T>();

  public void Release(T obj)
  {
    if ((object) obj == null)
      return;
    obj.Clear();
    this.m_Cache.Push(obj);
  }

  public void Clear()
  {
    while (this.m_Cache.Count > 0)
      ReferencePool.Release((IReference) this.m_Cache.Pop());
    this.m_Cache.Clear();
  }
}
