// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.Field.PrimeField
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.Field;

internal class PrimeField : IFiniteField
{
  protected readonly BigInteger characteristic;

  internal PrimeField(BigInteger characteristic) => this.characteristic = characteristic;

  public virtual BigInteger Characteristic => this.characteristic;

  public virtual int Dimension => 1;

  public override bool Equals(object obj)
  {
    if (this == obj)
      return true;
    return obj is PrimeField primeField && this.characteristic.Equals((object) primeField.characteristic);
  }

  public override int GetHashCode() => this.characteristic.GetHashCode();
}
