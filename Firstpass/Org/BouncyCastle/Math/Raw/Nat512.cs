// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Raw.Nat512
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.Raw;

internal abstract class Nat512
{
  public static void Mul(uint[] x, uint[] y, uint[] zz)
  {
    Nat256.Mul(x, y, zz);
    Nat256.Mul(x, 8, y, 8, zz, 16 /*0x10*/);
    uint eachOther = Nat256.AddToEachOther(zz, 8, zz, 16 /*0x10*/);
    uint cIn = eachOther + Nat256.AddTo(zz, 0, zz, 8, 0U);
    uint num1 = eachOther + Nat256.AddTo(zz, 24, zz, 16 /*0x10*/, cIn);
    uint[] numArray1 = Nat256.Create();
    uint[] numArray2 = Nat256.Create();
    bool flag = Nat256.Diff(x, 8, x, 0, numArray1, 0) != Nat256.Diff(y, 8, y, 0, numArray2, 0);
    uint[] ext = Nat256.CreateExt();
    Nat256.Mul(numArray1, numArray2, ext);
    int num2 = (int) Nat.AddWordAt(32 /*0x20*/, num1 + (flag ? Nat.AddTo(16 /*0x10*/, ext, 0, zz, 8) : (uint) Nat.SubFrom(16 /*0x10*/, ext, 0, zz, 8)), zz, 24);
  }

  public static void Square(uint[] x, uint[] zz)
  {
    Nat256.Square(x, zz);
    Nat256.Square(x, 8, zz, 16 /*0x10*/);
    uint eachOther = Nat256.AddToEachOther(zz, 8, zz, 16 /*0x10*/);
    uint cIn = eachOther + Nat256.AddTo(zz, 0, zz, 8, 0U);
    uint num1 = eachOther + Nat256.AddTo(zz, 24, zz, 16 /*0x10*/, cIn);
    uint[] numArray = Nat256.Create();
    Nat256.Diff(x, 8, x, 0, numArray, 0);
    uint[] ext = Nat256.CreateExt();
    Nat256.Square(numArray, ext);
    int num2 = (int) Nat.AddWordAt(32 /*0x20*/, num1 + (uint) Nat.SubFrom(16 /*0x10*/, ext, 0, zz, 8), zz, 24);
  }
}
