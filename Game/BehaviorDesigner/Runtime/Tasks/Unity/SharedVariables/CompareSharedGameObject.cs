// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.CompareSharedGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
public class CompareSharedGameObject : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first variable to compare")]
  public SharedGameObject variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to compare to")]
  public SharedGameObject compareTo;

  public override TaskStatus OnUpdate()
  {
    return (Object) this.variable.Value == (Object) null && (Object) this.compareTo.Value != (Object) null || (!((Object) this.variable.Value == (Object) null) || !((Object) this.compareTo.Value == (Object) null)) && !this.variable.Value.Equals((object) this.compareTo.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedGameObject) null;
    this.compareTo = (SharedGameObject) null;
  }
}
