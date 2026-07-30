// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ECBasisType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ECBasisType
{
  public const byte ec_basis_trinomial = 1;
  public const byte ec_basis_pentanomial = 2;

  public static bool IsValid(byte ecBasisType)
  {
    return ecBasisType >= (byte) 1 && ecBasisType <= (byte) 2;
  }
}
