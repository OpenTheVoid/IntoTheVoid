// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.SetValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Sets the value of the Vector2.")]
public class SetValue : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to get the values of")]
  public SharedVector2 vector2Value;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to set the values of")]
  public SharedVector2 vector2Variable;

  public override TaskStatus OnUpdate()
  {
    this.vector2Variable.Value = this.vector2Value.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Value = this.vector2Variable = (SharedVector2) Vector2.zero;
  }
}
