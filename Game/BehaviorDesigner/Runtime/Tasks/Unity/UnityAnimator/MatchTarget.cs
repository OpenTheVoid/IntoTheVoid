// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.MatchTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Automatically adjust the gameobject position and rotation so that the AvatarTarget reaches the matchPosition when the current state is at the specified progress. Returns Success.")]
public class MatchTarget : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position we want the body part to reach")]
  public SharedVector3 matchPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The rotation in which we want the body part to be")]
  public SharedQuaternion matchRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The body part that is involved in the match")]
  public AvatarTarget targetBodyPart;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Weights for matching position")]
  public Vector3 weightMaskPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Weights for matching rotation")]
  public float weightMaskRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Start time within the animation clip")]
  public float startNormalizedTime;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("End time within the animation clip")]
  public float targetNormalizedTime = 1f;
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
    this.animator.MatchTarget(this.matchPosition.Value, this.matchRotation.Value, this.targetBodyPart, new MatchTargetWeightMask(this.weightMaskPosition, this.weightMaskRotation), this.startNormalizedTime, this.targetNormalizedTime);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.matchPosition = (SharedVector3) Vector3.zero;
    this.matchRotation = (SharedQuaternion) Quaternion.identity;
    this.targetBodyPart = AvatarTarget.Root;
    this.weightMaskPosition = Vector3.zero;
    this.weightMaskRotation = 0.0f;
    this.startNormalizedTime = 0.0f;
    this.targetNormalizedTime = 1f;
  }
}
