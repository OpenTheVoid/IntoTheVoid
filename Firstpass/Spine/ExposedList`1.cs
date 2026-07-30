// Decompiled with JetBrains decompiler
// Type: Spine.ExposedList`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Spine;

[DebuggerDisplay("Count={Count}")]
public class ExposedList<T> : IEnumerable<T>, IEnumerable
{
  public T[] Items;
  public int Count;
  private const int DefaultCapacity = 4;
  private static readonly T[] EmptyArray = new T[0];
  private int version;

  public ExposedList() => this.Items = ExposedList<T>.EmptyArray;

  public ExposedList(IEnumerable<T> collection)
  {
    this.CheckCollection(collection);
    if (!(collection is ICollection<T> collection1))
    {
      this.Items = ExposedList<T>.EmptyArray;
      this.AddEnumerable(collection);
    }
    else
    {
      this.Items = new T[collection1.Count];
      this.AddCollection(collection1);
    }
  }

  public ExposedList(int capacity)
  {
    this.Items = capacity >= 0 ? new T[capacity] : throw new ArgumentOutOfRangeException(nameof (capacity));
  }

  internal ExposedList(T[] data, int size)
  {
    this.Items = data;
    this.Count = size;
  }

  public void Add(T item)
  {
    if (this.Count == this.Items.Length)
      this.GrowIfNeeded(1);
    this.Items[this.Count++] = item;
    ++this.version;
  }

  public void GrowIfNeeded(int addedCount)
  {
    int val2 = this.Count + addedCount;
    if (val2 <= this.Items.Length)
      return;
    this.Capacity = Math.Max(Math.Max(this.Capacity * 2, 4), val2);
  }

  public ExposedList<T> Resize(int newSize)
  {
    int length = this.Items.Length;
    T[] items = this.Items;
    if (newSize > length)
      Array.Resize<T>(ref this.Items, newSize);
    else if (newSize < length)
    {
      for (int index = newSize; index < length; ++index)
        items[index] = default (T);
    }
    this.Count = newSize;
    return this;
  }

  public void EnsureCapacity(int min)
  {
    if (this.Items.Length >= min)
      return;
    int num = this.Items.Length == 0 ? 4 : this.Items.Length * 2;
    if (num < min)
      num = min;
    this.Capacity = num;
  }

  private void CheckRange(int index, int count)
  {
    if (index < 0)
      throw new ArgumentOutOfRangeException(nameof (index));
    if (count < 0)
      throw new ArgumentOutOfRangeException(nameof (count));
    if ((uint) (index + count) > (uint) this.Count)
      throw new ArgumentException("index and count exceed length of list");
  }

  private void AddCollection(ICollection<T> collection)
  {
    int count = collection.Count;
    if (count == 0)
      return;
    this.GrowIfNeeded(count);
    collection.CopyTo(this.Items, this.Count);
    this.Count += count;
  }

  private void AddEnumerable(IEnumerable<T> enumerable)
  {
    foreach (T obj in enumerable)
      this.Add(obj);
  }

  public void AddRange(IEnumerable<T> collection)
  {
    this.CheckCollection(collection);
    if (collection is ICollection<T> collection1)
      this.AddCollection(collection1);
    else
      this.AddEnumerable(collection);
    ++this.version;
  }

  public int BinarySearch(T item) => Array.BinarySearch<T>(this.Items, 0, this.Count, item);

  public int BinarySearch(T item, IComparer<T> comparer)
  {
    return Array.BinarySearch<T>(this.Items, 0, this.Count, item, comparer);
  }

  public int BinarySearch(int index, int count, T item, IComparer<T> comparer)
  {
    this.CheckRange(index, count);
    return Array.BinarySearch<T>(this.Items, index, count, item, comparer);
  }

  public void Clear(bool clearArray = true)
  {
    if (clearArray)
      Array.Clear((Array) this.Items, 0, this.Items.Length);
    this.Count = 0;
    ++this.version;
  }

