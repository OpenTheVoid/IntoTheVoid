// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.SetLookAtWeight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Sets the look at weight. Returns success immediately after.")]
public class SetLookAtWeight : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("(0-1) the global weight of the LookAt, multiplier for other parameters.")]
  public SharedFloat weight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("(0-1) determines how much the body is involved in the LookAt.")]
  public float bodyWeight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("(0-1) determines how much the head is involved in the LookAt.")]
  public float headWeight = 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("(0-1) determines how much the eyes are involved in the LookAt.")]
  public float eyesWeight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("(0-1) 0.0 means the character is completely unrestrained in motion, 1.0 means he's completely clamped (look at becomes impossible), and 0.5 means he'll be able to move on half of the possible range (180 degrees).")]
  public float clampWeight = 0.5f;
  private Animator animator;
  private bool weightSet;

  public override void OnStart()
  {
    this.animator = this.GetComponent<Animator>();
    this.weightSet = false;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogWarning((object) "Animator is null");
      return TaskStatus.Failure;
    }
    return !this.weightSet ? TaskStatus.Running : TaskStatus.Success;
  }

  public override void OnAnimatorIK()
  {
    if ((Object) this.animator == (Object) null)
      return;
    this.animator.SetLookAtWeight(this.weight.Value, this.bodyWeight, this.headWeight, this.eyesWeight, this.clampWeight);
    this.weightSet = true;
  }

  public override void OnReset()
  {
    this.weight = (SharedFloat) 0.0f;
    this.bodyWeight = 0.0f;
    this.headWeight = 1f;
    this.eyesWeight = 0.0f;
    this.clampWeight = 0.5f;
  }
}
