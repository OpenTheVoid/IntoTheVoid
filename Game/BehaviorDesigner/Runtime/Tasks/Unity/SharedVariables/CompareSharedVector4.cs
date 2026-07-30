// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.CompareSharedVector4
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
public class CompareSharedVector4 : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first variable to compare")]
  public SharedVector4 variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to compare to")]
  public SharedVector4 compareTo;

  public override TaskStatus OnUpdate()
  {
    return !this.variable.Value.Equals(this.compareTo.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedVector4) Vector4.zero;
    this.compareTo = (SharedVector4) Vector4.zero;
  }
}
