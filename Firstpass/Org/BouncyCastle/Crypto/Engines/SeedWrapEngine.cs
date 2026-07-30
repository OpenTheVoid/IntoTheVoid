// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Engines.SeedWrapEngine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Engines;

public class SeedWrapEngine : Rfc3394WrapEngine
{
  public SeedWrapEngine()
    : base((IBlockCipher) new SeedEngine())
  {
  }
}