  public bool Contains(T item) => Array.IndexOf<T>(this.Items, item, 0, this.Count) != -1;

  public ExposedList<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
  {
    if (converter == null)
      throw new ArgumentNullException(nameof (converter));
    ExposedList<TOutput> exposedList = new ExposedList<TOutput>(this.Count);
    for (int index = 0; index < this.Count; ++index)
      exposedList.Items[index] = converter(this.Items[index]);
    exposedList.Count = this.Count;
    return exposedList;
  }

  public void CopyTo(T[] array) => Array.Copy((Array) this.Items, 0, (Array) array, 0, this.Count);

  public void CopyTo(T[] array, int arrayIndex)
  {
    Array.Copy((Array) this.Items, 0, (Array) array, arrayIndex, this.Count);
  }

  public void CopyTo(int index, T[] array, int arrayIndex, int count)
  {
    this.CheckRange(index, count);
    Array.Copy((Array) this.Items, index, (Array) array, arrayIndex, count);
  }

  public bool Exists(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    return this.GetIndex(0, this.Count, match) != -1;
  }

  public T Find(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    int index = this.GetIndex(0, this.Count, match);
    return index == -1 ? default (T) : this.Items[index];
  }

  private static void CheckMatch(Predicate<T> match)
  {
    if (match == null)
      throw new ArgumentNullException(nameof (match));
  }

  public ExposedList<T> FindAll(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    return this.FindAllList(match);
  }

  private ExposedList<T> FindAllList(Predicate<T> match)
  {
    ExposedList<T> allList = new ExposedList<T>();
    for (int index = 0; index < this.Count; ++index)
    {
      if (match(this.Items[index]))
        allList.Add(this.Items[index]);
    }
    return allList;
  }

  public int FindIndex(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    return this.GetIndex(0, this.Count, match);
  }

  public int FindIndex(int startIndex, Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    this.CheckIndex(startIndex);
    return this.GetIndex(startIndex, this.Count - startIndex, match);
  }

  public int FindIndex(int startIndex, int count, Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    this.CheckRange(startIndex, count);
    return this.GetIndex(startIndex, count, match);
  }

  private int GetIndex(int startIndex, int count, Predicate<T> match)
  {
    int num = startIndex + count;
    for (int index = startIndex; index < num; ++index)
    {
      if (match(this.Items[index]))
        return index;
    }
    return -1;
  }

  public T FindLast(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    int lastIndex = this.GetLastIndex(0, this.Count, match);
    return lastIndex != -1 ? this.Items[lastIndex] : default (T);
  }

  public int FindLastIndex(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    return this.GetLastIndex(0, this.Count, match);
  }

  public int FindLastIndex(int startIndex, Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    this.CheckIndex(startIndex);
    return this.GetLastIndex(0, startIndex + 1, match);
  }

  public int FindLastIndex(int startIndex, int count, Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    int num = startIndex - count + 1;
    this.CheckRange(num, count);
    return this.GetLastIndex(num, count, match);
  }

  private int GetLastIndex(int startIndex, int count, Predicate<T> match)
  {
    int lastIndex = startIndex + count;
    while (lastIndex != startIndex)
    {
      if (match(this.Items[--lastIndex]))
        return lastIndex;
    }
    return -1;
  }

  public void ForEach(Action<T> action)
  {
    if (action == null)
      throw new ArgumentNullException(nameof (action));
    for (int index = 0; index < this.Count; ++index)
      action(this.Items[index]);
  }

  public ExposedList<T>.Enumerator GetEnumerator() => new ExposedList<T>.Enumerator(this);

  public ExposedList<T> GetRange(int index, int count)
  {
    this.CheckRange(index, count);
    T[] objArray = new T[count];
    Array.Copy((Array) this.Items, index, (Array) objArray, 0, count);
    return new ExposedList<T>(objArray, count);
  }

