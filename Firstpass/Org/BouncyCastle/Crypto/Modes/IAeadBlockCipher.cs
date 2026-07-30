// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Modes.IAeadBlockCipher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Modes;

public interface IAeadBlockCipher
{
  string AlgorithmName { get; }

  IBlockCipher GetUnderlyingCipher();

  void Init(bool forEncryption, ICipherParameters parameters);

  int GetBlockSize();

  void ProcessAadByte(byte input);

  void ProcessAadBytes(byte[] inBytes, int inOff, int len);

  int ProcessByte(byte input, byte[] outBytes, int outOff);

  int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff);

  int DoFinal(byte[] outBytes, int outOff);

  byte[] GetMac();

  int GetUpdateOutputSize(int len);

  int GetOutputSize(int len);

  void Reset();
}
