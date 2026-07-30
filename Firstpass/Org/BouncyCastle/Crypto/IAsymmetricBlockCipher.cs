// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.IAsymmetricBlockCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

public interface IAsymmetricBlockCipher
{
  string AlgorithmName { get; }

  void Init(bool forEncryption, ICipherParameters parameters);

  int GetInputBlockSize();

  int GetOutputBlockSize();

  byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen);
}
