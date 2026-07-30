// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Modes.Gcm.GcmUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Utilities;

#nullable disable
namespace Org.BouncyCastle.Crypto.Modes.Gcm;

internal abstract class GcmUtilities
{
  private const uint E1 = 3774873600 /*0xE1000000*/;
  private const ulong E1L = 16212958658533785600 /*0xE100000000000000*/;
  private static readonly uint[] LOOKUP = GcmUtilities.GenerateLookup();

  private static uint[] GenerateLookup()
  {
    uint[] lookup = new uint[256 /*0x0100*/];
    for (int index1 = 0; index1 < 256 /*0x0100*/; ++index1)
    {
      uint num = 0;
      for (int index2 = 7; index2 >= 0; --index2)
      {
        if ((index1 & 1 << index2) != 0)
          num ^= 3774873600U /*0xE1000000*/ >> 7 - index2;
      }
      lookup[index1] = num;
    }
    return lookup;
  }

  internal static byte[] OneAsBytes()
  {
    byte[] numArray = new byte[16 /*0x10*/];
    numArray[0] = (byte) 128 /*0x80*/;
    return numArray;
  }

  internal static uint[] OneAsUints()
  {
    return new uint[4]
    {
      2147483648U /*0x80000000*/,
      0U,
      0U,
      0U
    };
  }

  internal static ulong[] OneAsUlongs()
  {
    return new ulong[2]
    {
      9223372036854775808UL /*0x8000000000000000*/,
      0UL
    };
  }

  internal static byte[] AsBytes(uint[] x) => Pack.UInt32_To_BE(x);

  internal static void AsBytes(uint[] x, byte[] z) => Pack.UInt32_To_BE(x, z, 0);

  internal static byte[] AsBytes(ulong[] x)
  {
    byte[] bs = new byte[16 /*0x10*/];
    Pack.UInt64_To_BE(x, bs, 0);
    return bs;
  }

  internal static void AsBytes(ulong[] x, byte[] z) => Pack.UInt64_To_BE(x, z, 0);

  internal static uint[] AsUints(byte[] bs)
  {
    uint[] ns = new uint[4];
    Pack.BE_To_UInt32(bs, 0, ns);
    return ns;
  }

  internal static void AsUints(byte[] bs, uint[] output) => Pack.BE_To_UInt32(bs, 0, output);

  internal static ulong[] AsUlongs(byte[] x)
  {
    ulong[] ns = new ulong[2];
    Pack.BE_To_UInt64(x, 0, ns);
    return ns;
  }

  public static void AsUlongs(byte[] x, ulong[] z) => Pack.BE_To_UInt64(x, 0, z);

  internal static void Multiply(byte[] x, byte[] y)
  {
    uint[] x1 = GcmUtilities.AsUints(x);
    GcmUtilities.Multiply(x1, GcmUtilities.AsUints(y));
    GcmUtilities.AsBytes(x1, x);
  }

  internal static void Multiply(uint[] x, uint[] y)
  {
    uint num1 = x[0];
    uint num2 = x[1];
    uint num3 = x[2];
    uint num4 = x[3];
    uint num5 = 0;
    uint num6 = 0;
    uint num7 = 0;
    uint num8 = 0;
    for (int index1 = 0; index1 < 4; ++index1)
    {
      int num9 = (int) y[index1];
      for (int index2 = 0; index2 < 32 /*0x20*/; ++index2)
      {
        uint num10 = (uint) (num9 >> 31 /*0x1F*/);
        num9 <<= 1;
        num5 ^= num1 & num10;
        num6 ^= num2 & num10;
        num7 ^= num3 & num10;
        num8 ^= num4 & num10;
        uint num11 = (uint) ((int) num4 << 31 /*0x1F*/ >> 8);
        num4 = num4 >> 1 | num3 << 31 /*0x1F*/;
        num3 = num3 >> 1 | num2 << 31 /*0x1F*/;
        num2 = num2 >> 1 | num1 << 31 /*0x1F*/;
        num1 = num1 >> 1 ^ num11 & 3774873600U /*0xE1000000*/;
      }
    }
    x[0] = num5;
    x[1] = num6;
    x[2] = num7;
    x[3] = num8;
  }

  internal static void Multiply(ulong[] x, ulong[] y)
  {
    ulong num1 = x[0];
    ulong num2 = x[1];
    ulong num3 = 0;
    ulong num4 = 0;
    for (int index1 = 0; index1 < 2; ++index1)
    {
      long num5 = (long) y[index1];
      for (int index2 = 0; index2 < 64 /*0x40*/; ++index2)
      {
        ulong num6 = (ulong) (num5 >> 63 /*0x3F*/);
        num5 <<= 1;
        num3 ^= num1 & num6;
        num4 ^= num2 & num6;
        ulong num7 = (ulong) ((long) num2 << 63 /*0x3F*/ >> 8);
        num2 = num2 >> 1 | num1 << 63 /*0x3F*/;
        num1 = num1 >> 1 ^ num7 & 16212958658533785600UL /*0xE100000000000000*/;
      }
    }
    x[0] = num3;
    x[1] = num4;
  }

