// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsClientContextImpl
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsClientContextImpl : AbstractTlsContext, TlsClientContext, TlsContext
{
  internal TlsClientContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters)
    : base(secureRandom, securityParameters)
  {
  }

  public override bool IsServer => false;
}
