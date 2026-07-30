// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.GetXYZ
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Stores the X, Y, and Z values of the Vector3.")]
public class GetXYZ : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to get the values of")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The X value")]
  [RequiredField]
  public SharedFloat storeX;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Y value")]
  [RequiredField]
  public SharedFloat storeY;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Z value")]
  [RequiredField]
  public SharedFloat storeZ;

  public override TaskStatus OnUpdate()
  {
    this.storeX.Value = this.vector3Variable.Value.x;
    this.storeY.Value = this.vector3Variable.Value.y;
    this.storeZ.Value = this.vector3Variable.Value.z;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = (SharedVector3) Vector3.zero;
    this.storeX = this.storeY = this.storeZ = (SharedFloat) 0.0f;
  }
}
