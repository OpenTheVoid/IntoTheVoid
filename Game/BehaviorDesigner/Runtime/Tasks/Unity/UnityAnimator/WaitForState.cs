// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.WaitForState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Waits for the Animator to reach the specified state.")]
public class WaitForState : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the state")]
  public SharedString stateName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The layer where the state is")]
  public SharedInt layer = -1;
  private Animator animator;
  private GameObject prevGameObject;
  private int stateHash;

  public override void OnAwake() => this.stateHash = Animator.StringToHash(this.stateName.Value);

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.animator = defaultGameObject.GetComponent<Animator>();
    this.prevGameObject = defaultGameObject;
    if (this.animator.HasState(this.layer.Value, this.stateHash))
      return;
    Debug.LogError((object) $"Error: The Animator does not have the state {this.stateName.Value} on layer {this.layer.Value.ToString()}");
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogWarning((object) "Animator is null");
      return TaskStatus.Failure;
    }
    return this.animator.GetCurrentAnimatorStateInfo(this.layer.Value).shortNameHash == this.stateHash ? TaskStatus.Success : TaskStatus.Running;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.stateName = (SharedString) "";
    this.layer = -1;
  }
}
