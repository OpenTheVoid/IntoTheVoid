// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Custom.Sec.SecT113Field
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.Raw;
using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT113Field
{
  private const ulong M49 = 562949953421311 /*0x01FFFFFFFFFFFF*/;
  private const ulong M57 = 144115188075855871 /*0x01FFFFFFFFFFFFFF*/;

  public static void Add(ulong[] x, ulong[] y, ulong[] z)
  {
    z[0] = x[0] ^ y[0];
    z[1] = x[1] ^ y[1];
  }

  public static void AddExt(ulong[] xx, ulong[] yy, ulong[] zz)
  {
    zz[0] = xx[0] ^ yy[0];
    zz[1] = xx[1] ^ yy[1];
    zz[2] = xx[2] ^ yy[2];
    zz[3] = xx[3] ^ yy[3];
  }

  public static void AddOne(ulong[] x, ulong[] z)
  {
    z[0] = x[0] ^ 1UL;
    z[1] = x[1];
  }

  public static ulong[] FromBigInteger(BigInteger x)
  {
    ulong[] z = Nat128.FromBigInteger64(x);
    SecT113Field.Reduce15(z, 0);
    return z;
  }

  public static void Invert(ulong[] x, ulong[] z)
  {
    if (Nat128.IsZero64(x))
      throw new InvalidOperationException();
    ulong[] numArray1 = Nat128.Create64();
    ulong[] numArray2 = Nat128.Create64();
    SecT113Field.Square(x, numArray1);
    SecT113Field.Multiply(numArray1, x, numArray1);
    SecT113Field.Square(numArray1, numArray1);
    SecT113Field.Multiply(numArray1, x, numArray1);
    SecT113Field.SquareN(numArray1, 3, numArray2);
    SecT113Field.Multiply(numArray2, numArray1, numArray2);
    SecT113Field.Square(numArray2, numArray2);
    SecT113Field.Multiply(numArray2, x, numArray2);
    SecT113Field.SquareN(numArray2, 7, numArray1);
    SecT113Field.Multiply(numArray1, numArray2, numArray1);
    SecT113Field.SquareN(numArray1, 14, numArray2);
    SecT113Field.Multiply(numArray2, numArray1, numArray2);
    SecT113Field.SquareN(numArray2, 28, numArray1);
    SecT113Field.Multiply(numArray1, numArray2, numArray1);
    SecT113Field.SquareN(numArray1, 56, numArray2);
    SecT113Field.Multiply(numArray2, numArray1, numArray2);
    SecT113Field.Square(numArray2, z);
  }

  public static void Multiply(ulong[] x, ulong[] y, ulong[] z)
  {
    ulong[] ext64 = Nat128.CreateExt64();
    SecT113Field.ImplMultiply(x, y, ext64);
    SecT113Field.Reduce(ext64, z);
  }

  public static void MultiplyAddToExt(ulong[] x, ulong[] y, ulong[] zz)
  {
    ulong[] ext64 = Nat128.CreateExt64();
    SecT113Field.ImplMultiply(x, y, ext64);
    SecT113Field.AddExt(zz, ext64, zz);
  }

  public static void Reduce(ulong[] xx, ulong[] z)
  {
    ulong num1 = xx[0];
    ulong num2 = xx[1];
    ulong num3 = xx[2];
    ulong num4 = xx[3];
    ulong num5 = num2 ^ (ulong) ((long) num4 << 15 ^ (long) num4 << 24);
    ulong num6 = num3 ^ num4 >> 49 ^ num4 >> 40;
    ulong num7 = num1 ^ (ulong) ((long) num6 << 15 ^ (long) num6 << 24);
    ulong num8 = num5 ^ num6 >> 49 ^ num6 >> 40;
    ulong num9 = num8 >> 49;
    z[0] = (ulong) ((long) num7 ^ (long) num9 ^ (long) num9 << 9);
    z[1] = num8 & 562949953421311UL /*0x01FFFFFFFFFFFF*/;
  }

  public static void Reduce15(ulong[] z, int zOff)
  {
    ulong num1 = z[zOff + 1];
    ulong num2 = num1 >> 49;
    z[zOff] ^= num2 ^ num2 << 9;
    z[zOff + 1] = num1 & 562949953421311UL /*0x01FFFFFFFFFFFF*/;
  }

  public static void Sqrt(ulong[] x, ulong[] z)
  {
    long num1 = (long) Interleave.Unshuffle(x[0]);
    ulong num2 = Interleave.Unshuffle(x[1]);
    ulong num3 = (ulong) (num1 & (long) uint.MaxValue | (long) num2 << 32 /*0x20*/);
    ulong num4 = (ulong) (num1 >>> 32 /*0x20*/ | (long) num2 & -4294967296L);
    z[0] = (ulong) ((long) num3 ^ (long) num4 << 57 ^ (long) num4 << 5);
    z[1] = num4 >> 7 ^ num4 >> 59;
  }

  public static void Square(ulong[] x, ulong[] z)
  {
    ulong[] ext64 = Nat128.CreateExt64();
    SecT113Field.ImplSquare(x, ext64);
    SecT113Field.Reduce(ext64, z);
  }

  public static void SquareAddToExt(ulong[] x, ulong[] zz)
  {
    ulong[] ext64 = Nat128.CreateExt64();
    SecT113Field.ImplSquare(x, ext64);
    SecT113Field.AddExt(zz, ext64, zz);
  }

  public static void SquareN(ulong[] x, int n, ulong[] z)
  {
    ulong[] ext64 = Nat128.CreateExt64();
    SecT113Field.ImplSquare(x, ext64);
    SecT113Field.Reduce(ext64, z);
    while (--n > 0)
    {
      SecT113Field.ImplSquare(z, ext64);
      SecT113Field.Reduce(ext64, z);
    }
  }

  public static uint Trace(ulong[] x) => (uint) x[0] & 1U;

  protected static void ImplMultiply(ulong[] x, ulong[] y, ulong[] zz)
  {
    long num1 = (long) x[0];
    ulong x1 = (ulong) ((num1 >>> 57 ^ (long) x[1] << 7) & 144115188075855871L /*0x01FFFFFFFFFFFFFF*/);
    long x2 = num1 & 144115188075855871L /*0x01FFFFFFFFFFFFFF*/;
    ulong num2 = y[0];
    ulong num3 = y[1];
    ulong y1 = (ulong) (((long) (num2 >> 57) ^ (long) num3 << 7) & 144115188075855871L /*0x01FFFFFFFFFFFFFF*/);
    ulong y2 = num2 & 144115188075855871UL /*0x01FFFFFFFFFFFFFF*/;
    ulong[] z = new ulong[6];
    SecT113Field.ImplMulw((ulong) x2, y2, z, 0);
    SecT113Field.ImplMulw(x1, y1, z, 2);
    SecT113Field.ImplMulw((ulong) x2 ^ x1, y2 ^ y1, z, 4);
    ulong num4 = z[1] ^ z[2];
    ulong num5 = z[0];
    ulong num6 = z[3];
    ulong num7 = z[4] ^ num5 ^ num4;
    ulong num8 = z[5] ^ num6 ^ num4;
    zz[0] = num5 ^ num7 << 57;
    zz[1] = num7 >> 7 ^ num8 << 50;
    zz[2] = num8 >> 14 ^ num6 << 43;
    zz[3] = num6 >> 21;
  }

  protected static void ImplMulw(ulong x, ulong y, ulong[] z, int zOff)
  {
    ulong[] numArray = new ulong[8];
    numArray[1] = y;
    numArray[2] = numArray[1] << 1;
    numArray[3] = numArray[2] ^ y;
    numArray[4] = numArray[2] << 1;
    numArray[5] = numArray[4] ^ y;
    numArray[6] = numArray[3] << 1;
    numArray[7] = numArray[6] ^ y;
    uint num1 = (uint) x;
    ulong num2 = 0;
    ulong num3 = numArray[(int) num1 & 7];
    int num4 = 48 /*0x30*/;
    do
    {
      uint num5 = (uint) (x >> num4);
      ulong num6 = (ulong) ((long) numArray[(int) num5 & 7] ^ (long) numArray[(int) (num5 >> 3) & 7] << 3 ^ (long) numArray[(int) (num5 >> 6) & 7] << 6);
      num3 ^= num6 << num4;
      num2 ^= num6 >> -num4;
    }
    while ((num4 -= 9) > 0);
    ulong num7 = num2 ^ (ulong) (((long) x & 72198606942111744L /*0x0100804020100800*/ & (long) y << 7 >> 63 /*0x3F*/) >>> 8);
    z[zOff] = num3 & 144115188075855871UL /*0x01FFFFFFFFFFFFFF*/;
    z[zOff + 1] = num3 >> 57 ^ num7 << 7;
  }

  protected static void ImplSquare(ulong[] x, ulong[] zz)
  {
    Interleave.Expand64To128(x[0], zz, 0);
    Interleave.Expand64To128(x[1], zz, 2);
  }
}
