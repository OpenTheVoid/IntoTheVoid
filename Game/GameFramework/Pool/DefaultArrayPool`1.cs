// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.DefaultArrayPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Threading;
using Unity.Profiling;

#nullable disable
namespace GameFramework.Pool;

public class DefaultArrayPool<T> : ArrayPool<T>
{
  private const int DefaultMaxArrayLength = 1048576 /*0x100000*/;
  private const int DefaultMaxNumberOfArraysPerBucket = 200;
  private static T[] s_emptyArray;
  private static readonly ProfilerMarker _PRF_DefaultArrayPool_DefaultArrayPool = new ProfilerMarker("DefaultArrayPool.DefaultArrayPool");
  private static readonly ProfilerMarker _PRF_DefaultArrayPool_Rent = new ProfilerMarker("DefaultArrayPool.Rent");
  private static readonly ProfilerMarker _PRF_DefaultArrayPool_Return = new ProfilerMarker("DefaultArrayPool.Return");
  private readonly DefaultArrayPool<T>.Bucket[] _buckets;

  public DefaultArrayPool()
    : this(1048576 /*0x100000*/, 200)
  {
  }

  public DefaultArrayPool(int maxArrayLength, int maxArraysPerBucket)
  {
    using (DefaultArrayPool<T>._PRF_DefaultArrayPool_DefaultArrayPool.Auto())
    {
      if (maxArrayLength <= 0)
        throw new ArgumentOutOfRangeException(nameof (maxArrayLength));
      if (maxArraysPerBucket <= 0)
        throw new ArgumentOutOfRangeException(nameof (maxArraysPerBucket));
      if (maxArrayLength > 1073741824 /*0x40000000*/)
        maxArrayLength = 1073741824 /*0x40000000*/;
      else if (maxArrayLength < 16 /*0x10*/)
        maxArrayLength = 16 /*0x10*/;
      int id = this.Id;
      DefaultArrayPool<T>.Bucket[] bucketArray = new DefaultArrayPool<T>.Bucket[Utilities.SelectBucketIndex(maxArrayLength) + 1];
      for (int binIndex = 0; binIndex < bucketArray.Length; ++binIndex)
        bucketArray[binIndex] = new DefaultArrayPool<T>.Bucket(Utilities.GetMaxSizeForBucket(binIndex), maxArraysPerBucket, id);
      this._buckets = bucketArray;
    }
  }

  private int Id => this.GetHashCode();

  public override T[] Rent(int minimumLength)
  {
    using (DefaultArrayPool<T>._PRF_DefaultArrayPool_Rent.Auto())
    {
      if (minimumLength < 0)
        throw new ArgumentOutOfRangeException(nameof (minimumLength));
      if (minimumLength == 0)
        return DefaultArrayPool<T>.s_emptyArray ?? (DefaultArrayPool<T>.s_emptyArray = new T[0]);
      int bucketIndex1 = -1;
      int bucketIndex2 = Utilities.SelectBucketIndex(minimumLength);
      T[] array;
      if (bucketIndex2 < this._buckets.Length)
      {
        array = this._buckets[bucketIndex2].Rent();
        if (array == null)
        {
          for (int index = bucketIndex2 + 1; index < this._buckets.Length && index < bucketIndex2 + 2; ++index)
          {
            array = this._buckets[index].Rent();
            if (array != null)
            {
              bucketIndex1 = index;
              break;
            }
          }
        }
        else
          bucketIndex1 = bucketIndex2;
        if (array == null)
        {
          array = new T[this._buckets[bucketIndex2]._bufferLength];
          bucketIndex1 = bucketIndex2;
          ArrayPoolMonitor.RecordAllocation<T>(array, bucketIndex2);
        }
      }
      else
      {
        array = new T[minimumLength];
        bucketIndex1 = -1;
        ArrayPoolMonitor.RecordAllocation<T>(array);
      }
      if (ArrayPoolMonitor.EnableMonitoring)
      {
        ArrayPoolMonitor.RecordRent<T>(array, minimumLength, bucketIndex1);
        if (bucketIndex1 >= 0 && bucketIndex1 < this._buckets.Length)
        {
          DefaultArrayPool<T>.Bucket bucket = this._buckets[bucketIndex1];
          ArrayPoolMonitor.UpdateBucketInfo<T>(bucketIndex1, bucket._bufferLength, bucket.GetCurrentCount(), bucket.GetMaxCapacity());
        }
      }
      return array;
    }
  }

  public override void Return(T[] array, bool clearArray = false)
  {
    using (DefaultArrayPool<T>._PRF_DefaultArrayPool_Return.Auto())
    {
      if (array == null)
        throw new ArgumentNullException(nameof (array));
      if (array.Length == 0)
        return;
      int bucketIndex = Utilities.SelectBucketIndex(array.Length);
      if (bucketIndex < this._buckets.Length)
      {
        if (clearArray)
          Array.Clear((Array) array, 0, array.Length);
        if (ArrayPoolMonitor.EnableMonitoring)
        {
          ArrayPoolMonitor.RecordReturn<T>(array, bucketIndex);
          DefaultArrayPool<T>.Bucket bucket = this._buckets[bucketIndex];
          ArrayPoolMonitor.UpdateBucketInfo<T>(bucketIndex, bucket._bufferLength, bucket.GetCurrentCount(), bucket.GetMaxCapacity());
        }
        this._buckets[bucketIndex].Return(array);
      }
      else
        ArrayPoolMonitor.RecordReturn<T>(array);
    }
  }

  private sealed class Bucket
  {
    internal readonly int _bufferLength;
    private readonly T[][] _buffers;
    private readonly int _poolId;
    private int _index;
    private readonly object _lock;

    internal int GetCurrentCount()
    {
      lock (this._lock)
        return this._buffers.Length - this._index;
    }

    internal int GetMaxCapacity() => this._buffers.Length;

    internal Bucket(int bufferLength, int numberOfBuffers, int poolId)
    {
      this._lock = new object();
      this._buffers = new T[numberOfBuffers][];
      this._bufferLength = bufferLength;
      this._poolId = poolId;
    }

    internal int Id => this.GetHashCode();

    internal T[] Rent()
    {
      T[][] buffers = this._buffers;
      T[] objArray = (T[]) null;
      bool flag = false;
      try
      {
        Monitor.Enter(this._lock);
        if (this._index < buffers.Length)
        {
          objArray = buffers[this._index];
          buffers[this._index++] = (T[]) null;
          flag = objArray == null;
        }
      }
      finally
      {
        Monitor.Exit(this._lock);
      }
      if (flag)
        objArray = new T[this._bufferLength];
      return objArray;
    }

    internal void Return(T[] array)
    {
      if (array.Length != this._bufferLength)
        return;
      try
      {
        Monitor.Enter(this._lock);
        if (this._index == 0)
          return;
        this._buffers[--this._index] = array;
      }
      finally
      {
        Monitor.Exit(this._lock);
      }
    }
  }
}
