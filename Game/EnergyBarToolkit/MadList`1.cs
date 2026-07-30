// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadList`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadList<T>
{
  private T[] arr;
  private int size;

  public MadList()
    : this(32 /*0x20*/)
  {
  }

  public MadList(int capacity) => this.arr = new T[capacity];

  public T[] Array
  {
    get => this.arr;
    set => this.arr = value;
  }

  public int Count => this.size;

  public void Add(T e)
  {
    this.EnsureCapacity(this.size + 1);
    this.arr[this.size] = e;
    ++this.size;
  }

  public T this[int index]
  {
    get
    {
      this.CheckRange(index);
      return this.arr[index];
    }
    set
    {
      this.CheckRange(index);
      this.arr[index] = value;
    }
  }

  private void CheckRange(int index)
  {
    if (index >= this.size)
      throw new IndexOutOfRangeException($"index {index.ToString()} out of range (size = {this.size.ToString()})");
  }

  public void Clear() => this.size = 0;

  public void Trim()
  {
    if (this.size == this.arr.Length)
      return;
    System.Array.Resize<T>(ref this.arr, this.size);
  }

  private void EnsureCapacity(int targetSize)
  {
    if (this.arr.Length >= targetSize)
      return;
    System.Array.Resize<T>(ref this.arr, Mathf.Min(targetSize * 2, 1048576 /*0x100000*/));
  }

  public int FindIndex(T obj)
  {
    for (int index = 0; index < this.size; ++index)
    {
      T obj1 = this.arr[index];
      if ((object) obj1 == null && (object) obj == null || (object) obj1 != null && obj1.Equals((object) obj))
        return index;
    }
    return -1;
  }

  public bool Contains(T obj) => this.FindIndex(obj) != -1;

  public bool Remove(T obj)
  {
    int index = this.FindIndex(obj);
    if (index == -1)
      return false;
    this.RemoveAt(index);
    return true;
  }

  public void RemoveAt(int index)
  {
    this.CheckRange(index);
    if (this.size > index + 1)
      this.ShiftLeft(index + 1);
    --this.size;
  }

  private void ShiftLeft(int firstIndex)
  {
    for (int from = firstIndex; from < this.size; ++from)
      this.Copy(from, from - 1);
  }

  private void Copy(int from, int to) => this.arr[to] = this.arr[from];
}
