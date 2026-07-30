// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IntAbs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Stores the absolute value of the int.")]
public class IntAbs : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The int to return the absolute value of")]
  public SharedInt intVariable;

  public override TaskStatus OnUpdate()
  {
    this.intVariable.Value = Mathf.Abs(this.intVariable.Value);
    return TaskStatus.Success;
  }

  public override void OnReset() => this.intVariable = (SharedInt) 0;
}
