// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.X509.IX509Extension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Utilities.Collections;
using System;

#nullable disable
namespace Org.BouncyCastle.X509;

public interface IX509Extension
{
  ISet GetCriticalExtensionOids();

  ISet GetNonCriticalExtensionOids();

  [Obsolete("Use version taking a DerObjectIdentifier instead")]
  Asn1OctetString GetExtensionValue(string oid);

  Asn1OctetString GetExtensionValue(DerObjectIdentifier oid);
}
