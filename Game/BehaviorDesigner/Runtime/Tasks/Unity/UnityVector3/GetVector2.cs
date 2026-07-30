// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.GetVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Stores the Vector2 value of the Vector3.")]
public class GetVector2 : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to get the Vector2 value of")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 value")]
  [RequiredField]
  public SharedVector2 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = (Vector2) this.vector3Variable.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedVector2) Vector2.zero;
  }
}
