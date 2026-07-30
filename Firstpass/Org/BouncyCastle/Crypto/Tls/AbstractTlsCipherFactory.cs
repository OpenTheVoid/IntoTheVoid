// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AbstractTlsCipherFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class AbstractTlsCipherFactory : TlsCipherFactory
{
  public virtual TlsCipher CreateCipher(
    TlsContext context,
    int encryptionAlgorithm,
    int macAlgorithm)
  {
    throw new TlsFatalAlert((byte) 80 /*0x50*/);
  }
}
