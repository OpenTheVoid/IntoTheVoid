// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.GetXY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Stores the X and Y values of the Vector2.")]
public class GetXY : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector2 to get the values of")]
  public SharedVector2 vector2Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The X value")]
  [RequiredField]
  public SharedFloat storeX;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Y value")]
  [RequiredField]
  public SharedFloat storeY;

  public override TaskStatus OnUpdate()
  {
    this.storeX.Value = this.vector2Variable.Value.x;
    this.storeY.Value = this.vector2Variable.Value.y;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector2Variable = (SharedVector2) Vector2.zero;
    this.storeX = this.storeY = (SharedFloat) 0.0f;
  }
}
