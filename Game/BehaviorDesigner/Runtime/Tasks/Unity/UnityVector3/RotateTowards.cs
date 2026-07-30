// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.RotateTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Rotate the current rotation to the target rotation.")]
public class RotateTowards : BehaviorDesigner.Runtime.Tasks.Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The current rotation in euler angles")]
  public SharedVector3 currentRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target rotation in euler angles")]
  public SharedVector3 targetRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum delta of the degrees")]
  public SharedFloat maxDegreesDelta;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum delta of the magnitude")]
  public SharedFloat maxMagnitudeDelta;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The rotation resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.RotateTowards(this.currentRotation.Value, this.targetRotation.Value, this.maxDegreesDelta.Value * ((float) System.Math.PI / 180f) * Time.deltaTime, this.maxMagnitudeDelta.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.currentRotation = this.targetRotation = this.storeResult = (SharedVector3) Vector3.zero;
    this.maxDegreesDelta = this.maxMagnitudeDelta = (SharedFloat) 0.0f;
  }
}
