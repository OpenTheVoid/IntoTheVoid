// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.ISO7816d4Padding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public class ISO7816d4Padding : IBlockCipherPadding
{
  public void Init(SecureRandom random)
  {
  }

  public string PaddingName => "ISO7816-4";

  public int AddPadding(byte[] input, int inOff)
  {
    int num = input.Length - inOff;
    input[inOff] = (byte) 128 /*0x80*/;
    for (++inOff; inOff < input.Length; ++inOff)
      input[inOff] = (byte) 0;
    return num;
  }

  public int PadCount(byte[] input)
  {
    int index = input.Length - 1;
    while (index > 0 && input[index] == (byte) 0)
      --index;
    if (input[index] != (byte) 128 /*0x80*/)
      throw new InvalidCipherTextException("pad block corrupted");
    return input.Length - index;
  }
}
