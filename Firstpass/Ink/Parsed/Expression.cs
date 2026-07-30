// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Expression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public abstract class Expression : Object
{
  private Container _prototypeRuntimeConstantExpression;

  public bool outputWhenComplete { get; set; }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container container = new Container();
    container.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
    this.GenerateIntoContainer(container);
    if (this.outputWhenComplete)
      container.AddContent((Ink.Runtime.Object) ControlCommand.EvalOutput());
    container.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    return (Ink.Runtime.Object) container;
  }

  public void GenerateConstantIntoContainer(Container container)
  {
    if ((Ink.Runtime.Object) this._prototypeRuntimeConstantExpression == (Ink.Runtime.Object) null)
    {
      this._prototypeRuntimeConstantExpression = new Container();
      this.GenerateIntoContainer(this._prototypeRuntimeConstantExpression);
    }
    foreach (Ink.Runtime.Object @object in this._prototypeRuntimeConstantExpression.content)
      container.AddContent(@object.Copy());
  }

  public abstract void GenerateIntoContainer(Container container);
}
