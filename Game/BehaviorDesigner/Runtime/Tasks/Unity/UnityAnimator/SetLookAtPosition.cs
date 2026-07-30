// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.SetLookAtPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Sets the look at position. Returns Success.")]
public class SetLookAtPosition : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position to lookAt")]
  public SharedVector3 position;
  private Animator animator;
  private bool positionSet;

  public override void OnStart()
  {
    this.animator = this.GetComponent<Animator>();
    this.positionSet = false;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogWarning((object) "Animator is null");
      return TaskStatus.Failure;
    }
    return !this.positionSet ? TaskStatus.Running : TaskStatus.Success;
  }

  public override void OnAnimatorIK()
  {
    if ((Object) this.animator == (Object) null)
      return;
    this.animator.SetLookAtPosition(this.position.Value);
    this.positionSet = true;
  }

  public override void OnReset() => this.position = (SharedVector3) Vector3.zero;
}
