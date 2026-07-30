// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.ArrayPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Profiling;

#nullable disable
namespace GameFramework.Pool;

public abstract class ArrayPool<T>
{
  private static volatile ArrayPool<T> s_sharedInstance;
  private static readonly ProfilerMarker _PRF_ArrayPool_EnsureSharedCreated = new ProfilerMarker("ArrayPool.EnsureSharedCreated");
  private static readonly ProfilerMarker _PRF_ArrayPool_Create = new ProfilerMarker("ArrayPool.Create");

  public static ArrayPool<T> Shared
  {
    get => ArrayPool<T>.s_sharedInstance ?? ArrayPool<T>.EnsureSharedCreated();
  }

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static ArrayPool<T> EnsureSharedCreated()
  {
    using (ArrayPool<T>._PRF_ArrayPool_EnsureSharedCreated.Auto())
    {
      Interlocked.CompareExchange<ArrayPool<T>>(ref ArrayPool<T>.s_sharedInstance, ArrayPool<T>.Create(), (ArrayPool<T>) null);
      return ArrayPool<T>.s_sharedInstance;
    }
  }

  public static ArrayPool<T> Create()
  {
    using (ArrayPool<T>._PRF_ArrayPool_Create.Auto())
      return (ArrayPool<T>) new DefaultArrayPool<T>();
  }

  public static ArrayPool<T> Create(int maxArrayLength, int maxArraysPerBucket)
  {
    using (ArrayPool<T>._PRF_ArrayPool_Create.Auto())
      return (ArrayPool<T>) new DefaultArrayPool<T>(maxArrayLength, maxArraysPerBucket);
  }

  public abstract T[] Rent(int minimumLength);

  public abstract void Return(T[] array, bool clearArray = false);
}
