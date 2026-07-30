// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.VerifierResult
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

internal class VerifierResult : IVerifier
{
  private readonly ISigner sig;

  internal VerifierResult(ISigner sig) => this.sig = sig;

  public bool IsVerified(byte[] signature) => this.sig.VerifySignature(signature);

  public bool IsVerified(byte[] signature, int off, int length)
  {
    byte[] destinationArray = new byte[length];
    Array.Copy((Array) signature, 0, (Array) destinationArray, off, destinationArray.Length);
    return this.sig.VerifySignature(signature);
  }
}
