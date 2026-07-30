// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedVector4
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedVector4 variable to the specified object. Returns Success.")]
public class SetSharedVector4 : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to set the SharedVector4 to")]
  public SharedVector4 targetValue;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedVector4 to set")]
  public SharedVector4 targetVariable;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = this.targetValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetValue = (SharedVector4) Vector4.zero;
    this.targetVariable = (SharedVector4) Vector4.zero;
  }
}
