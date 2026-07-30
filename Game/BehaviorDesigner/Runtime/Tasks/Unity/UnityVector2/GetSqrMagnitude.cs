// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.GetSqrMagnitude
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Stores the square magnitude of the Vector2.")]
public class GetSqrMagnitude : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to get the square magnitude of")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The square magnitude of the vector")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.vector2Variable.Value.sqrMagnitude;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = (SharedVector2) Vector2.zero;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
