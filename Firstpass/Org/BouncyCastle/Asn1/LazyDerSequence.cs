// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.LazyDerSequence
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1;

internal class LazyDerSequence : DerSequence
{
  private byte[] encoded;

  internal LazyDerSequence(byte[] encoded) => this.encoded = encoded;

  private void Parse()
  {
    lock (this)
    {
      if (this.encoded == null)
        return;
      Asn1InputStream asn1InputStream = (Asn1InputStream) new LazyAsn1InputStream(this.encoded);
      Asn1Object asn1Object;
      while ((asn1Object = asn1InputStream.ReadObject()) != null)
        this.AddObject((Asn1Encodable) asn1Object);
      this.encoded = (byte[]) null;
    }
  }

  public override Asn1Encodable this[int index]
  {
    get
    {
      this.Parse();
      return base[index];
    }
  }

  public override IEnumerator GetEnumerator()
  {
    this.Parse();
    return base.GetEnumerator();
  }

  public override int Count
  {
    get
    {
      this.Parse();
      return base.Count;
    }
  }

  internal override void Encode(DerOutputStream derOut)
  {
    lock (this)
    {
      if (this.encoded == null)
        base.Encode(derOut);
      else
        derOut.WriteEncoded(48 /*0x30*/, this.encoded);
    }
  }
}
