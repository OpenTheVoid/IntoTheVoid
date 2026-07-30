// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ConditionalSingleBranch
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class ConditionalSingleBranch : Object
{
  private Container _contentContainer;
  private Ink.Runtime.Divert _conditionalDivert;
  private Expression _ownExpression;
  private Weave _innerWeave;

  public bool isTrueBranch { get; set; }

  public Expression ownExpression
  {
    get => this._ownExpression;
    set
    {
      this._ownExpression = value;
      if (!(bool) (Object) this._ownExpression)
        return;
      this.AddContent<Expression>(this._ownExpression);
    }
  }

  public bool matchingEquality { get; set; }

  public bool isElse { get; set; }

  public bool isInline { get; set; }

  public Ink.Runtime.Divert returnDivert { get; protected set; }

  public ConditionalSingleBranch(List<Object> content)
  {
    if (content == null)
      return;
    this._innerWeave = new Weave(content);
    this.AddContent<Weave>(this._innerWeave);
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    if ((bool) (Object) this._innerWeave)
    {
      foreach (Object @object in this._innerWeave.content)
      {
        Text source = @object as Text;
        if ((bool) (Object) source && source.text.StartsWith("else:"))
          this.Warning("Saw the text 'else:' which is being treated as content. Did you mean '- else:'?", (Object) source);
      }
    }
    Container container = new Container();
    int num1 = !this.matchingEquality ? 0 : (!this.isElse ? 1 : 0);
    if (num1 != 0)
      container.AddContent((Ink.Runtime.Object) ControlCommand.Duplicate());
    this._conditionalDivert = new Ink.Runtime.Divert();
    this._conditionalDivert.isConditional = !this.isElse;
    if (!this.isTrueBranch && !this.isElse)
    {
      int num2 = (Object) this.ownExpression != (Object) null ? 1 : 0;
      if (num2 != 0)
        container.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
      if ((bool) (Object) this.ownExpression)
        this.ownExpression.GenerateIntoContainer(container);
      if (this.matchingEquality)
        container.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("=="));
      if (num2 != 0)
        container.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    }
    container.AddContent((Ink.Runtime.Object) this._conditionalDivert);
    this._contentContainer = this.GenerateRuntimeForContent();
    this._contentContainer.name = "b";
    if (!this.isInline)
      this._contentContainer.InsertContent((Ink.Runtime.Object) new StringValue("\n"), 0);
    if (num1 != 0 || this.isElse && this.matchingEquality)
      this._contentContainer.InsertContent((Ink.Runtime.Object) ControlCommand.PopEvaluatedValue(), 0);
    container.AddToNamedContentOnly((Ink.Runtime.INamedContent) this._contentContainer);
    this.returnDivert = new Ink.Runtime.Divert();
    this._contentContainer.AddContent((Ink.Runtime.Object) this.returnDivert);
    return (Ink.Runtime.Object) container;
  }

  private Container GenerateRuntimeForContent()
  {
    return (Object) this._innerWeave == (Object) null ? new Container() : this._innerWeave.rootContainer;
  }

  public override void ResolveReferences(Story context)
  {
    this._conditionalDivert.targetPath = this._contentContainer.path;
    base.ResolveReferences(context);
  }
}
