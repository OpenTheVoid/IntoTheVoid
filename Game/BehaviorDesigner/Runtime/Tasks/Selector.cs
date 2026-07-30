// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Selector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The selector task is similar to an \"or\" operation. It will return success as soon as one of its child tasks return success. If a child task returns failure then it will sequentially run the next task. If no child task returns success then it will return failure.")]
[TaskIcon("{SkinColor}SelectorIcon.png")]
public class Selector : Composite
{
  private int currentChildIndex;
  private TaskStatus executionStatus;

  public override int CurrentChildIndex() => this.currentChildIndex;

  public override bool CanExecute()
  {
    return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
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
