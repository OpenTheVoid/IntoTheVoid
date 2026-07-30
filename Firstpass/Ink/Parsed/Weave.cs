// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Weave
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class Weave : Object
{
  public List<IWeavePoint> looseEnds;
  public List<Weave.GatherPointToResolve> gatherPointsToResolve;
  private IWeavePoint previousWeavePoint;
  private bool addContentToPreviousWeavePoint;
  private bool hasSeenChoiceInSection;
  private int _unnamedGatherCount;
  private int _choiceCount;
  private Container _rootContainer;
  private Dictionary<string, IWeavePoint> _namedWeavePoints;

  public Container rootContainer
  {
    get
    {
      if ((Ink.Runtime.Object) this._rootContainer == (Ink.Runtime.Object) null)
        this.GenerateRuntimeObject();
      return this._rootContainer;
    }
  }

  private Container currentContainer { get; set; }

  public int baseIndentIndex { get; private set; }

  public Object lastParsedSignificantObject
  {
    get
    {
      if (this.content.Count == 0)
        return (Object) null;
      Object significantObject = (Object) null;
      for (int index = this.content.Count - 1; index >= 0; --index)
      {
        significantObject = this.content[index];
        Text text = significantObject as Text;
        if ((!(bool) (Object) text || !(text.text == "\n")) && !this.IsGlobalDeclaration(significantObject))
          break;
      }
      Weave weave = significantObject as Weave;
      if ((bool) (Object) weave)
        significantObject = weave.lastParsedSignificantObject;
      return significantObject;
    }
  }

  public Weave(List<Object> cont, int indentIndex = -1)
  {
    this.baseIndentIndex = indentIndex != -1 ? indentIndex : this.DetermineBaseIndentationFromContent(cont);
    this.AddContent<Object>(cont);
    this.ConstructWeaveHierarchyFromIndentation();
  }

  public void ResolveWeavePointNaming()
  {
    List<IWeavePoint> all = this.FindAll<IWeavePoint>((Object.FindQueryFunc<IWeavePoint>) (w => !string.IsNullOrEmpty(w.name)));
    this._namedWeavePoints = new Dictionary<string, IWeavePoint>();
    foreach (IWeavePoint source in all)
    {
      IWeavePoint weavePoint;
      if (this._namedWeavePoints.TryGetValue(source.name, out weavePoint))
      {
        string str = weavePoint is Gather ? "gather" : "choice";
        Object @object = (Object) weavePoint;
        this.Error($"A {str} with the same label name '{source.name}' already exists in this context on line {@object.debugMetadata.startLineNumber.ToString()}", (Object) source);
      }
      this._namedWeavePoints[source.name] = source;
    }
  }

  private void ConstructWeaveHierarchyFromIndentation()
  {
    for (int index1 = 0; index1 < this.content.Count; ++index1)
    {
      Object @object = this.content[index1];
      if (@object is IWeavePoint)
      {
        int num = ((IWeavePoint) @object).indentationDepth - 1;
        if (num > this.baseIndentIndex)
        {
          int index2 = index1;
          while (index1 < this.content.Count && (!(this.content[index1] is IWeavePoint weavePoint) || weavePoint.indentationDepth - 1 > this.baseIndentIndex))
            ++index1;
          int count = index1 - index2;
          List<Object> range = this.content.GetRange(index2, count);
          this.content.RemoveRange(index2, count);
          int indentIndex = num;
          Weave subContent = new Weave(range, indentIndex);
          this.InsertContent<Weave>(index2, subContent);
          index1 = index2;
        }
      }
    }
  }

  public int DetermineBaseIndentationFromContent(List<Object> contentList)
  {
    foreach (Object content in contentList)
    {
      if (content is IWeavePoint)
        return ((IWeavePoint) content).indentationDepth - 1;
    }
    return 0;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    this._rootContainer = this.currentContainer = new Container();
    this.looseEnds = new List<IWeavePoint>();
    this.gatherPointsToResolve = new List<Weave.GatherPointToResolve>();
    foreach (Object @object in this.content)
    {
      switch (@object)
      {
        case IWeavePoint _:
          this.AddRuntimeForWeavePoint((IWeavePoint) @object);
          continue;
        case Weave _:
          Weave nestedResult = (Weave) @object;
          this.AddRuntimeForNestedWeave(nestedResult);
          this.gatherPointsToResolve.AddRange((IEnumerable<Weave.GatherPointToResolve>) nestedResult.gatherPointsToResolve);
          continue;
        default:
          this.AddGeneralRuntimeContent(@object.runtimeObject);
          continue;
      }
    }
    this.PassLooseEndsToAncestors();
    return (Ink.Runtime.Object) this._rootContainer;
  }

  private void AddRuntimeForGather(Gather gather)
  {
    int num = !this.hasSeenChoiceInSection ? 1 : 0;
    this.hasSeenChoiceInSection = false;
    Container runtimeContainer = gather.runtimeContainer;
    if (gather.name == null)
    {
      runtimeContainer.name = "g-" + this._unnamedGatherCount.ToString();
      ++this._unnamedGatherCount;
    }
    if (num != 0)
      this.currentContainer.AddContent((Ink.Runtime.Object) runtimeContainer);
    else
      this._rootContainer.AddToNamedContentOnly((Ink.Runtime.INamedContent) runtimeContainer);
    foreach (Object looseEnd in this.looseEnds)
    {
      if (!(looseEnd is Gather) || ((Gather) looseEnd).indentationDepth != gather.indentationDepth)
      {
        Ink.Runtime.Divert contentObj;
        if (looseEnd is Divert)
        {
          contentObj = (Ink.Runtime.Divert) looseEnd.runtimeObject;
        }
        else
        {
          contentObj = new Ink.Runtime.Divert();
          (looseEnd as IWeavePoint).runtimeContainer.AddContent((Ink.Runtime.Object) contentObj);
        }
        this.gatherPointsToResolve.Add(new Weave.GatherPointToResolve()
        {
          divert = contentObj,
          targetRuntimeObj = (Ink.Runtime.Object) runtimeContainer
        });
      }
    }
    this.looseEnds.Clear();
    this.currentContainer = runtimeContainer;
  }

  private void AddRuntimeForWeavePoint(IWeavePoint weavePoint)
  {
    switch (weavePoint)
    {
      case Gather _:
        this.AddRuntimeForGather((Gather) weavePoint);
        break;
      case Choice _:
        if (this.previousWeavePoint is Gather)
          this.looseEnds.Remove(this.previousWeavePoint);
        Choice choice = (Choice) weavePoint;
        this.currentContainer.AddContent(choice.runtimeObject);
        choice.innerContentContainer.name = "c-" + this._choiceCount.ToString();
        this.currentContainer.AddToNamedContentOnly((Ink.Runtime.INamedContent) choice.innerContentContainer);
        ++this._choiceCount;
        this.hasSeenChoiceInSection = true;
        break;
    }
    this.addContentToPreviousWeavePoint = false;
    if (this.WeavePointHasLooseEnd(weavePoint))
    {
      this.looseEnds.Add(weavePoint);
      if ((bool) (Object) (weavePoint as Choice))
        this.addContentToPreviousWeavePoint = true;
    }
    this.previousWeavePoint = weavePoint;
  }

  public void AddRuntimeForNestedWeave(Weave nestedResult)
  {
    this.AddGeneralRuntimeContent((Ink.Runtime.Object) nestedResult.rootContainer);
    if (this.previousWeavePoint == null)
      return;
    this.looseEnds.Remove(this.previousWeavePoint);
    this.addContentToPreviousWeavePoint = false;
  }

  private void AddGeneralRuntimeContent(Ink.Runtime.Object content)
  {
    if (content == (Ink.Runtime.Object) null)
      return;
    if (this.addContentToPreviousWeavePoint)
      this.previousWeavePoint.runtimeContainer.AddContent(content);
    else
      this.currentContainer.AddContent(content);
  }

  private void PassLooseEndsToAncestors()
  {
    if (this.looseEnds.Count == 0)
      return;
    Weave weave1 = (Weave) null;
    Weave weave2 = (Weave) null;
    bool flag1 = false;
    for (Object parent = this.parent; parent != (Object) null; parent = parent.parent)
    {
      Weave weave3 = parent as Weave;
      if ((Object) weave3 != (Object) null)
      {
        if (!flag1 && (Object) weave1 == (Object) null)
          weave1 = weave3;
        if (flag1 && (Object) weave2 == (Object) null)
          weave2 = weave3;
      }
      switch (parent)
      {
        case Sequence _:
        case Conditional _:
          flag1 = true;
          break;
      }
    }
    if ((Object) weave1 == (Object) null && (Object) weave2 == (Object) null)
      return;
    for (int index = this.looseEnds.Count - 1; index >= 0; --index)
    {
      IWeavePoint looseEnd = this.looseEnds[index];
      bool flag2 = false;
      if (flag1)
      {
        switch (looseEnd)
        {
          case Choice _ when (Object) weave1 != (Object) null:
            weave1.ReceiveLooseEnd(looseEnd);
            flag2 = true;
            break;
          case Choice _:
            break;
          default:
            Weave weave4 = weave1 ?? weave2;
            if ((Object) weave4 != (Object) null)
            {
              weave4.ReceiveLooseEnd(looseEnd);
              flag2 = true;
              break;
            }
            break;
        }
      }
      else
      {
        weave1.ReceiveLooseEnd(looseEnd);
        flag2 = true;
      }
      if (flag2)
        this.looseEnds.RemoveAt(index);
    }
  }

  private void ReceiveLooseEnd(IWeavePoint childWeaveLooseEnd)
  {
    this.looseEnds.Add(childWeaveLooseEnd);
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (this.looseEnds != null && this.looseEnds.Count > 0)
    {
      bool flag = false;
      for (Object parent = this.parent; parent != (Object) null; parent = parent.parent)
      {
        switch (parent)
        {
          case Sequence _:
          case Conditional _:
            flag = true;
            goto label_6;
          default:
            continue;
        }
      }
label_6:
      if (flag)
        this.ValidateTermination(new Weave.BadTerminationHandler(this.BadNestedTerminationHandler));
    }
    foreach (Weave.GatherPointToResolve gatherPointToResolve in this.gatherPointsToResolve)
      gatherPointToResolve.divert.targetPath = gatherPointToResolve.targetRuntimeObj.path;
    this.CheckForWeavePointNamingCollisions();
  }

  public IWeavePoint WeavePointNamed(string name)
  {
    if (this._namedWeavePoints == null)
      return (IWeavePoint) null;
    IWeavePoint weavePoint = (IWeavePoint) null;
    return this._namedWeavePoints.TryGetValue(name, out weavePoint) ? weavePoint : (IWeavePoint) null;
  }

  private bool IsGlobalDeclaration(Object obj)
  {
    VariableAssignment variableAssignment = obj as VariableAssignment;
    return (bool) (Object) variableAssignment && variableAssignment.isGlobalDeclaration && variableAssignment.isDeclaration || (bool) (Object) (obj as ConstantDeclaration);
  }

  private IEnumerable<Object> ContentThatFollowsWeavePoint(IWeavePoint weavePoint)
  {
    Object obj = (Object) weavePoint;
    if (obj.content != null)
    {
      foreach (Object @object in obj.content)
      {
        if (!this.IsGlobalDeclaration(@object))
          yield return @object;
      }
    }
    Weave parentWeave = obj.parent as Weave;
    if ((Object) parentWeave == (Object) null)
      throw new Exception("Expected weave point parent to be weave?");
    for (int i = parentWeave.content.IndexOf(obj) + 1; i < parentWeave.content.Count; ++i)
    {
      Object @object = parentWeave.content[i];
      if (!this.IsGlobalDeclaration(@object))
      {
        switch (@object)
        {
          case IWeavePoint _:
            yield break;
          case Weave _:
            yield break;
          default:
            yield return @object;
            continue;
        }
      }
    }
  }

  public void ValidateTermination(Weave.BadTerminationHandler badTerminationHandler)
  {
    if (this.lastParsedSignificantObject is AuthorWarning)
      return;
    if ((this.looseEnds == null ? 0 : (this.looseEnds.Count > 0 ? 1 : 0)) != 0)
    {
      foreach (IWeavePoint looseEnd in this.looseEnds)
        this.ValidateFlowOfObjectsTerminates(this.ContentThatFollowsWeavePoint(looseEnd), (Object) looseEnd, badTerminationHandler);
    }
    else
    {
      foreach (Object @object in this.content)
      {
        if (@object is IWeavePoint)
          return;
      }
      this.ValidateFlowOfObjectsTerminates((IEnumerable<Object>) this.content, (Object) this, badTerminationHandler);
    }
  }

  private void BadNestedTerminationHandler(Object terminatingObj)
  {
    Conditional conditional = (Conditional) null;
    for (Object parent = terminatingObj.parent; parent != (Object) null; parent = parent.parent)
    {
      switch (parent)
      {
        case Sequence _:
        case Conditional _:
          conditional = parent as Conditional;
          goto label_5;
        default:
          continue;
      }
    }
label_5:
    string message = "Choices nested in conditionals or sequences need to explicitly divert afterwards.";
    if ((Object) conditional != (Object) null && conditional.FindAll<Choice>().Count == 1)
      message = "Choices with conditions should be written: '* {condition} choice'. Otherwise, " + message.ToLower();
    this.Error(message, terminatingObj);
  }

  private void ValidateFlowOfObjectsTerminates(
    IEnumerable<Object> objFlow,
    Object defaultObj,
    Weave.BadTerminationHandler badTerminationHandler)
  {
    bool flag = false;
    Object terminatingObj = defaultObj;
    foreach (Object @object in objFlow)
    {
      if ((Object) @object.Find<Divert>((Object.FindQueryFunc<Divert>) (d => !d.isThread && !d.isTunnel && !d.isFunctionCall && !(d.parent is DivertTarget))) != (Object) null)
        flag = true;
      if ((Object) @object.Find<TunnelOnwards>() != (Object) null)
      {
        flag = true;
        break;
      }
      terminatingObj = @object;
    }
    if (flag || terminatingObj is AuthorWarning)
      return;
    badTerminationHandler(terminatingObj);
  }

  private bool WeavePointHasLooseEnd(IWeavePoint weavePoint)
  {
    if (weavePoint.content == null)
      return true;
    for (int index = weavePoint.content.Count - 1; index >= 0; --index)
    {
      Divert divert = weavePoint.content[index] as Divert;
      if ((bool) (Object) divert && (divert.isThread || divert.isTunnel ? 1 : (divert.isFunctionCall ? 1 : 0)) == 0)
        return false;
    }
    return true;
  }

  private void CheckForWeavePointNamingCollisions()
  {
    if (this._namedWeavePoints == null)
      return;
    List<FlowBase> flowBaseList = new List<FlowBase>();
    foreach (Object @object in this.ancestry)
    {
      FlowBase flowBase = @object as FlowBase;
      if ((bool) (Object) flowBase)
        flowBaseList.Add(flowBase);
      else
        break;
    }
    foreach (KeyValuePair<string, IWeavePoint> namedWeavePoint in this._namedWeavePoints)
    {
      string key = namedWeavePoint.Key;
      Object source = (Object) namedWeavePoint.Value;
      foreach (FlowBase flowBase in flowBaseList)
      {
        Object @object = flowBase.ContentWithNameAtLevel(key);
        if ((bool) @object && @object != source)
          this.Error($"{source.GetType().Name} '{key}' has the same label name as a {@object.GetType().Name} (on {@object.debugMetadata})", source);
      }
    }
  }

  public class GatherPointToResolve
  {
    public Ink.Runtime.Divert divert;
    public Ink.Runtime.Object targetRuntimeObj;
  }

  public delegate void BadTerminationHandler(Object terminatingObj);
}
