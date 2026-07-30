// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.ClampMagnitude
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Clamps the magnitude of the Vector3.")]
public class ClampMagnitude : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to clamp the magnitude of")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The max length of the magnitude")]
  public SharedFloat maxLength;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The clamp magnitude resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = this.storeResult = (SharedVector3) Vector3.zero;
    this.maxLength = (SharedFloat) 0.0f;
  }
}
