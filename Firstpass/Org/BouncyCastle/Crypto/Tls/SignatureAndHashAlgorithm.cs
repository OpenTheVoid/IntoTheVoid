// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.SignatureAndHashAlgorithm
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class SignatureAndHashAlgorithm
{
  protected readonly byte mHash;
  protected readonly byte mSignature;

  public SignatureAndHashAlgorithm(byte hash, byte signature)
  {
    if (!TlsUtilities.IsValidUint8((int) hash))
      throw new ArgumentException("should be a uint8", nameof (hash));
    if (!TlsUtilities.IsValidUint8((int) signature))
      throw new ArgumentException("should be a uint8", nameof (signature));
    if (signature == (byte) 0)
      throw new ArgumentException("MUST NOT be \"anonymous\"", nameof (signature));
    this.mHash = hash;
    this.mSignature = signature;
  }

  public virtual byte Hash => this.mHash;

  public virtual byte Signature => this.mSignature;

  public override bool Equals(object obj)
  {
    if (!(obj is SignatureAndHashAlgorithm))
      return false;
    SignatureAndHashAlgorithm andHashAlgorithm = (SignatureAndHashAlgorithm) obj;
    return (int) andHashAlgorithm.Hash == (int) this.Hash && (int) andHashAlgorithm.Signature == (int) this.Signature;
  }

  public override int GetHashCode() => (int) this.Hash << 16 /*0x10*/ | (int) this.Signature;

  public virtual void Encode(Stream output)
  {
    TlsUtilities.WriteUint8(this.Hash, output);
    TlsUtilities.WriteUint8(this.Signature, output);
  }

  public static SignatureAndHashAlgorithm Parse(Stream input)
  {
    return new SignatureAndHashAlgorithm(TlsUtilities.ReadUint8(input), TlsUtilities.ReadUint8(input));
  }
}
