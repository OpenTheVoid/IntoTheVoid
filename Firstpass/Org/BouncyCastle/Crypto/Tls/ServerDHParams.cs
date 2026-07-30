// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ServerDHParams
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class ServerDHParams
{
  protected readonly DHPublicKeyParameters mPublicKey;

  public ServerDHParams(DHPublicKeyParameters publicKey)
  {
    this.mPublicKey = publicKey != null ? publicKey : throw new ArgumentNullException(nameof (publicKey));
  }

  public virtual DHPublicKeyParameters PublicKey => this.mPublicKey;

  public virtual void Encode(Stream output)
  {
    DHParameters parameters = this.mPublicKey.Parameters;
    BigInteger y = this.mPublicKey.Y;
    TlsDHUtilities.WriteDHParameter(parameters.P, output);
    TlsDHUtilities.WriteDHParameter(parameters.G, output);
    TlsDHUtilities.WriteDHParameter(y, output);
  }

  public static ServerDHParams Parse(Stream input)
  {
    BigInteger p = TlsDHUtilities.ReadDHParameter(input);
    BigInteger g = TlsDHUtilities.ReadDHParameter(input);
    return new ServerDHParams(TlsDHUtilities.ValidateDHPublicKey(new DHPublicKeyParameters(TlsDHUtilities.ReadDHParameter(input), new DHParameters(p, g))));
  }
}
