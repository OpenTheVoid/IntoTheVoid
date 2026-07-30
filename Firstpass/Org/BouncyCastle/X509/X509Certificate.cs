// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509Certificate
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Misc;
using Org.BouncyCastle.Asn1.Utilities;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.X509.Extension;
using System;
using System.Collections;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.X509;

public class X509Certificate : X509ExtensionBase
{
  private readonly X509CertificateStructure c;
  private readonly BasicConstraints basicConstraints;
  private readonly bool[] keyUsage;
  private bool hashValueSet;
  private int hashValue;

  protected X509Certificate()
  {
  }

  public X509Certificate(X509CertificateStructure c)
  {
    this.c = c;
    try
    {
      Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.19"));
      if (extensionValue != null)
        this.basicConstraints = BasicConstraints.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extensionValue));
    }
    catch (Exception ex)
    {
      throw new CertificateParsingException("cannot construct BasicConstraints: " + ex?.ToString());
    }
    try
    {
      Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.15"));
      if (extensionValue != null)
      {
        DerBitString instance = DerBitString.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extensionValue));
        byte[] bytes = instance.GetBytes();
        int num = bytes.Length * 8 - instance.PadBits;
        this.keyUsage = new bool[num < 9 ? 9 : num];
        for (int index = 0; index != num; ++index)
          this.keyUsage[index] = ((uint) bytes[index / 8] & (uint) (128 /*0x80*/ >> index % 8)) > 0U;
      }
      else
        this.keyUsage = (bool[]) null;
    }
    catch (Exception ex)
    {
      throw new CertificateParsingException("cannot construct KeyUsage: " + ex?.ToString());
    }
  }

  public virtual X509CertificateStructure CertificateStructure => this.c;

  public virtual bool IsValidNow => this.IsValid(DateTime.UtcNow);

  public virtual bool IsValid(DateTime time)
  {
    return time.CompareTo(this.NotBefore) >= 0 && time.CompareTo(this.NotAfter) <= 0;
  }

  public virtual void CheckValidity() => this.CheckValidity(DateTime.UtcNow);

  public virtual void CheckValidity(DateTime time)
  {
    if (time.CompareTo(this.NotAfter) > 0)
      throw new CertificateExpiredException("certificate expired on " + this.c.EndDate.GetTime());
    if (time.CompareTo(this.NotBefore) < 0)
      throw new CertificateNotYetValidException("certificate not valid until " + this.c.StartDate.GetTime());
  }

  public virtual int Version => this.c.Version;

  public virtual BigInteger SerialNumber => this.c.SerialNumber.Value;

  public virtual X509Name IssuerDN => this.c.Issuer;

  public virtual X509Name SubjectDN => this.c.Subject;

  public virtual DateTime NotBefore => this.c.StartDate.ToDateTime();

  public virtual DateTime NotAfter => this.c.EndDate.ToDateTime();

  public virtual byte[] GetTbsCertificate() => this.c.TbsCertificate.GetDerEncoded();

  public virtual byte[] GetSignature() => this.c.GetSignatureOctets();

  public virtual string SigAlgName
  {
    get => SignerUtilities.GetEncodingName(this.c.SignatureAlgorithm.Algorithm);
  }

  public virtual string SigAlgOid => this.c.SignatureAlgorithm.Algorithm.Id;

  public virtual byte[] GetSigAlgParams()
  {
    return this.c.SignatureAlgorithm.Parameters != null ? this.c.SignatureAlgorithm.Parameters.GetDerEncoded() : (byte[]) null;
  }

  public virtual DerBitString IssuerUniqueID => this.c.TbsCertificate.IssuerUniqueID;

  public virtual DerBitString SubjectUniqueID => this.c.TbsCertificate.SubjectUniqueID;

  public virtual bool[] GetKeyUsage()
  {
    return this.keyUsage != null ? (bool[]) this.keyUsage.Clone() : (bool[]) null;
  }

  public virtual IList GetExtendedKeyUsage()
  {
    Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.37"));
    if (extensionValue == null)
      return (IList) null;
    try
    {
      Asn1Sequence instance = Asn1Sequence.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extensionValue));
      IList arrayList = Platform.CreateArrayList();
      foreach (DerObjectIdentifier objectIdentifier in instance)
        arrayList.Add((object) objectIdentifier.Id);
      return arrayList;
    }
    catch (Exception ex)
    {
      throw new CertificateParsingException("error processing extended key usage extension", ex);
    }
  }

  public virtual int GetBasicConstraints()
  {
    if (this.basicConstraints == null || !this.basicConstraints.IsCA())
      return -1;
    return this.basicConstraints.PathLenConstraint == null ? int.MaxValue : this.basicConstraints.PathLenConstraint.IntValue;
  }

  public virtual ICollection GetSubjectAlternativeNames() => this.GetAlternativeNames("2.5.29.17");

  public virtual ICollection GetIssuerAlternativeNames() => this.GetAlternativeNames("2.5.29.18");

  protected virtual ICollection GetAlternativeNames(string oid)
  {
    Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier(oid));
    if (extensionValue == null)
      return (ICollection) null;
    GeneralNames instance = GeneralNames.GetInstance((object) X509ExtensionUtilities.FromExtensionValue(extensionValue));
    IList arrayList1 = Platform.CreateArrayList();
    foreach (GeneralName name in instance.GetNames())
    {
      IList arrayList2 = Platform.CreateArrayList();
      arrayList2.Add((object) name.TagNo);
      arrayList2.Add((object) name.Name.ToString());
      arrayList1.Add((object) arrayList2);
    }
    return (ICollection) arrayList1;
  }

  protected override X509Extensions GetX509Extensions()
  {
    return this.c.Version < 3 ? (X509Extensions) null : this.c.TbsCertificate.Extensions;
  }

  public virtual AsymmetricKeyParameter GetPublicKey()
  {
    return PublicKeyFactory.CreateKey(this.c.SubjectPublicKeyInfo);
  }

  public virtual byte[] GetEncoded() => this.c.GetDerEncoded();

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is X509Certificate x509Certificate && this.c.Equals((object) x509Certificate.c);
  }

  public override int GetHashCode()
  {
    lock (this)
    {
      if (!this.hashValueSet)
      {
        this.hashValue = this.c.GetHashCode();
        this.hashValueSet = true;
      }
    }
    return this.hashValue;
  }

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    string newLine = Platform.NewLine;
    stringBuilder.Append("  [0]         Version: ").Append(this.Version).Append(newLine);
    stringBuilder.Append("         SerialNumber: ").Append((object) this.SerialNumber).Append(newLine);
    stringBuilder.Append("             IssuerDN: ").Append((object) this.IssuerDN).Append(newLine);
    stringBuilder.Append("           Start Date: ").Append((object) this.NotBefore).Append(newLine);
    stringBuilder.Append("           Final Date: ").Append((object) this.NotAfter).Append(newLine);
    stringBuilder.Append("            SubjectDN: ").Append((object) this.SubjectDN).Append(newLine);
    stringBuilder.Append("           Public Key: ").Append((object) this.GetPublicKey()).Append(newLine);
    stringBuilder.Append("  Signature Algorithm: ").Append(this.SigAlgName).Append(newLine);
    byte[] signature = this.GetSignature();
    stringBuilder.Append("            Signature: ").Append(Hex.ToHexString(signature, 0, 20)).Append(newLine);
    for (int off = 20; off < signature.Length; off += 20)
    {
      int length = System.Math.Min(20, signature.Length - off);
      stringBuilder.Append("                       ").Append(Hex.ToHexString(signature, off, length)).Append(newLine);
    }
    X509Extensions extensions = this.c.TbsCertificate.Extensions;
    if (extensions != null)
    {
      IEnumerator enumerator = extensions.ExtensionOids.GetEnumerator();
      if (enumerator.MoveNext())
        stringBuilder.Append("       Extensions: \n");
      do
      {
        DerObjectIdentifier current = (DerObjectIdentifier) enumerator.Current;
        X509Extension x509Extension = extensions.GetExtension(current);
        if (x509Extension.Value != null)
        {
          Asn1Object asn1Object = Asn1Object.FromByteArray(x509Extension.Value.GetOctets());
          stringBuilder.Append("                       critical(").Append(x509Extension.IsCritical).Append(") ");
          try
          {
            if (current.Equals((object) X509Extensions.BasicConstraints))
              stringBuilder.Append((object) BasicConstraints.GetInstance((object) asn1Object));
            else if (current.Equals((object) X509Extensions.KeyUsage))
              stringBuilder.Append((object) KeyUsage.GetInstance((object) asn1Object));
            else if (current.Equals((object) MiscObjectIdentifiers.NetscapeCertType))
              stringBuilder.Append((object) new NetscapeCertType((DerBitString) asn1Object));
            else if (current.Equals((object) MiscObjectIdentifiers.NetscapeRevocationUrl))
              stringBuilder.Append((object) new NetscapeRevocationUrl((DerIA5String) asn1Object));
            else if (current.Equals((object) MiscObjectIdentifiers.VerisignCzagExtension))
            {
              stringBuilder.Append((object) new VerisignCzagExtension((DerIA5String) asn1Object));
            }
            else
            {
              stringBuilder.Append(current.Id);
              stringBuilder.Append(" value = ").Append(Asn1Dump.DumpAsString((Asn1Encodable) asn1Object));
            }
          }
          catch (Exception ex)
          {
            stringBuilder.Append(current.Id);
            stringBuilder.Append(" value = ").Append("*****");
          }
        }
        stringBuilder.Append(newLine);
      }
      while (enumerator.MoveNext());
    }
    return stringBuilder.ToString();
  }

  public virtual void Verify(AsymmetricKeyParameter key)
  {
    this.CheckSignature((IVerifierFactory) new Asn1VerifierFactory(this.c.SignatureAlgorithm, key));
  }

  public virtual void Verify(IVerifierFactoryProvider verifierProvider)
  {
    this.CheckSignature(verifierProvider.CreateVerifierFactory((object) this.c.SignatureAlgorithm));
  }

  protected virtual void CheckSignature(IVerifierFactory verifier)
  {
    if (!X509Certificate.IsAlgIDEqual(this.c.SignatureAlgorithm, this.c.TbsCertificate.Signature))
      throw new CertificateException("signature algorithm in TBS cert not same as outer cert");
    IStreamCalculator calculator = verifier.CreateCalculator();
    byte[] tbsCertificate = this.GetTbsCertificate();
    calculator.Stream.Write(tbsCertificate, 0, tbsCertificate.Length);
    Platform.Dispose(calculator.Stream);
    if (!((IVerifier) calculator.GetResult()).IsVerified(this.GetSignature()))
      throw new InvalidKeyException("Public key presented not for certificate signature");
  }

  private static bool IsAlgIDEqual(AlgorithmIdentifier id1, AlgorithmIdentifier id2)
  {
    if (!id1.Algorithm.Equals((object) id2.Algorithm))
      return false;
    Asn1Encodable parameters1 = id1.Parameters;
    Asn1Encodable parameters2 = id2.Parameters;
    if (parameters1 == null == (parameters2 == null))
      return object.Equals((object) parameters1, (object) parameters2);
    return parameters1 != null ? parameters1.ToAsn1Object() is Asn1Null : parameters2.ToAsn1Object() is Asn1Null;
  }
}
