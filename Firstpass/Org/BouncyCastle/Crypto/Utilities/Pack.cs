// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Utilities.Pack
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Utilities;

internal sealed class Pack
{
  private Pack()
  {
  }

  internal static void UInt16_To_BE(ushort n, byte[] bs)
  {
    bs[0] = (byte) ((uint) n >> 8);
    bs[1] = (byte) n;
  }

  internal static void UInt16_To_BE(ushort n, byte[] bs, int off)
  {
    bs[off] = (byte) ((uint) n >> 8);
    bs[off + 1] = (byte) n;
  }

  internal static ushort BE_To_UInt16(byte[] bs) => (ushort) ((uint) bs[0] << 8 | (uint) bs[1]);

  internal static ushort BE_To_UInt16(byte[] bs, int off)
  {
    return (ushort) ((uint) bs[off] << 8 | (uint) bs[off + 1]);
  }

  internal static byte[] UInt32_To_BE(uint n)
  {
    byte[] bs = new byte[4];
    Pack.UInt32_To_BE(n, bs, 0);
    return bs;
  }

  internal static void UInt32_To_BE(uint n, byte[] bs)
  {
    bs[0] = (byte) (n >> 24);
    bs[1] = (byte) (n >> 16 /*0x10*/);
    bs[2] = (byte) (n >> 8);
    bs[3] = (byte) n;
  }

  internal static void UInt32_To_BE(uint n, byte[] bs, int off)
  {
    bs[off] = (byte) (n >> 24);
    bs[off + 1] = (byte) (n >> 16 /*0x10*/);
    bs[off + 2] = (byte) (n >> 8);
    bs[off + 3] = (byte) n;
  }

  internal static byte[] UInt32_To_BE(uint[] ns)
  {
    byte[] bs = new byte[4 * ns.Length];
    Pack.UInt32_To_BE(ns, bs, 0);
    return bs;
  }

