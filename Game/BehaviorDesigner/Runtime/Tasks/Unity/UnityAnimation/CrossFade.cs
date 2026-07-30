// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation.CrossFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation;

[TaskCategory("Unity/Animation")]
[TaskDescription("Fades the animation over a period of time and fades other animations out. Returns Success.")]
public class CrossFade : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the animation")]
  public SharedString animationName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the animation. Use a negative value to play the animation backwards")]
  public SharedFloat animationSpeed = (SharedFloat) 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time it takes to blend")]
  public SharedFloat fadeLength = (SharedFloat) 0.3f;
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
    this.animation[this.animationName.Value].speed = this.animationSpeed.Value;
    if ((double) this.animation[this.animationName.Value].speed < 0.0)
      this.animation[this.animationName.Value].time = this.animation[this.animationName.Value].length;
    this.animation.CrossFade(this.animationName.Value, this.fadeLength.Value, this.playMode);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.animationName.Value = "";
    this.animationSpeed = (SharedFloat) 1f;
    this.fadeLength = (SharedFloat) 0.3f;
    this.playMode = PlayMode.StopSameLayer;
  }
}
