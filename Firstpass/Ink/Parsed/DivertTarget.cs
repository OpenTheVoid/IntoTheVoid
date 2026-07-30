// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.DivertTarget
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class DivertTarget : Expression
{
  public Divert divert;
  private DivertTargetValue _runtimeDivertTargetValue;
  private Ink.Runtime.Divert _runtimeDivert;

  public DivertTarget(Divert divert) => this.divert = this.AddContent<Divert>(divert);

  public override void GenerateIntoContainer(Container container)
  {
    this.divert.GenerateRuntimeObject();
    this._runtimeDivert = this.divert.runtimeDivert;
    this._runtimeDivertTargetValue = new DivertTargetValue();
    container.AddContent((Ink.Runtime.Object) this._runtimeDivertTargetValue);
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (this.divert.isDone || this.divert.isEnd)
    {
      this.Error("Can't Can't use -> DONE or -> END as variable divert targets", (Object) this);
    }
    else
    {
      Object parent1;
      for (Object @object = (Object) this; (bool) @object && @object is Expression; @object = parent1)
      {
        bool flag1 = false;
        bool flag2 = false;
        parent1 = @object.parent;
        switch (parent1)
        {
          case BinaryExpression _:
            BinaryExpression binaryExpression = parent1 as BinaryExpression;
            if (binaryExpression.opName != "==" && binaryExpression.opName != "!=")
            {
              flag1 = true;
            }
            else
            {
              if (!(binaryExpression.leftExpression is DivertTarget) && !(binaryExpression.leftExpression is VariableReference))
                flag1 = true;
              if (!(binaryExpression.rightExpression is DivertTarget) && !(binaryExpression.rightExpression is VariableReference))
                flag1 = true;
            }
            flag2 = true;
            break;
          case FunctionCall _:
            FunctionCall functionCall = parent1 as FunctionCall;
            if (!functionCall.isTurnsSince && !functionCall.isReadCount)
              flag1 = true;
            flag2 = true;
            break;
          case Expression _:
            flag1 = true;
            flag2 = true;
            break;
          // case MultipleConditionExpression _:
          //   flag1 = true;
          //   flag2 = true;
          //   break;
          case Choice _ when (Object) ((Choice) parent1).condition == @object:
            flag1 = true;
            flag2 = true;
            break;
          case Conditional _:
          case ConditionalSingleBranch _:
            flag1 = true;
            flag2 = true;
            break;
        }
        if (flag1)
          this.Error($"Can't use a divert target like that. Did you intend to call '{this.divert.target?.ToString()}' as a function: likeThis(), or check the read count: likeThis, with no arrows?", (Object) this);
        if (flag2)
          break;
      }
      if (this._runtimeDivert.hasVariableTarget)
        this.Error($"Since '{this.divert.target.dotSeparatedComponents}' is a variable, it shouldn't be preceded by '->' here.");
      this._runtimeDivertTargetValue.targetPath = this._runtimeDivert.targetPath;
      Object targetContent = this.divert.targetContent;
      if (!(targetContent != (Object) null))
        return;
      Container containerForCounting = targetContent.containerForCounting;
      if ((Ink.Runtime.Object) containerForCounting != (Ink.Runtime.Object) null)
      {
        FunctionCall parent2 = this.parent as FunctionCall;
        if ((bool) (Object) parent2 && parent2.isTurnsSince)
        {
          containerForCounting.turnIndexShouldBeCounted = true;
        }
        else
        {
          containerForCounting.visitsShouldBeCounted = true;
          containerForCounting.turnIndexShouldBeCounted = true;
        }
      }
      FlowBase flowBase = targetContent as FlowBase;
      if (!((Object) flowBase != (Object) null) || flowBase.arguments == null)
        return;
      foreach (FlowBase.Argument obj in flowBase.arguments)
      {
        if (obj.isByReference)
          this.Error($"Can't store a divert target to a knot or function that has by-reference arguments ('{flowBase.identifier?.ToString()}' has 'ref {obj.identifier?.ToString()}').");
      }
    }
  }

  public override bool Equals(object obj)
  {
    DivertTarget divertTarget = obj as DivertTarget;
    return !((Object) divertTarget == (Object) null) && this.divert.target.dotSeparatedComponents.Equals(divertTarget.divert.target.dotSeparatedComponents);
  }

  public override int GetHashCode() => this.divert.target.dotSeparatedComponents.GetHashCode();
}
