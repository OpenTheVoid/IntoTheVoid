// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedTransform variable to the specified object. Returns Success.")]
public class SetSharedTransform : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to set the SharedTransform to. If null the variable will be set to the current Transform")]
  public SharedTransform targetValue;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedTransform to set")]
  public SharedTransform targetVariable;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = (Object) this.targetValue.Value != (Object) null ? this.targetValue.Value : this.transform;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetValue = (SharedTransform) null;
    this.targetVariable = (SharedTransform) null;
  }
}
