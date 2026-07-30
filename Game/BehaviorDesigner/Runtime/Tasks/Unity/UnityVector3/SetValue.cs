// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.SetValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Sets the value of the Vector3.")]
public class SetValue : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to get the values of")]
  public SharedVector3 vector3Value;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to set the values of")]
  public SharedVector3 vector3Variable;

  public override TaskStatus OnUpdate()
  {
    this.vector3Variable.Value = this.vector3Value.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Value = this.vector3Variable = (SharedVector3) Vector3.zero;
  }
}
