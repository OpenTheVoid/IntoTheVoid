// Decompiled with JetBrains decompiler
// Type: Spine.Unity.WaitForSpineEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class WaitForSpineEvent : IEnumerator
{
  private EventData m_TargetEvent;
  private string m_EventName;
  private Spine.AnimationState m_AnimationState;
  private bool m_WasFired;
  private bool m_unsubscribeAfterFiring;

  private void Subscribe(Spine.AnimationState state, EventData eventDataReference, bool unsubscribe)
  {
    if (state == null)
    {
      Debug.LogWarning((object) "AnimationState argument was null. Coroutine will continue immediately.");
      this.m_WasFired = true;
    }
    else if (eventDataReference == null)
    {
      Debug.LogWarning((object) "eventDataReference argument was null. Coroutine will continue immediately.");
      this.m_WasFired = true;
    }
    else
    {
      this.m_AnimationState = state;
      this.m_TargetEvent = eventDataReference;
      state.Event += new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEvent);
      this.m_unsubscribeAfterFiring = unsubscribe;
    }
  }

  private void SubscribeByName(Spine.AnimationState state, string eventName, bool unsubscribe)
  {
    if (state == null)
    {
      Debug.LogWarning((object) "AnimationState argument was null. Coroutine will continue immediately.");
      this.m_WasFired = true;
    }
    else if (string.IsNullOrEmpty(eventName))
    {
      Debug.LogWarning((object) "eventName argument was null. Coroutine will continue immediately.");
      this.m_WasFired = true;
    }
    else
    {
      this.m_AnimationState = state;
      this.m_EventName = eventName;
      state.Event += new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEventByName);
      this.m_unsubscribeAfterFiring = unsubscribe;
    }
  }

  public WaitForSpineEvent(
    Spine.AnimationState state,
    EventData eventDataReference,
    bool unsubscribeAfterFiring = true)
  {
    this.Subscribe(state, eventDataReference, unsubscribeAfterFiring);
  }

  public WaitForSpineEvent(
    SkeletonAnimation skeletonAnimation,
    EventData eventDataReference,
    bool unsubscribeAfterFiring = true)
  {
    this.Subscribe(skeletonAnimation.state, eventDataReference, unsubscribeAfterFiring);
  }

  public WaitForSpineEvent(Spine.AnimationState state, string eventName, bool unsubscribeAfterFiring = true)
  {
    this.SubscribeByName(state, eventName, unsubscribeAfterFiring);
  }

  public WaitForSpineEvent(
    SkeletonAnimation skeletonAnimation,
    string eventName,
    bool unsubscribeAfterFiring = true)
  {
    this.SubscribeByName(skeletonAnimation.state, eventName, unsubscribeAfterFiring);
  }

  private void HandleAnimationStateEventByName(TrackEntry trackEntry, Spine.Event e)
  {
    this.m_WasFired |= e.Data.Name == this.m_EventName;
    if (!this.m_WasFired || !this.m_unsubscribeAfterFiring)
      return;
    this.m_AnimationState.Event -= new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEventByName);
  }

  private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
  {
    this.m_WasFired |= e.Data == this.m_TargetEvent;
    if (!this.m_WasFired || !this.m_unsubscribeAfterFiring)
      return;
    this.m_AnimationState.Event -= new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEvent);
  }

  public bool WillUnsubscribeAfterFiring
  {
    get => this.m_unsubscribeAfterFiring;
    set => this.m_unsubscribeAfterFiring = value;
  }

  public WaitForSpineEvent NowWaitFor(
    Spine.AnimationState state,
    EventData eventDataReference,
    bool unsubscribeAfterFiring = true)
  {
    ((IEnumerator) this).Reset();
    this.Clear(state);
    this.Subscribe(state, eventDataReference, unsubscribeAfterFiring);
    return this;
  }

  public WaitForSpineEvent NowWaitFor(
    Spine.AnimationState state,
    string eventName,
    bool unsubscribeAfterFiring = true)
  {
    ((IEnumerator) this).Reset();
    this.Clear(state);
    this.SubscribeByName(state, eventName, unsubscribeAfterFiring);
    return this;
  }

  private void Clear(Spine.AnimationState state)
  {
    state.Event -= new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEvent);
    state.Event -= new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEventByName);
  }

  bool IEnumerator.MoveNext()
  {
    if (!this.m_WasFired)
      return true;
    ((IEnumerator) this).Reset();
    return false;
  }

  void IEnumerator.Reset() => this.m_WasFired = false;

  object IEnumerator.Current => (object) null;
}
