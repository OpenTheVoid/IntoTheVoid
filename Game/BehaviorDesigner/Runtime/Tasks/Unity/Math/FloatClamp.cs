// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.FloatClamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Clamps the float between two values.")]
public class FloatClamp : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The float to clamp")]
  public SharedFloat floatVariable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum value of the float")]
  public SharedFloat minValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum value of the float")]
  public SharedFloat maxValue;

  public override TaskStatus OnUpdate()
  {
    this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.floatVariable = this.minValue = this.maxValue = (SharedFloat) 0.0f;
  }
}
