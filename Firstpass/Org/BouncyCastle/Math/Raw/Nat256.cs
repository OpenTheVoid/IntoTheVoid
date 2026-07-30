// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Raw.Nat256
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Math.Raw;

internal abstract class Nat256
{
  private const ulong M = 4294967295 /*0xFFFFFFFF*/;

  public static uint Add(uint[] x, uint[] y, uint[] z)
  {
    ulong num1 = 0UL + ((ulong) x[0] + (ulong) y[0]);
    z[0] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[1] + (ulong) y[1]);
    z[1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[2] + (ulong) y[2]);
    z[2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[3] + (ulong) y[3]);
    z[3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[4] + (ulong) y[4]);
    z[4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[5] + (ulong) y[5]);
    z[5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[6] + (ulong) y[6]);
    z[6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[7] + (ulong) y[7]);
    z[7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint Add(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
  {
    ulong num1 = 0UL + ((ulong) x[xOff] + (ulong) y[yOff]);
    z[zOff] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[xOff + 1] + (ulong) y[yOff + 1]);
    z[zOff + 1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[xOff + 2] + (ulong) y[yOff + 2]);
    z[zOff + 2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[xOff + 3] + (ulong) y[yOff + 3]);
    z[zOff + 3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[xOff + 4] + (ulong) y[yOff + 4]);
    z[zOff + 4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[xOff + 5] + (ulong) y[yOff + 5]);
    z[zOff + 5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[xOff + 6] + (ulong) y[yOff + 6]);
    z[zOff + 6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[xOff + 7] + (ulong) y[yOff + 7]);
    z[zOff + 7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint AddBothTo(uint[] x, uint[] y, uint[] z)
  {
    ulong num1 = 0UL + ((ulong) x[0] + (ulong) y[0] + (ulong) z[0]);
    z[0] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[1] + (ulong) y[1] + (ulong) z[1]);
    z[1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[2] + (ulong) y[2] + (ulong) z[2]);
    z[2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[3] + (ulong) y[3] + (ulong) z[3]);
    z[3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[4] + (ulong) y[4] + (ulong) z[4]);
    z[4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[5] + (ulong) y[5] + (ulong) z[5]);
    z[5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[6] + (ulong) y[6] + (ulong) z[6]);
    z[6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[7] + (ulong) y[7] + (ulong) z[7]);
    z[7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint AddBothTo(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
  {
    ulong num1 = 0UL + ((ulong) x[xOff] + (ulong) y[yOff] + (ulong) z[zOff]);
    z[zOff] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[xOff + 1] + (ulong) y[yOff + 1] + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[xOff + 2] + (ulong) y[yOff + 2] + (ulong) z[zOff + 2]);
    z[zOff + 2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[xOff + 3] + (ulong) y[yOff + 3] + (ulong) z[zOff + 3]);
    z[zOff + 3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[xOff + 4] + (ulong) y[yOff + 4] + (ulong) z[zOff + 4]);
    z[zOff + 4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[xOff + 5] + (ulong) y[yOff + 5] + (ulong) z[zOff + 5]);
    z[zOff + 5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[xOff + 6] + (ulong) y[yOff + 6] + (ulong) z[zOff + 6]);
    z[zOff + 6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[xOff + 7] + (ulong) y[yOff + 7] + (ulong) z[zOff + 7]);
    z[zOff + 7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint AddTo(uint[] x, uint[] z)
  {
    ulong num1 = 0UL + ((ulong) x[0] + (ulong) z[0]);
    z[0] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[1] + (ulong) z[1]);
    z[1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[2] + (ulong) z[2]);
    z[2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[3] + (ulong) z[3]);
    z[3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[4] + (ulong) z[4]);
    z[4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[5] + (ulong) z[5]);
    z[5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[6] + (ulong) z[6]);
    z[6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[7] + (ulong) z[7]);
    z[7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint AddTo(uint[] x, int xOff, uint[] z, int zOff, uint cIn)
  {
    ulong num1 = (ulong) cIn + ((ulong) x[xOff] + (ulong) z[zOff]);
    z[zOff] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) x[xOff + 1] + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) x[xOff + 2] + (ulong) z[zOff + 2]);
    z[zOff + 2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) x[xOff + 3] + (ulong) z[zOff + 3]);
    z[zOff + 3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) x[xOff + 4] + (ulong) z[zOff + 4]);
    z[zOff + 4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) x[xOff + 5] + (ulong) z[zOff + 5]);
    z[zOff + 5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) x[xOff + 6] + (ulong) z[zOff + 6]);
    z[zOff + 6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) x[xOff + 7] + (ulong) z[zOff + 7]);
    z[zOff + 7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static uint AddToEachOther(uint[] u, int uOff, uint[] v, int vOff)
  {
    ulong num1 = 0UL + ((ulong) u[uOff] + (ulong) v[vOff]);
    u[uOff] = (uint) num1;
    v[vOff] = (uint) num1;
    ulong num2 = (num1 >> 32 /*0x20*/) + ((ulong) u[uOff + 1] + (ulong) v[vOff + 1]);
    u[uOff + 1] = (uint) num2;
    v[vOff + 1] = (uint) num2;
    ulong num3 = (num2 >> 32 /*0x20*/) + ((ulong) u[uOff + 2] + (ulong) v[vOff + 2]);
    u[uOff + 2] = (uint) num3;
    v[vOff + 2] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + ((ulong) u[uOff + 3] + (ulong) v[vOff + 3]);
    u[uOff + 3] = (uint) num4;
    v[vOff + 3] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + ((ulong) u[uOff + 4] + (ulong) v[vOff + 4]);
    u[uOff + 4] = (uint) num5;
    v[vOff + 4] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + ((ulong) u[uOff + 5] + (ulong) v[vOff + 5]);
    u[uOff + 5] = (uint) num6;
    v[vOff + 5] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + ((ulong) u[uOff + 6] + (ulong) v[vOff + 6]);
    u[uOff + 6] = (uint) num7;
    v[vOff + 6] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + ((ulong) u[uOff + 7] + (ulong) v[vOff + 7]);
    u[uOff + 7] = (uint) num8;
    v[vOff + 7] = (uint) num8;
    return (uint) (num8 >> 32 /*0x20*/);
  }

  public static void Copy(uint[] x, uint[] z)
  {
    z[0] = x[0];
    z[1] = x[1];
    z[2] = x[2];
    z[3] = x[3];
    z[4] = x[4];
    z[5] = x[5];
    z[6] = x[6];
    z[7] = x[7];
  }

  public static void Copy64(ulong[] x, ulong[] z)
  {
    z[0] = x[0];
    z[1] = x[1];
    z[2] = x[2];
    z[3] = x[3];
  }

  public static uint[] Create() => new uint[8];

  public static ulong[] Create64() => new ulong[4];

  public static uint[] CreateExt() => new uint[16 /*0x10*/];

  public static ulong[] CreateExt64() => new ulong[8];

  public static bool Diff(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
  {
    int num = Nat256.Gte(x, xOff, y, yOff) ? 1 : 0;
    if (num != 0)
    {
      Nat256.Sub(x, xOff, y, yOff, z, zOff);
      return num != 0;
    }
    Nat256.Sub(y, yOff, x, xOff, z, zOff);
    return num != 0;
  }

  public static bool Eq(uint[] x, uint[] y)
  {
    for (int index = 7; index >= 0; --index)
    {
      if ((int) x[index] != (int) y[index])
        return false;
    }
    return true;
  }

  public static bool Eq64(ulong[] x, ulong[] y)
  {
    for (int index = 3; index >= 0; --index)
    {
      if ((long) x[index] != (long) y[index])
        return false;
    }
    return true;
  }

  public static uint[] FromBigInteger(BigInteger x)
  {
    if (x.SignValue < 0 || x.BitLength > 256 /*0x0100*/)
      throw new ArgumentException();
    uint[] numArray = Nat256.Create();
    int num = 0;
    for (; x.SignValue != 0; x = x.ShiftRight(32 /*0x20*/))
      numArray[num++] = (uint) x.IntValue;
    return numArray;
  }

  public static ulong[] FromBigInteger64(BigInteger x)
  {
    if (x.SignValue < 0 || x.BitLength > 256 /*0x0100*/)
      throw new ArgumentException();
    ulong[] numArray = Nat256.Create64();
    int num = 0;
    for (; x.SignValue != 0; x = x.ShiftRight(64 /*0x40*/))
      numArray[num++] = (ulong) x.LongValue;
    return numArray;
  }

  public static uint GetBit(uint[] x, int bit)
  {
    if (bit == 0)
      return x[0] & 1U;
    if ((bit & (int) byte.MaxValue) != bit)
      return 0;
    int index = bit >> 5;
    int num = bit & 31 /*0x1F*/;
    return x[index] >> num & 1U;
  }

  public static bool Gte(uint[] x, uint[] y)
  {
    for (int index = 7; index >= 0; --index)
    {
      uint num1 = x[index];
      uint num2 = y[index];
      if (num1 < num2)
        return false;
      if (num1 > num2)
        return true;
    }
    return true;
  }

  public static bool Gte(uint[] x, int xOff, uint[] y, int yOff)
  {
    for (int index = 7; index >= 0; --index)
    {
      uint num1 = x[xOff + index];
      uint num2 = y[yOff + index];
      if (num1 < num2)
        return false;
      if (num1 > num2)
        return true;
    }
    return true;
  }

  public static bool IsOne(uint[] x)
  {
    if (x[0] != 1U)
      return false;
    for (int index = 1; index < 8; ++index)
    {
      if (x[index] != 0U)
        return false;
    }
    return true;
  }

  public static bool IsOne64(ulong[] x)
  {
    if (x[0] != 1UL)
      return false;
    for (int index = 1; index < 4; ++index)
    {
      if (x[index] != 0UL)
        return false;
    }
    return true;
  }

  public static bool IsZero(uint[] x)
  {
    for (int index = 0; index < 8; ++index)
    {
      if (x[index] != 0U)
        return false;
    }
    return true;
  }

  public static bool IsZero64(ulong[] x)
  {
    for (int index = 0; index < 4; ++index)
    {
      if (x[index] != 0UL)
        return false;
    }
    return true;
  }

  public static void Mul(uint[] x, uint[] y, uint[] zz)
  {
    ulong num1 = (ulong) y[0];
    ulong num2 = (ulong) y[1];
    ulong num3 = (ulong) y[2];
    ulong num4 = (ulong) y[3];
    ulong num5 = (ulong) y[4];
    ulong num6 = (ulong) y[5];
    ulong num7 = (ulong) y[6];
    ulong num8 = (ulong) y[7];
    ulong num9 = 0;
    ulong num10 = (ulong) x[0];
    ulong num11 = num9 + num10 * num1;
    zz[0] = (uint) num11;
    ulong num12 = (num11 >> 32 /*0x20*/) + num10 * num2;
    zz[1] = (uint) num12;
    ulong num13 = (num12 >> 32 /*0x20*/) + num10 * num3;
    zz[2] = (uint) num13;
    ulong num14 = (num13 >> 32 /*0x20*/) + num10 * num4;
    zz[3] = (uint) num14;
    ulong num15 = (num14 >> 32 /*0x20*/) + num10 * num5;
    zz[4] = (uint) num15;
    ulong num16 = (num15 >> 32 /*0x20*/) + num10 * num6;
    zz[5] = (uint) num16;
    ulong num17 = (num16 >> 32 /*0x20*/) + num10 * num7;
    zz[6] = (uint) num17;
    ulong num18 = (num17 >> 32 /*0x20*/) + num10 * num8;
    zz[7] = (uint) num18;
    ulong num19 = num18 >> 32 /*0x20*/;
    zz[8] = (uint) num19;
    for (int index = 1; index < 8; ++index)
    {
      ulong num20 = 0;
      ulong num21 = (ulong) x[index];
      ulong num22 = num20 + (num21 * num1 + (ulong) zz[index]);
      zz[index] = (uint) num22;
      ulong num23 = (num22 >> 32 /*0x20*/) + (num21 * num2 + (ulong) zz[index + 1]);
      zz[index + 1] = (uint) num23;
      ulong num24 = (num23 >> 32 /*0x20*/) + (num21 * num3 + (ulong) zz[index + 2]);
      zz[index + 2] = (uint) num24;
      ulong num25 = (num24 >> 32 /*0x20*/) + (num21 * num4 + (ulong) zz[index + 3]);
      zz[index + 3] = (uint) num25;
      ulong num26 = (num25 >> 32 /*0x20*/) + (num21 * num5 + (ulong) zz[index + 4]);
      zz[index + 4] = (uint) num26;
      ulong num27 = (num26 >> 32 /*0x20*/) + (num21 * num6 + (ulong) zz[index + 5]);
      zz[index + 5] = (uint) num27;
      ulong num28 = (num27 >> 32 /*0x20*/) + (num21 * num7 + (ulong) zz[index + 6]);
      zz[index + 6] = (uint) num28;
      ulong num29 = (num28 >> 32 /*0x20*/) + (num21 * num8 + (ulong) zz[index + 7]);
      zz[index + 7] = (uint) num29;
      ulong num30 = num29 >> 32 /*0x20*/;
      zz[index + 8] = (uint) num30;
    }
  }

  public static void Mul(uint[] x, int xOff, uint[] y, int yOff, uint[] zz, int zzOff)
  {
    ulong num1 = (ulong) y[yOff];
    ulong num2 = (ulong) y[yOff + 1];
    ulong num3 = (ulong) y[yOff + 2];
    ulong num4 = (ulong) y[yOff + 3];
    ulong num5 = (ulong) y[yOff + 4];
    ulong num6 = (ulong) y[yOff + 5];
    ulong num7 = (ulong) y[yOff + 6];
    ulong num8 = (ulong) y[yOff + 7];
    ulong num9 = 0;
    ulong num10 = (ulong) x[xOff];
    ulong num11 = num9 + num10 * num1;
    zz[zzOff] = (uint) num11;
    ulong num12 = (num11 >> 32 /*0x20*/) + num10 * num2;
    zz[zzOff + 1] = (uint) num12;
    ulong num13 = (num12 >> 32 /*0x20*/) + num10 * num3;
    zz[zzOff + 2] = (uint) num13;
    ulong num14 = (num13 >> 32 /*0x20*/) + num10 * num4;
    zz[zzOff + 3] = (uint) num14;
    ulong num15 = (num14 >> 32 /*0x20*/) + num10 * num5;
    zz[zzOff + 4] = (uint) num15;
    ulong num16 = (num15 >> 32 /*0x20*/) + num10 * num6;
    zz[zzOff + 5] = (uint) num16;
    ulong num17 = (num16 >> 32 /*0x20*/) + num10 * num7;
    zz[zzOff + 6] = (uint) num17;
    ulong num18 = (num17 >> 32 /*0x20*/) + num10 * num8;
    zz[zzOff + 7] = (uint) num18;
    ulong num19 = num18 >> 32 /*0x20*/;
    zz[zzOff + 8] = (uint) num19;
    for (int index = 1; index < 8; ++index)
    {
      ++zzOff;
      ulong num20 = 0;
      ulong num21 = (ulong) x[xOff + index];
      ulong num22 = num20 + (num21 * num1 + (ulong) zz[zzOff]);
      zz[zzOff] = (uint) num22;
      ulong num23 = (num22 >> 32 /*0x20*/) + (num21 * num2 + (ulong) zz[zzOff + 1]);
      zz[zzOff + 1] = (uint) num23;
      ulong num24 = (num23 >> 32 /*0x20*/) + (num21 * num3 + (ulong) zz[zzOff + 2]);
      zz[zzOff + 2] = (uint) num24;
      ulong num25 = (num24 >> 32 /*0x20*/) + (num21 * num4 + (ulong) zz[zzOff + 3]);
      zz[zzOff + 3] = (uint) num25;
      ulong num26 = (num25 >> 32 /*0x20*/) + (num21 * num5 + (ulong) zz[zzOff + 4]);
      zz[zzOff + 4] = (uint) num26;
      ulong num27 = (num26 >> 32 /*0x20*/) + (num21 * num6 + (ulong) zz[zzOff + 5]);
      zz[zzOff + 5] = (uint) num27;
      ulong num28 = (num27 >> 32 /*0x20*/) + (num21 * num7 + (ulong) zz[zzOff + 6]);
      zz[zzOff + 6] = (uint) num28;
      ulong num29 = (num28 >> 32 /*0x20*/) + (num21 * num8 + (ulong) zz[zzOff + 7]);
      zz[zzOff + 7] = (uint) num29;
      ulong num30 = num29 >> 32 /*0x20*/;
      zz[zzOff + 8] = (uint) num30;
    }
  }

  public static uint MulAddTo(uint[] x, uint[] y, uint[] zz)
  {
    ulong num1 = (ulong) y[0];
    ulong num2 = (ulong) y[1];
    ulong num3 = (ulong) y[2];
    ulong num4 = (ulong) y[3];
    ulong num5 = (ulong) y[4];
    ulong num6 = (ulong) y[5];
    ulong num7 = (ulong) y[6];
    ulong num8 = (ulong) y[7];
    ulong num9 = 0;
    for (int index = 0; index < 8; ++index)
    {
      ulong num10 = 0;
      ulong num11 = (ulong) x[index];
      ulong num12 = num10 + (num11 * num1 + (ulong) zz[index]);
      zz[index] = (uint) num12;
      ulong num13 = (num12 >> 32 /*0x20*/) + (num11 * num2 + (ulong) zz[index + 1]);
      zz[index + 1] = (uint) num13;
      ulong num14 = (num13 >> 32 /*0x20*/) + (num11 * num3 + (ulong) zz[index + 2]);
      zz[index + 2] = (uint) num14;
      ulong num15 = (num14 >> 32 /*0x20*/) + (num11 * num4 + (ulong) zz[index + 3]);
      zz[index + 3] = (uint) num15;
      ulong num16 = (num15 >> 32 /*0x20*/) + (num11 * num5 + (ulong) zz[index + 4]);
      zz[index + 4] = (uint) num16;
      ulong num17 = (num16 >> 32 /*0x20*/) + (num11 * num6 + (ulong) zz[index + 5]);
      zz[index + 5] = (uint) num17;
      ulong num18 = (num17 >> 32 /*0x20*/) + (num11 * num7 + (ulong) zz[index + 6]);
      zz[index + 6] = (uint) num18;
      ulong num19 = (num18 >> 32 /*0x20*/) + (num11 * num8 + (ulong) zz[index + 7]);
      zz[index + 7] = (uint) num19;
      ulong num20 = (num19 >> 32 /*0x20*/) + (num9 + (ulong) zz[index + 8]);
      zz[index + 8] = (uint) num20;
      num9 = num20 >> 32 /*0x20*/;
    }
    return (uint) num9;
  }

  public static uint MulAddTo(uint[] x, int xOff, uint[] y, int yOff, uint[] zz, int zzOff)
  {
    ulong num1 = (ulong) y[yOff];
    ulong num2 = (ulong) y[yOff + 1];
    ulong num3 = (ulong) y[yOff + 2];
    ulong num4 = (ulong) y[yOff + 3];
    ulong num5 = (ulong) y[yOff + 4];
    ulong num6 = (ulong) y[yOff + 5];
    ulong num7 = (ulong) y[yOff + 6];
    ulong num8 = (ulong) y[yOff + 7];
    ulong num9 = 0;
    for (int index = 0; index < 8; ++index)
    {
      ulong num10 = 0;
      ulong num11 = (ulong) x[xOff + index];
      ulong num12 = num10 + (num11 * num1 + (ulong) zz[zzOff]);
      zz[zzOff] = (uint) num12;
      ulong num13 = (num12 >> 32 /*0x20*/) + (num11 * num2 + (ulong) zz[zzOff + 1]);
      zz[zzOff + 1] = (uint) num13;
      ulong num14 = (num13 >> 32 /*0x20*/) + (num11 * num3 + (ulong) zz[zzOff + 2]);
      zz[zzOff + 2] = (uint) num14;
      ulong num15 = (num14 >> 32 /*0x20*/) + (num11 * num4 + (ulong) zz[zzOff + 3]);
      zz[zzOff + 3] = (uint) num15;
      ulong num16 = (num15 >> 32 /*0x20*/) + (num11 * num5 + (ulong) zz[zzOff + 4]);
      zz[zzOff + 4] = (uint) num16;
      ulong num17 = (num16 >> 32 /*0x20*/) + (num11 * num6 + (ulong) zz[zzOff + 5]);
      zz[zzOff + 5] = (uint) num17;
      ulong num18 = (num17 >> 32 /*0x20*/) + (num11 * num7 + (ulong) zz[zzOff + 6]);
      zz[zzOff + 6] = (uint) num18;
      ulong num19 = (num18 >> 32 /*0x20*/) + (num11 * num8 + (ulong) zz[zzOff + 7]);
      zz[zzOff + 7] = (uint) num19;
      ulong num20 = (num19 >> 32 /*0x20*/) + (num9 + (ulong) zz[zzOff + 8]);
      zz[zzOff + 8] = (uint) num20;
      num9 = num20 >> 32 /*0x20*/;
      ++zzOff;
    }
    return (uint) num9;
  }

  public static ulong Mul33Add(
    uint w,
    uint[] x,
    int xOff,
    uint[] y,
    int yOff,
    uint[] z,
    int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) w;
    ulong num3 = (ulong) x[xOff];
    ulong num4 = num1 + (num2 * num3 + (ulong) y[yOff]);
    z[zOff] = (uint) num4;
    ulong num5 = num4 >> 32 /*0x20*/;
    ulong num6 = (ulong) x[xOff + 1];
    ulong num7 = num5 + (num2 * num6 + num3 + (ulong) y[yOff + 1]);
    z[zOff + 1] = (uint) num7;
    ulong num8 = num7 >> 32 /*0x20*/;
    ulong num9 = (ulong) x[xOff + 2];
    ulong num10 = num8 + (num2 * num9 + num6 + (ulong) y[yOff + 2]);
    z[zOff + 2] = (uint) num10;
    ulong num11 = num10 >> 32 /*0x20*/;
    ulong num12 = (ulong) x[xOff + 3];
    ulong num13 = num11 + (num2 * num12 + num9 + (ulong) y[yOff + 3]);
    z[zOff + 3] = (uint) num13;
    ulong num14 = num13 >> 32 /*0x20*/;
    ulong num15 = (ulong) x[xOff + 4];
    ulong num16 = num14 + (num2 * num15 + num12 + (ulong) y[yOff + 4]);
    z[zOff + 4] = (uint) num16;
    ulong num17 = num16 >> 32 /*0x20*/;
    ulong num18 = (ulong) x[xOff + 5];
    ulong num19 = num17 + (num2 * num18 + num15 + (ulong) y[yOff + 5]);
    z[zOff + 5] = (uint) num19;
    ulong num20 = num19 >> 32 /*0x20*/;
    ulong num21 = (ulong) x[xOff + 6];
    ulong num22 = num20 + (num2 * num21 + num18 + (ulong) y[yOff + 6]);
    z[zOff + 6] = (uint) num22;
    ulong num23 = num22 >> 32 /*0x20*/;
    ulong num24 = (ulong) x[xOff + 7];
    ulong num25 = num23 + (num2 * num24 + num21 + (ulong) y[yOff + 7]);
    z[zOff + 7] = (uint) num25;
    return (num25 >> 32 /*0x20*/) + num24;
  }

  public static uint MulByWord(uint x, uint[] z)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    ulong num3 = num1 + num2 * (ulong) z[0];
    z[0] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + num2 * (ulong) z[1];
    z[1] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + num2 * (ulong) z[2];
    z[2] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + num2 * (ulong) z[3];
    z[3] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + num2 * (ulong) z[4];
    z[4] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + num2 * (ulong) z[5];
    z[5] = (uint) num8;
    ulong num9 = (num8 >> 32 /*0x20*/) + num2 * (ulong) z[6];
    z[6] = (uint) num9;
    ulong num10 = (num9 >> 32 /*0x20*/) + num2 * (ulong) z[7];
    z[7] = (uint) num10;
    return (uint) (num10 >> 32 /*0x20*/);
  }

