// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ExternalDeclaration
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class ExternalDeclaration : Object, INamedContent
{
  public string name => this.identifier?.name;

  public Identifier identifier { get; set; }

  public List<string> argumentNames { get; set; }

  public ExternalDeclaration(Identifier identifier, List<string> argumentNames)
  {
    this.identifier = identifier;
    this.argumentNames = argumentNames;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    this.story.AddExternal(this);
    return (Ink.Runtime.Object) null;
  }
}
