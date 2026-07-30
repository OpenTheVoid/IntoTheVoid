// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Prototyping.SpineEventUnityHandler
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Spine.Unity.Prototyping;

public class SpineEventUnityHandler : MonoBehaviour
{
  public List<SpineEventUnityHandler.EventPair> events = new List<SpineEventUnityHandler.EventPair>();
  private ISkeletonComponent skeletonComponent;
  private IAnimationStateComponent animationStateComponent;

  private void Start()
  {
    this.skeletonComponent = this.skeletonComponent ?? this.GetComponent<ISkeletonComponent>();
    if (this.skeletonComponent == null)
      return;
    this.animationStateComponent = this.animationStateComponent ?? this.skeletonComponent as IAnimationStateComponent;
    if (this.animationStateComponent == null)
      return;
    Skeleton skeleton = this.skeletonComponent.Skeleton;
    if (skeleton == null)
      return;
    SkeletonData data = skeleton.Data;
    Spine.AnimationState animationState = this.animationStateComponent.AnimationState;
    foreach (SpineEventUnityHandler.EventPair eventPair in this.events)
    {
      SpineEventUnityHandler.EventPair ep = eventPair;
      EventData eventData = data.FindEvent(ep.spineEvent);
      ep.eventDelegate = ep.eventDelegate ?? (Spine.AnimationState.TrackEntryEventDelegate) ((trackEntry, e) =>
      {
        if (e.Data != eventData)
          return;
        ep.unityHandler.Invoke();
      });
      animationState.Event += ep.eventDelegate;
    }
  }

  private void OnDestroy()
  {
    this.animationStateComponent = this.animationStateComponent ?? this.GetComponent<IAnimationStateComponent>();
    if (this.animationStateComponent == null)
      return;
    Spine.AnimationState animationState = this.animationStateComponent.AnimationState;
    foreach (SpineEventUnityHandler.EventPair eventPair in this.events)
    {
      if (eventPair.eventDelegate != null)
        animationState.Event -= eventPair.eventDelegate;
      eventPair.eventDelegate = (Spine.AnimationState.TrackEntryEventDelegate) null;
    }
  }

  [Serializable]
  public class EventPair
  {
    [SpineEvent("", "", true, false, false)]
    public string spineEvent;
    public UnityEvent unityHandler;
    public Spine.AnimationState.TrackEntryEventDelegate eventDelegate;
  }
}
