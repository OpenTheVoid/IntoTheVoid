// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Choice
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;

#nullable disable
namespace Ink.Parsed;

public class Choice : Object, IWeavePoint, INamedContent
{
  private ChoicePoint _runtimeChoice;
  private Container _innerContentContainer;
  private Container _outerContainer;
  private Container _startContentRuntimeContainer;
  private Ink.Runtime.Divert _divertToStartContentOuter;
  private Ink.Runtime.Divert _divertToStartContentInner;
  private Container _r1Label;
  private Container _r2Label;
  private DivertTargetValue _returnToR1;
  private DivertTargetValue _returnToR2;
  private Expression _condition;

  public ContentList startContent { get; protected set; }

  public ContentList choiceOnlyContent { get; protected set; }

  public ContentList innerContent { get; protected set; }

  public string name => this.identifier?.name;

  public Identifier identifier { get; set; }

  public Expression condition
  {
    get => this._condition;
    set
    {
      this._condition = value;
      if (!(bool) (Object) this._condition)
        return;
      this.AddContent<Expression>(this._condition);
    }
  }

  public bool onceOnly { get; set; }

  public bool isInvisibleDefault { get; set; }

  public int indentationDepth { get; set; }

  public bool hasWeaveStyleInlineBrackets { get; set; }

  public Container runtimeContainer => this._innerContentContainer;

  public Container innerContentContainer => this._innerContentContainer;

  public override Container containerForCounting => this._innerContentContainer;

  public override Ink.Runtime.Path runtimePath => this._innerContentContainer.path;

  public Choice(ContentList startContent, ContentList choiceOnlyContent, ContentList innerContent)
  {
    this.startContent = startContent;
    this.choiceOnlyContent = choiceOnlyContent;
    this.innerContent = innerContent;
    this.indentationDepth = 1;
    if ((bool) (Object) startContent)
      this.AddContent<ContentList>(this.startContent);
    if ((bool) (Object) choiceOnlyContent)
      this.AddContent<ContentList>(this.choiceOnlyContent);
    if ((bool) (Object) innerContent)
      this.AddContent<ContentList>(this.innerContent);
    this.onceOnly = true;
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    this._outerContainer = new Container();
    this._runtimeChoice = new ChoicePoint(this.onceOnly);
    this._runtimeChoice.isInvisibleDefault = this.isInvisibleDefault;
    if ((bool) (Object) this.startContent || (bool) (Object) this.choiceOnlyContent || (bool) (Object) this.condition)
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
    if ((bool) (Object) this.startContent)
    {
      this._returnToR1 = new DivertTargetValue();
      this._outerContainer.AddContent((Ink.Runtime.Object) this._returnToR1);
      this._outerContainer.AddContent((Ink.Runtime.Object) new Ink.Runtime.VariableAssignment("$r", true));
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.BeginString());
      this._divertToStartContentOuter = new Ink.Runtime.Divert();
      this._outerContainer.AddContent((Ink.Runtime.Object) this._divertToStartContentOuter);
      this._startContentRuntimeContainer = this.startContent.GenerateRuntimeObject() as Container;
      this._startContentRuntimeContainer.name = "s";
      this._startContentRuntimeContainer.AddContent((Ink.Runtime.Object) new Ink.Runtime.Divert()
      {
        variableDivertName = "$r"
      });
      this._outerContainer.AddToNamedContentOnly((Ink.Runtime.INamedContent) this._startContentRuntimeContainer);
      this._r1Label = new Container();
      this._r1Label.name = "$r1";
      this._outerContainer.AddContent((Ink.Runtime.Object) this._r1Label);
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.EndString());
      this._runtimeChoice.hasStartContent = true;
    }
    if ((bool) (Object) this.choiceOnlyContent)
    {
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.BeginString());
      this._outerContainer.AddContentsOfContainer(this.choiceOnlyContent.GenerateRuntimeObject() as Container);
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.EndString());
      this._runtimeChoice.hasChoiceOnlyContent = true;
    }
    if ((bool) (Object) this.condition)
    {
      this.condition.GenerateIntoContainer(this._outerContainer);
      this._runtimeChoice.hasCondition = true;
    }
    if ((bool) (Object) this.startContent || (bool) (Object) this.choiceOnlyContent || (bool) (Object) this.condition)
      this._outerContainer.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    this._outerContainer.AddContent((Ink.Runtime.Object) this._runtimeChoice);
    this._innerContentContainer = new Container();
    if ((bool) (Object) this.startContent)
    {
      this._returnToR2 = new DivertTargetValue();
      this._innerContentContainer.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
      this._innerContentContainer.AddContent((Ink.Runtime.Object) this._returnToR2);
      this._innerContentContainer.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
      this._innerContentContainer.AddContent((Ink.Runtime.Object) new Ink.Runtime.VariableAssignment("$r", true));
      this._divertToStartContentInner = new Ink.Runtime.Divert();
      this._innerContentContainer.AddContent((Ink.Runtime.Object) this._divertToStartContentInner);
      this._r2Label = new Container();
      this._r2Label.name = "$r2";
      this._innerContentContainer.AddContent((Ink.Runtime.Object) this._r2Label);
    }
    if ((bool) (Object) this.innerContent)
      this._innerContentContainer.AddContentsOfContainer(this.innerContent.GenerateRuntimeObject() as Container);
    if (this.story.countAllVisits)
      this._innerContentContainer.visitsShouldBeCounted = true;
    this._innerContentContainer.countingAtStartOnly = true;
    return (Ink.Runtime.Object) this._outerContainer;
  }

  public override void ResolveReferences(Story context)
  {
    if ((bool) (Ink.Runtime.Object) this._innerContentContainer)
    {
      this._runtimeChoice.pathOnChoice = this._innerContentContainer.path;
      if (this.onceOnly)
        this._innerContentContainer.visitsShouldBeCounted = true;
    }
    if ((bool) (Ink.Runtime.Object) this._returnToR1)
      this._returnToR1.targetPath = this._r1Label.path;
    if ((bool) (Ink.Runtime.Object) this._returnToR2)
      this._returnToR2.targetPath = this._r2Label.path;
    if ((bool) (Ink.Runtime.Object) this._divertToStartContentOuter)
      this._divertToStartContentOuter.targetPath = this._startContentRuntimeContainer.path;
    if ((bool) (Ink.Runtime.Object) this._divertToStartContentInner)
      this._divertToStartContentInner.targetPath = this._startContentRuntimeContainer.path;
    base.ResolveReferences(context);
    if (this.identifier == null || this.identifier.name.Length <= 0)
      return;
    context.CheckForNamingCollisions((Object) this, this.identifier, Story.SymbolType.SubFlowAndWeave);
  }

  public override string ToString()
  {
    return (Object) this.choiceOnlyContent != (Object) null ? $"* {this.startContent}[{this.choiceOnlyContent}]..." : $"* {this.startContent}...";
  }
}
