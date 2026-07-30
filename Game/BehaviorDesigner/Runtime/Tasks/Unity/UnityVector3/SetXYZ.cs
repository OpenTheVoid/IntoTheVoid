// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.SetXYZ
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Sets the X, Y, and Z values of the Vector3.")]
public class SetXYZ : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to set the values of")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The X value. Set to None to have the value ignored")]
  public SharedFloat xValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Y value. Set to None to have the value ignored")]
  public SharedFloat yValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Z value. Set to None to have the value ignored")]
  public SharedFloat zValue;

  public override TaskStatus OnUpdate()
  {
    Vector3 vector3 = this.vector3Variable.Value;
    if (!this.xValue.IsNone)
      vector3.x = this.xValue.Value;
    if (!this.yValue.IsNone)
      vector3.y = this.yValue.Value;
    if (!this.zValue.IsNone)
      vector3.z = this.zValue.Value;
    this.vector3Variable.Value = vector3;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = (SharedVector3) Vector3.zero;
    this.xValue = this.yValue = this.zValue = (SharedFloat) 0.0f;
  }
}
