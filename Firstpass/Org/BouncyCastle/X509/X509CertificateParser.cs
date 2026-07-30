// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509CertificateParser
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

public class X509CertificateParser
{
  private static readonly PemParser PemCertParser = new PemParser("CERTIFICATE");
  private Asn1Set sData;
  private int sDataObjectCount;
  private Stream currentStream;

  private X509Certificate ReadDerCertificate(Asn1InputStream dIn)
  {
    Asn1Sequence asn1Sequence = (Asn1Sequence) dIn.ReadObject();
    if (asn1Sequence.Count <= 1 || !(asn1Sequence[0] is DerObjectIdentifier) || !asn1Sequence[0].Equals((object) PkcsObjectIdentifiers.SignedData))
      return this.CreateX509Certificate(X509CertificateStructure.GetInstance((object) asn1Sequence));
    this.sData = SignedData.GetInstance((object) Asn1Sequence.GetInstance((Asn1TaggedObject) asn1Sequence[1], true)).Certificates;
    return this.GetCertificate();
  }

  private X509Certificate GetCertificate()
  {
    if (this.sData != null)
    {
      while (this.sDataObjectCount < this.sData.Count)
      {
        object obj = (object) this.sData[this.sDataObjectCount++];
        if (obj is Asn1Sequence)
          return this.CreateX509Certificate(X509CertificateStructure.GetInstance(obj));
      }
    }
    return (X509Certificate) null;
  }

  private X509Certificate ReadPemCertificate(Stream inStream)
  {
    Asn1Sequence asn1Sequence = X509CertificateParser.PemCertParser.ReadPemObject(inStream);
    return asn1Sequence != null ? this.CreateX509Certificate(X509CertificateStructure.GetInstance((object) asn1Sequence)) : (X509Certificate) null;
  }

  protected virtual X509Certificate CreateX509Certificate(X509CertificateStructure c)
  {
    return new X509Certificate(c);
  }

  public X509Certificate ReadCertificate(byte[] input)
  {
    return this.ReadCertificate((Stream) new MemoryStream(input, false));
  }

  public ICollection ReadCertificates(byte[] input)
  {
    return this.ReadCertificates((Stream) new MemoryStream(input, false));
  }

  public X509Certificate ReadCertificate(Stream inStream)
  {
    if (inStream == null)
      throw new ArgumentNullException(nameof (inStream));
    if (!inStream.CanRead)
      throw new ArgumentException("inStream must be read-able", nameof (inStream));
    if (this.currentStream == null)
    {
      this.currentStream = inStream;
      this.sData = (Asn1Set) null;
      this.sDataObjectCount = 0;
    }
    else if (this.currentStream != inStream)
    {
      this.currentStream = inStream;
      this.sData = (Asn1Set) null;
      this.sDataObjectCount = 0;
    }
    try
    {
      if (this.sData != null)
      {
        if (this.sDataObjectCount != this.sData.Count)
          return this.GetCertificate();
        this.sData = (Asn1Set) null;
        this.sDataObjectCount = 0;
        return (X509Certificate) null;
      }
      PushbackStream pushbackStream = new PushbackStream(inStream);
      int b = pushbackStream.ReadByte();
      if (b < 0)
        return (X509Certificate) null;
      pushbackStream.Unread(b);
      return b != 48 /*0x30*/ ? this.ReadPemCertificate((Stream) pushbackStream) : this.ReadDerCertificate(new Asn1InputStream((Stream) pushbackStream));
    }
    catch (Exception ex)
    {
      throw new CertificateException("Failed to read certificate", ex);
    }
  }

  public ICollection ReadCertificates(Stream inStream)
  {
    IList arrayList = Platform.CreateArrayList();
    X509Certificate x509Certificate;
    while ((x509Certificate = this.ReadCertificate(inStream)) != null)
      arrayList.Add((object) x509Certificate);
    return (ICollection) arrayList;
  }
}
