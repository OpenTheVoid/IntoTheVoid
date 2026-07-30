// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.DigitallySigned
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class DigitallySigned
{
  protected readonly SignatureAndHashAlgorithm mAlgorithm;
  protected readonly byte[] mSignature;

  public DigitallySigned(SignatureAndHashAlgorithm algorithm, byte[] signature)
  {
    if (signature == null)
      throw new ArgumentNullException(nameof (signature));
    this.mAlgorithm = algorithm;
    this.mSignature = signature;
  }

  public virtual SignatureAndHashAlgorithm Algorithm => this.mAlgorithm;

  public virtual byte[] Signature => this.mSignature;

  public virtual void Encode(Stream output)
  {
    if (this.mAlgorithm != null)
      this.mAlgorithm.Encode(output);
    TlsUtilities.WriteOpaque16(this.mSignature, output);
  }

  public static DigitallySigned Parse(TlsContext context, Stream input)
  {
    SignatureAndHashAlgorithm algorithm = (SignatureAndHashAlgorithm) null;
    if (TlsUtilities.IsTlsV12(context))
      algorithm = SignatureAndHashAlgorithm.Parse(input);
    byte[] signature = TlsUtilities.ReadOpaque16(input);
    return new DigitallySigned(algorithm, signature);
  }
}
