// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.RC2Parameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class RC2Parameters : KeyParameter
{
  private readonly int bits;

  public RC2Parameters(byte[] key)
    : this(key, key.Length > 128 /*0x80*/ ? 1024 /*0x0400*/ : key.Length * 8)
  {
  }

  public RC2Parameters(byte[] key, int keyOff, int keyLen)
    : this(key, keyOff, keyLen, keyLen > 128 /*0x80*/ ? 1024 /*0x0400*/ : keyLen * 8)
  {
  }

  public RC2Parameters(byte[] key, int bits)
    : base(key)
  {
    this.bits = bits;
  }

  public RC2Parameters(byte[] key, int keyOff, int keyLen, int bits)
    : base(key, keyOff, keyLen)
  {
    this.bits = bits;
  }

  public int EffectiveKeyBits => this.bits;
}
