// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.IBufferedCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

public interface IBufferedCipher
{
  string AlgorithmName { get; }

  void Init(bool forEncryption, ICipherParameters parameters);

  int GetBlockSize();

  int GetOutputSize(int inputLen);

  int GetUpdateOutputSize(int inputLen);

  byte[] ProcessByte(byte input);

  int ProcessByte(byte input, byte[] output, int outOff);

  byte[] ProcessBytes(byte[] input);

  byte[] ProcessBytes(byte[] input, int inOff, int length);

  int ProcessBytes(byte[] input, byte[] output, int outOff);

  int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff);

  byte[] DoFinal();

  byte[] DoFinal(byte[] input);

  byte[] DoFinal(byte[] input, int inOff, int length);

  int DoFinal(byte[] output, int outOff);

  int DoFinal(byte[] input, byte[] output, int outOff);

  int DoFinal(byte[] input, int inOff, int length, byte[] output, int outOff);

  void Reset();
}
