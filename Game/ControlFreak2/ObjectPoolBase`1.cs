// Decompiled with JetBrains decompiler
// Type: ControlFreak2.ObjectPoolBase`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace ControlFreak2;

public abstract class ObjectPoolBase<T>
{
  protected List<T> usedList;
  protected List<T> unusedList;

  public ObjectPoolBase()
  {
    this.usedList = new List<T>();
    this.unusedList = new List<T>();
  }

  protected abstract T CreateInternalObject();

  protected virtual void OnDestroyObject(T obj)
  {
  }

  protected virtual void OnUseObject(T obj)
  {
  }

  protected virtual void OnUnuseObeject(T obj)
  {
  }

  public int GetAllocatedCount() => this.usedList.Count + this.unusedList.Count;

  public int GetUsedCount() => this.usedList.Count;

  public int GetUnusedCount() => this.unusedList.Count;

  public List<T> GetList() => this.usedList;

  public T GetNewObject(int insertPos = -1)
  {
    if (this.unusedList.Count == 0)
      return default (T);
    T unused = this.unusedList[this.unusedList.Count - 1];
    this.unusedList.RemoveAt(this.unusedList.Count - 1);
    this.OnUseObject(unused);
    if (insertPos < 0)
      this.usedList.Add(unused);
    else
      this.usedList.Insert(insertPos, unused);
    return unused;
  }

  public void UnuseObject(T obj)
  {
    int index = this.usedList.IndexOf(obj);
    if (index < 0)
      return;
    this.usedList.RemoveAt(index);
    this.OnUnuseObeject(obj);
    this.unusedList.Add(obj);
  }

  public void Clear()
  {
    for (int index = 0; index < this.usedList.Count; ++index)
      this.OnUnuseObeject(this.usedList[index]);
    this.unusedList.AddRange((IEnumerable<T>) this.usedList);
    this.usedList.Clear();
  }

  public void Trim(int maxCount, bool trimAtEnd = true)
  {
    if (maxCount < 0)
      maxCount = 0;
    int count = this.GetUsedCount() - maxCount;
    if (count <= 0)
      return;
    int index1 = trimAtEnd ? this.usedList.Count - count : 0;
    int num = index1 + count;
    for (int index2 = index1; index2 < num; ++index2)
    {
      T used = this.usedList[index2];
      this.OnUnuseObeject(used);
      this.unusedList.Add(used);
    }
    this.usedList.RemoveRange(index1, count);
  }

  public void EnsureCapacity(int count)
  {
    if (this.GetAllocatedCount() >= count)
      return;
    this.Allocate(count);
  }

  public void Allocate(int count)
  {
    if (count < 0)
      count = 0;
    if (count == this.GetAllocatedCount())
      return;
    if (count > this.GetAllocatedCount())
    {
      if (this.usedList.Capacity < count)
        this.usedList.Capacity = count;
      if (this.unusedList.Capacity < count)
        this.unusedList.Capacity = count;
      int num = count - this.GetAllocatedCount();
      for (int index = 0; index < num; ++index)
        this.unusedList.Add(this.CreateInternalObject() ?? throw new Exception($"Could not create a new object pool element [{typeof (T).ToString()}]!"));
    }
    else
    {
      int count1 = -(count - this.unusedList.Count);
      if (count1 > 0)
      {
        int index1 = this.usedList.Count - count1;
        for (int index2 = index1; index2 < this.usedList.Count; ++index2)
        {
          T used = this.usedList[index2];
          this.OnUnuseObeject(used);
          this.unusedList.Add(used);
        }
        this.usedList.RemoveRange(index1, count1);
      }
      int count2 = this.unusedList.Count - count;
      int index3 = this.unusedList.Count - count2;
      for (int index4 = index3; index4 < this.unusedList.Count; ++index4)
        this.OnDestroyObject(this.unusedList[index4]);
      this.unusedList.RemoveRange(index3, count2);
    }
  }

  public void DestroyAll() => this.Allocate(0);
}
