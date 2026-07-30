// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.Euler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the quaternion of a euler vector.")]
public class Euler : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The euler vector")]
  public SharedVector3 eulerVector;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored quaternion")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.Euler(this.eulerVector.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.eulerVector = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedQuaternion) Quaternion.identity;
  }
}
