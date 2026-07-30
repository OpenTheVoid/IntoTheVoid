// Decompiled with JetBrains decompiler
// Type: Spine.DrawOrderTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class DrawOrderTimeline : Timeline
{
  internal float[] frames;
  private int[][] drawOrders;

  public DrawOrderTimeline(int frameCount)
  {
    this.frames = new float[frameCount];
    this.drawOrders = new int[frameCount][];
  }

  public int PropertyId => 134217728 /*0x08000000*/;

  public int FrameCount => this.frames.Length;

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public int[][] DrawOrders
  {
    get => this.drawOrders;
    set => this.drawOrders = value;
  }

  public void SetFrame(int frameIndex, float time, int[] drawOrder)
  {
    this.frames[frameIndex] = time;
    this.drawOrders[frameIndex] = drawOrder;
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
    ExposedList<Slot> drawOrder1 = skeleton.drawOrder;
    ExposedList<Slot> slots = skeleton.slots;
    if (direction == MixDirection.Out && blend == MixBlend.Setup)
    {
      Array.Copy((Array) slots.Items, 0, (Array) drawOrder1.Items, 0, slots.Count);
    }
    else
    {
      float[] frames = this.frames;
      if ((double) time < (double) frames[0])
      {
        if (blend != MixBlend.Setup && blend != MixBlend.First)
          return;
        Array.Copy((Array) slots.Items, 0, (Array) drawOrder1.Items, 0, slots.Count);
      }
      else
      {
        int[] drawOrder2 = this.drawOrders[(double) time < (double) frames[frames.Length - 1] ? Animation.BinarySearch(frames, time) - 1 : frames.Length - 1];
        if (drawOrder2 == null)
        {
          Array.Copy((Array) slots.Items, 0, (Array) drawOrder1.Items, 0, slots.Count);
        }
        else
        {
          Slot[] items1 = drawOrder1.Items;
          Slot[] items2 = slots.Items;
          int index = 0;
          for (int length = drawOrder2.Length; index < length; ++index)
            items1[index] = items2[drawOrder2[index]];
        }
      }
    }
  }
}
