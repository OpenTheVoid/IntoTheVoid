// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ClientCertificateType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ClientCertificateType
{
  public const byte rsa_sign = 1;
  public const byte dss_sign = 2;
  public const byte rsa_fixed_dh = 3;
  public const byte dss_fixed_dh = 4;
  public const byte rsa_ephemeral_dh_RESERVED = 5;
  public const byte dss_ephemeral_dh_RESERVED = 6;
  public const byte fortezza_dms_RESERVED = 20;
  public const byte ecdsa_sign = 64 /*0x40*/;
  public const byte rsa_fixed_ecdh = 65;
  public const byte ecdsa_fixed_ecdh = 66;
}