  public int IndexOf(T item) => Array.IndexOf<T>(this.Items, item, 0, this.Count);

  public int IndexOf(T item, int index)
  {
    this.CheckIndex(index);
    return Array.IndexOf<T>(this.Items, item, index, this.Count - index);
  }

  public int IndexOf(T item, int index, int count)
  {
    if (index < 0)
      throw new ArgumentOutOfRangeException(nameof (index));
    if (count < 0)
      throw new ArgumentOutOfRangeException(nameof (count));
    if ((uint) (index + count) > (uint) this.Count)
      throw new ArgumentOutOfRangeException("index and count exceed length of list");
    return Array.IndexOf<T>(this.Items, item, index, count);
  }

  private void Shift(int start, int delta)
  {
    if (delta < 0)
      start -= delta;
    if (start < this.Count)
      Array.Copy((Array) this.Items, start, (Array) this.Items, start + delta, this.Count - start);
    this.Count += delta;
    if (delta >= 0)
      return;
    Array.Clear((Array) this.Items, this.Count, -delta);
  }

  private void CheckIndex(int index)
  {
    if (index < 0 || (uint) index > (uint) this.Count)
      throw new ArgumentOutOfRangeException(nameof (index));
  }

  public void Insert(int index, T item)
  {
    this.CheckIndex(index);
    if (this.Count == this.Items.Length)
      this.GrowIfNeeded(1);
    this.Shift(index, 1);
    this.Items[index] = item;
    ++this.version;
  }

  private void CheckCollection(IEnumerable<T> collection)
  {
    if (collection == null)
      throw new ArgumentNullException(nameof (collection));
  }

  public void InsertRange(int index, IEnumerable<T> collection)
  {
    this.CheckCollection(collection);
    this.CheckIndex(index);
    if (collection == this)
    {
      T[] objArray = new T[this.Count];
      this.CopyTo(objArray, 0);
      this.GrowIfNeeded(this.Count);
      this.Shift(index, objArray.Length);
      Array.Copy((Array) objArray, 0, (Array) this.Items, index, objArray.Length);
    }
    else if (collection is ICollection<T> collection1)
      this.InsertCollection(index, collection1);
    else
      this.InsertEnumeration(index, collection);
    ++this.version;
  }

  private void InsertCollection(int index, ICollection<T> collection)
  {
    int count = collection.Count;
    this.GrowIfNeeded(count);
    this.Shift(index, count);
    collection.CopyTo(this.Items, index);
  }

  private void InsertEnumeration(int index, IEnumerable<T> enumerable)
  {
    foreach (T obj in enumerable)
      this.Insert(index++, obj);
  }

  public int LastIndexOf(T item)
  {
    return Array.LastIndexOf<T>(this.Items, item, this.Count - 1, this.Count);
  }

  public int LastIndexOf(T item, int index)
  {
    this.CheckIndex(index);
    return Array.LastIndexOf<T>(this.Items, item, index, index + 1);
  }

  public int LastIndexOf(T item, int index, int count)
  {
    if (index < 0)
      throw new ArgumentOutOfRangeException(nameof (index), (object) index, "index is negative");
    if (count < 0)
      throw new ArgumentOutOfRangeException(nameof (count), (object) count, "count is negative");
    if (index - count + 1 < 0)
      throw new ArgumentOutOfRangeException(nameof (count), (object) count, "count is too large");
    return Array.LastIndexOf<T>(this.Items, item, index, count);
  }

  public bool Remove(T item)
  {
    int index = this.IndexOf(item);
    if (index != -1)
      this.RemoveAt(index);
    return index != -1;
  }

  public int RemoveAll(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    int index1 = 0;
    while (index1 < this.Count && !match(this.Items[index1]))
      ++index1;
    if (index1 == this.Count)
      return 0;
    ++this.version;
    int index2;
    for (index2 = index1 + 1; index2 < this.Count; ++index2)
    {
      if (!match(this.Items[index2]))
        this.Items[index1++] = this.Items[index2];
    }
    if (index2 - index1 > 0)
      Array.Clear((Array) this.Items, index1, index2 - index1);
    this.Count = index1;
    return index2 - index1;
  }

