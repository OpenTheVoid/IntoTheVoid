// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerStringBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class DerStringBase : Asn1Object, IAsn1String
{
  public abstract string GetString();

  public override string ToString() => this.GetString();

  protected override int Asn1GetHashCode() => this.GetString().GetHashCode();
}
