// Decompiled with JetBrains decompiler
// Type: Spine.Triangulator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public class Triangulator
{
  private readonly ExposedList<ExposedList<float>> convexPolygons = new ExposedList<ExposedList<float>>();
  private readonly ExposedList<ExposedList<int>> convexPolygonsIndices = new ExposedList<ExposedList<int>>();
  private readonly ExposedList<int> indicesArray = new ExposedList<int>();
  private readonly ExposedList<bool> isConcaveArray = new ExposedList<bool>();
  private readonly ExposedList<int> triangles = new ExposedList<int>();
  private readonly Pool<ExposedList<float>> polygonPool = new Pool<ExposedList<float>>();
  private readonly Pool<ExposedList<int>> polygonIndicesPool = new Pool<ExposedList<int>>();

  public ExposedList<int> Triangulate(ExposedList<float> verticesArray)
  {
    float[] items1 = verticesArray.Items;
    int num1 = verticesArray.Count >> 1;
    ExposedList<int> indicesArray = this.indicesArray;
    indicesArray.Clear();
    int[] items2 = indicesArray.Resize(num1).Items;
    for (int index = 0; index < num1; ++index)
      items2[index] = index;
    ExposedList<bool> isConcaveArray = this.isConcaveArray;
    bool[] items3 = isConcaveArray.Resize(num1).Items;
    int index1 = 0;
    for (int index2 = num1; index1 < index2; ++index1)
      items3[index1] = Triangulator.IsConcave(index1, num1, items1, items2);
    ExposedList<int> triangles = this.triangles;
    triangles.Clear();
    triangles.EnsureCapacity(Math.Max(0, num1 - 2) << 2);
    while (num1 > 3)
    {
      int index3 = num1 - 1;
      int index4 = 0;
      int index5 = 1;
      while (true)
      {
        if (!items3[index4])
        {
          int index6 = items2[index3] << 1;
          int index7 = items2[index4] << 1;
          int index8 = items2[index5] << 1;
          float num2 = items1[index6];
          float num3 = items1[index6 + 1];
          float num4 = items1[index7];
          float num5 = items1[index7 + 1];
          float num6 = items1[index8];
          float num7 = items1[index8 + 1];
          for (int index9 = (index5 + 1) % num1; index9 != index3; index9 = (index9 + 1) % num1)
          {
            if (items3[index9])
            {
              int index10 = items2[index9] << 1;
              float p3x = items1[index10];
              float p3y = items1[index10 + 1];
              if (Triangulator.PositiveArea(num6, num7, num2, num3, p3x, p3y) && Triangulator.PositiveArea(num2, num3, num4, num5, p3x, p3y) && Triangulator.PositiveArea(num4, num5, num6, num7, p3x, p3y))
                goto label_14;
            }
          }
          goto label_18;
        }
label_14:
        if (index5 != 0)
        {
          index3 = index4;
          index4 = index5;
          index5 = (index5 + 1) % num1;
        }
        else
          break;
      }
      while (items3[index4])
      {
        --index4;
        if (index4 <= 0)
          break;
      }
label_18:
      triangles.Add(items2[(num1 + index4 - 1) % num1]);
      triangles.Add(items2[index4]);
      triangles.Add(items2[(index4 + 1) % num1]);
      indicesArray.RemoveAt(index4);
      isConcaveArray.RemoveAt(index4);
      --num1;
      int index11 = (num1 + index4 - 1) % num1;
      int index12 = index4 == num1 ? 0 : index4;
      items3[index11] = Triangulator.IsConcave(index11, num1, items1, items2);
      items3[index12] = Triangulator.IsConcave(index12, num1, items1, items2);
    }
    if (num1 == 3)
    {
      triangles.Add(items2[2]);
      triangles.Add(items2[0]);
      triangles.Add(items2[1]);
    }
    return triangles;
  }

  public ExposedList<ExposedList<float>> Decompose(
    ExposedList<float> verticesArray,
    ExposedList<int> triangles)
  {
    float[] items1 = verticesArray.Items;
    ExposedList<ExposedList<float>> convexPolygons = this.convexPolygons;
    int index1 = 0;
    for (int count = convexPolygons.Count; index1 < count; ++index1)
      this.polygonPool.Free(convexPolygons.Items[index1]);
    convexPolygons.Clear();
    ExposedList<ExposedList<int>> convexPolygonsIndices = this.convexPolygonsIndices;
    int index2 = 0;
    for (int count = convexPolygonsIndices.Count; index2 < count; ++index2)
      this.polygonIndicesPool.Free(convexPolygonsIndices.Items[index2]);
    convexPolygonsIndices.Clear();
    ExposedList<int> exposedList1 = this.polygonIndicesPool.Obtain();
    exposedList1.Clear();
    ExposedList<float> exposedList2 = this.polygonPool.Obtain();
    exposedList2.Clear();
    int num1 = -1;
    int num2 = 0;
    int[] items2 = triangles.Items;
    int index3 = 0;
    for (int count = triangles.Count; index3 < count; index3 += 3)
    {
      int index4 = items2[index3] << 1;
      int index5 = items2[index3 + 1] << 1;
      int index6 = items2[index3 + 2] << 1;
      float p1x = items1[index4];
      float p1y = items1[index4 + 1];
      float p2x = items1[index5];
      float p2y = items1[index5 + 1];
      float num3 = items1[index6];
      float num4 = items1[index6 + 1];
      bool flag = false;
      if (num1 == index4)
      {
        int index7 = exposedList2.Count - 4;
        float[] items3 = exposedList2.Items;
        int num5 = Triangulator.Winding(items3[index7], items3[index7 + 1], items3[index7 + 2], items3[index7 + 3], num3, num4);
        int num6 = Triangulator.Winding(num3, num4, items3[0], items3[1], items3[2], items3[3]);
        int num7 = num2;
        if (num5 == num7 && num6 == num2)
        {
          exposedList2.Add(num3);
          exposedList2.Add(num4);
          exposedList1.Add(index6);
          flag = true;
        }
      }
      if (!flag)
      {
        if (exposedList2.Count > 0)
        {
          convexPolygons.Add(exposedList2);
          convexPolygonsIndices.Add(exposedList1);
        }
        else
        {
          this.polygonPool.Free(exposedList2);
          this.polygonIndicesPool.Free(exposedList1);
        }
        exposedList2 = this.polygonPool.Obtain();
        exposedList2.Clear();
        exposedList2.Add(p1x);
        exposedList2.Add(p1y);
        exposedList2.Add(p2x);
        exposedList2.Add(p2y);
        exposedList2.Add(num3);
        exposedList2.Add(num4);
        exposedList1 = this.polygonIndicesPool.Obtain();
        exposedList1.Clear();
        exposedList1.Add(index4);
        exposedList1.Add(index5);
        exposedList1.Add(index6);
        num2 = Triangulator.Winding(p1x, p1y, p2x, p2y, num3, num4);
        num1 = index4;
      }
    }
    if (exposedList2.Count > 0)
    {
      convexPolygons.Add(exposedList2);
      convexPolygonsIndices.Add(exposedList1);
    }
    int index8 = 0;
    for (int count = convexPolygons.Count; index8 < count; ++index8)
    {
      ExposedList<int> exposedList3 = convexPolygonsIndices.Items[index8];
      if (exposedList3.Count != 0)
      {
        int num8 = exposedList3.Items[0];
        int num9 = exposedList3.Items[exposedList3.Count - 1];
        ExposedList<float> exposedList4 = convexPolygons.Items[index8];
        int index9 = exposedList4.Count - 4;
        float[] items4 = exposedList4.Items;
        float p1x = items4[index9];
        float p1y = items4[index9 + 1];
        float p2x = items4[index9 + 2];
        float p2y = items4[index9 + 3];
        float num10 = items4[0];
        float num11 = items4[1];
        float p3x = items4[2];
        float p3y = items4[3];
        int num12 = Triangulator.Winding(p1x, p1y, p2x, p2y, num10, num11);
        for (int index10 = 0; index10 < count; ++index10)
        {
          if (index10 != index8)
          {
            ExposedList<int> exposedList5 = convexPolygonsIndices.Items[index10];
            if (exposedList5.Count == 3)
            {
              int num13 = exposedList5.Items[0];
              int num14 = exposedList5.Items[1];
              int num15 = exposedList5.Items[2];
              ExposedList<float> exposedList6 = convexPolygons.Items[index10];
              float num16 = exposedList6.Items[exposedList6.Count - 2];
              float num17 = exposedList6.Items[exposedList6.Count - 1];
              if (num13 == num8 && num14 == num9)
              {
                int num18 = Triangulator.Winding(p1x, p1y, p2x, p2y, num16, num17);
                int num19 = Triangulator.Winding(num16, num17, num10, num11, p3x, p3y);
                int num20 = num12;
                if (num18 == num20 && num19 == num12)
                {
                  exposedList6.Clear();
                  exposedList5.Clear();
                  exposedList4.Add(num16);
                  exposedList4.Add(num17);
                  exposedList3.Add(num15);
                  p1x = p2x;
                  p1y = p2y;
                  p2x = num16;
                  p2y = num17;
                  index10 = 0;
                }
              }
            }
          }
        }
      }
    }
    for (int index11 = convexPolygons.Count - 1; index11 >= 0; --index11)
    {
      ExposedList<float> exposedList7 = convexPolygons.Items[index11];
      if (exposedList7.Count == 0)
      {
        convexPolygons.RemoveAt(index11);
        this.polygonPool.Free(exposedList7);
        ExposedList<int> exposedList8 = convexPolygonsIndices.Items[index11];
        convexPolygonsIndices.RemoveAt(index11);
        this.polygonIndicesPool.Free(exposedList8);
      }
    }
    return convexPolygons;
  }

  private static bool IsConcave(int index, int vertexCount, float[] vertices, int[] indices)
  {
    int index1 = indices[(vertexCount + index - 1) % vertexCount] << 1;
    int index2 = indices[index] << 1;
    int index3 = indices[(index + 1) % vertexCount] << 1;
    return !Triangulator.PositiveArea(vertices[index1], vertices[index1 + 1], vertices[index2], vertices[index2 + 1], vertices[index3], vertices[index3 + 1]);
  }

  private static bool PositiveArea(
    float p1x,
    float p1y,
    float p2x,
    float p2y,
    float p3x,
    float p3y)
  {
    return (double) p1x * ((double) p3y - (double) p2y) + (double) p2x * ((double) p1y - (double) p3y) + (double) p3x * ((double) p2y - (double) p1y) >= 0.0;
  }

  private static int Winding(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y)
  {
    float num1 = p2x - p1x;
    float num2 = p2y - p1y;
    return (double) p3x * (double) num2 - (double) p3y * (double) num1 + (double) num1 * (double) p1y - (double) p1x * (double) num2 < 0.0 ? -1 : 1;
  }
}
