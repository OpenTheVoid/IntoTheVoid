// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.IDsa
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;

#nullable disable
namespace Org.BouncyCastle.Crypto;

public interface IDsa
{
  string AlgorithmName { get; }

  void Init(bool forSigning, ICipherParameters parameters);

  BigInteger[] GenerateSignature(byte[] message);

  bool VerifySignature(byte[] message, BigInteger r, BigInteger s);
}
