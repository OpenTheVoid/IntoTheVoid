// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Normalize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Normalize the Vector3.")]
public class Normalize : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to normalize")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The normalized resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.Normalize(this.vector3Variable.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = this.storeResult = (SharedVector3) Vector3.zero;
  }
}