  public void RemoveAt(int index)
  {
    if (index < 0 || (uint) index >= (uint) this.Count)
      throw new ArgumentOutOfRangeException(nameof (index));
    this.Shift(index, -1);
    Array.Clear((Array) this.Items, this.Count, 1);
    ++this.version;
  }

  public T Pop()
  {
    if (this.Count == 0)
      throw new InvalidOperationException("List is empty. Nothing to pop.");
    int index = this.Count - 1;
    T obj = this.Items[index];
    this.Items[index] = default (T);
    --this.Count;
    ++this.version;
    return obj;
  }

  public void RemoveRange(int index, int count)
  {
    this.CheckRange(index, count);
    if (count <= 0)
      return;
    this.Shift(index, -count);
    Array.Clear((Array) this.Items, this.Count, count);
    ++this.version;
  }

  public void Reverse()
  {
    Array.Reverse<T>(this.Items, 0, this.Count);
    ++this.version;
  }

  public void Reverse(int index, int count)
  {
    this.CheckRange(index, count);
    Array.Reverse<T>(this.Items, index, count);
    ++this.version;
  }

  public void Sort()
  {
    Array.Sort<T>(this.Items, 0, this.Count, (IComparer<T>) Comparer<T>.Default);
    ++this.version;
  }

  public void Sort(IComparer<T> comparer)
  {
    Array.Sort<T>(this.Items, 0, this.Count, comparer);
    ++this.version;
  }

  public void Sort(Comparison<T> comparison)
  {
    Array.Sort<T>(this.Items, comparison);
    ++this.version;
  }

  public void Sort(int index, int count, IComparer<T> comparer)
  {
    this.CheckRange(index, count);
    Array.Sort<T>(this.Items, index, count, comparer);
    ++this.version;
  }

  public T[] ToArray()
  {
    T[] destinationArray = new T[this.Count];
    Array.Copy((Array) this.Items, (Array) destinationArray, this.Count);
    return destinationArray;
  }

  public void TrimExcess() => this.Capacity = this.Count;

  public bool TrueForAll(Predicate<T> match)
  {
    ExposedList<T>.CheckMatch(match);
    for (int index = 0; index < this.Count; ++index)
    {
      if (!match(this.Items[index]))
        return false;
    }
    return true;
  }

  public int Capacity
  {
    get => this.Items.Length;
    set
    {
      if ((uint) value < (uint) this.Count)
        throw new ArgumentOutOfRangeException();
      Array.Resize<T>(ref this.Items, value);
    }
  }

  IEnumerator<T> IEnumerable<T>.GetEnumerator() => (IEnumerator<T>) this.GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
  {
    private ExposedList<T> l;
    private int next;
    private int ver;
    private T current;

    internal Enumerator(ExposedList<T> l)
      : this()
    {
      this.l = l;
      this.ver = l.version;
    }

    public void Dispose() => this.l = (ExposedList<T>) null;

    private void VerifyState()
    {
      if (this.l == null)
        throw new ObjectDisposedException(this.GetType().FullName);
      if (this.ver != this.l.version)
        throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
    }

    public bool MoveNext()
    {
      this.VerifyState();
      if (this.next < 0)
        return false;
      if (this.next < this.l.Count)
      {
        this.current = this.l.Items[this.next++];
        return true;
      }
      this.next = -1;
      return false;
    }

    public T Current => this.current;

    void IEnumerator.Reset()
    {
      this.VerifyState();
      this.next = 0;
    }

    object IEnumerator.Current
    {
      get
      {
        this.VerifyState();
        if (this.next <= 0)
          throw new InvalidOperationException();
        return (object) this.current;
      }
    }
  }
}
