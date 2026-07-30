// Decompiled with JetBrains decompiler
// Type: BestHTTP.Authentication.Credentials
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.Authentication;

public sealed class Credentials
{
  public AuthenticationTypes Type { get; private set; }

  public string UserName { get; private set; }

  public string Password { get; private set; }

  public Credentials(string userName, string password)
    : this(AuthenticationTypes.Unknown, userName, password)
  {
  }

  public Credentials(AuthenticationTypes type, string userName, string password)
  {
    this.Type = type;
    this.UserName = userName;
    this.Password = password;
  }
}
