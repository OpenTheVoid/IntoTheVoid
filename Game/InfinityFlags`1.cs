// Decompiled with JetBrains decompiler
// Type: InfinityFlags`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public struct InfinityFlags<T> where T : Enum
{
  private int _flag;
  private ulong overFlag0;

  private InfinityFlags(int v)
  {
    this._flag = 0;
    this.overFlag0 = 0UL;
    this.SetFrom(v);
  }

  private InfinityFlags(T t)
  {
    this._flag = 0;
    this.overFlag0 = 0UL;
    this.SetFrom(t.GetHashCode());
  }

  private (int, int) ToExtraFlagsIndex(int v)
  {
    if (v > 0)
      return (-1, -1);
    int num = -(v + 32 /*0x20*/) / 64 /*0x40*/;
    return num < 1 ? (num, -(v + 32 /*0x20*/) % 64 /*0x40*/) : throw new Exception("@zzr!!!");
  }

  private void SetFrom(int v)
  {
    if (v < 0)
    {
      (int num1, int num2) = this.ToExtraFlagsIndex(v);
      if (num1 != 0)
        return;
      this.overFlag0 |= (ulong) (1L << num2);
    }
    else
      this._flag = v;
  }

  public void Remove(InfinityFlags<T> a)
  {
    this._flag &= ~a._flag;
    this.overFlag0 &= ~a.overFlag0;
  }

  public static InfinityFlags<T> operator &(InfinityFlags<T> a, InfinityFlags<T> b)
  {
    return new InfinityFlags<T>(0)
    {
      _flag = a._flag & b._flag,
      overFlag0 = a.overFlag0 & b.overFlag0
    };
  }

  public static InfinityFlags<T> operator |(InfinityFlags<T> a, InfinityFlags<T> b)
  {
    return new InfinityFlags<T>(0)
    {
      _flag = a._flag | b._flag,
      overFlag0 = a.overFlag0 | b.overFlag0
    };
  }

  public static bool operator ==(InfinityFlags<T> a, InfinityFlags<T> b)
  {
    return a._flag == b._flag && (long) a.overFlag0 == (long) b.overFlag0;
  }

  public static bool operator !=(InfinityFlags<T> a, InfinityFlags<T> b) => !(a == b);

  public static bool operator ==(InfinityFlags<T> a, int b)
  {
    InfinityFlags<T> infinityFlags = new InfinityFlags<T>(0);
    infinityFlags.SetFrom(b);
    return a == infinityFlags;
  }

  public static bool operator !=(InfinityFlags<T> a, int b) => !(a == b);

  public static implicit operator InfinityFlags<T>(T b) => new InfinityFlags<T>(b);

  private static int OneCountIn(ulong x)
  {
    int num = 0;
    while (x != 0UL)
    {
      x &= x - 1UL;
      ++num;
    }
    return num;
  }

  private static int GetFirstSetBitPosition(ulong n)
  {
    int firstSetBitPosition = 0;
    if (n != 0UL)
    {
      while (((long) n & 1L) == 0L)
      {
        n >>= 1;
        ++firstSetBitPosition;
      }
    }
    else
      firstSetBitPosition = -1;
    return firstSetBitPosition;
  }

  public static implicit operator T(InfinityFlags<T> b)
  {
    int num = 0 + InfinityFlags<T>.OneCountIn(b.overFlag0);
    if (num > 1)
      throw new Exception("zzr fuck");
    if (num == 0)
      return (T) Enum.ToObject(typeof (T), b._flag);
    if (b._flag == 0)
    {
      if (b.overFlag0 != 0UL)
      {
        int firstSetBitPosition = InfinityFlags<T>.GetFirstSetBitPosition(b.overFlag0);
        if (firstSetBitPosition != -1)
          return (T) Enum.ToObject(typeof (T), -(firstSetBitPosition + 32 /*0x20*/));
      }
      throw new Exception("zzr fuck fuck");
    }
    throw new Exception("zzr fuck fuck fuck");
  }

  public void Clear()
  {
    this._flag = 0;
    this.overFlag0 = 0UL;
  }

  public static InfinityFlags<T> Or(params T[] flags)
  {
    InfinityFlags<T> flag = (InfinityFlags<T>) flags[0];
    for (int index = 1; index < flags.Length; ++index)
      flag |= (InfinityFlags<T>) flags[index];
    return flag;
  }
}
