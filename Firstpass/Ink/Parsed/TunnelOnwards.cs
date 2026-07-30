// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.TunnelOnwards
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class TunnelOnwards : Object
{
  private Divert _divertAfter;
  private DivertTargetValue _overrideDivertTarget;

  public Divert divertAfter
  {
    get => this._divertAfter;
    set
    {
      this._divertAfter = value;
      if (!(bool) (Object) this._divertAfter)
        return;
      this.AddContent<Divert>(this._divertAfter);
    }
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container runtimeObject1 = new Container();
    runtimeObject1.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
    if ((bool) (Object) this.divertAfter)
    {
      Container runtimeObject2 = this.divertAfter.GenerateRuntimeObject() as Container;
      if ((bool) (Ink.Runtime.Object) runtimeObject2)
      {
        List<Expression> arguments = this.divertAfter.arguments;
        if (arguments != null && arguments.Count > 0)
        {
          int num1 = -1;
          int num2 = -1;
          for (int index = 0; index < runtimeObject2.content.Count; ++index)
          {
            ControlCommand controlCommand = runtimeObject2.content[index] as ControlCommand;
            if ((bool) (Ink.Runtime.Object) controlCommand)
            {
              if (num1 == -1 && controlCommand.commandType == ControlCommand.CommandType.EvalStart)
                num1 = index;
              else if (controlCommand.commandType == ControlCommand.CommandType.EvalEnd)
                num2 = index;
            }
          }
          for (int index = num1 + 1; index < num2; ++index)
          {
            runtimeObject2.content[index].parent = (Ink.Runtime.Object) null;
            runtimeObject1.AddContent(runtimeObject2.content[index]);
          }
        }
      }
      this._overrideDivertTarget = new DivertTargetValue();
      runtimeObject1.AddContent((Ink.Runtime.Object) this._overrideDivertTarget);
    }
    else
      runtimeObject1.AddContent((Ink.Runtime.Object) new Void());
    runtimeObject1.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    runtimeObject1.AddContent((Ink.Runtime.Object) ControlCommand.PopTunnel());
    return (Ink.Runtime.Object) runtimeObject1;
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    if (!(bool) (Object) this.divertAfter || !(bool) this.divertAfter.targetContent)
      return;
    this._overrideDivertTarget.targetPath = this.divertAfter.targetContent.runtimePath;
  }
}
