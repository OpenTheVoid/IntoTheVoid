// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.ZeroBytePadding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public class ZeroBytePadding : IBlockCipherPadding
{
  public string PaddingName => nameof (ZeroBytePadding);

  public void Init(SecureRandom random)
  {
  }

  public int AddPadding(byte[] input, int inOff)
  {
    int num = input.Length - inOff;
    for (; inOff < input.Length; ++inOff)
      input[inOff] = (byte) 0;
    return num;
  }

  public int PadCount(byte[] input)
  {
    int length = input.Length;
    while (length > 0 && input[length - 1] == (byte) 0)
      --length;
    return input.Length - length;
  }
}
