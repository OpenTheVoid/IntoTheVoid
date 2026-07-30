// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Digests.Sha3Digest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Digests;

public class Sha3Digest : KeccakDigest
{
  private static int CheckBitLength(int bitLength)
  {
    if (bitLength <= 256 /*0x0100*/)
    {
      if (bitLength != 224 /*0xE0*/ && bitLength != 256 /*0x0100*/)
        goto label_4;
    }
    else if (bitLength != 384 && bitLength != 512 /*0x0200*/)
      goto label_4;
    return bitLength;
label_4:
    throw new ArgumentException(bitLength.ToString() + " not supported for SHA-3", nameof (bitLength));
  }

  public Sha3Digest()
    : this(256 /*0x0100*/)
  {
  }

  public Sha3Digest(int bitLength)
    : base(Sha3Digest.CheckBitLength(bitLength))
  {
  }

  public Sha3Digest(Sha3Digest source)
    : base((KeccakDigest) source)
  {
  }

  public override string AlgorithmName => "SHA3-" + this.fixedOutputLength.ToString();

  public override int DoFinal(byte[] output, int outOff)
  {
    this.Absorb(new byte[1]{ (byte) 2 }, 0, 2L);
    return base.DoFinal(output, outOff);
  }

  protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits)
  {
    if (partialBits < 0 || partialBits > 7)
      throw new ArgumentException("must be in the range [0,7]", nameof (partialBits));
    int partialByte1 = (int) partialByte & (1 << partialBits) - 1 | 2 << partialBits;
    int partialBits1 = partialBits + 2;
    if (partialBits1 >= 8)
    {
      this.oneByte[0] = (byte) partialByte1;
      this.Absorb(this.oneByte, 0, 8L);
      partialBits1 -= 8;
      partialByte1 >>= 8;
    }
    return base.DoFinal(output, outOff, (byte) partialByte1, partialBits1);
  }

  public override IMemoable Copy() => (IMemoable) new Sha3Digest(this);
}
