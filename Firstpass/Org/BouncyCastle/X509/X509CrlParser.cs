// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509CrlParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.X509;

public class X509CrlParser
{
  private static readonly PemParser PemCrlParser = new PemParser("CRL");
  private readonly bool lazyAsn1;
  private Asn1Set sCrlData;
  private int sCrlDataObjectCount;
  private Stream currentCrlStream;

  public X509CrlParser()
    : this(false)
  {
  }

  public X509CrlParser(bool lazyAsn1) => this.lazyAsn1 = lazyAsn1;

  private X509Crl ReadPemCrl(Stream inStream)
  {
    Asn1Sequence asn1Sequence = X509CrlParser.PemCrlParser.ReadPemObject(inStream);
    return asn1Sequence != null ? this.CreateX509Crl(CertificateList.GetInstance((object) asn1Sequence)) : (X509Crl) null;
  }

  private X509Crl ReadDerCrl(Asn1InputStream dIn)
  {
    Asn1Sequence asn1Sequence = (Asn1Sequence) dIn.ReadObject();
    if (asn1Sequence.Count <= 1 || !(asn1Sequence[0] is DerObjectIdentifier) || !asn1Sequence[0].Equals((object) PkcsObjectIdentifiers.SignedData))
      return this.CreateX509Crl(CertificateList.GetInstance((object) asn1Sequence));
    this.sCrlData = SignedData.GetInstance((object) Asn1Sequence.GetInstance((Asn1TaggedObject) asn1Sequence[1], true)).Crls;
    return this.GetCrl();
  }

  private X509Crl GetCrl()
  {
    return this.sCrlData == null || this.sCrlDataObjectCount >= this.sCrlData.Count ? (X509Crl) null : this.CreateX509Crl(CertificateList.GetInstance((object) this.sCrlData[this.sCrlDataObjectCount++]));
  }

  protected virtual X509Crl CreateX509Crl(CertificateList c) => new X509Crl(c);

  public X509Crl ReadCrl(byte[] input) => this.ReadCrl((Stream) new MemoryStream(input, false));

  public ICollection ReadCrls(byte[] input)
  {
    return this.ReadCrls((Stream) new MemoryStream(input, false));
  }

  public X509Crl ReadCrl(Stream inStream)
  {
    if (inStream == null)
      throw new ArgumentNullException(nameof (inStream));
    if (!inStream.CanRead)
      throw new ArgumentException("inStream must be read-able", nameof (inStream));
    if (this.currentCrlStream == null)
    {
      this.currentCrlStream = inStream;
      this.sCrlData = (Asn1Set) null;
      this.sCrlDataObjectCount = 0;
    }
    else if (this.currentCrlStream != inStream)
    {
      this.currentCrlStream = inStream;
      this.sCrlData = (Asn1Set) null;
      this.sCrlDataObjectCount = 0;
    }
    try
    {
      if (this.sCrlData != null)
      {
        if (this.sCrlDataObjectCount != this.sCrlData.Count)
          return this.GetCrl();
        this.sCrlData = (Asn1Set) null;
        this.sCrlDataObjectCount = 0;
        return (X509Crl) null;
      }
      PushbackStream pushbackStream = new PushbackStream(inStream);
      int b = pushbackStream.ReadByte();
      if (b < 0)
        return (X509Crl) null;
      pushbackStream.Unread(b);
      return b != 48 /*0x30*/ ? this.ReadPemCrl((Stream) pushbackStream) : this.ReadDerCrl(this.lazyAsn1 ? (Asn1InputStream) new LazyAsn1InputStream((Stream) pushbackStream) : new Asn1InputStream((Stream) pushbackStream));
    }
    catch (CrlException ex)
    {
      throw ex;
    }
    catch (Exception ex)
    {
      throw new CrlException(ex.ToString());
    }
  }

  public ICollection ReadCrls(Stream inStream)
  {
    IList arrayList = Platform.CreateArrayList();
    X509Crl x509Crl;
    while ((x509Crl = this.ReadCrl(inStream)) != null)
      arrayList.Add((object) x509Crl);
    return (ICollection) arrayList;
  }
}
