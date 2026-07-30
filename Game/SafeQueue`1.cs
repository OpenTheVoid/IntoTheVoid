// Decompiled with JetBrains decompiler
// Type: SafeQueue`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class SafeQueue<T>
{
  private readonly Queue<T> queue = new Queue<T>();

  public int Count
  {
    get
    {
      lock (this.queue)
        return this.queue.Count;
    }
  }

  public void Enqueue(T item)
  {
    lock (this.queue)
      this.queue.Enqueue(item);
  }

  public bool TryDequeue(out T result)
  {
    lock (this.queue)
    {
      result = default (T);
      if (this.queue.Count <= 0)
        return false;
      result = this.queue.Dequeue();
      return true;
    }
  }

  public bool TryDequeueAll(out T[] result)
  {
    lock (this.queue)
    {
      result = this.queue.ToArray();
      this.queue.Clear();
      return result.Length != 0;
    }
  }

  public void Clear()
  {
    lock (this.queue)
      this.queue.Clear();
  }
}
