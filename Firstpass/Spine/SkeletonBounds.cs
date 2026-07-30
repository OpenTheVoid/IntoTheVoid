// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonBounds
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class SkeletonBounds
{
  private ExposedList<Polygon> polygonPool = new ExposedList<Polygon>();
  private float minX;
  private float minY;
  private float maxX;
  private float maxY;

  public ExposedList<BoundingBoxAttachment> BoundingBoxes { get; private set; }

  public ExposedList<Polygon> Polygons { get; private set; }

  public float MinX
  {
    get => this.minX;
    set => this.minX = value;
  }

  public float MinY
  {
    get => this.minY;
    set => this.minY = value;
  }

  public float MaxX
  {
    get => this.maxX;
    set => this.maxX = value;
  }

  public float MaxY
  {
    get => this.maxY;
    set => this.maxY = value;
  }

  public float Width => this.maxX - this.minX;

  public float Height => this.maxY - this.minY;

  public SkeletonBounds()
  {
    this.BoundingBoxes = new ExposedList<BoundingBoxAttachment>();
    this.Polygons = new ExposedList<Polygon>();
  }

  public void Update(Skeleton skeleton, bool updateAabb)
  {
    ExposedList<BoundingBoxAttachment> boundingBoxes = this.BoundingBoxes;
    ExposedList<Polygon> polygons = this.Polygons;
    ExposedList<Slot> slots = skeleton.slots;
    int count1 = slots.Count;
    boundingBoxes.Clear();
    int index1 = 0;
    for (int count2 = polygons.Count; index1 < count2; ++index1)
      this.polygonPool.Add(polygons.Items[index1]);
    polygons.Clear();
    for (int index2 = 0; index2 < count1; ++index2)
    {
      Slot slot = slots.Items[index2];
      if (slot.attachment is BoundingBoxAttachment attachment)
      {
        boundingBoxes.Add(attachment);
        int count3 = this.polygonPool.Count;
        Polygon polygon;
        if (count3 > 0)
        {
          polygon = this.polygonPool.Items[count3 - 1];
          this.polygonPool.RemoveAt(count3 - 1);
        }
        else
          polygon = new Polygon();
        polygons.Add(polygon);
        int worldVerticesLength = attachment.worldVerticesLength;
        polygon.Count = worldVerticesLength;
        if (polygon.Vertices.Length < worldVerticesLength)
          polygon.Vertices = new float[worldVerticesLength];
        attachment.ComputeWorldVertices(slot, polygon.Vertices);
      }
    }
    if (updateAabb)
    {
      this.AabbCompute();
    }
    else
    {
      this.minX = (float) int.MinValue;
      this.minY = (float) int.MinValue;
      this.maxX = (float) int.MaxValue;
      this.maxY = (float) int.MaxValue;
    }
  }

  private void AabbCompute()
  {
    float val1_1 = (float) int.MaxValue;
    float val1_2 = (float) int.MaxValue;
    float val1_3 = (float) int.MinValue;
    float val1_4 = (float) int.MinValue;
    ExposedList<Polygon> polygons = this.Polygons;
    int index1 = 0;
    for (int count1 = polygons.Count; index1 < count1; ++index1)
    {
      Polygon polygon = polygons.Items[index1];
      float[] vertices = polygon.Vertices;
      int index2 = 0;
      for (int count2 = polygon.Count; index2 < count2; index2 += 2)
      {
        float val2_1 = vertices[index2];
        float val2_2 = vertices[index2 + 1];
        val1_1 = Math.Min(val1_1, val2_1);
        val1_2 = Math.Min(val1_2, val2_2);
        val1_3 = Math.Max(val1_3, val2_1);
        val1_4 = Math.Max(val1_4, val2_2);
      }
    }
    this.minX = val1_1;
    this.minY = val1_2;
    this.maxX = val1_3;
    this.maxY = val1_4;
  }

  public bool AabbContainsPoint(float x, float y)
  {
    return (double) x >= (double) this.minX && (double) x <= (double) this.maxX && (double) y >= (double) this.minY && (double) y <= (double) this.maxY;
  }

  public bool AabbIntersectsSegment(float x1, float y1, float x2, float y2)
  {
    float minX = this.minX;
    float minY = this.minY;
    float maxX = this.maxX;
    float maxY = this.maxY;
    if ((double) x1 <= (double) minX && (double) x2 <= (double) minX || (double) y1 <= (double) minY && (double) y2 <= (double) minY || (double) x1 >= (double) maxX && (double) x2 >= (double) maxX || (double) y1 >= (double) maxY && (double) y2 >= (double) maxY)
      return false;
    float num1 = (float) (((double) y2 - (double) y1) / ((double) x2 - (double) x1));
    float num2 = num1 * (minX - x1) + y1;
    if ((double) num2 > (double) minY && (double) num2 < (double) maxY)
      return true;
    float num3 = num1 * (maxX - x1) + y1;
    if ((double) num3 > (double) minY && (double) num3 < (double) maxY)
      return true;
    float num4 = (minY - y1) / num1 + x1;
    if ((double) num4 > (double) minX && (double) num4 < (double) maxX)
      return true;
    float num5 = (maxY - y1) / num1 + x1;
    return (double) num5 > (double) minX && (double) num5 < (double) maxX;
  }

  public bool AabbIntersectsSkeleton(SkeletonBounds bounds)
  {
    return (double) this.minX < (double) bounds.maxX && (double) this.maxX > (double) bounds.minX && (double) this.minY < (double) bounds.maxY && (double) this.maxY > (double) bounds.minY;
  }

  public bool ContainsPoint(Polygon polygon, float x, float y)
  {
    float[] vertices = polygon.Vertices;
    int count = polygon.Count;
    int index1 = count - 2;
    bool flag = false;
    for (int index2 = 0; index2 < count; index2 += 2)
    {
      float num1 = vertices[index2 + 1];
      float num2 = vertices[index1 + 1];
      if ((double) num1 < (double) y && (double) num2 >= (double) y || (double) num2 < (double) y && (double) num1 >= (double) y)
      {
        float num3 = vertices[index2];
        if ((double) num3 + ((double) y - (double) num1) / ((double) num2 - (double) num1) * ((double) vertices[index1] - (double) num3) < (double) x)
          flag = !flag;
      }
      index1 = index2;
    }
    return flag;
  }

  public BoundingBoxAttachment ContainsPoint(float x, float y)
  {
    ExposedList<Polygon> polygons = this.Polygons;
    int index = 0;
    for (int count = polygons.Count; index < count; ++index)
    {
      if (this.ContainsPoint(polygons.Items[index], x, y))
        return this.BoundingBoxes.Items[index];
    }
    return (BoundingBoxAttachment) null;
  }

  public BoundingBoxAttachment IntersectsSegment(float x1, float y1, float x2, float y2)
  {
    ExposedList<Polygon> polygons = this.Polygons;
    int index = 0;
    for (int count = polygons.Count; index < count; ++index)
    {
      if (this.IntersectsSegment(polygons.Items[index], x1, y1, x2, y2))
        return this.BoundingBoxes.Items[index];
    }
    return (BoundingBoxAttachment) null;
  }

  public bool IntersectsSegment(Polygon polygon, float x1, float y1, float x2, float y2)
  {
    float[] vertices = polygon.Vertices;
    int count = polygon.Count;
    float num1 = x1 - x2;
    float num2 = y1 - y2;
    float num3 = (float) ((double) x1 * (double) y2 - (double) y1 * (double) x2);
    float num4 = vertices[count - 2];
    float num5 = vertices[count - 1];
    for (int index = 0; index < count; index += 2)
    {
      float num6 = vertices[index];
      float num7 = vertices[index + 1];
      float num8 = (float) ((double) num4 * (double) num7 - (double) num5 * (double) num6);
      float num9 = num4 - num6;
      float num10 = num5 - num7;
      float num11 = (float) ((double) num1 * (double) num10 - (double) num2 * (double) num9);
      float num12 = (float) ((double) num3 * (double) num9 - (double) num1 * (double) num8) / num11;
      if (((double) num12 >= (double) num4 && (double) num12 <= (double) num6 || (double) num12 >= (double) num6 && (double) num12 <= (double) num4) && ((double) num12 >= (double) x1 && (double) num12 <= (double) x2 || (double) num12 >= (double) x2 && (double) num12 <= (double) x1))
      {
        float num13 = (float) ((double) num3 * (double) num10 - (double) num2 * (double) num8) / num11;
        if (((double) num13 >= (double) num5 && (double) num13 <= (double) num7 || (double) num13 >= (double) num7 && (double) num13 <= (double) num5) && ((double) num13 >= (double) y1 && (double) num13 <= (double) y2 || (double) num13 >= (double) y2 && (double) num13 <= (double) y1))
          return true;
      }
      num4 = num6;
      num5 = num7;
    }
    return false;
  }

  public Polygon GetPolygon(BoundingBoxAttachment attachment)
  {
    int index = this.BoundingBoxes.IndexOf(attachment);
    return index != -1 ? this.Polygons.Items[index] : (Polygon) null;
  }
}
