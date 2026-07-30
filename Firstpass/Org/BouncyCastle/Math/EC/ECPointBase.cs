// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.ECPointBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC;

public abstract class ECPointBase : ECPoint
{
  protected internal ECPointBase(
    ECCurve curve,
    ECFieldElement x,
    ECFieldElement y,
    bool withCompression)
    : base(curve, x, y, withCompression)
  {
  }

  protected internal ECPointBase(
    ECCurve curve,
    ECFieldElement x,
    ECFieldElement y,
    ECFieldElement[] zs,
    bool withCompression)
    : base(curve, x, y, zs, withCompression)
  {
  }

  public override byte[] GetEncoded(bool compressed)
  {
    if (this.IsInfinity)
      return new byte[1];
    ECPoint ecPoint = this.Normalize();
    byte[] encoded1 = ecPoint.XCoord.GetEncoded();
    if (compressed)
    {
      byte[] destinationArray = new byte[encoded1.Length + 1];
      destinationArray[0] = ecPoint.CompressionYTilde ? (byte) 3 : (byte) 2;
      Array.Copy((Array) encoded1, 0, (Array) destinationArray, 1, encoded1.Length);
      return destinationArray;
    }
    byte[] encoded2 = ecPoint.YCoord.GetEncoded();
    byte[] destinationArray1 = new byte[encoded1.Length + encoded2.Length + 1];
    destinationArray1[0] = (byte) 4;
    Array.Copy((Array) encoded1, 0, (Array) destinationArray1, 1, encoded1.Length);
    Array.Copy((Array) encoded2, 0, (Array) destinationArray1, encoded1.Length + 1, encoded2.Length);
    return destinationArray1;
  }

  public override ECPoint Multiply(BigInteger k)
  {
    return this.Curve.GetMultiplier().Multiply((ECPoint) this, k);
  }
}
