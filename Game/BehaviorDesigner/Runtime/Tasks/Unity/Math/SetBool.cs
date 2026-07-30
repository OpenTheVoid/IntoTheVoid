// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.SetBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Sets a bool value")]
public class SetBool : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The bool value to set")]
  [Header("设置值")]
  public SharedBool boolValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  [Header("被设置动参")]
  public SharedBool storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.boolValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.boolValue = (SharedBool) false;
}
