// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.IBlockCipherPadding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public interface IBlockCipherPadding
{
  void Init(SecureRandom random);

  string PaddingName { get; }

  int AddPadding(byte[] input, int inOff);

  int PadCount(byte[] input);
}
