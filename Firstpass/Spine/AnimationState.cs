// Decompiled with JetBrains decompiler
// Type: Spine.AnimationState
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Spine;

public class AnimationState
{
  private static readonly Animation EmptyAnimation = new Animation("<empty>", new ExposedList<Timeline>(), 0.0f);
  internal const int Subsequent = 0;
  internal const int First = 1;
  internal const int Hold = 2;
  internal const int HoldMix = 3;
  protected AnimationStateData data;
  private readonly ExposedList<TrackEntry> tracks = new ExposedList<TrackEntry>();
  private readonly ExposedList<Spine.Event> events = new ExposedList<Spine.Event>();
  private readonly EventQueue queue;
  private readonly HashSet<int> propertyIDs = new HashSet<int>();
  private bool animationsChanged;
  private float timeScale = 1f;
  private readonly Pool<TrackEntry> trackEntryPool = new Pool<TrackEntry>();

  internal void OnStart(TrackEntry entry)
  {
    if (this.Start == null)
      return;
    this.Start(entry);
  }

  internal void OnInterrupt(TrackEntry entry)
  {
    if (this.Interrupt == null)
      return;
    this.Interrupt(entry);
  }

  internal void OnEnd(TrackEntry entry)
  {
    if (this.End == null)
      return;
    this.End(entry);
  }

  internal void OnDispose(TrackEntry entry)
  {
    if (this.Dispose == null)
      return;
    this.Dispose(entry);
  }

  internal void OnComplete(TrackEntry entry)
  {
    if (this.Complete == null)
      return;
    this.Complete(entry);
  }

  internal void OnEvent(TrackEntry entry, Spine.Event e)
  {
    if (this.Event == null)
      return;
    this.Event(entry, e);
  }

  public event AnimationState.TrackEntryDelegate Start;

  public event AnimationState.TrackEntryDelegate Interrupt;

  public event AnimationState.TrackEntryDelegate End;

  public event AnimationState.TrackEntryDelegate Dispose;

  public event AnimationState.TrackEntryDelegate Complete;

  public event AnimationState.TrackEntryEventDelegate Event;

  public AnimationState(AnimationStateData data)
  {
    this.data = data != null ? data : throw new ArgumentNullException(nameof (data), "data cannot be null.");
    this.queue = new EventQueue(this, (Action) (() => this.animationsChanged = true), this.trackEntryPool);
  }

  public void Update(float delta)
  {
    delta *= this.timeScale;
    TrackEntry[] items = this.tracks.Items;
    int index = 0;
    for (int count = this.tracks.Count; index < count; ++index)
    {
      TrackEntry trackEntry = items[index];
      if (trackEntry != null)
      {
        trackEntry.animationLast = trackEntry.nextAnimationLast;
        trackEntry.trackLast = trackEntry.nextTrackLast;
        float num1 = delta * trackEntry.timeScale;
        if ((double) trackEntry.delay > 0.0)
        {
          trackEntry.delay -= num1;
          if ((double) trackEntry.delay <= 0.0)
          {
            num1 = -trackEntry.delay;
            trackEntry.delay = 0.0f;
          }
          else
            continue;
        }
        TrackEntry current = trackEntry.next;
        if (current != null)
        {
          float num2 = trackEntry.trackLast - current.delay;
          if ((double) num2 >= 0.0)
          {
            current.delay = 0.0f;
            current.trackTime = (double) trackEntry.timeScale == 0.0 ? 0.0f : (num2 / trackEntry.timeScale + delta) * current.timeScale;
            trackEntry.trackTime += num1;
            this.SetCurrent(index, current, true);
            for (; current.mixingFrom != null; current = current.mixingFrom)
              current.mixTime += delta;
            continue;
          }
        }
        else if ((double) trackEntry.trackLast >= (double) trackEntry.trackEnd && trackEntry.mixingFrom == null)
        {
          items[index] = (TrackEntry) null;
          this.queue.End(trackEntry);
          this.DisposeNext(trackEntry);
          continue;
        }
        if (trackEntry.mixingFrom != null && this.UpdateMixingFrom(trackEntry, delta))
        {
          TrackEntry mixingFrom = trackEntry.mixingFrom;
          trackEntry.mixingFrom = (TrackEntry) null;
          if (mixingFrom != null)
            mixingFrom.mixingTo = (TrackEntry) null;
          for (; mixingFrom != null; mixingFrom = mixingFrom.mixingFrom)
            this.queue.End(mixingFrom);
        }
        trackEntry.trackTime += num1;
      }
    }
    this.queue.Drain();
  }

