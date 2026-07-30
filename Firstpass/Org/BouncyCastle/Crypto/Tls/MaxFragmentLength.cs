// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.MaxFragmentLength
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class MaxFragmentLength
{
  public const byte pow2_9 = 1;
  public const byte pow2_10 = 2;
  public const byte pow2_11 = 3;
  public const byte pow2_12 = 4;

  public static bool IsValid(byte maxFragmentLength)
  {
    return maxFragmentLength >= (byte) 1 && maxFragmentLength <= (byte) 4;
  }
}
