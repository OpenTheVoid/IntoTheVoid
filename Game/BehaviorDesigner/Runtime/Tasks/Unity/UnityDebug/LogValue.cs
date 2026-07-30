// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug.LogValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug;

[TaskCategory("Unity/Debug")]
[TaskDescription("Log a variable value.")]
public class LogValue : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to output")]
  public SharedGenericVariable variable;

  public override TaskStatus OnUpdate()
  {
    Debug.Log(this.variable.Value.value.GetValue());
    return TaskStatus.Success;
  }

  public override void OnReset() => this.variable = (SharedGenericVariable) null;
}