  private bool UpdateMixingFrom(TrackEntry to, float delta)
  {
    TrackEntry mixingFrom = to.mixingFrom;
    if (mixingFrom == null)
      return true;
    bool flag = this.UpdateMixingFrom(mixingFrom, delta);
    mixingFrom.animationLast = mixingFrom.nextAnimationLast;
    mixingFrom.trackLast = mixingFrom.nextTrackLast;
    if ((double) to.mixTime > 0.0 && (double) to.mixTime >= (double) to.mixDuration)
    {
      if ((double) mixingFrom.totalAlpha == 0.0 || (double) to.mixDuration == 0.0)
      {
        to.mixingFrom = mixingFrom.mixingFrom;
        if (mixingFrom.mixingFrom != null)
          mixingFrom.mixingFrom.mixingTo = to;
        to.interruptAlpha = mixingFrom.interruptAlpha;
        this.queue.End(mixingFrom);
      }
      return flag;
    }
    mixingFrom.trackTime += delta * mixingFrom.timeScale;
    to.mixTime += delta;
    return false;
  }

  public bool Apply(Skeleton skeleton)
  {
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    if (this.animationsChanged)
      this.AnimationsChanged();
    ExposedList<Spine.Event> events = this.events;
    bool flag = false;
    TrackEntry[] items1 = this.tracks.Items;
    int index1 = 0;
    for (int count1 = this.tracks.Count; index1 < count1; ++index1)
    {
      TrackEntry trackEntry = items1[index1];
      if (trackEntry != null && (double) trackEntry.delay <= 0.0)
      {
        flag = true;
        MixBlend blend1 = index1 == 0 ? MixBlend.First : trackEntry.mixBlend;
        float alpha = trackEntry.alpha;
        if (trackEntry.mixingFrom != null)
          alpha *= this.ApplyMixingFrom(trackEntry, skeleton, blend1);
        else if ((double) trackEntry.trackTime >= (double) trackEntry.trackEnd && trackEntry.next == null)
          alpha = 0.0f;
        float animationLast = trackEntry.animationLast;
        float animationTime = trackEntry.AnimationTime;
        int count2 = trackEntry.animation.timelines.Count;
        ExposedList<Timeline> timelines = trackEntry.animation.timelines;
        Timeline[] items2 = timelines.Items;
        if (index1 == 0 && (double) alpha == 1.0 || blend1 == MixBlend.Add)
        {
          for (int index2 = 0; index2 < count2; ++index2)
            items2[index2].Apply(skeleton, animationLast, animationTime, events, alpha, blend1, MixDirection.In);
        }
        else
        {
          int[] items3 = trackEntry.timelineMode.Items;
          bool firstFrame = trackEntry.timelinesRotation.Count == 0;
          if (firstFrame)
            trackEntry.timelinesRotation.EnsureCapacity(timelines.Count << 1);
          float[] items4 = trackEntry.timelinesRotation.Items;
          for (int index3 = 0; index3 < count2; ++index3)
          {
            Timeline timeline = items2[index3];
            MixBlend blend2 = items3[index3] == 0 ? blend1 : MixBlend.Setup;
            if (timeline is RotateTimeline rotateTimeline)
              AnimationState.ApplyRotateTimeline(rotateTimeline, skeleton, animationTime, alpha, blend2, items4, index3 << 1, firstFrame);
            else
              timeline.Apply(skeleton, animationLast, animationTime, events, alpha, blend2, MixDirection.In);
          }
        }
        this.QueueEvents(trackEntry, animationTime);
        events.Clear(false);
        trackEntry.nextAnimationLast = animationTime;
        trackEntry.nextTrackLast = trackEntry.trackTime;
      }
    }
    this.queue.Drain();
    return flag;
  }

