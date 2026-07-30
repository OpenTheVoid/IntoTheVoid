// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ExporterLabel
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ExporterLabel
{
  public const string client_finished = "client finished";
  public const string server_finished = "server finished";
  public const string master_secret = "master secret";
  public const string key_expansion = "key expansion";
  public const string client_EAP_encryption = "client EAP encryption";
  public const string ttls_keying_material = "ttls keying material";
  public const string ttls_challenge = "ttls challenge";
  public const string dtls_srtp = "EXTRACTOR-dtls_srtp";
  public static readonly string extended_master_secret = "extended master secret";
}