  public static uint MulByWordAddTo(uint x, uint[] y, uint[] z)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    ulong num3 = num1 + (num2 * (ulong) z[0] + (ulong) y[0]);
    z[0] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + (num2 * (ulong) z[1] + (ulong) y[1]);
    z[1] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + (num2 * (ulong) z[2] + (ulong) y[2]);
    z[2] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + (num2 * (ulong) z[3] + (ulong) y[3]);
    z[3] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + (num2 * (ulong) z[4] + (ulong) y[4]);
    z[4] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + (num2 * (ulong) z[5] + (ulong) y[5]);
    z[5] = (uint) num8;
    ulong num9 = (num8 >> 32 /*0x20*/) + (num2 * (ulong) z[6] + (ulong) y[6]);
    z[6] = (uint) num9;
    ulong num10 = (num9 >> 32 /*0x20*/) + (num2 * (ulong) z[7] + (ulong) y[7]);
    z[7] = (uint) num10;
    return (uint) (num10 >> 32 /*0x20*/);
  }

  public static uint MulWordAddTo(uint x, uint[] y, int yOff, uint[] z, int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    ulong num3 = num1 + (num2 * (ulong) y[yOff] + (ulong) z[zOff]);
    z[zOff] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 1] + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 2] + (ulong) z[zOff + 2]);
    z[zOff + 2] = (uint) num5;
    ulong num6 = (num5 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 3] + (ulong) z[zOff + 3]);
    z[zOff + 3] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 4] + (ulong) z[zOff + 4]);
    z[zOff + 4] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 5] + (ulong) z[zOff + 5]);
    z[zOff + 5] = (uint) num8;
    ulong num9 = (num8 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 6] + (ulong) z[zOff + 6]);
    z[zOff + 6] = (uint) num9;
    ulong num10 = (num9 >> 32 /*0x20*/) + (num2 * (ulong) y[yOff + 7] + (ulong) z[zOff + 7]);
    z[zOff + 7] = (uint) num10;
    return (uint) (num10 >> 32 /*0x20*/);
  }

  public static uint Mul33DWordAdd(uint x, ulong y, uint[] z, int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    ulong num3 = y & (ulong) uint.MaxValue;
    ulong num4 = num1 + (num2 * num3 + (ulong) z[zOff]);
    z[zOff] = (uint) num4;
    ulong num5 = num4 >> 32 /*0x20*/;
    ulong num6 = y >> 32 /*0x20*/;
    ulong num7 = num5 + (num2 * num6 + num3 + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + (num6 + (ulong) z[zOff + 2]);
    z[zOff + 2] = (uint) num8;
    ulong num9 = (num8 >> 32 /*0x20*/) + (ulong) z[zOff + 3];
    z[zOff + 3] = (uint) num9;
    return num9 >> 32 /*0x20*/ != 0UL ? Nat.IncAt(8, z, zOff, 4) : 0U;
  }

  public static uint Mul33WordAdd(uint x, uint y, uint[] z, int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) y;
    ulong num3 = num1 + (num2 * (ulong) x + (ulong) z[zOff]);
    z[zOff] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + (num2 + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + (ulong) z[zOff + 2];
    z[zOff + 2] = (uint) num5;
    return num5 >> 32 /*0x20*/ != 0UL ? Nat.IncAt(8, z, zOff, 3) : 0U;
  }

  public static uint MulWordDwordAdd(uint x, ulong y, uint[] z, int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    ulong num3 = num1 + (num2 * y + (ulong) z[zOff]);
    z[zOff] = (uint) num3;
    ulong num4 = (num3 >> 32 /*0x20*/) + (num2 * (y >> 32 /*0x20*/) + (ulong) z[zOff + 1]);
    z[zOff + 1] = (uint) num4;
    ulong num5 = (num4 >> 32 /*0x20*/) + (ulong) z[zOff + 2];
    z[zOff + 2] = (uint) num5;
    return num5 >> 32 /*0x20*/ != 0UL ? Nat.IncAt(8, z, zOff, 3) : 0U;
  }

  public static uint MulWord(uint x, uint[] y, uint[] z, int zOff)
  {
    ulong num1 = 0;
    ulong num2 = (ulong) x;
    int index = 0;
    do
    {
      ulong num3 = num1 + num2 * (ulong) y[index];
      z[zOff + index] = (uint) num3;
      num1 = num3 >> 32 /*0x20*/;
    }
    while (++index < 8);
    return (uint) num1;
  }

  public static void Square(uint[] x, uint[] zz)
  {
    ulong num1 = (ulong) x[0];
    uint num2 = 0;
    int num3 = 7;
    int num4 = 16 /*0x10*/;
    do
    {
      long num5 = (long) x[num3--];
      ulong num6 = (ulong) (num5 * num5);
      int num7;
      zz[num7 = num4 - 1] = num2 << 31 /*0x1F*/ | (uint) (num6 >> 33);
      zz[num4 = num7 - 1] = (uint) (num6 >> 1);
      num2 = (uint) num6;
    }
    while (num3 > 0);
    ulong num8 = num1 * num1;
    ulong num9 = (ulong) (num2 << 31 /*0x1F*/) | num8 >> 33;
    zz[0] = (uint) num8;
    uint num10 = (uint) (num8 >> 32 /*0x20*/) & 1U;
    ulong num11 = (ulong) x[1];
    ulong num12 = (ulong) zz[2];
    ulong num13 = num9 + num11 * num1;
    uint num14 = (uint) num13;
    zz[1] = num14 << 1 | num10;
    uint num15 = num14 >> 31 /*0x1F*/;
    ulong num16 = num12 + (num13 >> 32 /*0x20*/);
    ulong num17 = (ulong) x[2];
    ulong num18 = (ulong) zz[3];
    ulong num19 = (ulong) zz[4];
    ulong num20 = num16 + num17 * num1;
    uint num21 = (uint) num20;
    zz[2] = num21 << 1 | num15;
    uint num22 = num21 >> 31 /*0x1F*/;
    ulong num23 = num18 + ((num20 >> 32 /*0x20*/) + num17 * num11);
    ulong num24 = num19 + (num23 >> 32 /*0x20*/);
    ulong num25 = num23 & (ulong) uint.MaxValue;
    ulong num26 = (ulong) x[3];
    ulong num27 = (ulong) zz[5];
    ulong num28 = (ulong) zz[6];
    ulong num29 = num25 + num26 * num1;
    uint num30 = (uint) num29;
    zz[3] = num30 << 1 | num22;
    uint num31 = num30 >> 31 /*0x1F*/;
    ulong num32 = num24 + ((num29 >> 32 /*0x20*/) + num26 * num11);
    ulong num33 = num27 + ((num32 >> 32 /*0x20*/) + num26 * num17);
    ulong num34 = num32 & (ulong) uint.MaxValue;
    ulong num35 = num28 + (num33 >> 32 /*0x20*/);
    ulong num36 = num33 & (ulong) uint.MaxValue;
    ulong num37 = (ulong) x[4];
    ulong num38 = (ulong) zz[7];
    ulong num39 = (ulong) zz[8];
    ulong num40 = num34 + num37 * num1;
    uint num41 = (uint) num40;
    zz[4] = num41 << 1 | num31;
    uint num42 = num41 >> 31 /*0x1F*/;
    ulong num43 = num36 + ((num40 >> 32 /*0x20*/) + num37 * num11);
    ulong num44 = num35 + ((num43 >> 32 /*0x20*/) + num37 * num17);
    ulong num45 = num43 & (ulong) uint.MaxValue;
    ulong num46 = num38 + ((num44 >> 32 /*0x20*/) + num37 * num26);
    ulong num47 = num44 & (ulong) uint.MaxValue;
    ulong num48 = num39 + (num46 >> 32 /*0x20*/);
    ulong num49 = num46 & (ulong) uint.MaxValue;
    ulong num50 = (ulong) x[5];
    ulong num51 = (ulong) zz[9];
    ulong num52 = (ulong) zz[10];
    ulong num53 = num45 + num50 * num1;
    uint num54 = (uint) num53;
    zz[5] = num54 << 1 | num42;
    uint num55 = num54 >> 31 /*0x1F*/;
    ulong num56 = num47 + ((num53 >> 32 /*0x20*/) + num50 * num11);
    ulong num57 = num49 + ((num56 >> 32 /*0x20*/) + num50 * num17);
    ulong num58 = num56 & (ulong) uint.MaxValue;
    ulong num59 = num48 + ((num57 >> 32 /*0x20*/) + num50 * num26);
    ulong num60 = num57 & (ulong) uint.MaxValue;
    ulong num61 = num51 + ((num59 >> 32 /*0x20*/) + num50 * num37);
    ulong num62 = num59 & (ulong) uint.MaxValue;
    ulong num63 = num52 + (num61 >> 32 /*0x20*/);
    ulong num64 = num61 & (ulong) uint.MaxValue;
    ulong num65 = (ulong) x[6];
    ulong num66 = (ulong) zz[11];
    ulong num67 = (ulong) zz[12];
    ulong num68 = num58 + num65 * num1;
    uint num69 = (uint) num68;
    zz[6] = num69 << 1 | num55;
    uint num70 = num69 >> 31 /*0x1F*/;
    ulong num71 = num60 + ((num68 >> 32 /*0x20*/) + num65 * num11);
    ulong num72 = num62 + ((num71 >> 32 /*0x20*/) + num65 * num17);
    ulong num73 = num71 & (ulong) uint.MaxValue;
    ulong num74 = num64 + ((num72 >> 32 /*0x20*/) + num65 * num26);
    ulong num75 = num72 & (ulong) uint.MaxValue;
    ulong num76 = num63 + ((num74 >> 32 /*0x20*/) + num65 * num37);
    ulong num77 = num74 & (ulong) uint.MaxValue;
    ulong num78 = num66 + ((num76 >> 32 /*0x20*/) + num65 * num50);
    ulong num79 = num76 & (ulong) uint.MaxValue;
    ulong num80 = num67 + (num78 >> 32 /*0x20*/);
    ulong num81 = num78 & (ulong) uint.MaxValue;
    ulong num82 = (ulong) x[7];
    ulong num83 = (ulong) zz[13];
    ulong num84 = (ulong) zz[14];
    ulong num85 = num73 + num82 * num1;
    uint num86 = (uint) num85;
    zz[7] = num86 << 1 | num70;
    uint num87 = num86 >> 31 /*0x1F*/;
    ulong num88 = num75 + ((num85 >> 32 /*0x20*/) + num82 * num11);
    ulong num89 = num77 + ((num88 >> 32 /*0x20*/) + num82 * num17);
    ulong num90 = num79 + ((num89 >> 32 /*0x20*/) + num82 * num26);
    ulong num91 = num81 + ((num90 >> 32 /*0x20*/) + num82 * num37);
    ulong num92 = num80 + ((num91 >> 32 /*0x20*/) + num82 * num50);
    ulong num93 = num83 + ((num92 >> 32 /*0x20*/) + num82 * num65);
    ulong num94 = num84 + (num93 >> 32 /*0x20*/);
    uint num95 = (uint) num88;
    zz[8] = num95 << 1 | num87;
    uint num96 = num95 >> 31 /*0x1F*/;
    uint num97 = (uint) num89;
    zz[9] = num97 << 1 | num96;
    uint num98 = num97 >> 31 /*0x1F*/;
    uint num99 = (uint) num90;
    zz[10] = num99 << 1 | num98;
    uint num100 = num99 >> 31 /*0x1F*/;
    uint num101 = (uint) num91;
    zz[11] = num101 << 1 | num100;
    uint num102 = num101 >> 31 /*0x1F*/;
    uint num103 = (uint) num92;
    zz[12] = num103 << 1 | num102;
    uint num104 = num103 >> 31 /*0x1F*/;
    uint num105 = (uint) num93;
    zz[13] = num105 << 1 | num104;
    uint num106 = num105 >> 31 /*0x1F*/;
    uint num107 = (uint) num94;
    zz[14] = num107 << 1 | num106;
    uint num108 = num107 >> 31 /*0x1F*/;
    uint num109 = zz[15] + (uint) (num94 >> 32 /*0x20*/);
    zz[15] = num109 << 1 | num108;
  }

  public static void Square(uint[] x, int xOff, uint[] zz, int zzOff)
  {
    ulong num1 = (ulong) x[xOff];
    uint num2 = 0;
    int num3 = 7;
    int num4 = 16 /*0x10*/;
    do
    {
      long num5 = (long) x[xOff + num3--];
      ulong num6 = (ulong) (num5 * num5);
      int num7;
      zz[zzOff + (num7 = num4 - 1)] = num2 << 31 /*0x1F*/ | (uint) (num6 >> 33);
      zz[zzOff + (num4 = num7 - 1)] = (uint) (num6 >> 1);
      num2 = (uint) num6;
    }
    while (num3 > 0);
    ulong num8 = num1 * num1;
    ulong num9 = (ulong) (num2 << 31 /*0x1F*/) | num8 >> 33;
    zz[zzOff] = (uint) num8;
    uint num10 = (uint) (num8 >> 32 /*0x20*/) & 1U;
    ulong num11 = (ulong) x[xOff + 1];
    ulong num12 = (ulong) zz[zzOff + 2];
    ulong num13 = num9 + num11 * num1;
    uint num14 = (uint) num13;
    zz[zzOff + 1] = num14 << 1 | num10;
    uint num15 = num14 >> 31 /*0x1F*/;
    ulong num16 = num12 + (num13 >> 32 /*0x20*/);
    ulong num17 = (ulong) x[xOff + 2];
    ulong num18 = (ulong) zz[zzOff + 3];
    ulong num19 = (ulong) zz[zzOff + 4];
    ulong num20 = num16 + num17 * num1;
    uint num21 = (uint) num20;
    zz[zzOff + 2] = num21 << 1 | num15;
    uint num22 = num21 >> 31 /*0x1F*/;
    ulong num23 = num18 + ((num20 >> 32 /*0x20*/) + num17 * num11);
    ulong num24 = num19 + (num23 >> 32 /*0x20*/);
    ulong num25 = num23 & (ulong) uint.MaxValue;
    ulong num26 = (ulong) x[xOff + 3];
    ulong num27 = (ulong) zz[zzOff + 5];
    ulong num28 = (ulong) zz[zzOff + 6];
    ulong num29 = num25 + num26 * num1;
    uint num30 = (uint) num29;
    zz[zzOff + 3] = num30 << 1 | num22;
    uint num31 = num30 >> 31 /*0x1F*/;
    ulong num32 = num24 + ((num29 >> 32 /*0x20*/) + num26 * num11);
    ulong num33 = num27 + ((num32 >> 32 /*0x20*/) + num26 * num17);
    ulong num34 = num32 & (ulong) uint.MaxValue;
    ulong num35 = num28 + (num33 >> 32 /*0x20*/);
    ulong num36 = num33 & (ulong) uint.MaxValue;
    ulong num37 = (ulong) x[xOff + 4];
    ulong num38 = (ulong) zz[zzOff + 7];
    ulong num39 = (ulong) zz[zzOff + 8];
    ulong num40 = num34 + num37 * num1;
    uint num41 = (uint) num40;
    zz[zzOff + 4] = num41 << 1 | num31;
    uint num42 = num41 >> 31 /*0x1F*/;
    ulong num43 = num36 + ((num40 >> 32 /*0x20*/) + num37 * num11);
    ulong num44 = num35 + ((num43 >> 32 /*0x20*/) + num37 * num17);
    ulong num45 = num43 & (ulong) uint.MaxValue;
    ulong num46 = num38 + ((num44 >> 32 /*0x20*/) + num37 * num26);
    ulong num47 = num44 & (ulong) uint.MaxValue;
    ulong num48 = num39 + (num46 >> 32 /*0x20*/);
    ulong num49 = num46 & (ulong) uint.MaxValue;
    ulong num50 = (ulong) x[xOff + 5];
    ulong num51 = (ulong) zz[zzOff + 9];
    ulong num52 = (ulong) zz[zzOff + 10];
    ulong num53 = num45 + num50 * num1;
    uint num54 = (uint) num53;
    zz[zzOff + 5] = num54 << 1 | num42;
    uint num55 = num54 >> 31 /*0x1F*/;
    ulong num56 = num47 + ((num53 >> 32 /*0x20*/) + num50 * num11);
    ulong num57 = num49 + ((num56 >> 32 /*0x20*/) + num50 * num17);
    ulong num58 = num56 & (ulong) uint.MaxValue;
    ulong num59 = num48 + ((num57 >> 32 /*0x20*/) + num50 * num26);
    ulong num60 = num57 & (ulong) uint.MaxValue;
    ulong num61 = num51 + ((num59 >> 32 /*0x20*/) + num50 * num37);
    ulong num62 = num59 & (ulong) uint.MaxValue;
    ulong num63 = num52 + (num61 >> 32 /*0x20*/);
    ulong num64 = num61 & (ulong) uint.MaxValue;
    ulong num65 = (ulong) x[xOff + 6];
    ulong num66 = (ulong) zz[zzOff + 11];
    ulong num67 = (ulong) zz[zzOff + 12];
    ulong num68 = num58 + num65 * num1;
    uint num69 = (uint) num68;
    zz[zzOff + 6] = num69 << 1 | num55;
    uint num70 = num69 >> 31 /*0x1F*/;
    ulong num71 = num60 + ((num68 >> 32 /*0x20*/) + num65 * num11);
    ulong num72 = num62 + ((num71 >> 32 /*0x20*/) + num65 * num17);
    ulong num73 = num71 & (ulong) uint.MaxValue;
    ulong num74 = num64 + ((num72 >> 32 /*0x20*/) + num65 * num26);
    ulong num75 = num72 & (ulong) uint.MaxValue;
    ulong num76 = num63 + ((num74 >> 32 /*0x20*/) + num65 * num37);
    ulong num77 = num74 & (ulong) uint.MaxValue;
    ulong num78 = num66 + ((num76 >> 32 /*0x20*/) + num65 * num50);
    ulong num79 = num76 & (ulong) uint.MaxValue;
    ulong num80 = num67 + (num78 >> 32 /*0x20*/);
    ulong num81 = num78 & (ulong) uint.MaxValue;
    ulong num82 = (ulong) x[xOff + 7];
    ulong num83 = (ulong) zz[zzOff + 13];
    ulong num84 = (ulong) zz[zzOff + 14];
    ulong num85 = num73 + num82 * num1;
    uint num86 = (uint) num85;
    zz[zzOff + 7] = num86 << 1 | num70;
    uint num87 = num86 >> 31 /*0x1F*/;
    ulong num88 = num75 + ((num85 >> 32 /*0x20*/) + num82 * num11);
    ulong num89 = num77 + ((num88 >> 32 /*0x20*/) + num82 * num17);
    ulong num90 = num79 + ((num89 >> 32 /*0x20*/) + num82 * num26);
    ulong num91 = num81 + ((num90 >> 32 /*0x20*/) + num82 * num37);
    ulong num92 = num80 + ((num91 >> 32 /*0x20*/) + num82 * num50);
    ulong num93 = num83 + ((num92 >> 32 /*0x20*/) + num82 * num65);
    ulong num94 = num84 + (num93 >> 32 /*0x20*/);
    uint num95 = (uint) num88;
    zz[zzOff + 8] = num95 << 1 | num87;
    uint num96 = num95 >> 31 /*0x1F*/;
    uint num97 = (uint) num89;
    zz[zzOff + 9] = num97 << 1 | num96;
    uint num98 = num97 >> 31 /*0x1F*/;
    uint num99 = (uint) num90;
    zz[zzOff + 10] = num99 << 1 | num98;
    uint num100 = num99 >> 31 /*0x1F*/;
    uint num101 = (uint) num91;
    zz[zzOff + 11] = num101 << 1 | num100;
    uint num102 = num101 >> 31 /*0x1F*/;
    uint num103 = (uint) num92;
    zz[zzOff + 12] = num103 << 1 | num102;
    uint num104 = num103 >> 31 /*0x1F*/;
    uint num105 = (uint) num93;
    zz[zzOff + 13] = num105 << 1 | num104;
    uint num106 = num105 >> 31 /*0x1F*/;
    uint num107 = (uint) num94;
    zz[zzOff + 14] = num107 << 1 | num106;
    uint num108 = num107 >> 31 /*0x1F*/;
    uint num109 = zz[zzOff + 15] + (uint) (num94 >> 32 /*0x20*/);
    zz[zzOff + 15] = num109 << 1 | num108;
  }

  public static int Sub(uint[] x, uint[] y, uint[] z)
  {
    long num1 = 0L + ((long) x[0] - (long) y[0]);
    z[0] = (uint) num1;
    long num2 = (num1 >> 32 /*0x20*/) + ((long) x[1] - (long) y[1]);
    z[1] = (uint) num2;
    long num3 = (num2 >> 32 /*0x20*/) + ((long) x[2] - (long) y[2]);
    z[2] = (uint) num3;
    long num4 = (num3 >> 32 /*0x20*/) + ((long) x[3] - (long) y[3]);
    z[3] = (uint) num4;
    long num5 = (num4 >> 32 /*0x20*/) + ((long) x[4] - (long) y[4]);
    z[4] = (uint) num5;
    long num6 = (num5 >> 32 /*0x20*/) + ((long) x[5] - (long) y[5]);
    z[5] = (uint) num6;
    long num7 = (num6 >> 32 /*0x20*/) + ((long) x[6] - (long) y[6]);
    z[6] = (uint) num7;
    long num8 = (num7 >> 32 /*0x20*/) + ((long) x[7] - (long) y[7]);
    z[7] = (uint) num8;
    return (int) (num8 >> 32 /*0x20*/);
  }

  public static int Sub(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
  {
    long num1 = 0L + ((long) x[xOff] - (long) y[yOff]);
    z[zOff] = (uint) num1;
    long num2 = (num1 >> 32 /*0x20*/) + ((long) x[xOff + 1] - (long) y[yOff + 1]);
    z[zOff + 1] = (uint) num2;
    long num3 = (num2 >> 32 /*0x20*/) + ((long) x[xOff + 2] - (long) y[yOff + 2]);
    z[zOff + 2] = (uint) num3;
    long num4 = (num3 >> 32 /*0x20*/) + ((long) x[xOff + 3] - (long) y[yOff + 3]);
    z[zOff + 3] = (uint) num4;
    long num5 = (num4 >> 32 /*0x20*/) + ((long) x[xOff + 4] - (long) y[yOff + 4]);
    z[zOff + 4] = (uint) num5;
    long num6 = (num5 >> 32 /*0x20*/) + ((long) x[xOff + 5] - (long) y[yOff + 5]);
    z[zOff + 5] = (uint) num6;
    long num7 = (num6 >> 32 /*0x20*/) + ((long) x[xOff + 6] - (long) y[yOff + 6]);
    z[zOff + 6] = (uint) num7;
    long num8 = (num7 >> 32 /*0x20*/) + ((long) x[xOff + 7] - (long) y[yOff + 7]);
    z[zOff + 7] = (uint) num8;
    return (int) (num8 >> 32 /*0x20*/);
  }

  public static int SubBothFrom(uint[] x, uint[] y, uint[] z)
  {
    long num1 = 0L + ((long) z[0] - (long) x[0] - (long) y[0]);
    z[0] = (uint) num1;
    long num2 = (num1 >> 32 /*0x20*/) + ((long) z[1] - (long) x[1] - (long) y[1]);
    z[1] = (uint) num2;
    long num3 = (num2 >> 32 /*0x20*/) + ((long) z[2] - (long) x[2] - (long) y[2]);
    z[2] = (uint) num3;
    long num4 = (num3 >> 32 /*0x20*/) + ((long) z[3] - (long) x[3] - (long) y[3]);
    z[3] = (uint) num4;
    long num5 = (num4 >> 32 /*0x20*/) + ((long) z[4] - (long) x[4] - (long) y[4]);
    z[4] = (uint) num5;
    long num6 = (num5 >> 32 /*0x20*/) + ((long) z[5] - (long) x[5] - (long) y[5]);
    z[5] = (uint) num6;
    long num7 = (num6 >> 32 /*0x20*/) + ((long) z[6] - (long) x[6] - (long) y[6]);
    z[6] = (uint) num7;
    long num8 = (num7 >> 32 /*0x20*/) + ((long) z[7] - (long) x[7] - (long) y[7]);
    z[7] = (uint) num8;
    return (int) (num8 >> 32 /*0x20*/);
  }

  public static int SubFrom(uint[] x, uint[] z)
  {
    long num1 = 0L + ((long) z[0] - (long) x[0]);
    z[0] = (uint) num1;
    long num2 = (num1 >> 32 /*0x20*/) + ((long) z[1] - (long) x[1]);
    z[1] = (uint) num2;
    long num3 = (num2 >> 32 /*0x20*/) + ((long) z[2] - (long) x[2]);
    z[2] = (uint) num3;
    long num4 = (num3 >> 32 /*0x20*/) + ((long) z[3] - (long) x[3]);
    z[3] = (uint) num4;
    long num5 = (num4 >> 32 /*0x20*/) + ((long) z[4] - (long) x[4]);
    z[4] = (uint) num5;
    long num6 = (num5 >> 32 /*0x20*/) + ((long) z[5] - (long) x[5]);
    z[5] = (uint) num6;
    long num7 = (num6 >> 32 /*0x20*/) + ((long) z[6] - (long) x[6]);
    z[6] = (uint) num7;
    long num8 = (num7 >> 32 /*0x20*/) + ((long) z[7] - (long) x[7]);
    z[7] = (uint) num8;
    return (int) (num8 >> 32 /*0x20*/);
  }

  public static int SubFrom(uint[] x, int xOff, uint[] z, int zOff)
  {
    long num1 = 0L + ((long) z[zOff] - (long) x[xOff]);
    z[zOff] = (uint) num1;
    long num2 = (num1 >> 32 /*0x20*/) + ((long) z[zOff + 1] - (long) x[xOff + 1]);
    z[zOff + 1] = (uint) num2;
    long num3 = (num2 >> 32 /*0x20*/) + ((long) z[zOff + 2] - (long) x[xOff + 2]);
    z[zOff + 2] = (uint) num3;
    long num4 = (num3 >> 32 /*0x20*/) + ((long) z[zOff + 3] - (long) x[xOff + 3]);
    z[zOff + 3] = (uint) num4;
    long num5 = (num4 >> 32 /*0x20*/) + ((long) z[zOff + 4] - (long) x[xOff + 4]);
    z[zOff + 4] = (uint) num5;
    long num6 = (num5 >> 32 /*0x20*/) + ((long) z[zOff + 5] - (long) x[xOff + 5]);
    z[zOff + 5] = (uint) num6;
    long num7 = (num6 >> 32 /*0x20*/) + ((long) z[zOff + 6] - (long) x[xOff + 6]);
    z[zOff + 6] = (uint) num7;
    long num8 = (num7 >> 32 /*0x20*/) + ((long) z[zOff + 7] - (long) x[xOff + 7]);
    z[zOff + 7] = (uint) num8;
    return (int) (num8 >> 32 /*0x20*/);
  }

  public static BigInteger ToBigInteger(uint[] x)
  {
    byte[] numArray = new byte[32 /*0x20*/];
    for (int index = 0; index < 8; ++index)
    {
      uint n = x[index];
      if (n != 0U)
        Pack.UInt32_To_BE(n, numArray, 7 - index << 2);
    }
    return new BigInteger(1, numArray);
  }

  public static BigInteger ToBigInteger64(ulong[] x)
  {
    byte[] numArray = new byte[32 /*0x20*/];
    for (int index = 0; index < 4; ++index)
    {
      ulong n = x[index];
      if (n != 0UL)
        Pack.UInt64_To_BE(n, numArray, 3 - index << 3);
    }
    return new BigInteger(1, numArray);
  }

  public static void Zero(uint[] z)
  {
    z[0] = 0U;
    z[1] = 0U;
    z[2] = 0U;
    z[3] = 0U;
    z[4] = 0U;
    z[5] = 0U;
    z[6] = 0U;
    z[7] = 0U;
  }
}
