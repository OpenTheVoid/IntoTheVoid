// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.IncDecExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class IncDecExpression : Expression
{
  public Identifier varIdentifier;
  public bool isInc;
  public Expression expression;
  private Ink.Runtime.VariableAssignment _runtimeAssignment;

  public IncDecExpression(Identifier varIdentifier, bool isInc)
  {
    this.varIdentifier = varIdentifier;
    this.isInc = isInc;
  }

  public IncDecExpression(Identifier varIdentifier, Expression expression, bool isInc)
    : this(varIdentifier, isInc)
  {
    this.expression = expression;
    this.AddContent<Expression>(expression);
  }

  public override void GenerateIntoContainer(Container container)
  {
    container.AddContent((Ink.Runtime.Object) new Ink.Runtime.VariableReference(this.varIdentifier?.name));
    if ((bool) (Object) this.expression)
      this.expression.GenerateIntoContainer(container);
    else
      container.AddContent((Ink.Runtime.Object) new IntValue(1));
    container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName(this.isInc ? "+" : "-"));
    this._runtimeAssignment = new Ink.Runtime.VariableAssignment(this.varIdentifier?.name, false);
    container.AddContent((Ink.Runtime.Object) this._runtimeAssignment);
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    FlowBase.VariableResolveResult variableResolveResult = context.ResolveVariableWithName(this.varIdentifier?.name, (Object) this);
    if (!variableResolveResult.found)
      this.Error($"variable for {this.incrementDecrementWord} could not be found: '{this.varIdentifier?.ToString()}' after searching: {this.descriptionOfScope}");
    this._runtimeAssignment.isGlobal = variableResolveResult.isGlobal;
    if (this.parent is Weave || this.parent is FlowBase || this.parent is ContentList)
      return;
    this.Error($"Can't use {this.incrementDecrementWord} as sub-expression");
  }

  private string incrementDecrementWord => this.isInc ? "increment" : "decrement";

  public override string ToString()
  {
    return (bool) (Object) this.expression ? this.varIdentifier?.ToString() + (this.isInc ? " += " : " -= ") + this.expression.ToString() : this.varIdentifier?.ToString() + (this.isInc ? "++" : "--");
  }
}
