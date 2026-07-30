// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.Ssl3Mac
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class Ssl3Mac : IMac
{
  private const byte IPAD_BYTE = 54;
  private const byte OPAD_BYTE = 92;
  internal static readonly byte[] IPAD = Ssl3Mac.GenPad((byte) 54, 48 /*0x30*/);
  internal static readonly byte[] OPAD = Ssl3Mac.GenPad((byte) 92, 48 /*0x30*/);
  private readonly IDigest digest;
  private readonly int padLength;
  private byte[] secret;

  public Ssl3Mac(IDigest digest)
  {
    this.digest = digest;
    if (digest.GetDigestSize() == 20)
      this.padLength = 40;
    else
      this.padLength = 48 /*0x30*/;
  }

  public virtual string AlgorithmName => this.digest.AlgorithmName + "/SSL3MAC";

  public virtual void Init(ICipherParameters parameters)
  {
    this.secret = Arrays.Clone(((KeyParameter) parameters).GetKey());
    this.Reset();
  }

  public virtual int GetMacSize() => this.digest.GetDigestSize();

  public virtual void Update(byte input) => this.digest.Update(input);

  public virtual void BlockUpdate(byte[] input, int inOff, int len)
  {
    this.digest.BlockUpdate(input, inOff, len);
  }

  public virtual int DoFinal(byte[] output, int outOff)
  {
    byte[] numArray = new byte[this.digest.GetDigestSize()];
    this.digest.DoFinal(numArray, 0);
    this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
    this.digest.BlockUpdate(Ssl3Mac.OPAD, 0, this.padLength);
    this.digest.BlockUpdate(numArray, 0, numArray.Length);
    int num = this.digest.DoFinal(output, outOff);
    this.Reset();
    return num;
  }

  public virtual void Reset()
  {
    this.digest.Reset();
    this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
    this.digest.BlockUpdate(Ssl3Mac.IPAD, 0, this.padLength);
  }

  private static byte[] GenPad(byte b, int count)
  {
    byte[] buf = new byte[count];
    Arrays.Fill(buf, b);
    return buf;
  }
}
