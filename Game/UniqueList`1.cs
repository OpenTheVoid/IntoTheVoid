// Decompiled with JetBrains decompiler
// Type: UniqueList`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
internal class UniqueList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
  private readonly List<T> m_List = new List<T>();
  private Dictionary<T, int> m_Dictionary = new Dictionary<T, int>();
  private int m_EnabledObjectCount;

  public void Add(T item) => this.Add(item, true);

  public void Add(T item, bool isActive)
  {
    this.m_List.Add(item);
    this.m_Dictionary.Add(item, this.m_List.Count - 1);
    if (!isActive)
      return;
    this.EnableItem(item);
  }

  public bool AddUnique(T item, bool isActive = true)
  {
    if (this.m_Dictionary.ContainsKey(item))
    {
      if (isActive)
        this.EnableItem(item);
      else
        this.DisableItem(item);
      return false;
    }
    this.Add(item, isActive);
    return true;
  }

  public bool EnableItem(T item)
  {
    int index2;
    if (!this.m_Dictionary.TryGetValue(item, out index2))
      return false;
    if (index2 < this.m_EnabledObjectCount)
      return true;
    if (index2 > this.m_EnabledObjectCount)
      this.Swap(this.m_EnabledObjectCount, index2);
    ++this.m_EnabledObjectCount;
    return true;
  }

  public bool DisableItem(T item)
  {
    int index1;
    if (!this.m_Dictionary.TryGetValue(item, out index1))
      return false;
    if (index1 >= this.m_EnabledObjectCount)
      return true;
    if (index1 < this.m_EnabledObjectCount - 1)
      this.Swap(index1, this.m_EnabledObjectCount - 1);
    --this.m_EnabledObjectCount;
    return true;
  }

  public bool Remove(T item)
  {
    int index = -1;
    if (!this.m_Dictionary.TryGetValue(item, out index))
      return false;
    this.RemoveAt(index);
    return true;
  }

  public IEnumerator<T> GetEnumerator() => throw new NotImplementedException();

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public void Clear()
  {
    this.m_List.Clear();
    this.m_Dictionary.Clear();
    this.m_EnabledObjectCount = 0;
  }

  public bool Contains(T item) => this.m_Dictionary.ContainsKey(item);

  public void CopyTo(T[] array, int arrayIndex) => this.m_List.CopyTo(array, arrayIndex);

  public int Count => this.m_EnabledObjectCount;

  public int Capacity => this.m_List.Count;

  public bool IsReadOnly => false;

  public int IndexOf(T item)
  {
    int num = -1;
    return this.m_Dictionary.TryGetValue(item, out num) ? num : -1;
  }

  public void Insert(int index, T item)
  {
    throw new NotSupportedException("Random Insertion is semantically invalid, since this structure does not guarantee ordering.");
  }

  public void RemoveAt(int index)
  {
    T key = this.m_List[index];
    if (index == this.m_List.Count - 1)
    {
      if (this.m_EnabledObjectCount == this.m_List.Count)
        --this.m_EnabledObjectCount;
      this.m_List.RemoveAt(index);
    }
    else
    {
      int num = this.m_List.Count - 1;
      if (index < this.m_EnabledObjectCount - 1)
      {
        this.Swap(--this.m_EnabledObjectCount, index);
        index = this.m_EnabledObjectCount;
      }
      else if (index == this.m_EnabledObjectCount - 1)
        --this.m_EnabledObjectCount;
      this.Swap(num, index);
      this.m_List.RemoveAt(num);
    }
    this.m_Dictionary.Remove(key);
  }

  private void Swap(int index1, int index2)
  {
    if (index1 == index2)
      return;
    T key1 = this.m_List[index1];
    T key2 = this.m_List[index2];
    this.m_List[index1] = key2;
    this.m_List[index2] = key1;
    this.m_Dictionary[key2] = index1;
    this.m_Dictionary[key1] = index2;
  }

  public T this[int index]
  {
    get
    {
      return (uint) index < (uint) this.m_EnabledObjectCount ? this.m_List[index] : throw new IndexOutOfRangeException();
    }
    set
    {
      this.m_Dictionary.Remove(this.m_List[index]);
      this.m_List[index] = value;
      this.m_Dictionary.Add(value, index);
    }
  }

  public void RemoveAll(Predicate<T> match)
  {
    int index = 0;
    while (index < this.m_List.Count)
    {
      T obj = this.m_List[index];
      if (match(obj))
        this.Remove(obj);
      else
        ++index;
    }
  }

  public void Sort(Comparison<T> sortLayoutFunction)
  {
    this.m_List.Sort(sortLayoutFunction);
    for (int index = 0; index < this.m_List.Count; ++index)
      this.m_Dictionary[this.m_List[index]] = index;
  }
}
