// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ListElementDefinition
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink.Parsed;

public class ListElementDefinition : Object
{
  public Identifier identifier;
  public int? explicitValue;
  public int seriesValue;
  public bool inInitialList;

  public string name => this.identifier?.name;

  public string fullName
  {
    get
    {
      ListDefinition parent = this.parent as ListDefinition;
      if ((Object) parent == (Object) null)
        throw new Exception("Can't get full name without a parent list");
      return $"{parent.identifier?.ToString()}.{this.name}";
    }
  }

  public ListElementDefinition(Identifier identifier, bool inInitialList, int? explicitValue = null)
  {
    this.identifier = identifier;
    this.inInitialList = inInitialList;
    this.explicitValue = explicitValue;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject() => throw new NotImplementedException();

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    context.CheckForNamingCollisions((Object) this, this.identifier, Story.SymbolType.ListItem);
  }

  public override string typeName => "List element";
}
