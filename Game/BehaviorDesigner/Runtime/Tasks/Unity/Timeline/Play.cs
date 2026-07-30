// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Timeline.Play
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline;

[TaskCategory("Unity/Timeline")]
[TaskDescription("Instatiates a Playable using the provided PlayableAsset and starts playback.")]
public class Play : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("An asset to instantiate a playable from.")]
  public PlayableAsset playableAsset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the task be stopped when the timeline has stopped playing?")]
  public SharedBool stopWhenComplete;
  private PlayableDirector playableDirector;
  private GameObject prevGameObject;
  private bool playbackStarted;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if ((Object) defaultGameObject != (Object) this.prevGameObject)
    {
      this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
      this.prevGameObject = defaultGameObject;
    }
    this.playbackStarted = false;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.playableDirector == (Object) null)
    {
      Debug.LogWarning((object) "PlayableDirector is null");
      return TaskStatus.Failure;
    }
    if (this.playbackStarted)
      return this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing ? TaskStatus.Running : TaskStatus.Success;
    if ((Object) this.playableAsset == (Object) null)
      this.playableDirector.Play();
    else
      this.playableDirector.Play(this.playableAsset);
    this.playbackStarted = true;
    return !this.stopWhenComplete.Value ? TaskStatus.Success : TaskStatus.Running;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.playableAsset = (PlayableAsset) null;
    this.stopWhenComplete = (SharedBool) false;
  }
}
