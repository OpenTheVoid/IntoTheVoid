// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ParallelSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the selector task, the parallel selector task will return success as soon as a child task returns success. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. If one tasks returns success the parallel selector task will end all of the child tasks and return success. If every child task returns failure then the parallel selector task will return failure.")]
[TaskIcon("{SkinColor}ParallelSelectorIcon.png")]
public class ParallelSelector : Composite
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
    bool flag = true;
    for (int index = 0; index < this.executionStatus.Length; ++index)
    {
      if (this.executionStatus[index] == TaskStatus.Running)
        flag = false;
      else if (this.executionStatus[index] == TaskStatus.Success)
        return TaskStatus.Success;
    }
    return !flag ? TaskStatus.Running : TaskStatus.Failure;
  }

  public override void OnEnd()
  {
    for (int index = 0; index < this.executionStatus.Length; ++index)
      this.executionStatus[index] = TaskStatus.Inactive;
    this.currentChildIndex = 0;
  }
}
