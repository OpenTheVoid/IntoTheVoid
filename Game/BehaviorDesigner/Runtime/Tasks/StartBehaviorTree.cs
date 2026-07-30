// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.StartBehaviorTree
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Start a new behavior tree and return success after it has been started.")]
[TaskIcon("{SkinColor}StartBehaviorTreeIcon.png")]
public class StartBehaviorTree : Action
{
  [Tooltip("The GameObject of the behavior tree that should be started. If null use the current behavior")]
  public SharedGameObject behaviorGameObject;
  [Tooltip("The group of the behavior tree that should be started")]
  public SharedInt group;
  [Tooltip("Should this task wait for the behavior tree to complete?")]
  public SharedBool waitForCompletion = (SharedBool) false;
  [Tooltip("Should the variables be synchronized?")]
  public SharedBool synchronizeVariables;
  private bool behaviorComplete;
  private Behavior behavior;

  public override void OnStart()
  {
    Behavior[] components = this.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
    if (components.Length == 1)
      this.behavior = components[0];
    else if (components.Length > 1)
    {
      for (int index = 0; index < components.Length; ++index)
      {
        if (components[index].Group == this.group.Value)
        {
          this.behavior = components[index];
          break;
        }
      }
      if ((Object) this.behavior == (Object) null)
        this.behavior = components[0];
    }
    if (!((Object) this.behavior != (Object) null))
      return;
    List<SharedVariable> allVariables = this.Owner.GetAllVariables();
    if (allVariables != null && this.synchronizeVariables.Value)
    {
      for (int index = 0; index < allVariables.Count; ++index)
        this.behavior.SetVariableValue(allVariables[index].Name, (object) allVariables[index]);
    }
    this.behavior.EnableBehavior();
    if (!this.waitForCompletion.Value)
      return;
    this.behaviorComplete = false;
    this.behavior.OnBehaviorEnd += new Behavior.BehaviorHandler(this.BehaviorEnded);
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.behavior == (Object) null)
      return TaskStatus.Failure;
    return this.waitForCompletion.Value && !this.behaviorComplete ? TaskStatus.Running : TaskStatus.Success;
  }

  private void BehaviorEnded(Behavior behavior) => this.behaviorComplete = true;

  public override void OnEnd()
  {
    if (!((Object) this.behavior != (Object) null) || !this.waitForCompletion.Value)
      return;
    this.behavior.OnBehaviorEnd -= new Behavior.BehaviorHandler(this.BehaviorEnded);
  }

  public override void OnReset()
  {
    this.behaviorGameObject = (SharedGameObject) null;
    this.group = (SharedInt) 0;
    this.waitForCompletion = (SharedBool) false;
    this.synchronizeVariables = (SharedBool) false;
  }
}
