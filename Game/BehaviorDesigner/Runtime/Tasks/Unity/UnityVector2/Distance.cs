// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.Distance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Returns the distance between two Vector2s.")]
public class Distance : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first Vector2")]
  public SharedVector2 firstVector2;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second Vector2")]
  public SharedVector2 secondVector2;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector2.Distance(this.firstVector2.Value, this.secondVector2.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.firstVector2 = this.secondVector2 = (SharedVector2) Vector2.zero;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
