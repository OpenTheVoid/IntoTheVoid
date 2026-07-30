// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.Multiply
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Multiply the Vector2 by a float.")]
public class Multiply : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to multiply of")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to multiply the Vector2 of")]
  public SharedFloat multiplyBy;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The multiplication resut")]
  [RequiredField]
  public SharedVector2 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.vector2Variable.Value * this.multiplyBy.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = this.storeResult = (SharedVector2) Vector2.zero;
    this.multiplyBy = (SharedFloat) 0.0f;
  }
}
