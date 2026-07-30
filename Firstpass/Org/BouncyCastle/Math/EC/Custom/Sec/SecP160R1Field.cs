// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Custom.Sec.SecP160R1Field
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.Raw;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP160R1Field
{
  internal static readonly uint[] P = new uint[5]
  {
    (uint) int.MaxValue,
    uint.MaxValue,
    uint.MaxValue,
    uint.MaxValue,
    uint.MaxValue
  };
  internal static readonly uint[] PExt = new uint[10]
  {
    1U,
    1073741825U /*0x40000001*/,
    0U,
    0U,
    0U,
    4294967294U,
    4294967294U,
    uint.MaxValue,
    uint.MaxValue,
    uint.MaxValue
  };
  private static readonly uint[] PExtInv = new uint[7]
  {
    uint.MaxValue,
    3221225470U,
    uint.MaxValue,
    uint.MaxValue,
    uint.MaxValue,
    1U,
    1U
  };
  private const uint P4 = 4294967295 /*0xFFFFFFFF*/;
  private const uint PExt9 = 4294967295 /*0xFFFFFFFF*/;
  private const uint PInv = 2147483649 /*0x80000001*/;

  public static void Add(uint[] x, uint[] y, uint[] z)
  {
    if (Nat160.Add(x, y, z) == 0U && (z[4] != uint.MaxValue || !Nat160.Gte(z, SecP160R1Field.P)))
      return;
    int num = (int) Nat.AddWordTo(5, 2147483649U /*0x80000001*/, z);
  }

  public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
  {
    if (Nat.Add(10, xx, yy, zz) == 0U && (zz[9] != uint.MaxValue || !Nat.Gte(10, zz, SecP160R1Field.PExt)) || Nat.AddTo(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) == 0U)
      return;
    int num = (int) Nat.IncAt(10, zz, SecP160R1Field.PExtInv.Length);
  }

  public static void AddOne(uint[] x, uint[] z)
  {
    if (Nat.Inc(5, x, z) == 0U && (z[4] != uint.MaxValue || !Nat160.Gte(z, SecP160R1Field.P)))
      return;
    int num = (int) Nat.AddWordTo(5, 2147483649U /*0x80000001*/, z);
  }

  public static uint[] FromBigInteger(BigInteger x)
  {
    uint[] numArray = Nat160.FromBigInteger(x);
    if (numArray[4] == uint.MaxValue && Nat160.Gte(numArray, SecP160R1Field.P))
      Nat160.SubFrom(SecP160R1Field.P, numArray);
    return numArray;
  }

  public static void Half(uint[] x, uint[] z)
  {
    if (((int) x[0] & 1) == 0)
    {
      int num1 = (int) Nat.ShiftDownBit(5, x, 0U, z);
    }
    else
    {
      uint c = Nat160.Add(x, SecP160R1Field.P, z);
      int num2 = (int) Nat.ShiftDownBit(5, z, c);
    }
  }

  public static void Multiply(uint[] x, uint[] y, uint[] z)
  {
    uint[] ext = Nat160.CreateExt();
    Nat160.Mul(x, y, ext);
    SecP160R1Field.Reduce(ext, z);
  }

  public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
  {
    if (Nat160.MulAddTo(x, y, zz) == 0U && (zz[9] != uint.MaxValue || !Nat.Gte(10, zz, SecP160R1Field.PExt)) || Nat.AddTo(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) == 0U)
      return;
    int num = (int) Nat.IncAt(10, zz, SecP160R1Field.PExtInv.Length);
  }

  public static void Negate(uint[] x, uint[] z)
  {
    if (Nat160.IsZero(x))
      Nat160.Zero(z);
    else
      Nat160.Sub(SecP160R1Field.P, x, z);
  }

  public static void Reduce(uint[] xx, uint[] z)
  {
    ulong num1 = (ulong) xx[5];
    ulong num2 = (ulong) xx[6];
    ulong num3 = (ulong) xx[7];
    ulong num4 = (ulong) xx[8];
    ulong num5 = (ulong) xx[9];
    ulong num6 = 0UL + (ulong) ((long) xx[0] + (long) num1 + ((long) num1 << 31 /*0x1F*/));
    z[0] = (uint) num6;
    ulong num7 = (num6 >> 32 /*0x20*/) + (ulong) ((long) xx[1] + (long) num2 + ((long) num2 << 31 /*0x1F*/));
    z[1] = (uint) num7;
    ulong num8 = (num7 >> 32 /*0x20*/) + (ulong) ((long) xx[2] + (long) num3 + ((long) num3 << 31 /*0x1F*/));
    z[2] = (uint) num8;
    ulong num9 = (num8 >> 32 /*0x20*/) + (ulong) ((long) xx[3] + (long) num4 + ((long) num4 << 31 /*0x1F*/));
    z[3] = (uint) num9;
    ulong num10 = (num9 >> 32 /*0x20*/) + (ulong) ((long) xx[4] + (long) num5 + ((long) num5 << 31 /*0x1F*/));
    z[4] = (uint) num10;
    SecP160R1Field.Reduce32((uint) (num10 >> 32 /*0x20*/), z);
  }

  public static void Reduce32(uint x, uint[] z)
  {
    if ((x == 0U || Nat160.MulWordsAdd(2147483649U /*0x80000001*/, x, z, 0) == 0U) && (z[4] != uint.MaxValue || !Nat160.Gte(z, SecP160R1Field.P)))
      return;
    int num = (int) Nat.AddWordTo(5, 2147483649U /*0x80000001*/, z);
  }

  public static void Square(uint[] x, uint[] z)
  {
    uint[] ext = Nat160.CreateExt();
    Nat160.Square(x, ext);
    SecP160R1Field.Reduce(ext, z);
  }

  public static void SquareN(uint[] x, int n, uint[] z)
  {
    uint[] ext = Nat160.CreateExt();
    Nat160.Square(x, ext);
    SecP160R1Field.Reduce(ext, z);
    while (--n > 0)
    {
      Nat160.Square(z, ext);
      SecP160R1Field.Reduce(ext, z);
    }
  }

  public static void Subtract(uint[] x, uint[] y, uint[] z)
  {
    if (Nat160.Sub(x, y, z) == 0)
      return;
    Nat.SubWordFrom(5, 2147483649U /*0x80000001*/, z);
  }

  public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
  {
    if (Nat.Sub(10, xx, yy, zz) == 0 || Nat.SubFrom(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) == 0)
      return;
    Nat.DecAt(10, zz, SecP160R1Field.PExtInv.Length);
  }

  public static void Twice(uint[] x, uint[] z)
  {
    if (Nat.ShiftUpBit(5, x, 0U, z) == 0U && (z[4] != uint.MaxValue || !Nat160.Gte(z, SecP160R1Field.P)))
      return;
    int num = (int) Nat.AddWordTo(5, 2147483649U /*0x80000001*/, z);
  }
}
