// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Divert
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Parsed;

public class Divert : Object
{
  public Path target { get; protected set; }

  public Object targetContent { get; protected set; }

  public List<Expression> arguments { get; protected set; }

  public Ink.Runtime.Divert runtimeDivert { get; protected set; }

  public bool isFunctionCall { get; set; }

  public bool isEmpty { get; set; }

  public bool isTunnel { get; set; }

  public bool isThread { get; set; }

  public bool isEnd => this.target != null && this.target.dotSeparatedComponents == "END";

  public bool isDone => this.target != null && this.target.dotSeparatedComponents == "DONE";

  public Divert(Path target, List<Expression> arguments = null)
  {
    this.target = target;
    this.arguments = arguments;
    if (arguments == null)
      return;
    this.AddContent<Object>(arguments.Cast<Object>().ToList<Object>());
  }

  public Divert(Object targetContent) => this.targetContent = targetContent;

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    if (this.isEnd)
      return (Ink.Runtime.Object) ControlCommand.End();
    if (this.isDone)
      return (Ink.Runtime.Object) ControlCommand.Done();
    this.runtimeDivert = new Ink.Runtime.Divert();
    this.ResolveTargetContent();
    this.CheckArgumentValidity();
    bool flag = this.arguments != null && this.arguments.Count > 0;
    if (!flag && !this.isFunctionCall && !this.isTunnel && !this.isThread)
      return (Ink.Runtime.Object) this.runtimeDivert;
    Container container = new Container();
    if (flag)
    {
      if (!this.isFunctionCall)
        container.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
      List<FlowBase.Argument> objList = (List<FlowBase.Argument>) null;
      if ((bool) this.targetContent)
        objList = (this.targetContent as FlowBase).arguments;
      for (int index = 0; index < this.arguments.Count; ++index)
      {
        Expression expression = this.arguments[index];
        FlowBase.Argument obj = (FlowBase.Argument) null;
        if (objList != null && index < objList.Count)
          obj = objList[index];
        if (obj != null && obj.isByReference)
        {
          VariableReference variableReference = expression as VariableReference;
          if ((Object) variableReference == (Object) null)
          {
            this.Error($"Expected variable name to pass by reference to 'ref {obj.identifier?.ToString()}' but saw {expression.ToString()}", (Object) null, false);
            break;
          }
          Path path = new Path(variableReference.pathIdentifiers);
          if (path.ResolveFromContext((Object) this) != (Object) null)
          {
            this.Error($"can't pass a read count by reference. '{path.dotSeparatedComponents}' is a knot/stitch/label, but '{this.target.dotSeparatedComponents}' requires the name of a VAR to be passed.", (Object) null, false);
            break;
          }
          VariablePointerValue contentObj = new VariablePointerValue(variableReference.name);
          container.AddContent((Ink.Runtime.Object) contentObj);
        }
        else
          expression.GenerateIntoContainer(container);
      }
      if (!this.isFunctionCall)
        container.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    }
    if (this.isThread)
      container.AddContent((Ink.Runtime.Object) ControlCommand.StartThread());
    else if (this.isFunctionCall || this.isTunnel)
    {
      this.runtimeDivert.pushesToStack = true;
      this.runtimeDivert.stackPushType = this.isFunctionCall ? PushPopType.Function : PushPopType.Tunnel;
    }
    container.AddContent((Ink.Runtime.Object) this.runtimeDivert);
    return (Ink.Runtime.Object) container;
  }

  public string PathAsVariableName() => this.target.firstComponent;

  private void ResolveTargetContent()
  {
    if (this.isEmpty || this.isEnd || !(this.targetContent == (Object) null))
      return;
    string variableTargetName = this.PathAsVariableName();
    if (variableTargetName != null)
    {
      FlowBase.VariableResolveResult variableResolveResult = this.ClosestFlowBase().ResolveVariableWithName(variableTargetName, (Object) this);
      if (variableResolveResult.found)
      {
        if (variableResolveResult.isArgument)
        {
          FlowBase.Argument obj = variableResolveResult.ownerFlow.arguments.Where<FlowBase.Argument>((Func<FlowBase.Argument, bool>) (a => a.identifier.name == variableTargetName)).First<FlowBase.Argument>();
          if (!obj.isDivertTarget)
            this.Error($"Since '{obj.identifier?.ToString()}' is used as a variable divert target (on {this.debugMetadata?.ToString()}), it should be marked as: -> {obj.identifier?.ToString()}", (Object) variableResolveResult.ownerFlow, false);
        }
        this.runtimeDivert.variableDivertName = variableTargetName;
        return;
      }
    }
    this.targetContent = this.target.ResolveFromContext((Object) this);
  }

  public override void ResolveReferences(Story context)
  {
    if (this.isEmpty || this.isEnd || this.isDone)
      return;
    if ((bool) this.targetContent)
      this.runtimeDivert.targetPath = this.targetContent.runtimePath;
    base.ResolveReferences(context);
    FlowBase targetContent = this.targetContent as FlowBase;
    if ((bool) (Object) targetContent)
    {
      if (!targetContent.isFunction && this.isFunctionCall)
        base.Error($"{targetContent.identifier?.ToString()} hasn't been marked as a function, but it's being called as one. Do you need to delcare the knot as '== function {targetContent.identifier?.ToString()} =='?");
      else if (targetContent.isFunction && !this.isFunctionCall && !(this.parent is DivertTarget))
        base.Error($"{targetContent.identifier?.ToString()} can't be diverted to. It can only be called as a function since it's been marked as such: '{targetContent.identifier?.ToString()}(...)'");
    }
    bool flag1 = this.targetContent != (Object) null;
    bool flag2 = false;
    bool flag3 = false;
    if (this.target.numberOfComponents == 1)
    {
      flag2 = FunctionCall.IsBuiltIn(this.target.firstComponent);
      flag3 = context.IsExternal(this.target.firstComponent);
      if (flag2 | flag3)
      {
        if (!this.isFunctionCall)
          base.Error($"{this.target.firstComponent} must be called as a function: ~ {this.target.firstComponent}()");
        if (!flag3)
          return;
        this.runtimeDivert.isExternal = true;
        if (this.arguments != null)
          this.runtimeDivert.externalArgs = this.arguments.Count;
        this.runtimeDivert.pushesToStack = false;
        this.runtimeDivert.targetPath = new Ink.Runtime.Path(this.target.firstComponent);
        this.CheckExternalArgumentValidity(context);
        return;
      }
    }
    if (this.runtimeDivert.variableDivertName != null || flag1 || flag2 || flag3)
      return;
    this.Error($"target not found: '{this.target?.ToString()}'", (Object) null, false);
  }

  private void CheckArgumentValidity()
  {
    if (this.isEmpty)
      return;
    int num = 0;
    if (this.arguments != null && this.arguments.Count > 0)
      num = this.arguments.Count;
    if (this.targetContent == (Object) null)
      return;
    FlowBase targetContent = this.targetContent as FlowBase;
    if (num == 0 && ((Object) targetContent == (Object) null || !targetContent.hasParameters))
      return;
    if ((Object) targetContent == (Object) null && num > 0)
      this.Error("target needs to be a knot or stitch in order to pass arguments", (Object) null, false);
    else if (targetContent.arguments == null && num > 0)
      this.Error($"target ({targetContent.name}) doesn't take parameters", (Object) null, false);
    else if (this.parent is DivertTarget)
    {
      if (num <= 0)
        return;
      this.Error("can't store arguments in a divert target variable", (Object) null, false);
    }
    else
    {
      int count = targetContent.arguments.Count;
      if (count != num)
      {
        string str = num != 0 ? (num >= count ? "but got " + num.ToString() : "but only got " + num.ToString()) : "but there weren't any passed to it";
        this.Error($"to '{targetContent.identifier?.ToString()}' requires {count.ToString()} arguments, {str}", (Object) null, false);
      }
      else
      {
        for (int index = 0; index < count; ++index)
        {
          FlowBase.Argument obj = targetContent.arguments[index];
          Expression source = this.arguments[index];
          if (obj.isDivertTarget)
          {
            VariableReference context = source as VariableReference;
            if (!(source is DivertTarget) && (Object) context == (Object) null)
              this.Error($"Target '{targetContent.identifier?.ToString()}' expects a divert target for the parameter named -> {obj.identifier?.ToString()} but saw {source?.ToString()}", (Object) source, false);
            else if ((Object) context != (Object) null)
            {
              Path path = new Path(context.pathIdentifiers);
              if (path.ResolveFromContext((Object) context) != (Object) null)
                this.Error($"Passing read count of '{path.dotSeparatedComponents}' instead of a divert target. You probably meant '{path?.ToString()}'", (Object) null, false);
            }
          }
        }
        if (!((Object) targetContent == (Object) null))
          return;
        this.Error("Can't call as a function or with arguments unless it's a knot or stitch", (Object) null, false);
      }
    }
  }

  private void CheckExternalArgumentValidity(Story context)
  {
    string firstComponent = this.target.firstComponent;
    ExternalDeclaration externalDeclaration = (ExternalDeclaration) null;
    context.externals.TryGetValue(firstComponent, out externalDeclaration);
    int count = externalDeclaration.argumentNames.Count;
    int num = 0;
    if (this.arguments != null)
      num = this.arguments.Count;
    if (num == count)
      return;
    this.Error($"incorrect number of arguments sent to external function '{firstComponent}'. Expected {count.ToString()} but got {num.ToString()}", (Object) null, false);
  }

  public override void Error(string message, Object source = null, bool isWarning = false)
  {
    if (source != (Object) this && (bool) source)
      base.Error(message, source);
    else if (this.isFunctionCall)
      base.Error("Function call " + message, source, isWarning);
    else
      base.Error("Divert " + message, source, isWarning);
  }

  public override string ToString()
  {
    return this.target != null ? this.target.ToString() : "-> <empty divert>";
  }
}
