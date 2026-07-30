// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.IStreamCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

public interface IStreamCipher
{
  string AlgorithmName { get; }

  void Init(bool forEncryption, ICipherParameters parameters);

  byte ReturnByte(byte input);

  void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff);

  void Reset();
}
