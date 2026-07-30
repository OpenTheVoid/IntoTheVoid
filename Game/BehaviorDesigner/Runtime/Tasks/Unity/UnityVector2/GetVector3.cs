// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.GetVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Stores the Vector3 value of the Vector2.")]
public class GetVector3 : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to get the Vector3 value of")]
  public SharedVector2 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 value")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = (Vector3) this.vector3Variable.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = (SharedVector2) Vector2.zero;
    this.storeResult = (SharedVector3) Vector3.zero;
  }
}
