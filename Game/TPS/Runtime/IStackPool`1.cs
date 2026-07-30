// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IStackPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class IStackPool<T>
{
  private static readonly Stack<Stack<T>> s_Pool = new Stack<Stack<T>>(8);
  private const int MAX_POOL_SIZE = 32 /*0x20*/;

  public static Stack<T> Get(int capacity = 8)
  {
    lock (IStackPool<T>.s_Pool)
      return IStackPool<T>.s_Pool.Count > 0 ? IStackPool<T>.s_Pool.Pop() : new Stack<T>(capacity);
  }

  public static void Release(Stack<T> stack)
  {
    if (stack == null)
      return;
    stack.Clear();
    lock (IStackPool<T>.s_Pool)
    {
      if (IStackPool<T>.s_Pool.Count >= 32 /*0x20*/)
        return;
      IStackPool<T>.s_Pool.Push(stack);
    }
  }

  public static void Clear()
  {
    lock (IStackPool<T>.s_Pool)
      IStackPool<T>.s_Pool.Clear();
  }
}
