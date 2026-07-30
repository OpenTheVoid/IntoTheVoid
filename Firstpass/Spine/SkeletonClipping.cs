// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonClipping
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class SkeletonClipping
{
  internal readonly Triangulator triangulator = new Triangulator();
  internal readonly ExposedList<float> clippingPolygon = new ExposedList<float>();
  internal readonly ExposedList<float> clipOutput = new ExposedList<float>(128 /*0x80*/);
  internal readonly ExposedList<float> clippedVertices = new ExposedList<float>(128 /*0x80*/);
  internal readonly ExposedList<int> clippedTriangles = new ExposedList<int>(128 /*0x80*/);
  internal readonly ExposedList<float> clippedUVs = new ExposedList<float>(128 /*0x80*/);
  internal readonly ExposedList<float> scratch = new ExposedList<float>();
  internal ClippingAttachment clipAttachment;
  internal ExposedList<ExposedList<float>> clippingPolygons;

  public ExposedList<float> ClippedVertices => this.clippedVertices;

  public ExposedList<int> ClippedTriangles => this.clippedTriangles;

  public ExposedList<float> ClippedUVs => this.clippedUVs;

  public bool IsClipping => this.clipAttachment != null;

  public int ClipStart(Slot slot, ClippingAttachment clip)
  {
    if (this.clipAttachment != null)
      return 0;
    this.clipAttachment = clip;
    int worldVerticesLength = clip.worldVerticesLength;
    float[] items = this.clippingPolygon.Resize(worldVerticesLength).Items;
    clip.ComputeWorldVertices(slot, 0, worldVerticesLength, items, 0);
    SkeletonClipping.MakeClockwise(this.clippingPolygon);
    this.clippingPolygons = this.triangulator.Decompose(this.clippingPolygon, this.triangulator.Triangulate(this.clippingPolygon));
    foreach (ExposedList<float> clippingPolygon in this.clippingPolygons)
    {
      SkeletonClipping.MakeClockwise(clippingPolygon);
      clippingPolygon.Add(clippingPolygon.Items[0]);
      clippingPolygon.Add(clippingPolygon.Items[1]);
    }
    return this.clippingPolygons.Count;
  }

  public void ClipEnd(Slot slot)
  {
    if (this.clipAttachment == null || this.clipAttachment.endSlot != slot.data)
      return;
    this.ClipEnd();
  }

  public void ClipEnd()
  {
    if (this.clipAttachment == null)
      return;
    this.clipAttachment = (ClippingAttachment) null;
    this.clippingPolygons = (ExposedList<ExposedList<float>>) null;
    this.clippedVertices.Clear();
    this.clippedTriangles.Clear();
    this.clippingPolygon.Clear();
  }

  public void ClipTriangles(
    float[] vertices,
    int verticesLength,
    int[] triangles,
    int trianglesLength,
    float[] uvs)
  {
    ExposedList<float> clipOutput = this.clipOutput;
    ExposedList<float> clippedVertices = this.clippedVertices;
    ExposedList<int> clippedTriangles = this.clippedTriangles;
    ExposedList<float>[] items1 = this.clippingPolygons.Items;
    int count1 = this.clippingPolygons.Count;
    int num1 = 0;
    clippedVertices.Clear();
    this.clippedUVs.Clear();
    clippedTriangles.Clear();
    for (int index1 = 0; index1 < trianglesLength; index1 += 3)
    {
      int index2 = triangles[index1] << 1;
      float vertex1 = vertices[index2];
      float vertex2 = vertices[index2 + 1];
      float uv1 = uvs[index2];
      float uv2 = uvs[index2 + 1];
      int index3 = triangles[index1 + 1] << 1;
      float vertex3 = vertices[index3];
      float vertex4 = vertices[index3 + 1];
      float uv3 = uvs[index3];
      float uv4 = uvs[index3 + 1];
      int index4 = triangles[index1 + 2] << 1;
      float vertex5 = vertices[index4];
      float vertex6 = vertices[index4 + 1];
      float uv5 = uvs[index4];
      float uv6 = uvs[index4 + 1];
      for (int index5 = 0; index5 < count1; ++index5)
      {
        int count2 = clippedVertices.Count;
        if (this.Clip(vertex1, vertex2, vertex3, vertex4, vertex5, vertex6, items1[index5], clipOutput))
        {
          int count3 = clipOutput.Count;
          if (count3 != 0)
          {
            float num2 = vertex4 - vertex6;
            float num3 = vertex5 - vertex3;
            float num4 = vertex1 - vertex5;
            float num5 = vertex6 - vertex2;
            float num6 = (float) (1.0 / ((double) num2 * (double) num4 + (double) num3 * ((double) vertex2 - (double) vertex6)));
            int num7 = count3 >> 1;
            float[] items2 = clipOutput.Items;
            float[] items3 = clippedVertices.Resize(count2 + num7 * 2).Items;
            float[] items4 = this.clippedUVs.Resize(count2 + num7 * 2).Items;
            for (int index6 = 0; index6 < count3; index6 += 2)
            {
              float num8 = items2[index6];
              float num9 = items2[index6 + 1];
              items3[count2] = num8;
              items3[count2 + 1] = num9;
              float num10 = num8 - vertex5;
              float num11 = num9 - vertex6;
              float num12 = (float) ((double) num2 * (double) num10 + (double) num3 * (double) num11) * num6;
              float num13 = (float) ((double) num5 * (double) num10 + (double) num4 * (double) num11) * num6;
              float num14 = 1f - num12 - num13;
              items4[count2] = (float) ((double) uv1 * (double) num12 + (double) uv3 * (double) num13 + (double) uv5 * (double) num14);
              items4[count2 + 1] = (float) ((double) uv2 * (double) num12 + (double) uv4 * (double) num13 + (double) uv6 * (double) num14);
              count2 += 2;
            }
            int count4 = clippedTriangles.Count;
            int[] items5 = clippedTriangles.Resize(count4 + 3 * (num7 - 2)).Items;
            int num15 = num7 - 1;
            for (int index7 = 1; index7 < num15; ++index7)
            {
              items5[count4] = num1;
              items5[count4 + 1] = num1 + index7;
              items5[count4 + 2] = num1 + index7 + 1;
              count4 += 3;
            }
            num1 += num15 + 1;
          }
        }
        else
        {
          float[] items6 = clippedVertices.Resize(count2 + 6).Items;
          float[] items7 = this.clippedUVs.Resize(count2 + 6).Items;
          items6[count2] = vertex1;
          items6[count2 + 1] = vertex2;
          items6[count2 + 2] = vertex3;
          items6[count2 + 3] = vertex4;
          items6[count2 + 4] = vertex5;
          items6[count2 + 5] = vertex6;
          items7[count2] = uv1;
          items7[count2 + 1] = uv2;
          items7[count2 + 2] = uv3;
          items7[count2 + 3] = uv4;
          items7[count2 + 4] = uv5;
          items7[count2 + 5] = uv6;
          int count5 = clippedTriangles.Count;
          int[] items8 = clippedTriangles.Resize(count5 + 3).Items;
          items8[count5] = num1;
          items8[count5 + 1] = num1 + 1;
          items8[count5 + 2] = num1 + 2;
          num1 += 3;
          break;
        }
      }
    }
  }

  internal bool Clip(
    float x1,
    float y1,
    float x2,
    float y2,
    float x3,
    float y3,
    ExposedList<float> clippingArea,
    ExposedList<float> output)
  {
    ExposedList<float> exposedList1 = output;
    bool flag1 = false;
    ExposedList<float> exposedList2;
    if (clippingArea.Count % 4 >= 2)
    {
      exposedList2 = output;
      output = this.scratch;
    }
    else
      exposedList2 = this.scratch;
    exposedList2.Clear();
    exposedList2.Add(x1);
    exposedList2.Add(y1);
    exposedList2.Add(x2);
    exposedList2.Add(y2);
    exposedList2.Add(x3);
    exposedList2.Add(y3);
    exposedList2.Add(x1);
    exposedList2.Add(y1);
    output.Clear();
    float[] items1 = clippingArea.Items;
    int num1 = clippingArea.Count - 4;
    int index1 = 0;
    while (true)
    {
      float num2 = items1[index1];
      float num3 = items1[index1 + 1];
      float num4 = items1[index1 + 2];
      float num5 = items1[index1 + 3];
      float num6 = num2 - num4;
      float num7 = num3 - num5;
      float[] items2 = exposedList2.Items;
      int num8 = exposedList2.Count - 2;
      int count = output.Count;
      for (int index2 = 0; index2 < num8; index2 += 2)
      {
        float num9 = items2[index2];
        float num10 = items2[index2 + 1];
        float num11 = items2[index2 + 2];
        float num12 = items2[index2 + 3];
        bool flag2 = (double) num6 * ((double) num12 - (double) num5) - (double) num7 * ((double) num11 - (double) num4) > 0.0;
        if ((double) num6 * ((double) num10 - (double) num5) - (double) num7 * ((double) num9 - (double) num4) > 0.0)
        {
          if (flag2)
          {
            output.Add(num11);
            output.Add(num12);
            continue;
          }
          float num13 = num12 - num10;
          float num14 = num11 - num9;
          float num15 = (float) ((double) num13 * ((double) num4 - (double) num2) - (double) num14 * ((double) num5 - (double) num3));
          if ((double) Math.Abs(num15) > 9.9999999747524271E-07)
          {
            float num16 = (float) ((double) num14 * ((double) num3 - (double) num10) - (double) num13 * ((double) num2 - (double) num9)) / num15;
            output.Add(num2 + (num4 - num2) * num16);
            output.Add(num3 + (num5 - num3) * num16);
          }
          else
          {
            output.Add(num2);
            output.Add(num3);
          }
        }
        else if (flag2)
        {
          float num17 = num12 - num10;
          float num18 = num11 - num9;
          float num19 = (float) ((double) num17 * ((double) num4 - (double) num2) - (double) num18 * ((double) num5 - (double) num3));
          if ((double) Math.Abs(num19) > 9.9999999747524271E-07)
          {
            float num20 = (float) ((double) num18 * ((double) num3 - (double) num10) - (double) num17 * ((double) num2 - (double) num9)) / num19;
            output.Add(num2 + (num4 - num2) * num20);
            output.Add(num3 + (num5 - num3) * num20);
          }
          else
          {
            output.Add(num2);
            output.Add(num3);
          }
          output.Add(num11);
          output.Add(num12);
        }
        flag1 = true;
      }
      if (count != output.Count)
      {
        output.Add(output.Items[0]);
        output.Add(output.Items[1]);
        if (index1 != num1)
        {
          ExposedList<float> exposedList3 = output;
          output = exposedList2;
          output.Clear();
          exposedList2 = exposedList3;
          index1 += 2;
        }
        else
          goto label_23;
      }
      else
        break;
    }
    exposedList1.Clear();
    return true;
label_23:
    if (exposedList1 != output)
    {
      exposedList1.Clear();
      int index3 = 0;
      for (int index4 = output.Count - 2; index3 < index4; ++index3)
        exposedList1.Add(output.Items[index3]);
    }
    else
      exposedList1.Resize(exposedList1.Count - 2);
    return flag1;
  }

  public static void MakeClockwise(ExposedList<float> polygon)
  {
    float[] items = polygon.Items;
    int count = polygon.Count;
    float num1 = (float) ((double) items[count - 2] * (double) items[1] - (double) items[0] * (double) items[count - 1]);
    int index1 = 0;
    for (int index2 = count - 3; index1 < index2; index1 += 2)
    {
      float num2 = items[index1];
      float num3 = items[index1 + 1];
      float num4 = items[index1 + 2];
      float num5 = items[index1 + 3];
      num1 += (float) ((double) num2 * (double) num5 - (double) num4 * (double) num3);
    }
    if ((double) num1 < 0.0)
      return;
    int index3 = 0;
    int num6 = count - 2;
    for (int index4 = count >> 1; index3 < index4; index3 += 2)
    {
      float num7 = items[index3];
      float num8 = items[index3 + 1];
      int index5 = num6 - index3;
      items[index3] = items[index5];
      items[index3 + 1] = items[index5 + 1];
      items[index5] = num7;
      items[index5 + 1] = num8;
    }
  }
}
