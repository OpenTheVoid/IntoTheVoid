// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug.DrawRay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug;

[TaskCategory("Unity/Debug")]
[TaskDescription("Draws a debug ray")]
public class DrawRay : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position")]
  public SharedVector3 start;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The direction")]
  public SharedVector3 direction;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The color")]
  public SharedColor color = (SharedColor) Color.white;

  public override TaskStatus OnUpdate()
  {
    Debug.DrawRay(this.start.Value, this.direction.Value, this.color.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.start = (SharedVector3) Vector3.zero;
    this.direction = (SharedVector3) Vector3.zero;
    this.color = (SharedColor) Color.white;
  }
}
