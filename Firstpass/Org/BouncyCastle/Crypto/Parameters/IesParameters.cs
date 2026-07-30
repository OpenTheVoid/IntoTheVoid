// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.IesParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class IesParameters : ICipherParameters
{
  private byte[] derivation;
  private byte[] encoding;
  private int macKeySize;

  public IesParameters(byte[] derivation, byte[] encoding, int macKeySize)
  {
    this.derivation = derivation;
    this.encoding = encoding;
    this.macKeySize = macKeySize;
  }

  public byte[] GetDerivationV() => this.derivation;

  public byte[] GetEncodingV() => this.encoding;

  public int MacKeySize => this.macKeySize;
}
