// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Return
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class Return : Object
{
  public Expression returnedExpression { get; protected set; }

  public Return(Expression returnedExpression = null)
  {
    if (!(bool) (Object) returnedExpression)
      return;
    this.returnedExpression = this.AddContent<Expression>(returnedExpression);
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container runtimeObject = new Container();
    if ((bool) (Object) this.returnedExpression)
    {
      runtimeObject.AddContent(this.returnedExpression.runtimeObject);
    }
    else
    {
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
      runtimeObject.AddContent((Ink.Runtime.Object) new Void());
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    }
    runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.PopFunction());
    return (Ink.Runtime.Object) runtimeObject;
  }
}
