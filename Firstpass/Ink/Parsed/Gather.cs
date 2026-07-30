// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Gather
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class Gather : Object, IWeavePoint, INamedContent
{
  public string name => this.identifier?.name;

  public Identifier identifier { get; set; }

  public int indentationDepth { get; protected set; }

  public Container runtimeContainer => (Container) this.runtimeObject;

  public Gather(Identifier identifier, int indentationDepth)
  {
    this.identifier = identifier;
    this.indentationDepth = indentationDepth;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container runtimeObject = new Container();
    runtimeObject.name = this.name;
    if (this.story.countAllVisits)
      runtimeObject.visitsShouldBeCounted = true;
    runtimeObject.countingAtStartOnly = true;
    if (this.content != null)
    {
      foreach (Object @object in this.content)
        runtimeObject.AddContent(@object.runtimeObject);
    }
    return (Ink.Runtime.Object) runtimeObject;
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (this.identifier == null || this.identifier.name.Length <= 0)
      return;
    context.CheckForNamingCollisions((Object) this, this.identifier, Story.SymbolType.SubFlowAndWeave);
  }
}
