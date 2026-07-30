// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.X509ExtensionBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities.Collections;
using System;

#nullable disable
namespace Org.BouncyCastle.X509;

public abstract class X509ExtensionBase : IX509Extension
{
  protected abstract X509Extensions GetX509Extensions();

  protected virtual ISet GetExtensionOids(bool critical)
  {
    X509Extensions x509Extensions = this.GetX509Extensions();
    if (x509Extensions == null)
      return (ISet) null;
    HashSet extensionOids = new HashSet();
    foreach (DerObjectIdentifier extensionOid in x509Extensions.ExtensionOids)
    {
      if (x509Extensions.GetExtension(extensionOid).IsCritical == critical)
        extensionOids.Add((object) extensionOid.Id);
    }
    return (ISet) extensionOids;
  }

  public virtual ISet GetNonCriticalExtensionOids() => this.GetExtensionOids(false);

  public virtual ISet GetCriticalExtensionOids() => this.GetExtensionOids(true);

  [Obsolete("Use version taking a DerObjectIdentifier instead")]
  public Asn1OctetString GetExtensionValue(string oid)
  {
    return this.GetExtensionValue(new DerObjectIdentifier(oid));
  }

  public virtual Asn1OctetString GetExtensionValue(DerObjectIdentifier oid)
  {
    X509Extensions x509Extensions = this.GetX509Extensions();
    if (x509Extensions != null)
    {
      X509Extension x509Extension = x509Extensions.GetExtension(oid);
      if (x509Extension != null)
        return x509Extension.Value;
    }
    return (Asn1OctetString) null;
  }
}
