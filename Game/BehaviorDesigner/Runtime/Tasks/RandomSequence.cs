// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.RandomSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the sequence task, the random sequence task will return success as soon as every child task returns success.  The difference is that the random sequence class will run its children in a random order. The sequence task is deterministic in that it will always run the tasks from left to right within the tree. The random sequence task shuffles the child tasks up and then begins execution in a random order. Other than that the random sequence class is the same as the sequence class. It will stop running tasks as soon as a single task ends in failure. On a task failure it will stop executing all of the child tasks and return failure. If no child returns failure then it will return success.")]
[TaskIcon("{SkinColor}RandomSequenceIcon.png")]
public class RandomSequence : Composite
{
  [Tooltip("Seed the random number generator to make things easier to debug")]
  public int seed;
  [Tooltip("Do we want to use the seed?")]
  public bool useSeed;
  private List<int> childIndexList = new List<int>();
  private Stack<int> childrenExecutionOrder = new Stack<int>();
  private TaskStatus executionStatus;

  public override void OnAwake()
  {
    if (this.useSeed)
      Random.InitState(this.seed);
    this.childIndexList.Clear();
    for (int index = 0; index < this.children.Count; ++index)
      this.childIndexList.Add(index);
  }

  public override void OnStart() => this.ShuffleChilden();

  public override int CurrentChildIndex() => this.childrenExecutionOrder.Peek();

  public override bool CanExecute()
  {
    return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    if (this.childrenExecutionOrder.Count > 0)
      this.childrenExecutionOrder.Pop();
    this.executionStatus = childStatus;
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.childrenExecutionOrder.Clear();
    this.executionStatus = TaskStatus.Inactive;
    this.ShuffleChilden();
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.childrenExecutionOrder.Clear();
  }

  public override void OnReset()
  {
    this.seed = 0;
    this.useSeed = false;
  }

  private void ShuffleChilden()
  {
    for (int count = this.childIndexList.Count; count > 0; --count)
    {
      int index = Random.Range(0, count);
      int childIndex = this.childIndexList[index];
      this.childrenExecutionOrder.Push(childIndex);
      this.childIndexList[index] = this.childIndexList[count - 1];
      this.childIndexList[count - 1] = childIndex;
    }
  }
}
