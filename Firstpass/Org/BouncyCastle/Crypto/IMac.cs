// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.IMac
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto;

public interface IMac
{
  void Init(ICipherParameters parameters);

  string AlgorithmName { get; }

  int GetMacSize();

  void Update(byte input);

  void BlockUpdate(byte[] input, int inOff, int len);

  int DoFinal(byte[] output, int outOff);

  void Reset();
}
