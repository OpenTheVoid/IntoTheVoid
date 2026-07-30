// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SendEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Sends an event to the behavior tree, returns success after sending the event.")]
[HelpURL("https://www.opsive.com/support/documentation/behavior-designer/events/")]
[TaskIcon("{SkinColor}SendEventIcon.png")]
public class SendEvent : Action
{
  [Tooltip("The GameObject of the behavior tree that should have the event sent to it. If null use the current behavior")]
  public SharedGameObject targetGameObject;
  [Tooltip("The event to send")]
  public SharedString eventName;
  [Tooltip("The group of the behavior tree that the event should be sent to")]
  public SharedInt group;
  [Tooltip("Optionally specify a first argument to send")]
  [SharedRequired]
  public SharedVariable argument1;
  [Tooltip("Optionally specify a second argument to send")]
  [SharedRequired]
  public SharedVariable argument2;
  [Tooltip("Optionally specify a third argument to send")]
  [SharedRequired]
  public SharedVariable argument3;
  private BehaviorTree behaviorTree;

  public override void OnStart()
  {
    BehaviorTree[] components = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponents<BehaviorTree>();
    if (components.Length == 1)
    {
      this.behaviorTree = components[0];
    }
    else
    {
      if (components.Length <= 1)
        return;
      for (int index = 0; index < components.Length; ++index)
      {
        if (components[index].Group == this.group.Value)
        {
          this.behaviorTree = components[index];
          break;
        }
      }
      if (!((Object) this.behaviorTree == (Object) null))
        return;
      this.behaviorTree = components[0];
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this.argument1 == null || this.argument1.IsNone)
      this.behaviorTree.SendEvent(this.eventName.Value);
    else if (this.argument2 == null || this.argument2.IsNone)
      this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
    else if (this.argument3 == null || this.argument3.IsNone)
      this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
    else
      this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.eventName = (SharedString) "";
  }
}
