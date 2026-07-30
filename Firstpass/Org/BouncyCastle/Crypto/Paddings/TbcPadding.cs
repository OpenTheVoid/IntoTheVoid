// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Paddings.TbcPadding
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Paddings;

public class TbcPadding : IBlockCipherPadding
{
  public string PaddingName => "TBC";

  public virtual void Init(SecureRandom random)
  {
  }

  public virtual int AddPadding(byte[] input, int inOff)
  {
    int num1 = input.Length - inOff;
    byte num2 = inOff <= 0 ? (((int) input[input.Length - 1] & 1) == 0 ? byte.MaxValue : (byte) 0) : (((int) input[inOff - 1] & 1) == 0 ? byte.MaxValue : (byte) 0);
    for (; inOff < input.Length; ++inOff)
      input[inOff] = num2;
    return num1;
  }

  public virtual int PadCount(byte[] input)
  {
    byte num1 = input[input.Length - 1];
    int num2 = input.Length - 1;
    while (num2 > 0 && (int) input[num2 - 1] == (int) num1)
      --num2;
    return input.Length - num2;
  }
}
