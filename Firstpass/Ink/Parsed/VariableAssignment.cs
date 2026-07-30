// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.VariableAssignment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class VariableAssignment : Object
{
  private Ink.Runtime.VariableAssignment _runtimeAssignment;

  public string variableName => this.variableIdentifier.name;

  public Identifier variableIdentifier { get; protected set; }

  public Expression expression { get; protected set; }

  public ListDefinition listDefinition { get; protected set; }

  public bool isGlobalDeclaration { get; set; }

  public bool isNewTemporaryDeclaration { get; set; }

  public bool isDeclaration => this.isGlobalDeclaration || this.isNewTemporaryDeclaration;

  public VariableAssignment(Identifier identifier, Expression assignedExpression)
  {
    this.variableIdentifier = identifier;
    if (!(bool) (Object) assignedExpression)
      return;
    this.expression = this.AddContent<Expression>(assignedExpression);
  }

  public VariableAssignment(Identifier identifier, ListDefinition listDef)
  {
    this.variableIdentifier = identifier;
    if ((bool) (Object) listDef)
    {
      this.listDefinition = this.AddContent<ListDefinition>(listDef);
      this.listDefinition.variableAssignment = this;
    }
    this.isGlobalDeclaration = true;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    FlowBase flowBase = (FlowBase) null;
    if (this.isGlobalDeclaration)
      flowBase = (FlowBase) this.story;
    else if (this.isNewTemporaryDeclaration)
      flowBase = this.ClosestFlowBase();
    if ((bool) (Object) flowBase)
      flowBase.TryAddNewVariableDeclaration(this);
    if (this.isGlobalDeclaration)
      return (Ink.Runtime.Object) null;
    Container runtimeObject = new Container();
    if ((Object) this.expression != (Object) null)
      runtimeObject.AddContent(this.expression.runtimeObject);
    else if ((Object) this.listDefinition != (Object) null)
      runtimeObject.AddContent(this.listDefinition.runtimeObject);
    this._runtimeAssignment = new Ink.Runtime.VariableAssignment(this.variableName, this.isNewTemporaryDeclaration);
    runtimeObject.AddContent((Ink.Runtime.Object) this._runtimeAssignment);
    return (Ink.Runtime.Object) runtimeObject;
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (this.isDeclaration && (Object) this.listDefinition == (Object) null)
      context.CheckForNamingCollisions((Object) this, this.variableIdentifier, this.isGlobalDeclaration ? Story.SymbolType.Var : Story.SymbolType.Temp);
    if (this.isGlobalDeclaration)
    {
      VariableReference expression = this.expression as VariableReference;
      if ((bool) (Object) expression && !expression.isConstantReference && !expression.isListItemReference)
        this.Error("global variable assignments cannot refer to other variables, only literal values, constants and list items");
    }
    if (this.isNewTemporaryDeclaration)
      return;
    FlowBase.VariableResolveResult variableResolveResult = context.ResolveVariableWithName(this.variableName, (Object) this);
    if (!variableResolveResult.found)
    {
      if (this.story.constants.ContainsKey(this.variableName))
        this.Error($"Can't re-assign to a constant (do you need to use VAR when declaring '{this.variableName}'?)", (Object) this);
      else
        this.Error($"Variable could not be found to assign to: '{this.variableName}'", (Object) this);
    }
    if (!((Ink.Runtime.Object) this._runtimeAssignment != (Ink.Runtime.Object) null))
      return;
    this._runtimeAssignment.isGlobal = variableResolveResult.isGlobal;
  }

  public override string typeName
  {
    get
    {
      if (this.isNewTemporaryDeclaration)
        return "temp";
      return this.isGlobalDeclaration ? "VAR" : "variable assignment";
    }
  }
}
