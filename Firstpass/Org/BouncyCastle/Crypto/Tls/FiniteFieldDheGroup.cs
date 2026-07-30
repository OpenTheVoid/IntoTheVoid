// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.FiniteFieldDheGroup
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class FiniteFieldDheGroup
{
  public const byte ffdhe2432 = 0;
  public const byte ffdhe3072 = 1;
  public const byte ffdhe4096 = 2;
  public const byte ffdhe6144 = 3;
  public const byte ffdhe8192 = 4;

  public static bool IsValid(byte group) => group >= (byte) 0 && group <= (byte) 4;
}
