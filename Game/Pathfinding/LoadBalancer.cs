// Decompiled with JetBrains decompiler
// Type: Pathfinding.LoadBalancer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace Pathfinding;

public static class LoadBalancer
{
  private static readonly Queue<int>[] _frameQueues = new Queue<int>[5];
  private static int _nextAssignFrame = 0;

  static LoadBalancer()
  {
    for (int index = 0; index < LoadBalancer._frameQueues.Length; ++index)
      LoadBalancer._frameQueues[index] = new Queue<int>();
  }

  public static int AssignUpdateFrame(int instanceId)
  {
    int index1 = 0;
    int count = LoadBalancer._frameQueues[0].Count;
    for (int index2 = 1; index2 < LoadBalancer._frameQueues.Length; ++index2)
    {
      if (LoadBalancer._frameQueues[index2].Count < count)
      {
        count = LoadBalancer._frameQueues[index2].Count;
        index1 = index2;
      }
    }
    LoadBalancer._frameQueues[index1].Enqueue(instanceId);
    return index1;
  }

  public static void UnregisterInstance(int instanceId, int assignedFrame)
  {
    Queue<int> frameQueue = LoadBalancer._frameQueues[assignedFrame];
    Queue<int> intQueue = new Queue<int>();
    while (frameQueue.Count > 0)
    {
      int num = frameQueue.Dequeue();
      if (num != instanceId)
        intQueue.Enqueue(num);
    }
    LoadBalancer._frameQueues[assignedFrame] = intQueue;
  }
}
