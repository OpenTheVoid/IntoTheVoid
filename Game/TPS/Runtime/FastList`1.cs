// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FastList`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

public class FastList<T>
{
  public T[] Items;
  private const int DEFAULT_CAPACITY = 4;
  private const int SHRINK_THRESHOLD = 16 /*0x10*/;

  public int Count { get; private set; }

  public int Capacity => this.Items.Length;

  public FastList(int capacity = 4)
  {
    this.Items = new T[capacity];
    this.Count = 0;
  }

  public void Add(T item)
  {
    if (this.Count == this.Items.Length)
      Array.Resize<T>(ref this.Items, this.Items.Length * 2);
    this.Items[this.Count++] = item;
  }

  public void Clear(bool shrink = false)
  {
    Array.Clear((Array) this.Items, 0, this.Count);
    this.Count = 0;
    if (!shrink || this.Items.Length <= 16 /*0x10*/ || this.Items.Length <= 8)
      return;
    Array.Resize<T>(ref this.Items, this.Items.Length / 2);
  }

  public void RemoveAt(int index)
  {
    if (index < 0 || index >= this.Count)
      return;
    --this.Count;
    if (index < this.Count)
      Array.Copy((Array) this.Items, index + 1, (Array) this.Items, index, this.Count - index);
    this.Items[this.Count] = default (T);
  }
}
