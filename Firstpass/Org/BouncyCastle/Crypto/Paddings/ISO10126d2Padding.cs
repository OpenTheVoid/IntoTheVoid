// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.ISO10126d2Padding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public class ISO10126d2Padding : IBlockCipherPadding
{
  private SecureRandom random;

  public void Init(SecureRandom random)
  {
    this.random = random != null ? random : new SecureRandom();
  }

  public string PaddingName => "ISO10126-2";

  public int AddPadding(byte[] input, int inOff)
  {
    byte num = (byte) (input.Length - inOff);
    for (; inOff < input.Length - 1; ++inOff)
      input[inOff] = (byte) this.random.NextInt();
    input[inOff] = num;
    return (int) num;
  }

  public int PadCount(byte[] input)
  {
    int num = (int) input[input.Length - 1] & (int) byte.MaxValue;
    if (num <= input.Length)
      return num;
    throw new InvalidCipherTextException("pad block corrupted");
  }
}
