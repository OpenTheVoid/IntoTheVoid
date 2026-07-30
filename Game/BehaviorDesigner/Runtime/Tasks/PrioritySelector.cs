// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.PrioritySelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the selector task, the priority selector task will return success as soon as a child task returns success. Instead of running the tasks sequentially from left to right within the tree, the priority selector will ask the task what its priority is to determine the order. The higher priority tasks have a higher chance at being run first.")]
[TaskIcon("{SkinColor}PrioritySelectorIcon.png")]
public class PrioritySelector : Composite
{
  private int currentChildIndex;
  private TaskStatus executionStatus;
  private List<int> childrenExecutionOrder = new List<int>();

  public override void OnStart()
  {
    this.childrenExecutionOrder.Clear();
    for (int index1 = 0; index1 < this.children.Count; ++index1)
    {
      bool inRefreshRate;
      float priority = this.children[index1].GetPriority(false, out inRefreshRate);
      int index2 = this.childrenExecutionOrder.Count;
      for (int index3 = 0; index3 < this.childrenExecutionOrder.Count; ++index3)
      {
        if ((double) this.children[this.childrenExecutionOrder[index3]].GetPriority(false, out inRefreshRate) < (double) priority)
        {
          index2 = index3;
          break;
        }
      }
      this.childrenExecutionOrder.Insert(index2, index1);
    }
  }

  public override int CurrentChildIndex() => this.childrenExecutionOrder[this.currentChildIndex];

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
