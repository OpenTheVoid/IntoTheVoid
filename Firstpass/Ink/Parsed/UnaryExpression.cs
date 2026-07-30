// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.UnaryExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System;

#nullable disable
namespace Ink.Parsed;

public class UnaryExpression : Expression
{
  public Expression innerExpression;
  public string op;

  public static Expression WithInner(Expression inner, string op)
  {
    Number number = inner as Number;
    if ((bool) (Object) number)
    {
      switch (op)
      {
        case "-":
          if (number.value is int)
            return (Expression) new Number((object) -(int) number.value);
          if (number.value is float)
            return (Expression) new Number((object) (float) -(double) (float) number.value);
          break;
        case "!":
        case "not":
          if (number.value is int)
            return (Expression) new Number((object) ((int) number.value == 0));
          if (number.value is float)
            return (Expression) new Number((object) ((double) (float) number.value == 0.0));
          if (number.value is bool)
            return (Expression) new Number((object) !(bool) number.value);
          break;
      }
      throw new Exception("Unexpected operation or number type");
    }
    return (Expression) new UnaryExpression(inner, op);
  }

  public UnaryExpression(Expression inner, string op)
  {
    this.innerExpression = this.AddContent<Expression>(inner);
    this.op = op;
  }

  public override void GenerateIntoContainer(Container container)
  {
    this.innerExpression.GenerateIntoContainer(container);
    container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName(this.nativeNameForOp));
  }

  public override string ToString() => this.nativeNameForOp + this.innerExpression?.ToString();

  private string nativeNameForOp
  {
    get
    {
      if (this.op == "-")
        return "_";
      return this.op == "not" ? "!" : this.op;
    }
  }
}
