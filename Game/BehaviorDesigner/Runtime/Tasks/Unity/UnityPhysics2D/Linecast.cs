// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D.Linecast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D;

[TaskCategory("Unity/Physics2D")]
[TaskDescription("Returns success if there is any collider intersecting the line between start and end")]
public class Linecast : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The starting position of the linecast.")]
  public SharedVector2 startPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The ending position of the linecast.")]
  public SharedVector2 endPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Selectively ignore colliders.")]
  public LayerMask layerMask = -1;

  public override TaskStatus OnUpdate()
  {
    return !(bool) Physics2D.Linecast(this.startPosition.Value, this.endPosition.Value, (int) this.layerMask) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.startPosition = (SharedVector2) Vector2.zero;
    this.endPosition = (SharedVector2) Vector2.zero;
    this.layerMask = -1;
  }
}
