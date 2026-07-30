// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.AuthorWarning
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Parsed;

public class AuthorWarning : Object
{
  public string warningMessage;

  public AuthorWarning(string message) => this.warningMessage = message;

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    this.Warning(this.warningMessage);
    return (Ink.Runtime.Object) null;
  }
}
