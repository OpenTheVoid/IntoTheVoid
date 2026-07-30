// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedGameObject variable to the specified object. Returns Success.")]
public class SetSharedGameObject : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to set the SharedGameObject to. If null the variable will be set to the current GameObject")]
  public SharedGameObject targetValue;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedGameObject to set")]
  public SharedGameObject targetVariable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Can the target value be null?")]
  public SharedBool valueCanBeNull;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = (Object) this.targetValue.Value != (Object) null || this.valueCanBeNull.Value ? this.targetValue.Value : this.gameObject;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.valueCanBeNull = (SharedBool) false;
    this.targetValue = (SharedGameObject) null;
    this.targetVariable = (SharedGameObject) null;
  }
}
