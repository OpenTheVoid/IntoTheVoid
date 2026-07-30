// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Sequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
[TaskIcon("{SkinColor}SequenceIcon.png")]
public class Sequence : Composite
{
  private int currentChildIndex;
  private TaskStatus executionStatus;

  public override int CurrentChildIndex() => this.currentChildIndex;

  public override bool CanExecute()
  {
    return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Failure;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    ++this.currentChildIndex;
    this.executionStatus = childStatus;
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.currentChildIndex = childIndex;
    this.executionStatus = TaskStatus.Inactive;
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.currentChildIndex = 0;
  }
}
