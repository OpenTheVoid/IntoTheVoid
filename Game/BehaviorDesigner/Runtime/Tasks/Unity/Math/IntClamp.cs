// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IntClamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Clamps the int between two values.")]
public class IntClamp : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The int to clamp")]
  public SharedInt intVariable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum value of the int")]
  public SharedInt minValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum value of the int")]
  public SharedInt maxValue;

  public override TaskStatus OnUpdate()
  {
    this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.intVariable = this.minValue = this.maxValue = (SharedInt) 0;
  }
}
