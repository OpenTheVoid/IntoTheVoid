// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Signers.IDsaKCalculator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Signers;

public interface IDsaKCalculator
{
  bool IsDeterministic { get; }

  void Init(BigInteger n, SecureRandom random);

  void Init(BigInteger n, BigInteger d, byte[] message);

  BigInteger NextK();
}
