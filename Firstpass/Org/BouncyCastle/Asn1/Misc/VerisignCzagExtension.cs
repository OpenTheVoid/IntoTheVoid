// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Misc.VerisignCzagExtension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1.Misc;

public class VerisignCzagExtension(DerIA5String str) : DerIA5String(str.GetString())
{
  public override string ToString() => "VerisignCzagExtension: " + this.GetString();
}