  private float ApplyMixingFrom(TrackEntry to, Skeleton skeleton, MixBlend blend)
  {
    TrackEntry mixingFrom = to.mixingFrom;
    if (mixingFrom.mixingFrom != null)
    {
      double num1 = (double) this.ApplyMixingFrom(mixingFrom, skeleton, blend);
    }
    float num2;
    if ((double) to.mixDuration == 0.0)
    {
      num2 = 1f;
      if (blend == MixBlend.First)
        blend = MixBlend.Setup;
    }
    else
    {
      num2 = to.mixTime / to.mixDuration;
      if ((double) num2 > 1.0)
        num2 = 1f;
      if (blend != MixBlend.First)
        blend = mixingFrom.mixBlend;
    }
    ExposedList<Spine.Event> events = (double) num2 < (double) mixingFrom.eventThreshold ? this.events : (ExposedList<Spine.Event>) null;
    bool flag1 = (double) num2 < (double) mixingFrom.attachmentThreshold;
    bool flag2 = (double) num2 < (double) mixingFrom.drawOrderThreshold;
    float animationLast = mixingFrom.animationLast;
    float animationTime = mixingFrom.AnimationTime;
    ExposedList<Timeline> timelines = mixingFrom.animation.timelines;
    int count = timelines.Count;
    Timeline[] items1 = timelines.Items;
    float num3 = mixingFrom.alpha * to.interruptAlpha;
    float alpha1 = num3 * (1f - num2);
    if (blend == MixBlend.Add)
    {
      for (int index = 0; index < count; ++index)
        items1[index].Apply(skeleton, animationLast, animationTime, events, alpha1, blend, MixDirection.Out);
    }
    else
    {
      int[] items2 = mixingFrom.timelineMode.Items;
      TrackEntry[] items3 = mixingFrom.timelineHoldMix.Items;
      bool firstFrame = mixingFrom.timelinesRotation.Count == 0;
      if (firstFrame)
        mixingFrom.timelinesRotation.Resize(timelines.Count << 1);
      float[] items4 = mixingFrom.timelinesRotation.Items;
      mixingFrom.totalAlpha = 0.0f;
      for (int index = 0; index < count; ++index)
      {
        Timeline timeline = items1[index];
        MixDirection direction = MixDirection.Out;
        MixBlend blend1;
        float alpha2;
        switch (items2[index])
        {
          case 0:
            if ((flag1 || !(timeline is AttachmentTimeline)) && (flag2 || !(timeline is DrawOrderTimeline)))
            {
              blend1 = blend;
              alpha2 = alpha1;
              break;
            }
            continue;
          case 1:
            blend1 = MixBlend.Setup;
            alpha2 = alpha1;
            break;
          case 2:
            blend1 = MixBlend.Setup;
            alpha2 = num3;
            break;
          default:
            blend1 = MixBlend.Setup;
            TrackEntry trackEntry = items3[index];
            alpha2 = num3 * Math.Max(0.0f, (float) (1.0 - (double) trackEntry.mixTime / (double) trackEntry.mixDuration));
            break;
        }
        mixingFrom.totalAlpha += alpha2;
        if (timeline is RotateTimeline rotateTimeline)
        {
          AnimationState.ApplyRotateTimeline(rotateTimeline, skeleton, animationTime, alpha2, blend1, items4, index << 1, firstFrame);
        }
        else
        {
          if (blend1 == MixBlend.Setup)
          {
            switch (timeline)
            {
              case AttachmentTimeline _:
                if (flag1)
                {
                  direction = MixDirection.In;
                  break;
                }
                break;
              case DrawOrderTimeline _:
                if (flag2)
                {
                  direction = MixDirection.In;
                  break;
                }
                break;
            }
          }
          timeline.Apply(skeleton, animationLast, animationTime, events, alpha2, blend1, direction);
        }
      }
    }
    if ((double) to.mixDuration > 0.0)
      this.QueueEvents(mixingFrom, animationTime);
    this.events.Clear(false);
    mixingFrom.nextAnimationLast = animationTime;
    mixingFrom.nextTrackLast = mixingFrom.trackTime;
    return num2;
  }

