// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.Pkcs7Padding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public class Pkcs7Padding : IBlockCipherPadding
{
  public void Init(SecureRandom random)
  {
  }

  public string PaddingName => "PKCS7";

  public int AddPadding(byte[] input, int inOff)
  {
    byte num = (byte) (input.Length - inOff);
    for (; inOff < input.Length; ++inOff)
      input[inOff] = num;
    return (int) num;
  }

  public int PadCount(byte[] input)
  {
    byte num1 = input[input.Length - 1];
    int num2 = (int) num1;
    if (num2 < 1 || num2 > input.Length)
      throw new InvalidCipherTextException("pad block corrupted");
    for (int index = 2; index <= num2; ++index)
    {
      if ((int) input[input.Length - index] != (int) num1)
        throw new InvalidCipherTextException("pad block corrupted");
    }
    return num2;
  }
}
