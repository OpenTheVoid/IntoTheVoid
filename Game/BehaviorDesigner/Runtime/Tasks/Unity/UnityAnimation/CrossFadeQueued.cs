// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation.CrossFadeQueued
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation;

[TaskCategory("Unity/Animation")]
[TaskDescription("Cross fades an animation after previous animations has finished playing. Returns Success.")]
public class CrossFadeQueued : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the animation")]
  public SharedString animationName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time it takes to blend")]
  public float fadeLength = 0.3f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Specifies when the animation should start playing")]
  public QueueMode queue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The play mode of the animation")]
  public PlayMode playMode;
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
    this.animation.CrossFadeQueued(this.animationName.Value, this.fadeLength, this.queue, this.playMode);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.animationName.Value = "";
    this.fadeLength = 0.3f;
    this.queue = QueueMode.CompleteOthers;
    this.playMode = PlayMode.StopSameLayer;
  }
}
