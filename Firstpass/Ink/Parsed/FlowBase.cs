// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.FlowBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public abstract class FlowBase : Object, INamedContent
{
  public Dictionary<string, VariableAssignment> variableDeclarations;
  private Weave _rootWeave;
  private Dictionary<string, FlowBase> _subFlowsByName;
  private Ink.Runtime.Divert _startingSubFlowDivert;
  private Ink.Runtime.Object _startingSubFlowRuntime;
  private FlowBase _firstChildFlow;

  public string name => this.identifier?.name;

  public Identifier identifier { get; set; }

  public List<FlowBase.Argument> arguments { get; protected set; }

  public bool hasParameters => this.arguments != null && this.arguments.Count > 0;

  public abstract FlowLevel flowLevel { get; }

  public bool isFunction { get; protected set; }

  public FlowBase(
    Identifier name = null,
    List<Object> topLevelObjects = null,
    List<FlowBase.Argument> arguments = null,
    bool isFunction = false,
    bool isIncludedStory = false)
  {
    this.identifier = name;
    if (topLevelObjects == null)
      topLevelObjects = new List<Object>();
    this.PreProcessTopLevelObjects(topLevelObjects);
    topLevelObjects = this.SplitWeaveAndSubFlowContent(topLevelObjects, this is Story && !isIncludedStory);
    this.AddContent<Object>(topLevelObjects);
    this.arguments = arguments;
    this.isFunction = isFunction;
    this.variableDeclarations = new Dictionary<string, VariableAssignment>();
  }

  private List<Object> SplitWeaveAndSubFlowContent(List<Object> contentObjs, bool isRootStory)
  {
    List<Object> cont = new List<Object>();
    List<Object> collection = new List<Object>();
    this._subFlowsByName = new Dictionary<string, FlowBase>();
    foreach (Object contentObj in contentObjs)
    {
      FlowBase flowBase = contentObj as FlowBase;
      if ((bool) (Object) flowBase)
      {
        if ((Object) this._firstChildFlow == (Object) null)
          this._firstChildFlow = flowBase;
        collection.Add(contentObj);
        this._subFlowsByName[flowBase.identifier?.name] = flowBase;
      }
      else
        cont.Add(contentObj);
    }
    if (isRootStory)
    {
      cont.Add((Object) new Gather((Identifier) null, 1));
      cont.Add((Object) new Divert(new Path(Identifier.Done)));
    }
    List<Object> objectList = new List<Object>();
    if (cont.Count > 0)
    {
      this._rootWeave = new Weave(cont, 0);
      objectList.Add((Object) this._rootWeave);
    }
    if (collection.Count > 0)
      objectList.AddRange((IEnumerable<Object>) collection);
    return objectList;
  }

  protected virtual void PreProcessTopLevelObjects(List<Object> topLevelObjects)
  {
  }

  public FlowBase.VariableResolveResult ResolveVariableWithName(string varName, Object fromNode)
  {
    FlowBase.VariableResolveResult variableResolveResult = new FlowBase.VariableResolveResult();
    FlowBase flowBase = fromNode == (Object) null ? this : fromNode.ClosestFlowBase();
    if (flowBase.arguments != null)
    {
      foreach (FlowBase.Argument obj in flowBase.arguments)
      {
        if (obj.identifier.name.Equals(varName))
        {
          variableResolveResult.found = true;
          variableResolveResult.isArgument = true;
          variableResolveResult.ownerFlow = flowBase;
          return variableResolveResult;
        }
      }
    }
    Story story = this.story;
    if ((Object) flowBase != (Object) story && flowBase.variableDeclarations.ContainsKey(varName))
    {
      variableResolveResult.found = true;
      variableResolveResult.ownerFlow = flowBase;
      variableResolveResult.isTemporary = true;
      return variableResolveResult;
    }
    if (story.variableDeclarations.ContainsKey(varName))
    {
      variableResolveResult.found = true;
      variableResolveResult.ownerFlow = (FlowBase) story;
      variableResolveResult.isGlobal = true;
      return variableResolveResult;
    }
    variableResolveResult.found = false;
    return variableResolveResult;
  }

  public void TryAddNewVariableDeclaration(VariableAssignment varDecl)
  {
    string variableName = varDecl.variableName;
    if (this.variableDeclarations.ContainsKey(variableName))
    {
      string str = "";
      if (this.variableDeclarations[variableName].debugMetadata != null)
        str = $" ({this.variableDeclarations[variableName].debugMetadata?.ToString()})";
      this.Error($"found declaration variable '{variableName}' that was already declared{str}", (Object) varDecl);
    }
    else
      this.variableDeclarations[varDecl.variableName] = varDecl;
  }

  public void ResolveWeavePointNaming()
  {
    if ((bool) (Object) this._rootWeave)
      this._rootWeave.ResolveWeavePointNaming();
    if (this._subFlowsByName == null)
      return;
    foreach (KeyValuePair<string, FlowBase> keyValuePair in this._subFlowsByName)
      keyValuePair.Value.ResolveWeavePointNaming();
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Return source1 = (Return) null;
    if (this.isFunction)
      this.CheckForDisallowedFunctionFlowControl();
    else if (this.flowLevel == FlowLevel.Knot || this.flowLevel == FlowLevel.Stitch)
    {
      source1 = this.Find<Return>();
      if ((Object) source1 != (Object) null)
        this.Error($"Return statements can only be used in knots that are declared as functions: == function {this.identifier?.ToString()} ==", (Object) source1);
    }
    Container container = new Container();
    container.name = this.identifier?.name;
    if (this.story.countAllVisits)
      container.visitsShouldBeCounted = true;
    this.GenerateArgumentVariableAssignments(container);
    for (int index = 0; this.content != null && index < this.content.Count; ++index)
    {
      Object @object = this.content[index];
      if (@object is FlowBase)
      {
        FlowBase source2 = (FlowBase) @object;
        Ink.Runtime.Object runtimeObject = source2.runtimeObject;
        if (index == 0 && !source2.hasParameters && this.flowLevel == FlowLevel.Knot)
        {
          this._startingSubFlowDivert = new Ink.Runtime.Divert();
          container.AddContent((Ink.Runtime.Object) this._startingSubFlowDivert);
          this._startingSubFlowRuntime = runtimeObject;
        }
        Ink.Runtime.INamedContent namedContentObj = (Ink.Runtime.INamedContent) runtimeObject;
        Ink.Runtime.INamedContent namedContent = (Ink.Runtime.INamedContent) null;
        if (container.namedContent.TryGetValue(namedContentObj.name, out namedContent))
          this.Error($"{this.GetType().Name} already contains flow named '{namedContentObj.name}' (at {(namedContent as Ink.Runtime.Object).debugMetadata})", (Object) source2);
        container.AddToNamedContentOnly(namedContentObj);
      }
      else
        container.AddContent(@object.runtimeObject);
    }
    if (this.flowLevel != FlowLevel.Story && !this.isFunction && (Object) this._rootWeave != (Object) null && (Object) source1 == (Object) null)
      this._rootWeave.ValidateTermination(new Weave.BadTerminationHandler(this.WarningInTermination));
    return (Ink.Runtime.Object) container;
  }

  private void GenerateArgumentVariableAssignments(Container container)
  {
    if (this.arguments == null || this.arguments.Count == 0)
      return;
    for (int index = this.arguments.Count - 1; index >= 0; --index)
    {
      Ink.Runtime.VariableAssignment contentObj = new Ink.Runtime.VariableAssignment(this.arguments[index].identifier?.name, true);
      container.AddContent((Ink.Runtime.Object) contentObj);
    }
  }

  public Object ContentWithNameAtLevel(string name, FlowLevel? level = null, bool deepSearch = false)
  {
    FlowLevel? nullable1 = level;
    FlowLevel flowLevel1 = this.flowLevel;
    if (((nullable1 ?? default) == flowLevel1 & nullable1.HasValue || !level.HasValue) && name == this.identifier?.name)
      return (Object) this;
    FlowLevel? nullable2 = level;
    FlowLevel flowLevel2 = FlowLevel.WeavePoint;
    if ((nullable2 ?? default) == flowLevel2 & nullable2.HasValue || !level.HasValue)
    {
      if ((bool) (Object) this._rootWeave)
      {
        Object @object = (Object) this._rootWeave.WeavePointNamed(name);
        if ((bool) @object)
          return @object;
      }
      nullable2 = level;
      FlowLevel flowLevel3 = FlowLevel.WeavePoint;
      if ((nullable2 ?? default) == flowLevel3 & nullable2.HasValue)
        return !deepSearch ? (Object) null : this.DeepSearchForAnyLevelContent(name);
    }
    if (level.HasValue)
    {
      nullable2 = level;
      FlowLevel flowLevel4 = this.flowLevel;
      if ((nullable2 ?? default) < flowLevel4 & nullable2.HasValue)
        return (Object) null;
    }
    FlowBase flowBase = (FlowBase) null;
    if (this._subFlowsByName.TryGetValue(name, out flowBase))
    {
      if (level.HasValue)
      {
        nullable2 = level;
        FlowLevel flowLevel5 = flowBase.flowLevel;
        if (!((nullable2 ?? default) == flowLevel5 & nullable2.HasValue))
          goto label_17;
      }
      return (Object) flowBase;
    }
label_17:
    return !deepSearch ? (Object) null : this.DeepSearchForAnyLevelContent(name);
  }

  private Object DeepSearchForAnyLevelContent(string name)
  {
    Object object1 = this.ContentWithNameAtLevel(name, new FlowLevel?(FlowLevel.WeavePoint));
    if ((bool) object1)
      return object1;
    foreach (KeyValuePair<string, FlowBase> keyValuePair in this._subFlowsByName)
    {
      Object object2 = keyValuePair.Value.ContentWithNameAtLevel(name, deepSearch: true);
      if ((bool) object2)
        return object2;
    }
    return (Object) null;
  }

  public override void ResolveReferences(Story context)
  {
    if ((bool) (Ink.Runtime.Object) this._startingSubFlowDivert)
      this._startingSubFlowDivert.targetPath = this._startingSubFlowRuntime.path;
    base.ResolveReferences(context);
    if (this.arguments != null)
    {
      foreach (FlowBase.Argument obj in this.arguments)
        context.CheckForNamingCollisions((Object) this, obj.identifier, Story.SymbolType.Arg, "argument");
      for (int index1 = 0; index1 < this.arguments.Count; ++index1)
      {
        for (int index2 = index1 + 1; index2 < this.arguments.Count; ++index2)
        {
          if (this.arguments[index1].identifier?.name == this.arguments[index2].identifier?.name)
            this.Error($"Multiple arguments with the same name: '{this.arguments[index1].identifier?.ToString()}'");
        }
      }
    }
    if (this.flowLevel == FlowLevel.Story)
      return;
    Story.SymbolType symbolType = this.flowLevel == FlowLevel.Knot ? Story.SymbolType.Knot : Story.SymbolType.SubFlowAndWeave;
    context.CheckForNamingCollisions((Object) this, this.identifier, symbolType);
  }

  private void CheckForDisallowedFunctionFlowControl()
  {
    if (!(this is Knot))
      this.Error("Functions cannot be stitches - i.e. they should be defined as '== function myFunc ==' rather than public to another knot.");
    foreach (KeyValuePair<string, FlowBase> keyValuePair in this._subFlowsByName)
    {
      string key = keyValuePair.Key;
      FlowBase source = keyValuePair.Value;
      this.Error($"Functions may not contain stitches, but saw '{key}' within the function '{this.identifier?.ToString()}'", (Object) source);
    }
    foreach (Divert source in this._rootWeave.FindAll<Divert>())
    {
      if (!source.isFunctionCall && !(source.parent is DivertTarget))
        this.Error($"Functions may not contain diverts, but saw '{source.ToString()}'", (Object) source);
    }
    foreach (Choice source in this._rootWeave.FindAll<Choice>())
      this.Error($"Functions may not contain choices, but saw '{source.ToString()}'", (Object) source);
  }

  private void WarningInTermination(Object terminatingObject)
  {
    string message = "Apparent loose end exists where the flow runs out. Do you need a '-> DONE' statement, choice or divert?";
    if (terminatingObject.parent == (Object) this._rootWeave && (bool) (Object) this._firstChildFlow)
      message = $"{message} Note that if you intend to enter '{this._firstChildFlow.identifier?.ToString()}' next, you need to divert to it explicitly.";
    Divert divert = terminatingObject as Divert;
    if ((bool) (Object) divert && divert.isTunnel)
      message = $"{message} When final tunnel to '{divert.target?.ToString()} ->' returns it won't have anywhere to go.";
    this.Warning(message, terminatingObject);
  }

  protected Dictionary<string, FlowBase> subFlowsByName => this._subFlowsByName;

  public override string typeName => this.isFunction ? "Function" : this.flowLevel.ToString();

  public override string ToString() => $"{this.typeName} '{this.identifier?.ToString()}'";

  public class Argument
  {
    public Identifier identifier;
    public bool isByReference;
    public bool isDivertTarget;
  }

  public struct VariableResolveResult
  {
    public bool found;
    public bool isGlobal;
    public bool isArgument;
    public bool isTemporary;
    public FlowBase ownerFlow;
  }
}
