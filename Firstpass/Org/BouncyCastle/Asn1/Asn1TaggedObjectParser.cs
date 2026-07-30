// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1TaggedObjectParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public interface Asn1TaggedObjectParser : IAsn1Convertible
{
  int TagNo { get; }

  IAsn1Convertible GetObjectParser(int tag, bool isExplicit);
}
