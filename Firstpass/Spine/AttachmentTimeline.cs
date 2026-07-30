// Decompiled with JetBrains decompiler
// Type: Spine.AttachmentTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class AttachmentTimeline : Timeline, ISlotTimeline
{
  internal int slotIndex;
  internal float[] frames;
  internal string[] attachmentNames;

  public AttachmentTimeline(int frameCount)
  {
    this.frames = new float[frameCount];
    this.attachmentNames = new string[frameCount];
  }

  public int PropertyId => 67108864 /*0x04000000*/ + this.slotIndex;

  public int FrameCount => this.frames.Length;

  public int SlotIndex
  {
    set
    {
      this.slotIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.slotIndex;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public string[] AttachmentNames
  {
    get => this.attachmentNames;
    set => this.attachmentNames = value;
  }

  public void SetFrame(int frameIndex, float time, string attachmentName)
  {
    this.frames[frameIndex] = time;
    this.attachmentNames[frameIndex] = attachmentName;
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
    Slot slot = skeleton.slots.Items[this.slotIndex];
    if (direction == MixDirection.Out && blend == MixBlend.Setup)
    {
      string attachmentName = slot.data.attachmentName;
      slot.Attachment = attachmentName == null ? (Attachment) null : skeleton.GetAttachment(this.slotIndex, attachmentName);
    }
    else
    {
      float[] frames = this.frames;
      if ((double) time < (double) frames[0])
      {
        if (blend != MixBlend.Setup && blend != MixBlend.First)
          return;
        string attachmentName = slot.data.attachmentName;
        slot.Attachment = attachmentName == null ? (Attachment) null : skeleton.GetAttachment(this.slotIndex, attachmentName);
      }
      else
      {
        string attachmentName = this.attachmentNames[(double) time < (double) frames[frames.Length - 1] ? Animation.BinarySearch(frames, time) - 1 : frames.Length - 1];
        slot.Attachment = attachmentName == null ? (Attachment) null : skeleton.GetAttachment(this.slotIndex, attachmentName);
      }
    }
  }
}