  internal static void UInt32_To_BE(uint[] ns, byte[] bs, int off)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      Pack.UInt32_To_BE(ns[index], bs, off);
      off += 4;
    }
  }

  internal static uint BE_To_UInt32(byte[] bs)
  {
    return (uint) ((int) bs[0] << 24 | (int) bs[1] << 16 /*0x10*/ | (int) bs[2] << 8) | (uint) bs[3];
  }

  internal static uint BE_To_UInt32(byte[] bs, int off)
  {
    return (uint) ((int) bs[off] << 24 | (int) bs[off + 1] << 16 /*0x10*/ | (int) bs[off + 2] << 8) | (uint) bs[off + 3];
  }

  internal static void BE_To_UInt32(byte[] bs, int off, uint[] ns)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      ns[index] = Pack.BE_To_UInt32(bs, off);
      off += 4;
    }
  }

  internal static byte[] UInt64_To_BE(ulong n)
  {
    byte[] bs = new byte[8];
    Pack.UInt64_To_BE(n, bs, 0);
    return bs;
  }

  internal static void UInt64_To_BE(ulong n, byte[] bs)
  {
    Pack.UInt32_To_BE((uint) (n >> 32 /*0x20*/), bs);
    Pack.UInt32_To_BE((uint) n, bs, 4);
  }

  internal static void UInt64_To_BE(ulong n, byte[] bs, int off)
  {
    Pack.UInt32_To_BE((uint) (n >> 32 /*0x20*/), bs, off);
    Pack.UInt32_To_BE((uint) n, bs, off + 4);
  }

  internal static byte[] UInt64_To_BE(ulong[] ns)
  {
    byte[] bs = new byte[8 * ns.Length];
    Pack.UInt64_To_BE(ns, bs, 0);
    return bs;
  }

  internal static void UInt64_To_BE(ulong[] ns, byte[] bs, int off)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      Pack.UInt64_To_BE(ns[index], bs, off);
      off += 8;
    }
  }

  internal static ulong BE_To_UInt64(byte[] bs)
  {
    return (ulong) Pack.BE_To_UInt32(bs) << 32 /*0x20*/ | (ulong) Pack.BE_To_UInt32(bs, 4);
  }

  internal static ulong BE_To_UInt64(byte[] bs, int off)
  {
    return (ulong) Pack.BE_To_UInt32(bs, off) << 32 /*0x20*/ | (ulong) Pack.BE_To_UInt32(bs, off + 4);
  }

  internal static void BE_To_UInt64(byte[] bs, int off, ulong[] ns)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      ns[index] = Pack.BE_To_UInt64(bs, off);
      off += 8;
    }
  }

  internal static void UInt16_To_LE(ushort n, byte[] bs)
  {
    bs[0] = (byte) n;
    bs[1] = (byte) ((uint) n >> 8);
  }

  internal static void UInt16_To_LE(ushort n, byte[] bs, int off)
  {
    bs[off] = (byte) n;
    bs[off + 1] = (byte) ((uint) n >> 8);
  }

  internal static ushort LE_To_UInt16(byte[] bs) => (ushort) ((uint) bs[0] | (uint) bs[1] << 8);

  internal static ushort LE_To_UInt16(byte[] bs, int off)
  {
    return (ushort) ((uint) bs[off] | (uint) bs[off + 1] << 8);
  }

  internal static byte[] UInt32_To_LE(uint n)
  {
    byte[] bs = new byte[4];
    Pack.UInt32_To_LE(n, bs, 0);
    return bs;
  }

  internal static void UInt32_To_LE(uint n, byte[] bs)
  {
    bs[0] = (byte) n;
    bs[1] = (byte) (n >> 8);
    bs[2] = (byte) (n >> 16 /*0x10*/);
    bs[3] = (byte) (n >> 24);
  }

  internal static void UInt32_To_LE(uint n, byte[] bs, int off)
  {
    bs[off] = (byte) n;
    bs[off + 1] = (byte) (n >> 8);
    bs[off + 2] = (byte) (n >> 16 /*0x10*/);
    bs[off + 3] = (byte) (n >> 24);
  }

  internal static byte[] UInt32_To_LE(uint[] ns)
  {
    byte[] bs = new byte[4 * ns.Length];
    Pack.UInt32_To_LE(ns, bs, 0);
    return bs;
  }

  internal static void UInt32_To_LE(uint[] ns, byte[] bs, int off)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      Pack.UInt32_To_LE(ns[index], bs, off);
      off += 4;
    }
  }

  internal static uint LE_To_UInt32(byte[] bs)
  {
    return (uint) ((int) bs[0] | (int) bs[1] << 8 | (int) bs[2] << 16 /*0x10*/ | (int) bs[3] << 24);
  }

  internal static uint LE_To_UInt32(byte[] bs, int off)
  {
    return (uint) ((int) bs[off] | (int) bs[off + 1] << 8 | (int) bs[off + 2] << 16 /*0x10*/ | (int) bs[off + 3] << 24);
  }

  internal static void LE_To_UInt32(byte[] bs, int off, uint[] ns)
  {
    for (int index = 0; index < ns.Length; ++index)
    {
      ns[index] = Pack.LE_To_UInt32(bs, off);
      off += 4;
    }
  }

  internal static void LE_To_UInt32(byte[] bs, int bOff, uint[] ns, int nOff, int count)
  {
    for (int index = 0; index < count; ++index)
    {
      ns[nOff + index] = Pack.LE_To_UInt32(bs, bOff);
      bOff += 4;
    }
  }

  internal static uint[] LE_To_UInt32(byte[] bs, int off, int count)
  {
    uint[] uint32 = new uint[count];
    for (int index = 0; index < uint32.Length; ++index)
    {
      uint32[index] = Pack.LE_To_UInt32(bs, off);
      off += 4;
    }
    return uint32;
  }

  internal static byte[] UInt64_To_LE(ulong n)
  {
    byte[] bs = new byte[8];
    Pack.UInt64_To_LE(n, bs, 0);
    return bs;
  }

  internal static void UInt64_To_LE(ulong n, byte[] bs)
  {
    Pack.UInt32_To_LE((uint) n, bs);
    Pack.UInt32_To_LE((uint) (n >> 32 /*0x20*/), bs, 4);
  }

  internal static void UInt64_To_LE(ulong n, byte[] bs, int off)
  {
    Pack.UInt32_To_LE((uint) n, bs, off);
    Pack.UInt32_To_LE((uint) (n >> 32 /*0x20*/), bs, off + 4);
  }

  internal static ulong LE_To_UInt64(byte[] bs)
  {
    uint uint32 = Pack.LE_To_UInt32(bs);
    return (ulong) Pack.LE_To_UInt32(bs, 4) << 32 /*0x20*/ | (ulong) uint32;
  }

  internal static ulong LE_To_UInt64(byte[] bs, int off)
  {
    uint uint32 = Pack.LE_To_UInt32(bs, off);
    return (ulong) Pack.LE_To_UInt32(bs, off + 4) << 32 /*0x20*/ | (ulong) uint32;
  }
}
