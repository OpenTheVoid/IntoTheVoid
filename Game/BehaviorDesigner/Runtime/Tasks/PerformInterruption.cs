// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.PerformInterruption
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Perform the actual interruption. This will immediately stop the specified tasks from running and will return success or failure depending on the value of interrupt success.")]
[TaskIcon("{SkinColor}PerformInterruptionIcon.png")]
public class PerformInterruption : Action
{
  [Tooltip("The list of tasks to interrupt. Can be any number of tasks")]
  public Interrupt[] interruptTasks;
  [Tooltip("When we interrupt the task should we return a task status of success?")]
  public SharedBool interruptSuccess;

  public override TaskStatus OnUpdate()
  {
    for (int index = 0; index < this.interruptTasks.Length; ++index)
      this.interruptTasks[index].DoInterrupt(this.interruptSuccess.Value ? TaskStatus.Success : TaskStatus.Failure);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.interruptTasks = (Interrupt[]) null;
    this.interruptSuccess = (SharedBool) false;
  }
}
