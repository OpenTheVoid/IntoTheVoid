// Decompiled with JetBrains decompiler
// Type: HeapObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class HeapObjectPool<T> where T : new()
{
  private static readonly Stack<T> s_pool = new Stack<T>();

  public static int GetCount() => HeapObjectPool<T>.s_pool.Count;

  public static T GetObject()
  {
    T obj;
    if (HeapObjectPool<T>.s_pool.Count > 0)
    {
      obj = HeapObjectPool<T>.s_pool.Pop();
      heapObjectInterface = (object) obj as IHeapObjectInterface;
    }
    else
    {
      obj = new T();
      if (obj is IHeapObjectInterface heapObjectInterface)
        heapObjectInterface.OnInit();
    }
    heapObjectInterface?.OnPop();
    return obj;
  }

  public static void PutObject(T obj)
  {
    if (obj is IHeapObjectInterface heapObjectInterface)
      heapObjectInterface.OnPush();
    HeapObjectPool<T>.s_pool.Push(obj);
  }
}
