// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.LookRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the quaternion of a forward vector.")]
public class LookRotation : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The forward vector")]
  public SharedVector3 forwardVector;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second Vector3")]
  public SharedVector3 secondVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored quaternion")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.LookRotation(this.forwardVector.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.forwardVector = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedQuaternion) Quaternion.identity;
  }
}
