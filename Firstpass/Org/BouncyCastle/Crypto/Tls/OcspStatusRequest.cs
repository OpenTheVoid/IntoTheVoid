// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.OcspStatusRequest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class OcspStatusRequest
{
  protected readonly IList mResponderIDList;
  protected readonly X509Extensions mRequestExtensions;

  public OcspStatusRequest(IList responderIDList, X509Extensions requestExtensions)
  {
    this.mResponderIDList = responderIDList;
    this.mRequestExtensions = requestExtensions;
  }

  public virtual IList ResponderIDList => this.mResponderIDList;

  public virtual X509Extensions RequestExtensions => this.mRequestExtensions;

  public virtual void Encode(Stream output)
  {
    if (this.mResponderIDList == null || this.mResponderIDList.Count < 1)
    {
      TlsUtilities.WriteUint16(0, output);
    }
    else
    {
      MemoryStream output1 = new MemoryStream();
      for (int index = 0; index < this.mResponderIDList.Count; ++index)
        TlsUtilities.WriteOpaque16(((Asn1Encodable) this.mResponderIDList[index]).GetEncoded("DER"), (Stream) output1);
      TlsUtilities.CheckUint16(output1.Length);
      TlsUtilities.WriteUint16((int) output1.Length, output);
      output1.WriteTo(output);
    }
    if (this.mRequestExtensions == null)
    {
      TlsUtilities.WriteUint16(0, output);
    }
    else
    {
      byte[] encoded = this.mRequestExtensions.GetEncoded("DER");
      TlsUtilities.CheckUint16(encoded.Length);
      TlsUtilities.WriteUint16(encoded.Length, output);
      output.Write(encoded, 0, encoded.Length);
    }
  }

  public static OcspStatusRequest Parse(Stream input)
  {
    IList arrayList = Platform.CreateArrayList();
    int length1 = TlsUtilities.ReadUint16(input);
    if (length1 > 0)
    {
      MemoryStream input1 = new MemoryStream(TlsUtilities.ReadFully(length1, input), false);
      do
      {
        ResponderID instance = ResponderID.GetInstance((object) TlsUtilities.ReadDerObject(TlsUtilities.ReadOpaque16((Stream) input1)));
        arrayList.Add((object) instance);
      }
      while (input1.Position < input1.Length);
    }
    X509Extensions requestExtensions = (X509Extensions) null;
    int length2 = TlsUtilities.ReadUint16(input);
    if (length2 > 0)
      requestExtensions = X509Extensions.GetInstance((object) TlsUtilities.ReadDerObject(TlsUtilities.ReadFully(length2, input)));
    return new OcspStatusRequest(arrayList, requestExtensions);
  }
}
