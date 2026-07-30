// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadObjectPool<T>
{
  private List<MadObjectPool<T>.Item> list;

  public MadObjectPool(int capacity) => this.list = new List<MadObjectPool<T>.Item>(capacity);

  public void Add(T obj) => this.list.Add(new MadObjectPool<T>.Item(obj));

  public bool CanTake() => this.FindFree() != -1;

  public T Take()
  {
    int free = this.FindFree();
    if (free == -1)
      return default (T);
    MadObjectPool<T>.Item obj = this.list[free];
    obj.free = false;
    return obj.obj;
  }

  public void Release(T obj)
  {
    MadObjectPool<T>.Item obj1 = this.list[this.Find(obj)];
    if (obj1.free)
      Debug.LogError((object) "Item is already free");
    else
      obj1.free = true;
  }

  private int FindFree()
  {
    int count = this.list.Count;
    for (int index = 0; index < count; ++index)
    {
      if (this.list[index].free)
        return index;
    }
    return -1;
  }

  private int Find(T obj)
  {
    int count = this.list.Count;
    for (int index = 0; index < count; ++index)
    {
      if ((object) this.list[index].obj == (object) obj)
        return index;
    }
    return -1;
  }

  private class Item
  {
    public bool free = true;
    public T obj;

    public Item(T obj) => this.obj = obj;
  }
}
