// Decompiled with JetBrains decompiler
// Type: Spine.VertexAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class VertexAttachment : Attachment
{
  private static int nextID = 0;
  private static readonly object nextIdLock = new object();
  internal readonly int id;
  internal int[] bones;
  internal float[] vertices;
  internal int worldVerticesLength;

  public int Id => this.id;

  public int[] Bones
  {
    get => this.bones;
    set => this.bones = value;
  }

  public float[] Vertices
  {
    get => this.vertices;
    set => this.vertices = value;
  }

  public int WorldVerticesLength
  {
    get => this.worldVerticesLength;
    set => this.worldVerticesLength = value;
  }

  public VertexAttachment(string name)
    : base(name)
  {
    lock (VertexAttachment.nextIdLock)
      this.id = (VertexAttachment.nextID++ & (int) ushort.MaxValue) << 11;
  }

  public void ComputeWorldVertices(Slot slot, float[] worldVertices)
  {
    this.ComputeWorldVertices(slot, 0, this.worldVerticesLength, worldVertices, 0);
  }

  public void ComputeWorldVertices(
    Slot slot,
    int start,
    int count,
    float[] worldVertices,
    int offset,
    int stride = 2)
  {
    count = offset + (count >> 1) * stride;
    Skeleton skeleton = slot.bone.skeleton;
    ExposedList<float> attachmentVertices = slot.attachmentVertices;
    float[] numArray = this.vertices;
    int[] bones = this.bones;
    if (bones == null)
    {
      if (attachmentVertices.Count > 0)
        numArray = attachmentVertices.Items;
      Bone bone = slot.bone;
      float worldX = bone.worldX;
      float worldY = bone.worldY;
      float a = bone.a;
      float b = bone.b;
      float c = bone.c;
      float d = bone.d;
      int index1 = start;
      for (int index2 = offset; index2 < count; index2 += stride)
      {
        float num1 = numArray[index1];
        float num2 = numArray[index1 + 1];
        worldVertices[index2] = (float) ((double) num1 * (double) a + (double) num2 * (double) b) + worldX;
        worldVertices[index2 + 1] = (float) ((double) num1 * (double) c + (double) num2 * (double) d) + worldY;
        index1 += 2;
      }
    }
    else
    {
      int index3 = 0;
      int num3 = 0;
      for (int index4 = 0; index4 < start; index4 += 2)
      {
        int num4 = bones[index3];
        index3 += num4 + 1;
        num3 += num4;
      }
      Bone[] items1 = skeleton.bones.Items;
      if (attachmentVertices.Count == 0)
      {
        int index5 = offset;
        int index6 = num3 * 3;
        for (; index5 < count; index5 += stride)
        {
          float num5 = 0.0f;
          float num6 = 0.0f;
          int num7 = bones[index3++] + index3;
          while (index3 < num7)
          {
            Bone bone = items1[bones[index3]];
            float num8 = numArray[index6];
            float num9 = numArray[index6 + 1];
            float num10 = numArray[index6 + 2];
            num5 += ((float) ((double) num8 * (double) bone.a + (double) num9 * (double) bone.b) + bone.worldX) * num10;
            num6 += ((float) ((double) num8 * (double) bone.c + (double) num9 * (double) bone.d) + bone.worldY) * num10;
            ++index3;
            index6 += 3;
          }
          worldVertices[index5] = num5;
          worldVertices[index5 + 1] = num6;
        }
      }
      else
      {
        float[] items2 = attachmentVertices.Items;
        int index7 = offset;
        int index8 = num3 * 3;
        int index9 = num3 << 1;
        for (; index7 < count; index7 += stride)
        {
          float num11 = 0.0f;
          float num12 = 0.0f;
          int num13 = bones[index3++] + index3;
          while (index3 < num13)
          {
            Bone bone = items1[bones[index3]];
            float num14 = numArray[index8] + items2[index9];
            float num15 = numArray[index8 + 1] + items2[index9 + 1];
            float num16 = numArray[index8 + 2];
            num11 += ((float) ((double) num14 * (double) bone.a + (double) num15 * (double) bone.b) + bone.worldX) * num16;
            num12 += ((float) ((double) num14 * (double) bone.c + (double) num15 * (double) bone.d) + bone.worldY) * num16;
            ++index3;
            index8 += 3;
            index9 += 2;
          }
          worldVertices[index7] = num11;
          worldVertices[index7 + 1] = num12;
        }
      }
    }
  }

  public virtual bool ApplyDeform(VertexAttachment sourceAttachment) => this == sourceAttachment;
}
