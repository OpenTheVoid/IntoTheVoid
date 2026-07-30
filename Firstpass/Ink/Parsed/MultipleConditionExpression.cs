// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.MultipleConditionExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Parsed;

public class MultipleConditionExpression : Expression
{
  public List<Expression> subExpressions => this.content.Cast<Expression>().ToList<Expression>();

  public MultipleConditionExpression(List<Expression> conditionExpressions)
  {
    this.AddContent<Expression>(conditionExpressions);
  }

  public override void GenerateIntoContainer(Container container)
  {
    bool flag = true;
    foreach (Expression subExpression in this.subExpressions)
    {
      subExpression.GenerateIntoContainer(container);
      if (!flag)
        container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("&&"));
      flag = false;
    }
  }
}
