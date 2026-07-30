// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTime.SetTimeScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime;

[TaskCategory("Unity/Time")]
[TaskDescription("Sets the scale at which time is passing.")]
public class SetTimeScale : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The timescale")]
  public SharedFloat timeScale;

  public override TaskStatus OnUpdate()
  {
    Time.timeScale = this.timeScale.Value;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.timeScale.Value = 0.0f;
}
