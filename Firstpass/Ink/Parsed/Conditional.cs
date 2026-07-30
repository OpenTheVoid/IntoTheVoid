// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Conditional
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Parsed;

public class Conditional : Object
{
  private ControlCommand _reJoinTarget;

  public Expression initialCondition { get; private set; }

  public List<ConditionalSingleBranch> branches { get; private set; }

  public Conditional(Expression condition, List<ConditionalSingleBranch> branches)
  {
    this.initialCondition = condition;
    if ((bool) (Object) this.initialCondition)
      this.AddContent<Expression>(condition);
    this.branches = branches;
    if (this.branches == null)
      return;
    this.AddContent<Object>(this.branches.Cast<Object>().ToList<Object>());
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container runtimeObject1 = new Container();
    if ((bool) (Object) this.initialCondition)
      runtimeObject1.AddContent(this.initialCondition.runtimeObject);
    foreach (Object branch in this.branches)
    {
      Container runtimeObject2 = (Container) branch.runtimeObject;
      runtimeObject1.AddContent((Ink.Runtime.Object) runtimeObject2);
    }
    if ((Object) this.initialCondition != (Object) null && (Object) this.branches[0].ownExpression != (Object) null && !this.branches[this.branches.Count - 1].isElse)
      runtimeObject1.AddContent((Ink.Runtime.Object) ControlCommand.PopEvaluatedValue());
    this._reJoinTarget = ControlCommand.NoOp();
    runtimeObject1.AddContent((Ink.Runtime.Object) this._reJoinTarget);
    return (Ink.Runtime.Object) runtimeObject1;
  }

  public override void ResolveReferences(Story context)
  {
    Ink.Runtime.Path path = this._reJoinTarget.path;
    foreach (ConditionalSingleBranch branch in this.branches)
      branch.returnDivert.targetPath = path;
    base.ResolveReferences(context);
  }
}
