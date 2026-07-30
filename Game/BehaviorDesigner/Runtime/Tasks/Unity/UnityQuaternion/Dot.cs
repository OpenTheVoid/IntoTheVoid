// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.Dot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the dot product between two rotations.")]
public class Dot : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first rotation")]
  public SharedQuaternion leftRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second rotation")]
  public SharedQuaternion rightRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.leftRotation = this.rightRotation = (SharedQuaternion) Quaternion.identity;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
