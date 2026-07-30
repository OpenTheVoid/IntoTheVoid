// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.StopBehaviorTree
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Pause or disable a behavior tree and return success after it has been stopped.")]
[TaskIcon("{SkinColor}StopBehaviorTreeIcon.png")]
public class StopBehaviorTree : Action
{
  [Tooltip("The GameObject of the behavior tree that should be stopped. If null use the current behavior")]
  public SharedGameObject behaviorGameObject;
  [Tooltip("The group of the behavior tree that should be stopped")]
  public SharedInt group;
  [Tooltip("Should the behavior be paused or completely disabled")]
  public SharedBool pauseBehavior = (SharedBool) false;
  private Behavior behavior;

  public override void OnStart()
  {
    Behavior[] components = this.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
    if (components.Length == 1)
    {
      this.behavior = components[0];
    }
    else
    {
      if (components.Length <= 1)
        return;
      for (int index = 0; index < components.Length; ++index)
      {
        if (components[index].Group == this.group.Value)
        {
          this.behavior = components[index];
          break;
        }
      }
      if (!((Object) this.behavior == (Object) null))
        return;
      this.behavior = components[0];
    }
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.behavior == (Object) null)
      return TaskStatus.Failure;
    this.behavior.DisableBehavior(this.pauseBehavior.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.behaviorGameObject = (SharedGameObject) null;
    this.group = (SharedInt) 0;
    this.pauseBehavior = (SharedBool) false;
  }
}
