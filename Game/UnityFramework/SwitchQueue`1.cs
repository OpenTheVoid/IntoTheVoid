// Decompiled with JetBrains decompiler
// Type: UnityFramework.SwitchQueue`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;

#nullable disable
namespace UnityFramework;

public class SwitchQueue<T> where T : class
{
  private Queue mConsumeQueue;
  private Queue mProduceQueue;

  public SwitchQueue()
  {
    this.mConsumeQueue = new Queue(16 /*0x10*/);
    this.mProduceQueue = new Queue(16 /*0x10*/);
  }

  public SwitchQueue(int capcity)
  {
    this.mConsumeQueue = new Queue(capcity);
    this.mProduceQueue = new Queue(capcity);
  }

  public void Push(T obj)
  {
    lock (this.mProduceQueue)
      this.mProduceQueue.Enqueue((object) obj);
  }

  public T Pop() => (T) this.mConsumeQueue.Dequeue();

  public bool Empty() => this.mConsumeQueue.Count == 0;

  public void Switch()
  {
    lock (this.mProduceQueue)
      Utility.Swap<Queue>(ref this.mConsumeQueue, ref this.mProduceQueue);
  }

  public void Clear()
  {
    lock (this.mProduceQueue)
    {
      this.mConsumeQueue.Clear();
      this.mProduceQueue.Clear();
    }
  }
}
