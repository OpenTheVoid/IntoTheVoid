// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Parallel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the sequence task, the parallel task will run each child task until a child task returns failure. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. Like the sequence class, the parallel task will return success once all of its children tasks have return success. If one tasks returns failure the parallel task will end all of the child tasks and return failure.")]
[TaskIcon("{SkinColor}ParallelIcon.png")]
public class Parallel : Composite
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

  public override TaskStatus OverrideStatus(TaskStatus status)
  {
    bool flag = true;
    for (int index = 0; index < this.executionStatus.Length; ++index)
    {
      if (this.executionStatus[index] == TaskStatus.Running)
        flag = false;
      else if (this.executionStatus[index] == TaskStatus.Failure)
        return TaskStatus.Failure;
    }
    return !flag ? TaskStatus.Running : TaskStatus.Success;
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.currentChildIndex = 0;
    for (int index = 0; index < this.executionStatus.Length; ++index)
      this.executionStatus[index] = TaskStatus.Inactive;
  }

  public override void OnEnd()
  {
    for (int index = 0; index < this.executionStatus.Length; ++index)
      this.executionStatus[index] = TaskStatus.Inactive;
    this.currentChildIndex = 0;
  }
}
