// Decompiled with JetBrains decompiler
// Type: Spine.EventTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class EventTimeline : Timeline
{
  internal float[] frames;
  private Event[] events;

  public EventTimeline(int frameCount)
  {
    this.frames = new float[frameCount];
    this.events = new Event[frameCount];
  }

  public int PropertyId => 117440512 /*0x07000000*/;

  public int FrameCount => this.frames.Length;

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public Event[] Events
  {
    get => this.events;
    set => this.events = value;
  }

  public void SetFrame(int frameIndex, Event e)
  {
    this.frames[frameIndex] = e.Time;
    this.events[frameIndex] = e;
  }

  public void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    ExposedList<Event> firedEvents,
    float alpha,
    MixBlend blend,
    MixDirection direction)
  {
    if (firedEvents == null)
      return;
    float[] frames = this.frames;
    int length = frames.Length;
    if ((double) lastTime > (double) time)
    {
      this.Apply(skeleton, lastTime, (float) int.MaxValue, firedEvents, alpha, blend, direction);
      lastTime = -1f;
    }
    else if ((double) lastTime >= (double) frames[length - 1])
      return;
    if ((double) time < (double) frames[0])
      return;
    int index;
    if ((double) lastTime < (double) frames[0])
    {
      index = 0;
    }
    else
    {
      index = Animation.BinarySearch(frames, lastTime);
      float num = frames[index];
      while (index > 0 && (double) frames[index - 1] == (double) num)
        --index;
    }
    for (; index < length && (double) time >= (double) frames[index]; ++index)
      firedEvents.Add(this.events[index]);
  }
}
