// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.Sequence
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Runtime;
using System.Collections.Generic;

#nullable disable
namespace Ink.Parsed;

public class Sequence : Object
{
  public List<Object> sequenceElements;
  public SequenceType sequenceType;
  private List<Sequence.SequenceDivertToResolve> _sequenceDivertsToResove;

  public Sequence(List<ContentList> elementContentLists, SequenceType sequenceType)
  {
    this.sequenceType = sequenceType;
    this.sequenceElements = new List<Object>();
    foreach (ContentList elementContentList in elementContentLists)
    {
      List<Object> content = elementContentList.content;
      Object subContent = content == null || content.Count == 0 ? (Object) elementContentList : (Object) new Weave(content);
      this.sequenceElements.Add(subContent);
      this.AddContent<Object>(subContent);
    }
  }

  public override Ink.Runtime.Object GenerateRuntimeObject()
  {
    Container runtimeObject = new Container();
    runtimeObject.visitsShouldBeCounted = true;
    runtimeObject.countingAtStartOnly = true;
    this._sequenceDivertsToResove = new List<Sequence.SequenceDivertToResolve>();
    runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
    runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.VisitIndex());
    bool flag1 = (this.sequenceType & SequenceType.Once) > (SequenceType) 0;
    bool flag2 = (this.sequenceType & SequenceType.Cycle) > (SequenceType) 0;
    bool flag3 = (this.sequenceType & SequenceType.Stopping) > (SequenceType) 0;
    int num = (this.sequenceType & SequenceType.Shuffle) > (SequenceType) 0 ? 1 : 0;
    int count1 = this.sequenceElements.Count;
    if (flag1)
      ++count1;
    if (flag3 | flag1)
    {
      runtimeObject.AddContent((Ink.Runtime.Object) new IntValue(count1 - 1));
      runtimeObject.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("MIN"));
    }
    else if (flag2)
    {
      runtimeObject.AddContent((Ink.Runtime.Object) new IntValue(this.sequenceElements.Count));
      runtimeObject.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("%"));
    }
    if (num != 0)
    {
      ControlCommand controlCommand = ControlCommand.NoOp();
      if (flag1 | flag3)
      {
        int intVal = flag3 ? this.sequenceElements.Count - 1 : this.sequenceElements.Count;
        runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.Duplicate());
        runtimeObject.AddContent((Ink.Runtime.Object) new IntValue(intVal));
        runtimeObject.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("=="));
        Ink.Runtime.Divert divert = new Ink.Runtime.Divert();
        divert.isConditional = true;
        runtimeObject.AddContent((Ink.Runtime.Object) divert);
        this.AddDivertToResolve(divert, (Ink.Runtime.Object) controlCommand);
      }
      int count2 = this.sequenceElements.Count;
      if (flag3)
        --count2;
      runtimeObject.AddContent((Ink.Runtime.Object) new IntValue(count2));
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.SequenceShuffleIndex());
      if (flag1 | flag3)
        runtimeObject.AddContent((Ink.Runtime.Object) controlCommand);
    }
    runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
    ControlCommand controlCommand1 = ControlCommand.NoOp();
    for (int index = 0; index < count1; ++index)
    {
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalStart());
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.Duplicate());
      runtimeObject.AddContent((Ink.Runtime.Object) new IntValue(index));
      runtimeObject.AddContent((Ink.Runtime.Object) NativeFunctionCall.CallWithName("=="));
      runtimeObject.AddContent((Ink.Runtime.Object) ControlCommand.EvalEnd());
      Ink.Runtime.Divert divert1 = new Ink.Runtime.Divert();
      divert1.isConditional = true;
      runtimeObject.AddContent((Ink.Runtime.Object) divert1);
      Container container = index >= this.sequenceElements.Count ? new Container() : (Container) this.sequenceElements[index].runtimeObject;
      container.name = "s" + index.ToString();
      container.InsertContent((Ink.Runtime.Object) ControlCommand.PopEvaluatedValue(), 0);
      Ink.Runtime.Divert divert2 = new Ink.Runtime.Divert();
      container.AddContent((Ink.Runtime.Object) divert2);
      runtimeObject.AddToNamedContentOnly((Ink.Runtime.INamedContent) container);
      this.AddDivertToResolve(divert1, (Ink.Runtime.Object) container);
      this.AddDivertToResolve(divert2, (Ink.Runtime.Object) controlCommand1);
    }
    runtimeObject.AddContent((Ink.Runtime.Object) controlCommand1);
    return (Ink.Runtime.Object) runtimeObject;
  }

  private void AddDivertToResolve(Ink.Runtime.Divert divert, Ink.Runtime.Object targetContent)
  {
    this._sequenceDivertsToResove.Add(new Sequence.SequenceDivertToResolve()
    {
      divert = divert,
      targetContent = targetContent
    });
  }

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    foreach (Sequence.SequenceDivertToResolve sequenceDivertToResolve in this._sequenceDivertsToResove)
      sequenceDivertToResolve.divert.targetPath = sequenceDivertToResolve.targetContent.path;
  }

  private class SequenceDivertToResolve
  {
    public Ink.Runtime.Divert divert;
    public Ink.Runtime.Object targetContent;
  }
}
