// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.FunctionCall
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class FunctionCall : Expression
{
  public bool shouldPopReturnedValue;
  private Divert _proxyDivert;
  private DivertTarget _divertTargetToCount;
  private VariableReference _variableReferenceToCount;

  public string name => this._proxyDivert.target.firstComponent;

  public Divert proxyDivert => this._proxyDivert;

  public List<Expression> arguments => this._proxyDivert.arguments;

  public Ink.Runtime.Divert runtimeDivert => this._proxyDivert.runtimeDivert;

  public bool isChoiceCount => this.name == "CHOICE_COUNT";

  public bool isTurns => this.name == "TURNS";

  public bool isTurnsSince => this.name == "TURNS_SINCE";

  public bool isRandom => this.name == "RANDOM";

  public bool isSeedRandom => this.name == "SEED_RANDOM";

  public bool isListRange => this.name == "LIST_RANGE";

  public bool isListRandom => this.name == "LIST_RANDOM";

  public bool isReadCount => this.name == "READ_COUNT";

  public FunctionCall(Identifier functionName, List<Expression> arguments)
  {
    this._proxyDivert = new Divert(new Path(functionName), arguments);
    this._proxyDivert.isFunctionCall = true;
    this.AddContent<Divert>(this._proxyDivert);
  }

  public override void GenerateIntoContainer(Container container)
  {
    ListDefinition listDefinition = this.story.ResolveList(this.name);
    bool flag = false;
    if (this.isChoiceCount)
    {
      if (this.arguments.Count > 0)
        this.Error("The CHOICE_COUNT() function shouldn't take any arguments");
      container.AddContent((Ink.Runtime.Object) ControlCommand.ChoiceCount());
    }
    else if (this.isTurns)
    {
      if (this.arguments.Count > 0)
        this.Error("The TURNS() function shouldn't take any arguments");
      container.AddContent((Ink.Runtime.Object) ControlCommand.Turns());
    }
    else if (this.isTurnsSince || this.isReadCount)
    {
      DivertTarget divertTarget = this.arguments[0] as DivertTarget;
      VariableReference variableReference = this.arguments[0] as VariableReference;
      if (this.arguments.Count != 1 || (Object) divertTarget == (Object) null && (Object) variableReference == (Object) null)
      {
        this.Error($"The {this.name}() function should take one argument: a divert target to the target knot, stitch, gather or choice you want to check. e.g. TURNS_SINCE(-> myKnot)");
        return;
      }
      if ((bool) (Object) divertTarget)
      {
        this._divertTargetToCount = divertTarget;
        this.AddContent<DivertTarget>(this._divertTargetToCount);
        this._divertTargetToCount.GenerateIntoContainer(container);
      }
      else
      {
        this._variableReferenceToCount = variableReference;
        this.AddContent<VariableReference>(this._variableReferenceToCount);
        this._variableReferenceToCount.GenerateIntoContainer(container);
      }
      if (this.isTurnsSince)
        container.AddContent((Ink.Runtime.Object) ControlCommand.TurnsSince());
      else
        container.AddContent((Ink.Runtime.Object) ControlCommand.ReadCount());
    }
    else if (this.isRandom)
    {
      if (this.arguments.Count != 2)
        this.Error("RANDOM should take 2 parameters: a minimum and a maximum integer");
      for (int index = 0; index < this.arguments.Count; ++index)
      {
        if (this.arguments[index] is Number && !((this.arguments[index] as Number).value is int))
          this.Error($"RANDOM's {(index == 0 ? "minimum" : "maximum")} parameter should be an integer");
        this.arguments[index].GenerateIntoContainer(container);
      }
      container.AddContent((Ink.Runtime.Object) ControlCommand.Random());
    }
    else if (this.isSeedRandom)
    {
      if (this.arguments.Count != 1)
        this.Error("SEED_RANDOM should take 1 parameter - an integer seed");
      Number number = this.arguments[0] as Number;
      if ((bool) (Object) number && !(number.value is int))
        this.Error("SEED_RANDOM's parameter should be an integer seed");
      this.arguments[0].GenerateIntoContainer(container);
      container.AddContent((Ink.Runtime.Object) ControlCommand.SeedRandom());
    }
    else if (this.isListRange)
    {
      if (this.arguments.Count != 3)
        this.Error("LIST_RANGE should take 3 parameters - a list, a min and a max");
      for (int index = 0; index < this.arguments.Count; ++index)
        this.arguments[index].GenerateIntoContainer(container);
      container.AddContent((Ink.Runtime.Object) ControlCommand.ListRange());
    }
    else if (this.isListRandom)
    {
      if (this.arguments.Count != 1)
        this.Error("LIST_RANDOM should take 1 parameter - a list");
      this.arguments[0].GenerateIntoContainer(container);
      container.AddContent((Ink.Runtime.Object) ControlCommand.ListRandom());
    }
    else if (NativeFunctionCall.CallExistsWithName(this.name))
    {
      NativeFunctionCall nativeFunctionCall = NativeFunctionCall.CallWithName(this.name);
      if (nativeFunctionCall.numberOfParameters != this.arguments.Count)
      {
        string message = $"{this.name} should take {nativeFunctionCall.numberOfParameters.ToString()} parameter";
        if (nativeFunctionCall.numberOfParameters > 1)
          message += "s";
        this.Error(message);
      }
      for (int index = 0; index < this.arguments.Count; ++index)
        this.arguments[index].GenerateIntoContainer(container);
      container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName(this.name));
    }
    else if ((Object) listDefinition != (Object) null)
    {
      if (this.arguments.Count > 1)
        this.Error("Can currently only construct a list from one integer (or an empty list from a given list definition)");
      if (this.arguments.Count == 1)
      {
        container.AddContent((Ink.Runtime.Object) new StringValue(this.name));
        this.arguments[0].GenerateIntoContainer(container);
        container.AddContent((Ink.Runtime.Object) ControlCommand.ListFromInt());
      }
      else
      {
        InkList list = new InkList();
        list.SetInitialOriginName(this.name);
        container.AddContent((Ink.Runtime.Object) new ListValue(list));
      }
    }
    else
    {
      container.AddContent(this._proxyDivert.runtimeObject);
      flag = true;
    }
    if (!flag)
      this.content.Remove((Object) this._proxyDivert);
    if (!this.shouldPopReturnedValue)
      return;
    container.AddContent((Ink.Runtime.Object) ControlCommand.PopEvaluatedValue());
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (!this.content.Contains((Object) this._proxyDivert) && this.arguments != null)
    {
      foreach (Object @object in this.arguments)
        @object.ResolveReferences(context);
    }
    if ((bool) (Object) this._divertTargetToCount)
    {
      Divert divert = this._divertTargetToCount.divert;
      bool flag = divert.runtimeDivert.variableDivertName != null;
      if (flag)
      {
        this.Error($"When getting the TURNS_SINCE() of a variable target, remove the '->' - i.e. it should just be TURNS_SINCE({divert.runtimeDivert.variableDivertName})");
      }
      else
      {
        Object targetContent = divert.targetContent;
        if (targetContent == (Object) null)
        {
          if (flag)
            return;
          this.Error($"Failed to find target for TURNS_SINCE: '{divert.target?.ToString()}'");
        }
        else
          targetContent.containerForCounting.turnIndexShouldBeCounted = true;
      }
    }
    else
    {
      if (!(bool) (Object) this._variableReferenceToCount || this._variableReferenceToCount.runtimeVarRef.pathForCount == null)
        return;
      this.Error($"Should be {this.name}(-> {this._variableReferenceToCount.name}). Usage without the '->' only makes sense for variable targets.");
    }
  }

  public static bool IsBuiltIn(string name)
  {
    return NativeFunctionCall.CallExistsWithName(name) || name == "CHOICE_COUNT" || name == "TURNS_SINCE" || name == "TURNS" || name == "RANDOM" || name == "SEED_RANDOM" || name == "LIST_VALUE" || name == "LIST_RANDOM" || name == "READ_COUNT";
  }

  public override string ToString()
  {
    return $"{this.name}({string.Join(", ", this.arguments.ToStringsArray<Expression>())})";
  }
}
