// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.AbstractFpCurve
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.Field;
using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractFpCurve(BigInteger q) : ECCurve(FiniteFields.GetPrimeField(q))
{
  public override bool IsValidFieldElement(BigInteger x)
  {
    return x != null && x.SignValue >= 0 && x.CompareTo(this.Field.Characteristic) < 0;
  }

  protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
  {
    ECFieldElement ecFieldElement = this.FromBigInteger(X1);
    ECFieldElement y = ecFieldElement.Square().Add(this.A).Multiply(ecFieldElement).Add(this.B).Sqrt();
    if (y == null)
      throw new ArgumentException("Invalid point compression");
    if (y.TestBitZero() != (yTilde == 1))
      y = y.Negate();
    return this.CreateRawPoint(ecFieldElement, y, true);
  }
}
