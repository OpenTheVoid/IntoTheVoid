// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.Normalize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Normalize the Vector2.")]
public class Normalize : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to normalize")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The normalized resut")]
  [RequiredField]
  public SharedVector2 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.vector2Variable.Value.normalized;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = this.storeResult = (SharedVector2) Vector2.zero;
  }
}
