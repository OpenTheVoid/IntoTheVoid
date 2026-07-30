// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedRect variable to the specified object. Returns Success.")]
public class SetSharedRect : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to set the SharedRect to")]
  public SharedRect targetValue;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedRect to set")]
  public SharedRect targetVariable;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = this.targetValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetValue = (SharedRect) new Rect();
    this.targetVariable = (SharedRect) new Rect();
  }
}
