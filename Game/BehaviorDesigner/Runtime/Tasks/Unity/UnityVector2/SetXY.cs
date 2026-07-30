// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.SetXY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Sets the X and Y values of the Vector2.")]
public class SetXY : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to set the values of")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The X value. Set to None to have the value ignored")]
  public SharedFloat xValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Y value. Set to None to have the value ignored")]
  public SharedFloat yValue;

  public override TaskStatus OnUpdate()
  {
    Vector2 vector2 = this.vector2Variable.Value;
    if (!this.xValue.IsNone)
      vector2.x = this.xValue.Value;
    if (!this.yValue.IsNone)
      vector2.y = this.yValue.Value;
    this.vector2Variable.Value = vector2;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = (SharedVector2) Vector2.zero;
    this.xValue = this.yValue = (SharedFloat) 0.0f;
  }
}
