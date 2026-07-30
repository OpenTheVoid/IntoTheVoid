// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PriorityDataStructure`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class PriorityDataStructure<T> where T : PriorityDataStructureBase
{
  private List<T> _list;
  private T _curValue;
  private bool isDirty;

  public PriorityDataStructure()
  {
    this._list = new List<T>();
    this._curValue = default (T);
  }

  public void Add(T data)
  {
    if ((object) data == null)
      return;
    if ((object) this._curValue != null)
    {
      if (data.priority >= this._curValue.priority)
        this._curValue = data;
    }
    else
      this._curValue = data;
    this._list.Add(data);
  }

  public void Remove(T data)
  {
    if ((object) data == null)
      return;
    if (this._list.Contains(data))
      this._list.Remove(data);
    if ((object) this._curValue != (object) data)
      return;
    if (this._list.Count > 0)
    {
      this.isDirty = true;
    }
    else
    {
      this._curValue = default (T);
      this.isDirty = false;
    }
  }

  public void Reset()
  {
    this._list?.Clear();
    this._curValue = default (T);
  }

  public void Clear()
  {
    this._list?.Clear();
    this._list = (List<T>) null;
    this._curValue = default (T);
  }

  public T GetTopPriorityData()
  {
    if (this.isDirty && this._list.Count > 0)
    {
      this.QuickSort(0, this._list.Count - 1);
      List<T> list = this._list;
      this._curValue = list[list.Count - 1];
      this.isDirty = false;
    }
    return this._list.Count != 0 ? this._curValue : default (T);
  }

  private void QuickSort(int start, int end)
  {
    if (start >= end)
      return;
    T obj = this._list[start];
    int index1 = start;
    int index2 = end;
    while (index1 < index2)
    {
      while (index1 < index2 && this._list[index2].priority >= obj.priority)
        --index2;
      this._list[index1] = this._list[index2];
      while (index1 < index2 && this._list[index1].priority <= obj.priority)
        ++index1;
      this._list[index2] = this._list[index1];
    }
    this._list[index1] = obj;
    this.QuickSort(start, index1 - 1);
    this.QuickSort(index1 + 1, end);
  }
}
