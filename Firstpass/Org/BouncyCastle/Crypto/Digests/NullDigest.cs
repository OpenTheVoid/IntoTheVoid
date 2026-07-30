// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Digests.NullDigest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Digests;

public class NullDigest : IDigest
{
  private readonly MemoryStream bOut = new MemoryStream();

  public string AlgorithmName => "NULL";

  public int GetByteLength() => 0;

  public int GetDigestSize() => (int) this.bOut.Length;

  public void Update(byte b) => this.bOut.WriteByte(b);

  public void BlockUpdate(byte[] inBytes, int inOff, int len)
  {
    this.bOut.Write(inBytes, inOff, len);
  }

  public int DoFinal(byte[] outBytes, int outOff)
  {
    byte[] array = this.bOut.ToArray();
    array.CopyTo((Array) outBytes, outOff);
    this.Reset();
    return array.Length;
  }

  public void Reset() => this.bOut.SetLength(0L);
}
