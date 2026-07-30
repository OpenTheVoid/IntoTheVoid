// Decompiled with JetBrains decompiler
// Type: Spine.Animation
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Animation
{
  internal string name;
  internal ExposedList<Timeline> timelines;
  internal float duration;

  public Animation(string name, ExposedList<Timeline> timelines, float duration)
  {
    if (name == null)
      throw new ArgumentNullException(nameof (name), "name cannot be null.");
    if (timelines == null)
      throw new ArgumentNullException(nameof (timelines), "timelines cannot be null.");
    this.name = name;
    this.timelines = timelines;
    this.duration = duration;
  }

  public ExposedList<Timeline> Timelines
  {
    get => this.timelines;
    set => this.timelines = value;
  }

  public float Duration
  {
    get => this.duration;
    set => this.duration = value;
  }

  public string Name => this.name;

  public void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    bool loop,
    ExposedList<Event> events,
    float alpha,
    MixBlend blend,
    MixDirection direction)
  {
    if (skeleton == null)
      throw new ArgumentNullException(nameof (skeleton), "skeleton cannot be null.");
    if (loop && (double) this.duration != 0.0)
    {
      time %= this.duration;
      if ((double) lastTime > 0.0)
        lastTime %= this.duration;
    }
    ExposedList<Timeline> timelines = this.timelines;
    int index = 0;
    for (int count = timelines.Count; index < count; ++index)
      timelines.Items[index].Apply(skeleton, lastTime, time, events, alpha, blend, direction);
  }

  public override string ToString() => this.name;

  internal static int BinarySearch(float[] values, float target, int step)
  {
    int num1 = 0;
    int num2 = values.Length / step - 2;
    if (num2 == 0)
      return step;
    int num3 = num2 >>> 1;
    while (true)
    {
      if ((double) values[(num3 + 1) * step] <= (double) target)
        num1 = num3 + 1;
      else
        num2 = num3;
      if (num1 != num2)
        num3 = num1 + num2 >>> 1;
      else
        break;
    }
    return (num1 + 1) * step;
  }

  internal static int BinarySearch(float[] values, float target)
  {
    int num1 = 0;
    int num2 = values.Length - 2;
    if (num2 == 0)
      return 1;
    int num3 = num2 >>> 1;
    while (true)
    {
      if ((double) values[num3 + 1] <= (double) target)
        num1 = num3 + 1;
      else
        num2 = num3;
      if (num1 != num2)
        num3 = num1 + num2 >>> 1;
      else
        break;
    }
    return num1 + 1;
  }

  internal static int LinearSearch(float[] values, float target, int step)
  {
    int index1 = 0;
    for (int index2 = values.Length - step; index1 <= index2; index1 += step)
    {
      if ((double) values[index1] > (double) target)
        return index1;
    }
    return -1;
  }
}
