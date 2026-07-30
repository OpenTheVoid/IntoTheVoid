// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.MoveTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Move from the current position to the target position.")]
public class MoveTowards : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The current position")]
  public SharedVector3 currentPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target position")]
  public SharedVector3 targetPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The movement speed")]
  public SharedFloat speed;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The move resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.currentPosition = this.targetPosition = this.storeResult = (SharedVector3) Vector3.zero;
    this.speed = (SharedFloat) 0.0f;
  }
}
