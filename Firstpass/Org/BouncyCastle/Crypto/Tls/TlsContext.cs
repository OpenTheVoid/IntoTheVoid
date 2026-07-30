// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsContext
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsContext
{
  IRandomGenerator NonceRandomGenerator { get; }

  SecureRandom SecureRandom { get; }

  SecurityParameters SecurityParameters { get; }

  bool IsServer { get; }

  ProtocolVersion ClientVersion { get; }

  ProtocolVersion ServerVersion { get; }

  TlsSession ResumableSession { get; }

  object UserObject { get; set; }

  byte[] ExportKeyingMaterial(string asciiLabel, byte[] context_value, int length);
}
