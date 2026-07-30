// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Digests.ShakeDigest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Digests;

public class ShakeDigest : KeccakDigest, IXof, IDigest
{
  private static int CheckBitLength(int bitLength)
  {
    return bitLength == 128 /*0x80*/ || bitLength == 256 /*0x0100*/ ? bitLength : throw new ArgumentException(bitLength.ToString() + " not supported for SHAKE", nameof (bitLength));
  }

  public ShakeDigest()
    : this(128 /*0x80*/)
  {
  }

  public ShakeDigest(int bitLength)
    : base(ShakeDigest.CheckBitLength(bitLength))
  {
  }

  public ShakeDigest(ShakeDigest source)
    : base((KeccakDigest) source)
  {
  }

  public override string AlgorithmName => "SHAKE" + this.fixedOutputLength.ToString();

  public override int DoFinal(byte[] output, int outOff)
  {
    return this.DoFinal(output, outOff, this.GetDigestSize());
  }

  public virtual int DoFinal(byte[] output, int outOff, int outLen)
  {
    this.DoOutput(output, outOff, outLen);
    this.Reset();
    return outLen;
  }

  public virtual int DoOutput(byte[] output, int outOff, int outLen)
  {
    if (!this.squeezing)
      this.Absorb(new byte[1]{ (byte) 15 }, 0, 4L);
    this.Squeeze(output, outOff, (long) outLen * 8L);
    return outLen;
  }

  protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits)
  {
    return this.DoFinal(output, outOff, this.GetDigestSize(), partialByte, partialBits);
  }

  protected virtual int DoFinal(
    byte[] output,
    int outOff,
    int outLen,
    byte partialByte,
    int partialBits)
  {
    if (partialBits < 0 || partialBits > 7)
      throw new ArgumentException("must be in the range [0,7]", nameof (partialBits));
    int num = (int) partialByte & (1 << partialBits) - 1 | 15 << partialBits;
    int databitlen = partialBits + 4;
    if (databitlen >= 8)
    {
      this.oneByte[0] = (byte) num;
      this.Absorb(this.oneByte, 0, 8L);
      databitlen -= 8;
      num >>= 8;
    }
    if (databitlen > 0)
    {
      this.oneByte[0] = (byte) num;
      this.Absorb(this.oneByte, 0, (long) databitlen);
    }
    this.Squeeze(output, outOff, (long) outLen * 8L);
    this.Reset();
    return outLen;
  }

  public override IMemoable Copy() => (IMemoable) new ShakeDigest(this);
}
