// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.VariableReference
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Parsed;

public class VariableReference : Expression
{
  private Identifier _singleIdentifier;
  public List<Identifier> pathIdentifiers;
  public bool isConstantReference;
  public bool isListItemReference;
  private Ink.Runtime.VariableReference _runtimeVarRef;

  public string name { get; private set; }

  public Identifier identifier
  {
    get
    {
      if (this.pathIdentifiers == null || this.pathIdentifiers.Count == 0)
        return (Identifier) null;
      if (this._singleIdentifier == null)
      {
        string str = string.Join(".", this.path.ToArray());
        DebugMetadata debugMetadata = this.pathIdentifiers.Aggregate<Identifier, DebugMetadata>(this.pathIdentifiers.First<Identifier>().debugMetadata, (Func<DebugMetadata, Identifier, DebugMetadata>) ((acc, id) => acc.Merge(id.debugMetadata)));
        this._singleIdentifier = new Identifier()
        {
          name = str,
          debugMetadata = debugMetadata
        };
      }
      return this._singleIdentifier;
    }
  }

  public List<string> path { get; private set; }

  public Ink.Runtime.VariableReference runtimeVarRef => this._runtimeVarRef;

  public VariableReference(List<Identifier> pathIdentifiers)
  {
    this.pathIdentifiers = pathIdentifiers;
    this.path = pathIdentifiers.Select<Identifier, string>((Func<Identifier, string>) (id => id?.name)).ToList<string>();
    this.name = string.Join<Identifier>(".", (IEnumerable<Identifier>) pathIdentifiers);
  }

  public override void GenerateIntoContainer(Container container)
  {
    Expression expression = (Expression) null;
    if (this.story.constants.TryGetValue(this.name, out expression))
    {
      expression.GenerateConstantIntoContainer(container);
      this.isConstantReference = true;
    }
    else
    {
      this._runtimeVarRef = new Ink.Runtime.VariableReference(this.name);
      if (this.path.Count == 1 || this.path.Count == 2)
      {
        string listName = (string) null;
        string itemName;
        if (this.path.Count == 1)
        {
          itemName = this.path[0];
        }
        else
        {
          listName = this.path[0];
          itemName = this.path[1];
        }
        if ((bool) (Object) this.story.ResolveListItem(listName, itemName, (Object) this))
          this.isListItemReference = true;
      }
      container.AddContent((Ink.Runtime.Object) this._runtimeVarRef);
    }
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (this.isConstantReference || this.isListItemReference)
      return;
    Path path = new Path(this.pathIdentifiers);
    Object @object = path.ResolveFromContext((Object) this);
    if ((bool) @object)
    {
      @object.containerForCounting.visitsShouldBeCounted = true;
      if ((Ink.Runtime.Object) this._runtimeVarRef == (Ink.Runtime.Object) null)
        return;
      this._runtimeVarRef.pathForCount = @object.runtimePath;
      this._runtimeVarRef.name = (string) null;
      FlowBase flowBase = @object as FlowBase;
      if (!(bool) (Object) flowBase || !flowBase.isFunction || !(this.parent is Weave) && !(this.parent is ContentList) && !(this.parent is FlowBase))
        return;
      this.Warning($"'{flowBase.identifier?.ToString()}' being used as read count rather than being called as function. Perhaps you intended to write {flowBase.name}()");
    }
    else if (this.path.Count > 1)
    {
      string message = "Could not find target for read count: " + path?.ToString();
      if (this.path.Count <= 2)
        message = $"{message}, or couldn't find list item with the name {string.Join(",", this.path.ToArray())}";
      this.Error(message);
    }
    else
    {
      if (context.ResolveVariableWithName(this.name, (Object) this).found)
        return;
      this.Error("Unresolved variable: " + this.ToString(), (Object) this);
    }
  }

  public override string ToString() => string.Join(".", this.path.ToArray());
}
