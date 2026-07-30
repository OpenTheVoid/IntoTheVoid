// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug.DrawLine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug;

[TaskCategory("Unity/Debug")]
[TaskDescription("Draws a debug line")]
public class DrawLine : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The start position")]
  public SharedVector3 start;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The end position")]
  public SharedVector3 end;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The color")]
  public SharedColor color = (SharedColor) Color.white;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Duration the line will be visible for in seconds.\nDefault: 0 means 1 frame.")]
  public SharedFloat duration;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Whether the line should show through world geometry.")]
  public SharedBool depthTest = (SharedBool) true;

  public override TaskStatus OnUpdate()
  {
    Debug.DrawLine(this.start.Value, this.end.Value, this.color.Value, this.duration.Value, this.depthTest.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.start = (SharedVector3) Vector3.zero;
    this.end = (SharedVector3) Vector3.zero;
    this.color = (SharedColor) Color.white;
    this.duration = (SharedFloat) 0.0f;
    this.depthTest = (SharedBool) true;
  }
}
