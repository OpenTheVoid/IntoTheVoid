// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.Angle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the angle in degrees between two rotations.")]
public class Angle : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first rotation")]
  public SharedQuaternion firstRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second rotation")]
  public SharedQuaternion secondRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.Angle(this.firstRotation.Value, this.secondRotation.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.firstRotation = this.secondRotation = (SharedQuaternion) Quaternion.identity;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
