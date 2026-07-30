// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.CompareSharedGameObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
public class CompareSharedGameObjectList : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first variable to compare")]
  public SharedGameObjectList variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to compare to")]
  public SharedGameObjectList compareTo;

  public override TaskStatus OnUpdate()
  {
    if (this.variable.Value == null && this.compareTo.Value != null)
      return TaskStatus.Failure;
    if (this.variable.Value == null && this.compareTo.Value == null)
      return TaskStatus.Success;
    if (this.variable.Value.Count != this.compareTo.Value.Count)
      return TaskStatus.Failure;
    for (int index = 0; index < this.variable.Value.Count; ++index)
    {
      if ((Object) this.variable.Value[index] != (Object) this.compareTo.Value[index])
        return TaskStatus.Failure;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedGameObjectList) null;
    this.compareTo = (SharedGameObjectList) null;
  }
}
