// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Field.GenericPolynomialExtensionField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;

#nullable disable
namespace Org.BouncyCastle.Math.Field;

internal class GenericPolynomialExtensionField : 
  IPolynomialExtensionField,
  IExtensionField,
  IFiniteField
{
  protected readonly IFiniteField subfield;
  protected readonly IPolynomial minimalPolynomial;

  internal GenericPolynomialExtensionField(IFiniteField subfield, IPolynomial polynomial)
  {
    this.subfield = subfield;
    this.minimalPolynomial = polynomial;
  }

  public virtual BigInteger Characteristic => this.subfield.Characteristic;

  public virtual int Dimension => this.subfield.Dimension * this.minimalPolynomial.Degree;

  public virtual IFiniteField Subfield => this.subfield;

  public virtual int Degree => this.minimalPolynomial.Degree;

  public virtual IPolynomial MinimalPolynomial => this.minimalPolynomial;

  public override bool Equals(object obj)
  {
    if (this == obj)
      return true;
    return obj is GenericPolynomialExtensionField polynomialExtensionField && this.subfield.Equals((object) polynomialExtensionField.subfield) && this.minimalPolynomial.Equals((object) polynomialExtensionField.minimalPolynomial);
  }

  public override int GetHashCode()
  {
    return this.subfield.GetHashCode() ^ Integers.RotateLeft(this.minimalPolynomial.GetHashCode(), 16 /*0x10*/);
  }
}
