// Decompiled with JetBrains decompiler
// Type: MapLineGenerator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class MapLineGenerator
{
  private GameObject lineRendererTemplate;
  private GameObject lineRendererDarkTemplate;
  private GameObject dottedLineRendererTemplate;
  private GameObject dottedLineRendererDarkTemplate;
  private bool ok = true;
  private List<MapLineGenerator.LineData> lineDataList = new List<MapLineGenerator.LineData>();
  private List<GameObject> generatedLines = new List<GameObject>();

  public MapLineGenerator(GameObject go)
  {
    if ((UnityEngine.Object) go.transform.Find("LineTemp") == (UnityEngine.Object) null)
    {
      this.ok = false;
    }
    else
    {
      this.lineRendererTemplate = go.transform.Find("LineTemp").gameObject;
      this.lineRendererDarkTemplate = go.transform.Find("LineTempDark").gameObject;
      this.dottedLineRendererTemplate = go.transform.Find("DotLineTemp").gameObject;
      this.dottedLineRendererDarkTemplate = go.transform.Find("DotLineTempDark").gameObject;
    }
  }

  private static bool IsSamePoint(Vector3 point1, Vector3 point2)
  {
    return (double) Vector3.Distance(point1, point2) < 0.0099999997764825821;
  }

  public void Clear()
  {
    this.lineDataList.Clear();
    foreach (GameObject generatedLine in this.generatedLines)
    {
      if ((UnityEngine.Object) generatedLine != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) generatedLine);
    }
    this.generatedLines.Clear();
  }

  public void InsertLine(Transform start, Transform end, bool isDotted, bool withExtraPoints)
  {
    if ((UnityEngine.Object) start == (UnityEngine.Object) null || (UnityEngine.Object) end == (UnityEngine.Object) null)
      return;
    MapLineGeneratorExtraPoints component = start.GetComponent<MapLineGeneratorExtraPoints>();
    if (withExtraPoints)
    {
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && (UnityEngine.Object) component.target == (UnityEngine.Object) end)
      {
        List<Transform> extraPoints = component.extraPoints;
        for (int index = 0; index < extraPoints.Count; ++index)
        {
          Transform end1 = extraPoints[index];
          if (index == 0)
            this.InsertLine(start, end1, isDotted, false);
          else
            this.InsertLine(extraPoints[index - 1], end1, isDotted, false);
        }
        List<Transform> transformList = extraPoints;
        this.InsertLine(transformList[transformList.Count - 1], end, isDotted, false);
        return;
      }
      if ((bool) (UnityEngine.Object) end.GetComponent<MapLineGeneratorExtraPoints>())
        return;
    }
    Vector3 position1 = start.position;
    Vector3 position2 = end.position;
    foreach (MapLineGenerator.LineData lineData in this.lineDataList)
    {
      if (MapLineGenerator.IsSamePoint(lineData.start, position1) && MapLineGenerator.IsSamePoint(lineData.end, position2) || MapLineGenerator.IsSamePoint(lineData.start, position2) && MapLineGenerator.IsSamePoint(lineData.end, position1))
        return;
    }
    this.lineDataList.Add(new MapLineGenerator.LineData()
    {
      start = position1,
      end = position2,
      isDotted = isDotted
    });
  }

  private List<MapLineGenerator.LineRendererData> ReGroupMergedLines(
    List<MapLineGenerator.LineRendererData> input,
    bool isdot)
  {
    List<Vector3[]> vector3ArrayList = new List<Vector3[]>();
    foreach (MapLineGenerator.LineRendererData lineRendererData in input)
      vector3ArrayList.Add(lineRendererData.ToLineRendererPositions().ToArray());
    List<Vector3> vector3List1 = new List<Vector3>();
    for (int index1 = 0; index1 < vector3ArrayList.Count; ++index1)
    {
      for (int index2 = index1 + 1; index2 < vector3ArrayList.Count; ++index2)
      {
        for (int index3 = 0; index3 < vector3ArrayList[index1].Length; ++index3)
        {
          for (int index4 = 0; index4 < vector3ArrayList[index2].Length; ++index4)
          {
            if (MapLineGenerator.IsSamePoint(vector3ArrayList[index1][index3], vector3ArrayList[index2][index4]))
              vector3List1.Add(vector3ArrayList[index1][index3]);
          }
        }
      }
    }
    List<Vector3[]> source = new List<Vector3[]>();
    foreach (Vector3[] vector3Array in vector3ArrayList)
    {
      List<Vector3> vector3List2 = new List<Vector3>();
      foreach (Vector3 vector3 in vector3Array)
      {
        vector3List2.Add(vector3);
        if (vector3List1.Contains(vector3))
        {
          source.Add(vector3List2.ToArray());
          vector3List2.Clear();
          vector3List2.Add(vector3);
        }
      }
      source.Add(vector3List2.ToArray());
    }
    Vector3[] vector3Array1 = new Vector3[source.Count];
    for (int index = 0; index < source.Count; ++index)
    {
      if (source[index].Length >= 2)
      {
        Vector3[] vector3Array2 = source[index];
        Vector3 vector3 = vector3Array2[vector3Array2.Length - 1] - source[index][0];
        vector3Array1[index] = vector3.normalized;
      }
    }
    for (int index5 = 0; index5 < vector3Array1.Length; ++index5)
    {
      if (!(vector3Array1[index5] == Vector3.zero))
      {
        for (int index6 = index5 + 1; index6 < vector3Array1.Length; ++index6)
        {
          if (!(vector3Array1[index6] == Vector3.zero) && (double) Vector3.Dot(vector3Array1[index5], vector3Array1[index6]) > 0.800000011920929)
          {
            Vector3 zero = Vector3.zero;
            Vector3 vector3_1;
            if (source[index5][0] == source[index6][0])
            {
              vector3_1 = source[index5][0];
            }
            else
            {
              Vector3 vector3_2 = source[index5][0];
              Vector3[] vector3Array3 = source[index6];
              Vector3 vector3_3 = vector3Array3[vector3Array3.Length - 1];
              if (vector3_2 == vector3_3)
              {
                vector3_1 = source[index5][0];
              }
              else
              {
                Vector3[] vector3Array4 = source[index5];
                if (vector3Array4[vector3Array4.Length - 1] == source[index6][0])
                {
                  Vector3[] vector3Array5 = source[index5];
                  vector3_1 = vector3Array5[vector3Array5.Length - 1];
                }
                else
                {
                  Vector3[] vector3Array6 = source[index5];
                  Vector3 vector3_4 = vector3Array6[vector3Array6.Length - 1];
                  Vector3[] vector3Array7 = source[index6];
                  Vector3 vector3_5 = vector3Array7[vector3Array7.Length - 1];
                  if (vector3_4 == vector3_5)
                  {
                    Vector3[] vector3Array8 = source[index5];
                    vector3_1 = vector3Array8[vector3Array8.Length - 1];
                  }
                  else
                    continue;
                }
              }
            }
            if (source[index5][0] == vector3_1)
              source[index5] = ((IEnumerable<Vector3>) source[index5]).Reverse<Vector3>().ToArray<Vector3>();
            Vector3[] vector3Array9 = source[index6];
            if (vector3Array9[vector3Array9.Length - 1] == vector3_1)
              source[index6] = ((IEnumerable<Vector3>) source[index6]).Reverse<Vector3>().ToArray<Vector3>();
            source[index5] = ((IEnumerable<Vector3>) source[index5]).Take<Vector3>(source[index5].Length - 1).Concat<Vector3>((IEnumerable<Vector3>) source[index6]).ToArray<Vector3>();
            source[index6] = new Vector3[0];
            vector3Array1[index6] = Vector3.zero;
            break;
          }
        }
      }
    }
    return source.Where<Vector3[]>((Func<Vector3[], bool>) (x => x.Length != 0)).Select<Vector3[], MapLineGenerator.LineRendererData>((Func<Vector3[], MapLineGenerator.LineRendererData>) (p => MapLineGenerator.LineRendererData.FromPoints(p, isdot))).ToList<MapLineGenerator.LineRendererData>();
  }

  public void DrawLine(Vector3[] positions, bool isDot)
  {
    GameObject line = (GameObject) null;
    Transform parent = this.dottedLineRendererTemplate.transform.parent;
    GameObject gameObject;
    if (isDot)
    {
      line = UnityEngine.Object.Instantiate<GameObject>(this.dottedLineRendererTemplate, parent);
      gameObject = UnityEngine.Object.Instantiate<GameObject>(this.dottedLineRendererDarkTemplate, parent);
    }
    else
    {
      line = UnityEngine.Object.Instantiate<GameObject>(this.lineRendererTemplate, parent);
      gameObject = UnityEngine.Object.Instantiate<GameObject>(this.lineRendererDarkTemplate, parent);
    }
    line.gameObject.SetActive(true);
    line.transform.localScale = Vector3.one;
    line.transform.localPosition = Vector3.zero;
    gameObject.gameObject.SetActive(true);
    gameObject.transform.localScale = Vector3.one;
    gameObject.transform.localPosition = Vector3.zero;
    LineRenderer component1 = line.GetComponent<LineRenderer>();
    positions = ((IEnumerable<Vector3>) positions).Select<Vector3, Vector3>((Func<Vector3, Vector3>) (x => line.transform.InverseTransformPoint(x))).ToArray<Vector3>();
    component1.positionCount = positions.Length;
    component1.SetPositions(positions);
    LineRenderer component2 = gameObject.GetComponent<LineRenderer>();
    component2.positionCount = positions.Length;
    component2.SetPositions(positions);
    this.generatedLines.Add(line);
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
      this.generatedLines.Add(gameObject);
    gameObject.transform.localPosition = new Vector3(0.0f, -3.6f, 0.0f);
  }

  private bool IsDot(Vector3 s, Vector3 e)
  {
    foreach (MapLineGenerator.LineData lineData in this.lineDataList)
    {
      if (lineData.isDotted && (lineData.start == s && lineData.end == e || lineData.start == e && lineData.end == s))
        return true;
    }
    return false;
  }

  public void BuildLines()
  {
    if (!this.ok)
      return;
    foreach (MapLineGenerator.LineRendererData reGroupMergedLine in this.ReGroupMergedLines(this.Merge(this.lineDataList, true), true))
    {
      MapLineGenerator.SplineInterpolationUtil.spline[] array = MapLineGenerator.SplineInterpolationUtil.Foo(reGroupMergedLine.ToLineRendererPositions().ToArray()).ToArray();
      List<Vector3> vector3List1 = new List<Vector3>();
      if (array.Length != 0)
      {
        bool isDot = this.IsDot(array[0].StartPoint, array[0].EndPoint);
        vector3List1.Add(array[0].SplinePoint);
        for (int index = 1; index < array.Length; ++index)
        {
          MapLineGenerator.SplineInterpolationUtil.spline spline = array[index];
          bool flag = this.IsDot(spline.StartPoint, spline.EndPoint);
          if (isDot != flag)
          {
            if (vector3List1.Count > 1)
            {
              vector3List1.Add(spline.SplinePoint);
              this.DrawLine(vector3List1.ToArray(), isDot);
              vector3List1.Clear();
            }
            vector3List1.Add(spline.SplinePoint);
            isDot = flag;
          }
          else
            vector3List1.Add(spline.SplinePoint);
        }
        if (array.Length > 1)
        {
          List<Vector3> vector3List2 = vector3List1;
          MapLineGenerator.SplineInterpolationUtil.spline[] splineArray = array;
          Vector3 splinePoint = splineArray[splineArray.Length - 1].SplinePoint;
          vector3List2.Add(splinePoint);
        }
        if (vector3List1.Count > 0)
          this.DrawLine(vector3List1.ToArray(), isDot);
      }
    }
  }

  private List<MapLineGenerator.LineRendererData> Merge(
    List<MapLineGenerator.LineData> lines,
    bool canMergeDot = false)
  {
    List<MapLineGenerator.LineRendererData> lineRendererDataList = new List<MapLineGenerator.LineRendererData>();
    foreach (MapLineGenerator.LineData line in lines)
    {
      bool flag = false;
      foreach (MapLineGenerator.LineRendererData lineRendererData in lineRendererDataList)
      {
        if (lineRendererData.TryMerge(line, canMergeDot))
        {
          flag = true;
          break;
        }
      }
      if (!flag)
      {
        MapLineGenerator.LineRendererData lineRendererData = new MapLineGenerator.LineRendererData();
        lineRendererData.TryMerge(line, canMergeDot);
        lineRendererDataList.Add(lineRendererData);
      }
    }
    return lineRendererDataList;
  }

  public static class SplineInterpolationUtil
  {
    public static List<MapLineGenerator.SplineInterpolationUtil.spline> Foo(Vector3[] points)
    {
      return MapLineGenerator.SplineInterpolationUtil.GenerateSpline(points, 20);
    }

    private static List<MapLineGenerator.SplineInterpolationUtil.spline> GenerateSpline(
      Vector3[] points,
      int resolution)
    {
      List<MapLineGenerator.SplineInterpolationUtil.spline> spline1 = new List<MapLineGenerator.SplineInterpolationUtil.spline>();
      if (points.Length == 0)
        return spline1;
      int index1 = points.Length - 1;
      MapLineGenerator.SplineInterpolationUtil.spline spline2;
      for (int i = 0; i < index1; ++i)
      {
        for (int index2 = 0; index2 < resolution; ++index2)
        {
          float t = (float) index2 / (float) resolution;
          Vector3 cubicSplinePoint = MapLineGenerator.SplineInterpolationUtil.CalculateCubicSplinePoint(i, t, points);
          List<MapLineGenerator.SplineInterpolationUtil.spline> splineList = spline1;
          spline2 = new MapLineGenerator.SplineInterpolationUtil.spline();
          spline2.SplinePoint = cubicSplinePoint;
          spline2.StartPoint = points[i];
          spline2.EndPoint = points[i + 1];
          MapLineGenerator.SplineInterpolationUtil.spline spline3 = spline2;
          splineList.Add(spline3);
        }
      }
      List<MapLineGenerator.SplineInterpolationUtil.spline> splineList1 = spline1;
      spline2 = new MapLineGenerator.SplineInterpolationUtil.spline();
      spline2.SplinePoint = points[index1];
      spline2.StartPoint = points[index1];
      spline2.EndPoint = points[index1];
      MapLineGenerator.SplineInterpolationUtil.spline spline4 = spline2;
      splineList1.Add(spline4);
      return spline1;
    }

    private static Vector3 CalculateCubicSplinePoint(int i, float t, Vector3[] points)
    {
      Vector3 vector3_1 = i > 0 ? points[i - 1] : points[i];
      Vector3 point1 = points[i];
      Vector3 point2 = points[i + 1];
      Vector3 vector3_2 = i < points.Length - 2 ? points[i + 2] : points[i + 1];
      float num1 = t * t;
      float num2 = num1 * t;
      Vector3 vector3_3 = 2f * point1;
      Vector3 vector3_4 = point2 - vector3_1;
      Vector3 vector3_5 = 2f * vector3_1 - 5f * point1 + 4f * point2 - vector3_2;
      Vector3 vector3_6 = -vector3_1 + 3f * point1 - 3f * point2 + vector3_2;
      return 0.5f * (vector3_3 + vector3_4 * t + vector3_5 * num1 + vector3_6 * num2);
    }

    public struct spline
    {
      public Vector3 SplinePoint;
      public Vector3 StartPoint;
      public Vector3 EndPoint;
    }
  }

  private struct LineData
  {
    public Vector3 start;
    public Vector3 end;
    public bool isDotted;

    public MapLineGenerator.LineData Swap()
    {
      return new MapLineGenerator.LineData()
      {
        start = this.end,
        end = this.start,
        isDotted = this.isDotted
      };
    }
  }

  private class LineRendererData
  {
    private List<MapLineGenerator.LineData> datas;

    public LineRendererData() => this.datas = new List<MapLineGenerator.LineData>();

    public bool IsDotted() => this.datas.Count != 0 && this.datas[0].isDotted;

    public bool ContainsLine(Vector3 s, Vector3 e)
    {
      foreach (MapLineGenerator.LineData data in this.datas)
      {
        if (MapLineGenerator.IsSamePoint(data.start, s) && MapLineGenerator.IsSamePoint(data.end, e) || MapLineGenerator.IsSamePoint(data.start, e) && MapLineGenerator.IsSamePoint(data.end, s))
          return true;
      }
      return false;
    }

    public bool TryMerge(MapLineGenerator.LineData d, bool canMergeDot)
    {
      if (this.datas.Count == 0)
      {
        this.datas.Add(d);
        return true;
      }
      if (!canMergeDot && d.isDotted != this.datas[0].isDotted)
        return false;
      Vector3 start = this.datas[0].start;
      List<MapLineGenerator.LineData> datas = this.datas;
      Vector3 end = datas[datas.Count - 1].end;
      if (MapLineGenerator.IsSamePoint(start, d.start))
      {
        this.datas.Insert(0, d.Swap());
        return true;
      }
      if (MapLineGenerator.IsSamePoint(start, d.end))
      {
        this.datas.Insert(0, d);
        return true;
      }
      if (MapLineGenerator.IsSamePoint(end, d.start))
      {
        this.datas.Add(d);
        return true;
      }
      if (!MapLineGenerator.IsSamePoint(end, d.end))
        return false;
      this.datas.Add(d.Swap());
      return true;
    }

    public List<Vector3> ToLineRendererPositions()
    {
      List<Vector3> rendererPositions = new List<Vector3>();
      foreach (MapLineGenerator.LineData data in this.datas)
        rendererPositions.Add(data.start);
      if (this.datas.Count > 0)
      {
        List<Vector3> vector3List = rendererPositions;
        List<MapLineGenerator.LineData> datas = this.datas;
        Vector3 end = datas[datas.Count - 1].end;
        vector3List.Add(end);
      }
      return rendererPositions;
    }

    public static MapLineGenerator.LineRendererData FromPoints(Vector3[] input, bool isDotted)
    {
      MapLineGenerator.LineRendererData lineRendererData = new MapLineGenerator.LineRendererData();
      for (int index = 0; index < input.Length - 1; ++index)
        lineRendererData.datas.Add(new MapLineGenerator.LineData()
        {
          start = input[index],
          end = input[index + 1],
          isDotted = isDotted
        });
      return lineRendererData;
    }
  }
}
