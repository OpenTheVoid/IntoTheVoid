// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.FloatAbs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Stores the absolute value of the float.")]
public class FloatAbs : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The float to return the absolute value of")]
  public SharedFloat floatVariable;

  public override TaskStatus OnUpdate()
  {
    this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
    return TaskStatus.Success;
  }

  public override void OnReset() => this.floatVariable = (SharedFloat) 0.0f;
}