  internal static void MultiplyP(uint[] x)
  {
    uint num = GcmUtilities.ShiftRight(x) >> 8;
    x[0] ^= num & 3774873600U /*0xE1000000*/;
  }

  internal static void MultiplyP(uint[] x, uint[] z)
  {
    uint num = GcmUtilities.ShiftRight(x, z) >> 8;
    z[0] ^= num & 3774873600U /*0xE1000000*/;
  }

  internal static void MultiplyP8(uint[] x)
  {
    uint num = GcmUtilities.ShiftRightN(x, 8);
    x[0] ^= GcmUtilities.LOOKUP[(int) (num >> 24)];
  }

  internal static void MultiplyP8(uint[] x, uint[] y)
  {
    uint num = GcmUtilities.ShiftRightN(x, 8, y);
    y[0] ^= GcmUtilities.LOOKUP[(int) (num >> 24)];
  }

  internal static uint ShiftRight(uint[] x)
  {
    uint num1 = x[0];
    x[0] = num1 >> 1;
    uint num2 = num1 << 31 /*0x1F*/;
    uint num3 = x[1];
    x[1] = num3 >> 1 | num2;
    uint num4 = num3 << 31 /*0x1F*/;
    uint num5 = x[2];
    x[2] = num5 >> 1 | num4;
    uint num6 = num5 << 31 /*0x1F*/;
    uint num7 = x[3];
    x[3] = num7 >> 1 | num6;
    return num7 << 31 /*0x1F*/;
  }

  internal static uint ShiftRight(uint[] x, uint[] z)
  {
    uint num1 = x[0];
    z[0] = num1 >> 1;
    uint num2 = num1 << 31 /*0x1F*/;
    uint num3 = x[1];
    z[1] = num3 >> 1 | num2;
    uint num4 = num3 << 31 /*0x1F*/;
    uint num5 = x[2];
    z[2] = num5 >> 1 | num4;
    uint num6 = num5 << 31 /*0x1F*/;
    uint num7 = x[3];
    z[3] = num7 >> 1 | num6;
    return num7 << 31 /*0x1F*/;
  }

  internal static uint ShiftRightN(uint[] x, int n)
  {
    uint num1 = x[0];
    int num2 = 32 /*0x20*/ - n;
    x[0] = num1 >> n;
    uint num3 = num1 << num2;
    uint num4 = x[1];
    x[1] = num4 >> n | num3;
    uint num5 = num4 << num2;
    uint num6 = x[2];
    x[2] = num6 >> n | num5;
    uint num7 = num6 << num2;
    uint num8 = x[3];
    x[3] = num8 >> n | num7;
    return num8 << num2;
  }

  internal static uint ShiftRightN(uint[] x, int n, uint[] z)
  {
    uint num1 = x[0];
    int num2 = 32 /*0x20*/ - n;
    z[0] = num1 >> n;
    uint num3 = num1 << num2;
    uint num4 = x[1];
    z[1] = num4 >> n | num3;
    uint num5 = num4 << num2;
    uint num6 = x[2];
    z[2] = num6 >> n | num5;
    uint num7 = num6 << num2;
    uint num8 = x[3];
    z[3] = num8 >> n | num7;
    return num8 << num2;
  }

  internal static void Xor(byte[] x, byte[] y)
  {
    int index1 = 0;
    do
    {
      x[index1] ^= y[index1];
      int index2 = index1 + 1;
      x[index2] ^= y[index2];
      int index3 = index2 + 1;
      x[index3] ^= y[index3];
      int index4 = index3 + 1;
      x[index4] ^= y[index4];
      index1 = index4 + 1;
    }
    while (index1 < 16 /*0x10*/);
  }

  internal static void Xor(byte[] x, byte[] y, int yOff, int yLen)
  {
    while (--yLen >= 0)
      x[yLen] ^= y[yOff + yLen];
  }

  internal static void Xor(byte[] x, byte[] y, byte[] z)
  {
    int index1 = 0;
    do
    {
      z[index1] = (byte) ((uint) x[index1] ^ (uint) y[index1]);
      int index2 = index1 + 1;
      z[index2] = (byte) ((uint) x[index2] ^ (uint) y[index2]);
      int index3 = index2 + 1;
      z[index3] = (byte) ((uint) x[index3] ^ (uint) y[index3]);
      int index4 = index3 + 1;
      z[index4] = (byte) ((uint) x[index4] ^ (uint) y[index4]);
      index1 = index4 + 1;
    }
    while (index1 < 16 /*0x10*/);
  }

  internal static void Xor(uint[] x, uint[] y)
  {
    x[0] ^= y[0];
    x[1] ^= y[1];
    x[2] ^= y[2];
    x[3] ^= y[3];
  }

  internal static void Xor(uint[] x, uint[] y, uint[] z)
  {
    z[0] = x[0] ^ y[0];
    z[1] = x[1] ^ y[1];
    z[2] = x[2] ^ y[2];
    z[3] = x[3] ^ y[3];
  }

  internal static void Xor(ulong[] x, ulong[] y)
  {
    x[0] ^= y[0];
    x[1] ^= y[1];
  }

  internal static void Xor(ulong[] x, ulong[] y, ulong[] z)
  {
    z[0] = x[0] ^ y[0];
    z[1] = x[1] ^ y[1];
  }
}
