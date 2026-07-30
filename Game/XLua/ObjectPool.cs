// Decompiled with JetBrains decompiler
// Type: XLua.ObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace XLua;

public class ObjectPool
{
  private const int LIST_END = -1;
  private const int ALLOCED = -2;
  private ObjectPool.Slot[] list = new ObjectPool.Slot[512 /*0x0200*/];
  private int freelist = -1;
  private int count;

  public object this[int i] => i >= 0 && i < this.count ? this.list[i].obj : (object) null;

  public void Clear()
  {
    this.freelist = -1;
    this.count = 0;
    this.list = new ObjectPool.Slot[512 /*0x0200*/];
  }

  private void extend_capacity()
  {
    ObjectPool.Slot[] slotArray = new ObjectPool.Slot[this.list.Length * 2];
    for (int index = 0; index < this.list.Length; ++index)
      slotArray[index] = this.list[index];
    this.list = slotArray;
  }

  public int Add(object obj)
  {
    int index;
    if (this.freelist != -1)
    {
      index = this.freelist;
      this.list[index].obj = obj;
      this.freelist = this.list[index].next;
      this.list[index].next = -2;
    }
    else
    {
      if (this.count == this.list.Length)
        this.extend_capacity();
      index = this.count;
      this.list[index] = new ObjectPool.Slot(-2, obj);
      this.count = index + 1;
    }
    return index;
  }

  public bool TryGetValue(int index, out object obj)
  {
    if (index >= 0 && index < this.count && this.list[index].next == -2)
    {
      obj = this.list[index].obj;
      return true;
    }
    obj = (object) null;
    return false;
  }

  public object Get(int index)
  {
    return index >= 0 && index < this.count ? this.list[index].obj : (object) null;
  }

  public object Remove(int index)
  {
    if (index < 0 || index >= this.count || this.list[index].next != -2)
      return (object) null;
    object obj = this.list[index].obj;
    this.list[index].obj = (object) null;
    this.list[index].next = this.freelist;
    this.freelist = index;
    return obj;
  }

  public object Replace(int index, object o)
  {
    if (index < 0 || index >= this.count)
      return (object) null;
    object obj = this.list[index].obj;
    this.list[index].obj = o;
    return obj;
  }

  public int Check(
    int check_pos,
    int max_check,
    Func<object, bool> checker,
    Dictionary<object, int> reverse_map)
  {
    if (this.count == 0)
      return 0;
    for (int index = 0; index < Math.Min(max_check, this.count); ++index)
    {
      check_pos %= this.count;
      if (this.list[check_pos].next == -2 && this.list[check_pos].obj != null && !checker(this.list[check_pos].obj))
      {
        object key = this.Replace(check_pos, (object) null);
        int num;
        if (reverse_map.TryGetValue(key, out num) && num == check_pos)
          reverse_map.Remove(key);
      }
      ++check_pos;
    }
    return check_pos %= this.count;
  }

  private struct Slot(int next, object obj)
  {
    public int next = next;
    public object obj = obj;
  }
}
