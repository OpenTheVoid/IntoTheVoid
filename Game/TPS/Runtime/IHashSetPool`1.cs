// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IHashSetPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine.Pool;

#nullable disable
namespace TPS.RunTime;

public static class IHashSetPool<T>
{
  public static HashSet<T> Get() => CollectionPool<HashSet<T>, T>.Get();

  public static HashSet<T> Get(int capacity = 0)
  {
    HashSet<T> objSet = CollectionPool<HashSet<T>, T>.Get();
    objSet.EnsureCapacity(capacity);
    return objSet;
  }

  public static void Release(HashSet<T> list)
  {
    if (list == null)
      return;
    list.Clear();
    CollectionPool<HashSet<T>, T>.Release(list);
  }
}
