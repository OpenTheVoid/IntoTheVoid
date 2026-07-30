// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Path
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Parsed;

public class Path
{
  private string _dotSeparatedComponents;
  private FlowLevel? _baseTargetLevel;

  public FlowLevel baseTargetLevel
  {
    get => this.baseLevelIsAmbiguous ? FlowLevel.Story : this._baseTargetLevel.Value;
  }

  public bool baseLevelIsAmbiguous => !this._baseTargetLevel.HasValue;

  public string firstComponent
  {
    get
    {
      return this.components == null || this.components.Count == 0 ? (string) null : this.components[0].name;
    }
  }

  public int numberOfComponents => this.components.Count;

  public string dotSeparatedComponents
  {
    get
    {
      if (this._dotSeparatedComponents == null)
        this._dotSeparatedComponents = string.Join(".", this.components.Select<Identifier, string>((Func<Identifier, string>) (c => c?.name)));
      return this._dotSeparatedComponents;
    }
  }

  public List<Identifier> components { get; }

  public Path(FlowLevel baseFlowLevel, List<Identifier> components)
  {
    this._baseTargetLevel = new FlowLevel?(baseFlowLevel);
    this.components = components;
  }

  public Path(List<Identifier> components)
  {
    this._baseTargetLevel = new FlowLevel?();
    this.components = components;
  }

  public Path(Identifier ambiguousName)
  {
    this._baseTargetLevel = new FlowLevel?();
    this.components = new List<Identifier>();
    this.components.Add(ambiguousName);
  }

  public override string ToString()
  {
    if (this.components != null && this.components.Count != 0)
      return "-> " + this.dotSeparatedComponents;
    return this.baseTargetLevel == FlowLevel.WeavePoint ? "-> <next gather point>" : "<invalid Path>";
  }

  public Object ResolveFromContext(Object context)
  {
    if (this.components == null || this.components.Count == 0)
      return (Object) null;
    Object rootTarget = this.ResolveBaseTarget(context);
    if (rootTarget == (Object) null)
      return (Object) null;
    return this.components.Count > 1 ? this.ResolveTailComponents(rootTarget) : rootTarget;
  }

  private Object ResolveBaseTarget(Object originalContext)
  {
    string firstComponent = this.firstComponent;
    for (Object context = originalContext; context != (Object) null; context = context.parent)
    {
      bool forceDeepSearch = context == originalContext;
      Object childFromContext = this.TryGetChildFromContext(context, firstComponent, new FlowLevel?(), forceDeepSearch);
      if (childFromContext != (Object) null)
        return childFromContext;
    }
    return (Object) null;
  }

  private Object ResolveTailComponents(Object rootTarget)
  {
    Object context = rootTarget;
    for (int index = 1; index < this.components.Count; ++index)
    {
      string name = this.components[index].name;
      FlowBase flowBase = context as FlowBase;
      FlowLevel flowLevel = !((Object) flowBase != (Object) null) ? FlowLevel.WeavePoint : flowBase.flowLevel + 1;
      context = this.TryGetChildFromContext(context, name, new FlowLevel?(flowLevel));
      if (context == (Object) null)
        break;
    }
    return context;
  }

  private Object TryGetChildFromContext(
    Object context,
    string childName,
    FlowLevel? minimumLevel,
    bool forceDeepSearch = false)
  {
    bool flag = !minimumLevel.HasValue;
    Weave weave = context as Weave;
    if ((Object) weave != (Object) null)
    {
      if (!flag)
      {
        FlowLevel? nullable = minimumLevel;
        FlowLevel flowLevel = FlowLevel.WeavePoint;
        if (!((nullable ?? default) == flowLevel & nullable.HasValue))
          goto label_4;
      }
      return (Object) weave.WeavePointNamed(childName);
    }
label_4:
    FlowBase flowBase = context as FlowBase;
    if (!((Object) flowBase != (Object) null))
      return (Object) null;
    bool deepSearch = forceDeepSearch || flowBase.flowLevel == FlowLevel.Knot;
    return flowBase.ContentWithNameAtLevel(childName, minimumLevel, deepSearch);
  }
}
