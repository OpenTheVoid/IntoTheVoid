// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsECDsaSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDsaSigner : TlsDsaSigner
{
  public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
  {
    return publicKey is ECPublicKeyParameters;
  }

  protected override IDsa CreateDsaImpl(byte hashAlgorithm)
  {
    return (IDsa) new ECDsaSigner((IDsaKCalculator) new HMacDsaKCalculator(TlsUtilities.CreateHash(hashAlgorithm)));
  }

  protected override byte SignatureAlgorithm => 3;
}
