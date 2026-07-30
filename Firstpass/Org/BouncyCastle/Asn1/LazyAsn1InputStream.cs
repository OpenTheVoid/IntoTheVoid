// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.LazyAsn1InputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class LazyAsn1InputStream : Asn1InputStream
{
  public LazyAsn1InputStream(byte[] input)
    : base(input)
  {
  }

  public LazyAsn1InputStream(Stream inputStream)
    : base(inputStream)
  {
  }

  internal override DerSequence CreateDerSequence(DefiniteLengthInputStream dIn)
  {
    return (DerSequence) new LazyDerSequence(dIn.ToArray());
  }

  internal override DerSet CreateDerSet(DefiniteLengthInputStream dIn)
  {
    return (DerSet) new LazyDerSet(dIn.ToArray());
  }
}
