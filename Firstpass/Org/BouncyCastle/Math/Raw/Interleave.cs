// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Raw.Interleave
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.Raw;

internal abstract class Interleave
{
  private const ulong M32 = 1431655765 /*0x55555555*/;
  private const ulong M64 = 6148914691236517205 /*0x5555555555555555*/;

  internal static uint Expand8to16(uint x)
  {
    x &= (uint) byte.MaxValue;
    x = (uint) (((int) x | (int) x << 4) & 3855);
    x = (uint) (((int) x | (int) x << 2) & 13107 /*0x3333*/);
    x = (uint) (((int) x | (int) x << 1) & 21845 /*0x5555*/);
    return x;
  }

  internal static uint Expand16to32(uint x)
  {
    x &= (uint) ushort.MaxValue;
    x = (uint) (((int) x | (int) x << 8) & 16711935);
    x = (uint) (((int) x | (int) x << 4) & 252645135);
    x = (uint) (((int) x | (int) x << 2) & 858993459 /*0x33333333*/);
    x = (uint) (((int) x | (int) x << 1) & 1431655765 /*0x55555555*/);
    return x;
  }

  internal static ulong Expand32to64(uint x)
  {
    uint num1 = (uint) (((int) x ^ (int) (x >> 8)) & 65280);
    x ^= num1 ^ num1 << 8;
    uint num2 = (uint) (((int) x ^ (int) (x >> 4)) & 15728880 /*0xF000F0*/);
    x ^= num2 ^ num2 << 4;
    uint num3 = (uint) (((int) x ^ (int) (x >> 2)) & 202116108);
    x ^= num3 ^ num3 << 2;
    uint num4 = (uint) (((int) x ^ (int) (x >> 1)) & 572662306 /*0x22222222*/);
    x ^= num4 ^ num4 << 1;
    return (ulong) (((long) (x >> 1) & 1431655765L /*0x55555555*/) << 32 /*0x20*/ | (long) x & 1431655765L /*0x55555555*/);
  }

  internal static void Expand64To128(ulong x, ulong[] z, int zOff)
  {
    ulong num1 = (x ^ x >> 16 /*0x10*/) & 4294901760UL;
    x ^= num1 ^ num1 << 16 /*0x10*/;
    ulong num2 = (ulong) (((long) x ^ (long) (x >> 8)) & 280375465148160L /*0xFF000000FF00*/);
    x ^= num2 ^ num2 << 8;
    ulong num3 = (ulong) (((long) x ^ (long) (x >> 4)) & 67555025218437360L /*0xF000F000F000F0*/);
    x ^= num3 ^ num3 << 4;
    ulong num4 = (ulong) (((long) x ^ (long) (x >> 2)) & 868082074056920076L);
    x ^= num4 ^ num4 << 2;
    ulong num5 = (ulong) (((long) x ^ (long) (x >> 1)) & 2459565876494606882L /*0x2222222222222222*/);
    x ^= num5 ^ num5 << 1;
    z[zOff] = x & 6148914691236517205UL /*0x5555555555555555*/;
    z[zOff + 1] = x >> 1 & 6148914691236517205UL /*0x5555555555555555*/;
  }

  internal static ulong Unshuffle(ulong x)
  {
    ulong num1 = (ulong) (((long) x ^ (long) (x >> 1)) & 2459565876494606882L /*0x2222222222222222*/);
    x ^= num1 ^ num1 << 1;
    ulong num2 = (ulong) (((long) x ^ (long) (x >> 2)) & 868082074056920076L);
    x ^= num2 ^ num2 << 2;
    ulong num3 = (ulong) (((long) x ^ (long) (x >> 4)) & 67555025218437360L /*0xF000F000F000F0*/);
    x ^= num3 ^ num3 << 4;
    ulong num4 = (ulong) (((long) x ^ (long) (x >> 8)) & 280375465148160L /*0xFF000000FF00*/);
    x ^= num4 ^ num4 << 8;
    ulong num5 = (x ^ x >> 16 /*0x10*/) & 4294901760UL;
    x ^= num5 ^ num5 << 16 /*0x10*/;
    return x;
  }
}
