// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.ClampMagnitude
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Clamps the magnitude of the Vector2.")]
public class ClampMagnitude : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to clamp the magnitude of")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The max length of the magnitude")]
  public SharedFloat maxLength;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The clamp magnitude resut")]
  [RequiredField]
  public SharedVector2 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector2.ClampMagnitude(this.vector2Variable.Value, this.maxLength.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = this.storeResult = (SharedVector2) Vector2.zero;
    this.maxLength = (SharedFloat) 0.0f;
  }
}
