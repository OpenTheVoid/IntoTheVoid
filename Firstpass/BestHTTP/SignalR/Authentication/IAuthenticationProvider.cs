// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Authentication.IAuthenticationProvider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SignalR.Authentication;

public interface IAuthenticationProvider
{
  bool IsPreAuthRequired { get; }

  event OnAuthenticationSuccededDelegate OnAuthenticationSucceded;

  event OnAuthenticationFailedDelegate OnAuthenticationFailed;

  void StartAuthentication();

  void PrepareRequest(HTTPRequest request, RequestTypes type);
}
