// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTime.GetDeltaTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTime;

[TaskCategory("Unity/Time")]
[TaskDescription("Returns the time in seconds it took to complete the last frame.")]
public class GetDeltaTime : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Time.deltaTime;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.storeResult = (SharedFloat) 0.0f;
}
