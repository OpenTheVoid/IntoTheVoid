// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.MoveTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Move towards the specified position. The position can either be specified by a transform or position. If the transform is used then the position will not be used.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}MoveTowardsIcon.png")]
public class MoveTowards : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the agent")]
  public SharedFloat speed;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has arrived when the magnitude is less than this value")]
  public SharedFloat arriveDistance = (SharedFloat) 0.1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agent be looking at the target position?")]
  public SharedBool lookAtTarget = (SharedBool) true;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Max rotation delta if lookAtTarget is enabled")]
  public SharedFloat maxLookAtRotationDelta;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is moving towards")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("If target is null then use the target position")]
  public SharedVector3 targetPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("PositionOffset")]
  public SharedVector3 targetPositionOffset;

  public override void OnStart()
  {
    base.OnStart();
    this.target = (SharedGameObject) Object.FindObjectOfType<UltimateCharacterLocomotion>().gameObject;
  }

  public override TaskStatus OnUpdate()
  {
    Vector3 target = this.Target();
    if ((double) Vector3.Magnitude(this.transform.position - target) < (double) this.arriveDistance.Value)
      return TaskStatus.Success;
    this.transform.position = Vector3.MoveTowards(this.transform.position, target, this.speed.Value * Time.deltaTime);
    if (this.lookAtTarget.Value && (double) (target - this.transform.position).sqrMagnitude > 0.0099999997764825821)
      this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(target - this.transform.position), this.maxLookAtRotationDelta.Value);
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    return this.target == null || (Object) this.target.Value == (Object) null ? this.targetPosition.Value + this.targetPositionOffset.Value : this.target.Value.transform.position + this.targetPositionOffset.Value;
  }

  public override void OnReset() => base.OnReset();
}
