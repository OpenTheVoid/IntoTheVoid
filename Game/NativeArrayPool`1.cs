// Decompiled with JetBrains decompiler
// Type: NativeArrayPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using Unity.Collections;

#nullable disable
public class NativeArrayPool<T> where T : struct
{
  private readonly Stack<NativeArray<T>> pool = new Stack<NativeArray<T>>();

  public NativeArray<T> Get(int length)
  {
    if (this.pool.Count > 0)
    {
      NativeArray<T> nativeArray = this.pool.Pop();
      if (nativeArray.Length >= length)
        return nativeArray;
      nativeArray.Dispose();
    }
    return new NativeArray<T>(length, Allocator.Persistent);
  }

  public void Release(NativeArray<T> array) => this.pool.Push(array);

  public void Clear()
  {
    foreach (NativeArray<T> nativeArray in this.pool)
      nativeArray.Dispose();
    this.pool.Clear();
  }
}
