// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation.Blend
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation;

[TaskCategory("Unity/Animation")]
[TaskDescription("Blends the animation. Returns Success.")]
public class Blend : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the animation")]
  public SharedString animationName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The weight the animation should blend to")]
  public float targetWeight = 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time it takes to blend")]
  public float fadeLength = 0.3f;
  private Animation animation;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.animation = defaultGameObject.GetComponent<Animation>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animation == (Object) null)
    {
      Debug.LogWarning((object) "Animation is null");
      return TaskStatus.Failure;
    }
    this.animation.Blend(this.animationName.Value, this.targetWeight, this.fadeLength);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.animationName = (SharedString) "";
    this.targetWeight = 1f;
    this.fadeLength = 0.3f;
  }
}