  private static void ApplyRotateTimeline(
    RotateTimeline rotateTimeline,
    Skeleton skeleton,
    float time,
    float alpha,
    MixBlend blend,
    float[] timelinesRotation,
    int i,
    bool firstFrame)
  {
    if (firstFrame)
      timelinesRotation[i] = 0.0f;
    if ((double) alpha == 1.0)
    {
      rotateTimeline.Apply(skeleton, 0.0f, time, (ExposedList<Spine.Event>) null, 1f, blend, MixDirection.In);
    }
    else
    {
      Bone bone = skeleton.bones.Items[rotateTimeline.boneIndex];
      float[] frames = rotateTimeline.frames;
      float num1;
      float num2;
      if ((double) time < (double) frames[0])
      {
        switch (blend)
        {
          case MixBlend.Setup:
            bone.rotation = bone.data.rotation;
            return;
          case MixBlend.First:
            num1 = bone.rotation;
            num2 = bone.data.rotation;
            break;
          default:
            return;
        }
      }
      else
      {
        num1 = blend == MixBlend.Setup ? bone.data.rotation : bone.rotation;
        if ((double) time >= (double) frames[frames.Length - 2])
        {
          num2 = bone.data.rotation + frames[frames.Length - 1];
        }
        else
        {
          int index = Animation.BinarySearch(frames, time, 2);
          float num3 = frames[index - 1];
          float num4 = frames[index];
          float curvePercent = rotateTimeline.GetCurvePercent((index >> 1) - 1, (float) (1.0 - ((double) time - (double) num4) / ((double) frames[index - 2] - (double) num4)));
          float num5 = frames[index + 1] - num3;
          float num6 = num5 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num5 / 360.0)) * 360);
          float num7 = num3 + num6 * curvePercent + bone.data.rotation;
          num2 = num7 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num7 / 360.0)) * 360);
        }
      }
      float num8 = num2 - num1;
      float num9 = num8 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num8 / 360.0)) * 360);
      float num10;
      if ((double) num9 == 0.0)
      {
        num10 = timelinesRotation[i];
      }
      else
      {
        float num11;
        float num12;
        if (firstFrame)
        {
          num11 = 0.0f;
          num12 = num9;
        }
        else
        {
          num11 = timelinesRotation[i];
          num12 = timelinesRotation[i + 1];
        }
        bool flag1 = (double) num9 > 0.0;
        bool flag2 = (double) num11 >= 0.0;
        if (Math.Sign(num12) != Math.Sign(num9) && (double) Math.Abs(num12) <= 90.0)
        {
          if ((double) Math.Abs(num11) > 180.0)
            num11 += (float) (360 * Math.Sign(num11));
          flag2 = flag1;
        }
        num10 = (float) ((double) num9 + (double) num11 - (double) num11 % 360.0);
        if (flag2 != flag1)
          num10 += (float) (360 * Math.Sign(num11));
        timelinesRotation[i] = num10;
      }
      timelinesRotation[i + 1] = num9;
      float num13 = num1 + num10 * alpha;
      bone.rotation = num13 - (float) ((16384 /*0x4000*/ - (int) (16384.499999999996 - (double) num13 / 360.0)) * 360);
    }
  }

  private void QueueEvents(TrackEntry entry, float animationTime)
  {
    float animationStart = entry.animationStart;
    float animationEnd = entry.animationEnd;
    float num1 = animationEnd - animationStart;
    float num2 = entry.trackLast % num1;
    ExposedList<Spine.Event> events = this.events;
    Spine.Event[] items = events.Items;
    int index = 0;
    int count;
    for (count = events.Count; index < count; ++index)
    {
      Spine.Event e = items[index];
      if ((double) e.time >= (double) num2)
      {
        if ((double) e.time <= (double) animationEnd)
          this.queue.Event(entry, e);
      }
      else
        break;
    }
    if (!entry.loop ? (double) animationTime >= (double) animationEnd && (double) entry.animationLast < (double) animationEnd : (double) num1 == 0.0 || (double) num2 > (double) entry.trackTime % (double) num1)
      this.queue.Complete(entry);
    for (; index < count; ++index)
    {
      if ((double) items[index].time >= (double) animationStart)
        this.queue.Event(entry, items[index]);
    }
  }

  public void ClearTracks()
  {
    bool drainDisabled = this.queue.drainDisabled;
    this.queue.drainDisabled = true;
    int trackIndex = 0;
    for (int count = this.tracks.Count; trackIndex < count; ++trackIndex)
      this.ClearTrack(trackIndex);
    this.tracks.Clear();
    this.queue.drainDisabled = drainDisabled;
    this.queue.Drain();
  }

  public void ClearTrack(int trackIndex)
  {
    if (trackIndex >= this.tracks.Count)
      return;
    TrackEntry entry = this.tracks.Items[trackIndex];
    if (entry == null)
      return;
    this.queue.End(entry);
    this.DisposeNext(entry);
    TrackEntry trackEntry = entry;
    while (true)
    {
      TrackEntry mixingFrom = trackEntry.mixingFrom;
      if (mixingFrom != null)
      {
        this.queue.End(mixingFrom);
        trackEntry.mixingFrom = (TrackEntry) null;
        trackEntry.mixingTo = (TrackEntry) null;
        trackEntry = mixingFrom;
      }
      else
        break;
    }
    this.tracks.Items[entry.trackIndex] = (TrackEntry) null;
    this.queue.Drain();
  }

  private void SetCurrent(int index, TrackEntry current, bool interrupt)
  {
    TrackEntry index1 = this.ExpandToIndex(index);
    this.tracks.Items[index] = current;
    if (index1 != null)
    {
      if (interrupt)
        this.queue.Interrupt(index1);
      current.mixingFrom = index1;
      index1.mixingTo = current;
      current.mixTime = 0.0f;
      if (index1.mixingFrom != null && (double) index1.mixDuration > 0.0)
        current.interruptAlpha *= Math.Min(1f, index1.mixTime / index1.mixDuration);
      index1.timelinesRotation.Clear();
    }
    this.queue.Start(current);
  }

  public TrackEntry SetAnimation(int trackIndex, string animationName, bool loop)
  {
    return this.SetAnimation(trackIndex, this.data.skeletonData.FindAnimation(animationName) ?? throw new ArgumentException("Animation not found: " + animationName, nameof (animationName)), loop);
  }

  public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop)
  {
    if (animation == null)
      throw new ArgumentNullException(nameof (animation), "animation cannot be null.");
    bool interrupt = true;
    TrackEntry trackEntry = this.ExpandToIndex(trackIndex);
    if (trackEntry != null)
    {
      if ((double) trackEntry.nextTrackLast == -1.0)
      {
        this.tracks.Items[trackIndex] = trackEntry.mixingFrom;
        this.queue.Interrupt(trackEntry);
        this.queue.End(trackEntry);
        this.DisposeNext(trackEntry);
        trackEntry = trackEntry.mixingFrom;
        interrupt = false;
      }
      else
        this.DisposeNext(trackEntry);
    }
    TrackEntry current = this.NewTrackEntry(trackIndex, animation, loop, trackEntry);
    this.SetCurrent(trackIndex, current, interrupt);
    this.queue.Drain();
    return current;
  }

  public TrackEntry AddAnimation(int trackIndex, string animationName, bool loop, float delay)
  {
    return this.AddAnimation(trackIndex, this.data.skeletonData.FindAnimation(animationName) ?? throw new ArgumentException("Animation not found: " + animationName, nameof (animationName)), loop, delay);
  }

  public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay)
  {
    if (animation == null)
      throw new ArgumentNullException(nameof (animation), "animation cannot be null.");
    TrackEntry last = this.ExpandToIndex(trackIndex);
    if (last != null)
    {
      while (last.next != null)
        last = last.next;
    }
    TrackEntry current = this.NewTrackEntry(trackIndex, animation, loop, last);
    if (last == null)
    {
      this.SetCurrent(trackIndex, current, true);
      this.queue.Drain();
    }
    else
    {
      last.next = current;
      if ((double) delay <= 0.0)
      {
        float val1 = last.animationEnd - last.animationStart;
        if ((double) val1 != 0.0)
        {
          if (last.loop)
            delay += val1 * (float) (1 + (int) ((double) last.trackTime / (double) val1));
          else
            delay += Math.Max(val1, last.trackTime);
          delay -= this.data.GetMix(last.animation, animation);
        }
        else
          delay = last.trackTime;
      }
    }
    current.delay = delay;
    return current;
  }

  public TrackEntry SetEmptyAnimation(int trackIndex, float mixDuration)
  {
    TrackEntry trackEntry = this.SetAnimation(trackIndex, AnimationState.EmptyAnimation, false);
    trackEntry.mixDuration = mixDuration;
    trackEntry.trackEnd = mixDuration;
    return trackEntry;
  }

  public TrackEntry AddEmptyAnimation(int trackIndex, float mixDuration, float delay)
  {
    if ((double) delay <= 0.0)
      delay -= mixDuration;
    TrackEntry trackEntry = this.AddAnimation(trackIndex, AnimationState.EmptyAnimation, false, delay);
    trackEntry.mixDuration = mixDuration;
    trackEntry.trackEnd = mixDuration;
    return trackEntry;
  }

  public void SetEmptyAnimations(float mixDuration)
  {
    bool drainDisabled = this.queue.drainDisabled;
    this.queue.drainDisabled = true;
    int index = 0;
    for (int count = this.tracks.Count; index < count; ++index)
    {
      TrackEntry trackEntry = this.tracks.Items[index];
      if (trackEntry != null)
        this.SetEmptyAnimation(trackEntry.trackIndex, mixDuration);
    }
    this.queue.drainDisabled = drainDisabled;
    this.queue.Drain();
  }

  private TrackEntry ExpandToIndex(int index)
  {
    if (index < this.tracks.Count)
      return this.tracks.Items[index];
    this.tracks.Resize(index + 1);
    return (TrackEntry) null;
  }

  private TrackEntry NewTrackEntry(
    int trackIndex,
    Animation animation,
    bool loop,
    TrackEntry last)
  {
    TrackEntry trackEntry = this.trackEntryPool.Obtain();
    trackEntry.trackIndex = trackIndex;
    trackEntry.animation = animation;
    trackEntry.loop = loop;
    trackEntry.holdPrevious = false;
    trackEntry.eventThreshold = 0.0f;
    trackEntry.attachmentThreshold = 0.0f;
    trackEntry.drawOrderThreshold = 0.0f;
    trackEntry.animationStart = 0.0f;
    trackEntry.animationEnd = animation.Duration;
    trackEntry.animationLast = -1f;
    trackEntry.nextAnimationLast = -1f;
    trackEntry.delay = 0.0f;
    trackEntry.trackTime = 0.0f;
    trackEntry.trackLast = -1f;
    trackEntry.nextTrackLast = -1f;
    trackEntry.trackEnd = float.MaxValue;
    trackEntry.timeScale = 1f;
    trackEntry.alpha = 1f;
    trackEntry.interruptAlpha = 1f;
    trackEntry.mixTime = 0.0f;
    trackEntry.mixDuration = last == null ? 0.0f : this.data.GetMix(last.animation, animation);
    return trackEntry;
  }

  private void DisposeNext(TrackEntry entry)
  {
    for (TrackEntry next = entry.next; next != null; next = next.next)
      this.queue.Dispose(next);
    entry.next = (TrackEntry) null;
  }

  private void AnimationsChanged()
  {
    this.animationsChanged = false;
    this.propertyIDs.Clear();
    TrackEntry[] items = this.tracks.Items;
    int index = 0;
    for (int count = this.tracks.Count; index < count; ++index)
    {
      TrackEntry entry = items[index];
      if (entry != null)
      {
        while (entry.mixingFrom != null)
          entry = entry.mixingFrom;
        do
        {
          if (entry.mixingTo == null || entry.mixBlend != MixBlend.Add)
            this.SetTimelineModes(entry);
          entry = entry.mixingTo;
        }
        while (entry != null);
      }
    }
  }

  private void SetTimelineModes(TrackEntry entry)
  {
    TrackEntry mixingTo1 = entry.mixingTo;
    Timeline[] items1 = entry.animation.timelines.Items;
    int count = entry.animation.timelines.Count;
    int[] items2 = entry.timelineMode.Resize(count).Items;
    entry.timelineHoldMix.Clear();
    TrackEntry[] items3 = entry.timelineHoldMix.Resize(count).Items;
    HashSet<int> propertyIds = this.propertyIDs;
    if (mixingTo1 != null && mixingTo1.holdPrevious)
    {
      for (int index = 0; index < count; ++index)
      {
        propertyIds.Add(items1[index].PropertyId);
        items2[index] = 2;
      }
    }
    else
    {
      for (int index = 0; index < count; ++index)
      {
        int propertyId = items1[index].PropertyId;
        if (!propertyIds.Add(propertyId))
        {
          items2[index] = 0;
          continue;
        }
        if (mixingTo1 == null || !AnimationState.HasTimeline(mixingTo1, propertyId))
        {
          items2[index] = 1;
          continue;
        }
        for (TrackEntry mixingTo2 = mixingTo1.mixingTo; mixingTo2 != null; mixingTo2 = mixingTo2.mixingTo)
        {
          if (!AnimationState.HasTimeline(mixingTo2, propertyId))
          {
            if ((double) mixingTo2.mixDuration > 0.0)
            {
              items2[index] = 3;
              items3[index] = mixingTo2;
              goto label_18;
            }
            break;
          }
        }
        items2[index] = 2;
        continue;
label_18:;
      }
    }
  }

  private static bool HasTimeline(TrackEntry entry, int id)
  {
    Timeline[] items = entry.animation.timelines.Items;
    int index = 0;
    for (int count = entry.animation.timelines.Count; index < count; ++index)
    {
      if (items[index].PropertyId == id)
        return true;
    }
    return false;
  }

  public TrackEntry GetCurrent(int trackIndex)
  {
    return trackIndex >= this.tracks.Count ? (TrackEntry) null : this.tracks.Items[trackIndex];
  }

  public void ClearListenerNotifications() => this.queue.Clear();

  public float TimeScale
  {
    get => this.timeScale;
    set => this.timeScale = value;
  }

  public AnimationStateData Data
  {
    get => this.data;
    set
    {
      this.data = this.data != null ? value : throw new ArgumentNullException("data", "data cannot be null.");
    }
  }

  public ExposedList<TrackEntry> Tracks => this.tracks;

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    int index = 0;
    for (int count = this.tracks.Count; index < count; ++index)
    {
      TrackEntry trackEntry = this.tracks.Items[index];
      if (trackEntry != null)
      {
        if (stringBuilder.Length > 0)
          stringBuilder.Append(", ");
        stringBuilder.Append(trackEntry.ToString());
      }
    }
    return stringBuilder.Length == 0 ? "<none>" : stringBuilder.ToString();
  }

  public delegate void TrackEntryDelegate(TrackEntry trackEntry);

  public delegate void TrackEntryEventDelegate(TrackEntry trackEntry, Spine.Event e);
}
