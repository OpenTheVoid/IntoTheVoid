// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPProxy
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Authentication;
using System;

#nullable disable
namespace BestHTTP;

public sealed class HTTPProxy
{
  public Uri Address { get; set; }

  public Credentials Credentials { get; set; }

  public bool IsTransparent { get; set; }

  public bool SendWholeUri { get; set; }

  public bool NonTransparentForHTTPS { get; set; }

  public HTTPProxy(Uri address)
    : this(address, (Credentials) null, false)
  {
  }

  public HTTPProxy(Uri address, Credentials credentials)
    : this(address, credentials, false)
  {
  }

  public HTTPProxy(Uri address, Credentials credentials, bool isTransparent)
    : this(address, credentials, isTransparent, true)
  {
  }

  public HTTPProxy(Uri address, Credentials credentials, bool isTransparent, bool sendWholeUri)
    : this(address, credentials, isTransparent, true, true)
  {
  }

  public HTTPProxy(
    Uri address,
    Credentials credentials,
    bool isTransparent,
    bool sendWholeUri,
    bool nonTransparentForHTTPS)
  {
    this.Address = address;
    this.Credentials = credentials;
    this.IsTransparent = isTransparent;
    this.SendWholeUri = sendWholeUri;
    this.NonTransparentForHTTPS = nonTransparentForHTTPS;
  }
}
