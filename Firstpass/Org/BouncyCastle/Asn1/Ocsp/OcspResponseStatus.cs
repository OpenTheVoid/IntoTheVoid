// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Ocsp.OcspResponseStatus
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1.Ocsp;

public class OcspResponseStatus : DerEnumerated
{
  public const int Successful = 0;
  public const int MalformedRequest = 1;
  public const int InternalError = 2;
  public const int TryLater = 3;
  public const int SignatureRequired = 5;
  public const int Unauthorized = 6;

  public OcspResponseStatus(int value)
    : base(value)
  {
  }

  public OcspResponseStatus(DerEnumerated value)
    : base(value.Value.IntValue)
  {
  }
}
