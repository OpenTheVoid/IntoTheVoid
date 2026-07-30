// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.BinaryExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class BinaryExpression : Expression
{
  public Expression leftExpression;
  public Expression rightExpression;
  public string opName;

  public BinaryExpression(Expression left, Expression right, string opName)
  {
    this.leftExpression = this.AddContent<Expression>(left);
    this.rightExpression = this.AddContent<Expression>(right);
    this.opName = opName;
  }

  public override void GenerateIntoContainer(Container container)
  {
    this.leftExpression.GenerateIntoContainer(container);
    this.rightExpression.GenerateIntoContainer(container);
    this.opName = this.NativeNameForOp(this.opName);
    container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName(this.opName));
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (!(this.NativeNameForOp(this.opName) == "?"))
      return;
    UnaryExpression leftExpression = this.leftExpression as UnaryExpression;
    if (!((Object) leftExpression != (Object) null) || !(leftExpression.op == "not") && !(leftExpression.op == "!"))
      return;
    this.Error($"Using 'not' or '!' here negates '{leftExpression.innerExpression?.ToString()}' rather than the result of the '?' or 'has' operator. You need to add parentheses around the (A ? B) expression.");
  }

  private string NativeNameForOp(string opName)
  {
    switch (opName)
    {
      case "and":
        return "&&";
      case "or":
        return "||";
      case "mod":
        return "%";
      case "has":
        return "?";
      case "hasnt":
        return "!?";
      default:
        return opName;
    }
  }

  public override string ToString()
  {
    return $"({this.leftExpression} {this.opName} {this.rightExpression})";
  }
}
