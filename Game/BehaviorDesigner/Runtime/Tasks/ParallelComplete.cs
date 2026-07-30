// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ParallelComplete
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the parallel selector task, except the parallel complete task will return the child status as soon as the child returns success or failure.The child tasks are executed simultaneously.")]
[TaskIcon("{SkinColor}ParallelCompleteIcon.png")]
public class ParallelComplete : Composite
{
  private int currentChildIndex;
  private TaskStatus[] executionStatus;

  public override void OnAwake() => this.executionStatus = new TaskStatus[this.children.Count];

  public override void OnChildStarted(int childIndex)
  {
    ++this.currentChildIndex;
    this.executionStatus[childIndex] = TaskStatus.Running;
  }

  public override bool CanRunParallelChildren() => true;

  public override int CurrentChildIndex() => this.currentChildIndex;

  public override bool CanExecute() => this.currentChildIndex < this.children.Count;

  public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
  {
    this.executionStatus[childIndex] = childStatus;
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.currentChildIndex = 0;
    for (int index = 0; index < this.executionStatus.Length; ++index)
      this.executionStatus[index] = TaskStatus.Inactive;
  }

  public override TaskStatus OverrideStatus(TaskStatus status)
  {
    if (this.currentChildIndex == 0)
      return TaskStatus.Success;
    for (int index = 0; index < this.currentChildIndex; ++index)
    {
      if (this.executionStatus[index] == TaskStatus.Success || this.executionStatus[index] == TaskStatus.Failure)
        return this.executionStatus[index];
    }
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    for (int index = 0; index < this.executionStatus.Length; ++index)
      this.executionStatus[index] = TaskStatus.Inactive;
    this.currentChildIndex = 0;
  }
}
