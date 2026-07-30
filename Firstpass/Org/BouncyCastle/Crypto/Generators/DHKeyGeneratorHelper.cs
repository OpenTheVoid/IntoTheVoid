// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Generators.DHKeyGeneratorHelper
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Generators;

internal class DHKeyGeneratorHelper
{
  internal static readonly DHKeyGeneratorHelper Instance = new DHKeyGeneratorHelper();

  private DHKeyGeneratorHelper()
  {
  }

  internal BigInteger CalculatePrivate(DHParameters dhParams, SecureRandom random)
  {
    int l = dhParams.L;
    if (l != 0)
    {
      int num = l >> 2;
      BigInteger k;
      do
      {
        k = new BigInteger(l, (Random) random).SetBit(l - 1);
      }
      while (WNafUtilities.GetNafWeight(k) < num);
      return k;
    }
    BigInteger min = BigInteger.Two;
    int m = dhParams.M;
    if (m != 0)
      min = BigInteger.One.ShiftLeft(m - 1);
    BigInteger max = (dhParams.Q ?? dhParams.P).Subtract(BigInteger.Two);
    int num1 = max.BitLength >> 2;
    BigInteger randomInRange;
    do
    {
      randomInRange = BigIntegers.CreateRandomInRange(min, max, random);
    }
    while (WNafUtilities.GetNafWeight(randomInRange) < num1);
    return randomInRange;
  }

  internal BigInteger CalculatePublic(DHParameters dhParams, BigInteger x)
  {
    return dhParams.G.ModPow(x, dhParams.P);
  }
}
