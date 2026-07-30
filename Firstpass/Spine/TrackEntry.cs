// Decompiled with JetBrains decompiler
// Type: Spine.TrackEntry
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class TrackEntry : Pool<TrackEntry>.IPoolable
{
  internal Animation animation;
  internal TrackEntry next;
  internal TrackEntry mixingFrom;
  internal TrackEntry mixingTo;
  internal int trackIndex;
  internal bool loop;
  internal bool holdPrevious;
  internal float eventThreshold;
  internal float attachmentThreshold;
  internal float drawOrderThreshold;
  internal float animationStart;
  internal float animationEnd;
  internal float animationLast;
  internal float nextAnimationLast;
  internal float delay;
  internal float trackTime;
  internal float trackLast;
  internal float nextTrackLast;
  internal float trackEnd;
  internal float timeScale = 1f;
  internal float alpha;
  internal float mixTime;
  internal float mixDuration;
  internal float interruptAlpha;
  internal float totalAlpha;
  internal MixBlend mixBlend = MixBlend.Replace;
  internal readonly ExposedList<int> timelineMode = new ExposedList<int>();
  internal readonly ExposedList<TrackEntry> timelineHoldMix = new ExposedList<TrackEntry>();
  internal readonly ExposedList<float> timelinesRotation = new ExposedList<float>();

  public event AnimationState.TrackEntryDelegate Start;

  public event AnimationState.TrackEntryDelegate Interrupt;

  public event AnimationState.TrackEntryDelegate End;

  public event AnimationState.TrackEntryDelegate Dispose;

  public event AnimationState.TrackEntryDelegate Complete;

  public event AnimationState.TrackEntryEventDelegate Event;

  internal void OnStart()
  {
    if (this.Start == null)
      return;
    this.Start(this);
  }

  internal void OnInterrupt()
  {
    if (this.Interrupt == null)
      return;
    this.Interrupt(this);
  }

  internal void OnEnd()
  {
    if (this.End == null)
      return;
    this.End(this);
  }

  internal void OnDispose()
  {
    if (this.Dispose == null)
      return;
    this.Dispose(this);
  }

  internal void OnComplete()
  {
    if (this.Complete == null)
      return;
    this.Complete(this);
  }

  internal void OnEvent(Spine.Event e)
  {
    if (this.Event == null)
      return;
    this.Event(this, e);
  }

  public void Reset()
  {
    this.next = (TrackEntry) null;
    this.mixingFrom = (TrackEntry) null;
    this.mixingTo = (TrackEntry) null;
    this.animation = (Animation) null;
    this.Start = (AnimationState.TrackEntryDelegate) null;
    this.Interrupt = (AnimationState.TrackEntryDelegate) null;
    this.End = (AnimationState.TrackEntryDelegate) null;
    this.Dispose = (AnimationState.TrackEntryDelegate) null;
    this.Complete = (AnimationState.TrackEntryDelegate) null;
    this.Event = (AnimationState.TrackEntryEventDelegate) null;
    this.timelineMode.Clear();
    this.timelineHoldMix.Clear();
    this.timelinesRotation.Clear();
  }

  public int TrackIndex => this.trackIndex;

  public Animation Animation => this.animation;

  public bool Loop
  {
    get => this.loop;
    set => this.loop = value;
  }

  public float Delay
  {
    get => this.delay;
    set => this.delay = value;
  }

  public float TrackTime
  {
    get => this.trackTime;
    set => this.trackTime = value;
  }

  public float TrackEnd
  {
    get => this.trackEnd;
    set => this.trackEnd = value;
  }

  public float AnimationStart
  {
    get => this.animationStart;
    set => this.animationStart = value;
  }

  public float AnimationEnd
  {
    get => this.animationEnd;
    set => this.animationEnd = value;
  }

  public float AnimationLast
  {
    get => this.animationLast;
    set
    {
      this.animationLast = value;
      this.nextAnimationLast = value;
    }
  }

  public float AnimationTime
  {
    get
    {
      if (!this.loop)
        return Math.Min(this.trackTime + this.animationStart, this.animationEnd);
      float num = this.animationEnd - this.animationStart;
      return (double) num == 0.0 ? this.animationStart : this.trackTime % num + this.animationStart;
    }
  }

  public float TimeScale
  {
    get => this.timeScale;
    set => this.timeScale = value;
  }

  public float Alpha
  {
    get => this.alpha;
    set => this.alpha = value;
  }

  public float EventThreshold
  {
    get => this.eventThreshold;
    set => this.eventThreshold = value;
  }

  public float AttachmentThreshold
  {
    get => this.attachmentThreshold;
    set => this.attachmentThreshold = value;
  }

  public float DrawOrderThreshold
  {
    get => this.drawOrderThreshold;
    set => this.drawOrderThreshold = value;
  }

  public TrackEntry Next => this.next;

  public bool IsComplete
  {
    get => (double) this.trackTime >= (double) this.animationEnd - (double) this.animationStart;
  }

  public float MixTime
  {
    get => this.mixTime;
    set => this.mixTime = value;
  }

  public float MixDuration
  {
    get => this.mixDuration;
    set => this.mixDuration = value;
  }

  public MixBlend MixBlend
  {
    get => this.mixBlend;
    set => this.mixBlend = value;
  }

  public TrackEntry MixingFrom => this.mixingFrom;

  public TrackEntry MixingTo => this.mixingTo;

  public bool HoldPrevious
  {
    get => this.holdPrevious;
    set => this.holdPrevious = value;
  }

  public void ResetRotationDirections() => this.timelinesRotation.Clear();

  public override string ToString() => this.animation != null ? this.animation.name : "<none>";
}
