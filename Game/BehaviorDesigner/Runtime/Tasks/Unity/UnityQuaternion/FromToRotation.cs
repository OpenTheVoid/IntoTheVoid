// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.FromToRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores a rotation which rotates from the first direction to the second.")]
public class FromToRotation : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from rotation")]
  public SharedVector3 fromDirection;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to rotation")]
  public SharedVector3 toDirection;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromDirection = this.toDirection = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedQuaternion) Quaternion.identity;
  }
}
