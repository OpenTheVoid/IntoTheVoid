// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.IsName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Returns success if the specified name matches the name of the active state.")]
public class IsName : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The layer's index")]
  public SharedInt index;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The state name to compare")]
  public SharedString name;
  private Animator animator;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.animator = defaultGameObject.GetComponent<Animator>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogWarning((object) "Animator is null");
      return TaskStatus.Failure;
    }
    return !this.animator.GetCurrentAnimatorStateInfo(this.index.Value).IsName(this.name.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.index = (SharedInt) 0;
    this.name = (SharedString) "";
  }
}
