// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.BigIntegers
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Utilities;

public abstract class BigIntegers
{
  private const int MaxIterations = 1000;

  public static byte[] AsUnsignedByteArray(BigInteger n) => n.ToByteArrayUnsigned();

  public static byte[] AsUnsignedByteArray(int length, BigInteger n)
  {
    byte[] byteArrayUnsigned = n.ToByteArrayUnsigned();
    if (byteArrayUnsigned.Length > length)
      throw new ArgumentException("standard length exceeded", nameof (n));
    if (byteArrayUnsigned.Length == length)
      return byteArrayUnsigned;
    byte[] destinationArray = new byte[length];
    Array.Copy((Array) byteArrayUnsigned, 0, (Array) destinationArray, destinationArray.Length - byteArrayUnsigned.Length, byteArrayUnsigned.Length);
    return destinationArray;
  }

  public static BigInteger CreateRandomInRange(BigInteger min, BigInteger max, SecureRandom random)
  {
    int num = min.CompareTo(max);
    if (num >= 0)
    {
      if (num > 0)
        throw new ArgumentException("'min' may not be greater than 'max'");
      return min;
    }
    if (min.BitLength > max.BitLength / 2)
      return BigIntegers.CreateRandomInRange(BigInteger.Zero, max.Subtract(min), random).Add(min);
    for (int index = 0; index < 1000; ++index)
    {
      BigInteger randomInRange = new BigInteger(max.BitLength, (Random) random);
      if (randomInRange.CompareTo(min) >= 0 && randomInRange.CompareTo(max) <= 0)
        return randomInRange;
    }
    return new BigInteger(max.Subtract(min).BitLength - 1, (Random) random).Add(min);
  }
}
