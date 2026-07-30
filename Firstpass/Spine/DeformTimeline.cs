// Decompiled with JetBrains decompiler
// Type: Spine.DeformTimeline
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class DeformTimeline : CurveTimeline, ISlotTimeline
{
  internal int slotIndex;
  internal VertexAttachment attachment;
  internal float[] frames;
  internal float[][] frameVertices;

  public DeformTimeline(int frameCount)
    : base(frameCount)
  {
    this.frames = new float[frameCount];
    this.frameVertices = new float[frameCount][];
  }

  public override int PropertyId => 805306368 /*0x30000000*/ + this.attachment.id + this.slotIndex;

  public int SlotIndex
  {
    set
    {
      this.slotIndex = value >= 0 ? value : throw new ArgumentOutOfRangeException("index must be >= 0.");
    }
    get => this.slotIndex;
  }

  public VertexAttachment Attachment
  {
    get => this.attachment;
    set => this.attachment = value;
  }

  public float[] Frames
  {
    get => this.frames;
    set => this.frames = value;
  }

  public float[][] Vertices
  {
    get => this.frameVertices;
    set => this.frameVertices = value;
  }

  public void SetFrame(int frameIndex, float time, float[] vertices)
  {
    this.frames[frameIndex] = time;
    this.frameVertices[frameIndex] = vertices;
  }

  public override void Apply(
    Skeleton skeleton,
    float lastTime,
    float time,
    ExposedList<Event> firedEvents,
    float alpha,
    MixBlend blend,
    MixDirection direction)
  {
    Slot slot = skeleton.slots.Items[this.slotIndex];
    if (!(slot.attachment is VertexAttachment attachment) || !attachment.ApplyDeform(this.attachment))
      return;
    ExposedList<float> attachmentVertices = slot.attachmentVertices;
    if (attachmentVertices.Count == 0)
      blend = MixBlend.Setup;
    float[][] frameVertices = this.frameVertices;
    int length = frameVertices[0].Length;
    float[] frames = this.frames;
    if ((double) time < (double) frames[0])
    {
      switch (blend)
      {
        case MixBlend.Setup:
          attachmentVertices.Clear();
          break;
        case MixBlend.Replace:
          if ((double) alpha == 1.0)
          {
            attachmentVertices.Clear();
            break;
          }
          if (attachmentVertices.Capacity < length)
            attachmentVertices.Capacity = length;
          attachmentVertices.Count = length;
          float[] items1 = attachmentVertices.Items;
          if (attachment.bones == null)
          {
            float[] vertices = attachment.vertices;
            for (int index = 0; index < length; ++index)
              items1[index] += (vertices[index] - items1[index]) * alpha;
            break;
          }
          alpha = 1f - alpha;
          for (int index = 0; index < length; ++index)
            items1[index] *= alpha;
          break;
      }
    }
    else
    {
      if (attachmentVertices.Capacity < length)
        attachmentVertices.Capacity = length;
      attachmentVertices.Count = length;
      float[] items2 = attachmentVertices.Items;
      if ((double) time >= (double) frames[frames.Length - 1])
      {
        float[] sourceArray = frameVertices[frames.Length - 1];
        if ((double) alpha == 1.0)
        {
          if (blend == MixBlend.Add)
          {
            if (attachment.bones == null)
            {
              float[] vertices = attachment.vertices;
              for (int index = 0; index < length; ++index)
                items2[index] += sourceArray[index] - vertices[index];
            }
            else
            {
              for (int index = 0; index < length; ++index)
                items2[index] += sourceArray[index];
            }
          }
          else
            Array.Copy((Array) sourceArray, 0, (Array) items2, 0, length);
        }
        else
        {
          switch (blend)
          {
            case MixBlend.Setup:
              if (attachment.bones == null)
              {
                float[] vertices = attachment.vertices;
                for (int index = 0; index < length; ++index)
                {
                  float num = vertices[index];
                  items2[index] = num + (sourceArray[index] - num) * alpha;
                }
                break;
              }
              for (int index = 0; index < length; ++index)
                items2[index] = sourceArray[index] * alpha;
              break;
            case MixBlend.First:
            case MixBlend.Replace:
              for (int index = 0; index < length; ++index)
                items2[index] += (sourceArray[index] - items2[index]) * alpha;
              break;
            case MixBlend.Add:
              if (attachment.bones == null)
              {
                float[] vertices = attachment.vertices;
                for (int index = 0; index < length; ++index)
                  items2[index] += (sourceArray[index] - vertices[index]) * alpha;
                break;
              }
              for (int index = 0; index < length; ++index)
                items2[index] += sourceArray[index] * alpha;
              break;
          }
        }
      }
      else
      {
        int index1 = Animation.BinarySearch(frames, time);
        float[] numArray1 = frameVertices[index1 - 1];
        float[] numArray2 = frameVertices[index1];
        float num1 = frames[index1];
        float curvePercent = this.GetCurvePercent(index1 - 1, (float) (1.0 - ((double) time - (double) num1) / ((double) frames[index1 - 1] - (double) num1)));
        if ((double) alpha == 1.0)
        {
          if (blend == MixBlend.Add)
          {
            if (attachment.bones == null)
            {
              float[] vertices = attachment.vertices;
              for (int index2 = 0; index2 < length; ++index2)
              {
                float num2 = numArray1[index2];
                items2[index2] += num2 + (numArray2[index2] - num2) * curvePercent - vertices[index2];
              }
            }
            else
            {
              for (int index3 = 0; index3 < length; ++index3)
              {
                float num3 = numArray1[index3];
                items2[index3] += num3 + (numArray2[index3] - num3) * curvePercent;
              }
            }
          }
          else
          {
            for (int index4 = 0; index4 < length; ++index4)
            {
              float num4 = numArray1[index4];
              items2[index4] = num4 + (numArray2[index4] - num4) * curvePercent;
            }
          }
        }
        else
        {
          switch (blend)
          {
            case MixBlend.Setup:
              if (attachment.bones == null)
              {
                float[] vertices = attachment.vertices;
                for (int index5 = 0; index5 < length; ++index5)
                {
                  float num5 = numArray1[index5];
                  float num6 = vertices[index5];
                  items2[index5] = num6 + (num5 + (numArray2[index5] - num5) * curvePercent - num6) * alpha;
                }
                break;
              }
              for (int index6 = 0; index6 < length; ++index6)
              {
                float num7 = numArray1[index6];
                items2[index6] = (num7 + (numArray2[index6] - num7) * curvePercent) * alpha;
              }
              break;
            case MixBlend.First:
            case MixBlend.Replace:
              for (int index7 = 0; index7 < length; ++index7)
              {
                float num8 = numArray1[index7];
                items2[index7] += (num8 + (numArray2[index7] - num8) * curvePercent - items2[index7]) * alpha;
              }
              break;
            case MixBlend.Add:
              if (attachment.bones == null)
              {
                float[] vertices = attachment.vertices;
                for (int index8 = 0; index8 < length; ++index8)
                {
                  float num9 = numArray1[index8];
                  items2[index8] += (num9 + (numArray2[index8] - num9) * curvePercent - vertices[index8]) * alpha;
                }
                break;
              }
              for (int index9 = 0; index9 < length; ++index9)
              {
                float num10 = numArray1[index9];
                items2[index9] += (num10 + (numArray2[index9] - num10) * curvePercent) * alpha;
              }
              break;
          }
        }
      }
    }
  }
}
