// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Prng.IRandomGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Prng;

public interface IRandomGenerator
{
  void AddSeedMaterial(byte[] seed);

  void AddSeedMaterial(long seed);

  void NextBytes(byte[] bytes);

  void NextBytes(byte[] bytes, int start, int len);
}
