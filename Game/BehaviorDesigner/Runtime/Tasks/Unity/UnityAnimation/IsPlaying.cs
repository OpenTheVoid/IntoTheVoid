// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation.IsPlaying
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation;

[TaskCategory("Unity/Animation")]
[TaskDescription("Returns Success if the animation is currently playing.")]
public class IsPlaying : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the animation")]
  public SharedString animationName;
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
    return string.IsNullOrEmpty(this.animationName.Value) ? (!this.animation.isPlaying ? TaskStatus.Failure : TaskStatus.Success) : (!this.animation.IsPlaying(this.animationName.Value) ? TaskStatus.Failure : TaskStatus.Success);
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.animationName.Value = "";
  }
}
