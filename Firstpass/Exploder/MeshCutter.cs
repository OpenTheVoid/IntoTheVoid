// Decompiled with JetBrains decompiler
// Type: Exploder.MeshCutter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace Exploder;

public class MeshCutter
{
  private List<int>[] triangles;
  private List<Vector3>[] vertices;
  private List<Vector3>[] normals;
  private List<Vector2>[] uvs;
  private List<Vector4>[] tangents;
  private List<Color32>[] vertexColors;
  private List<int> cutTris;
  private int[] triCache;
  private Vector3[] centroid;
  private int[] triCounter;
  private Array<int> polygonIndicesArray;
  private Contour contour;
  private Dictionary<long, int>[] cutVertCache;
  private Dictionary<int, int>[] cornerVertCache;
  private int contourBufferSize;
  private Color crossSectionVertexColour;
  private Vector4 crossSectionUV;

  public void Init(int trianglesNum, int verticesNum)
  {
    this.AllocateBuffers(trianglesNum, verticesNum, false, false);
    this.AllocateContours(trianglesNum / 2);
  }

  private void AllocateBuffers(
    int trianglesNum,
    int verticesNum,
    bool useMeshTangents,
    bool useVertexColors)
  {
    if (this.triangles == null || this.triangles[0].Capacity < trianglesNum)
    {
      this.triangles = new List<int>[2]
      {
        new List<int>(trianglesNum),
        new List<int>(trianglesNum)
      };
    }
    else
    {
      this.triangles[0].Clear();
      this.triangles[1].Clear();
    }
    if (this.vertices == null || this.vertices[0].Capacity < verticesNum || this.triCache.Length < verticesNum || useMeshTangents && (this.tangents == null || this.tangents[0].Capacity < verticesNum) || useVertexColors && (this.vertexColors == null || this.vertexColors[0].Capacity < verticesNum))
    {
      this.vertices = new List<Vector3>[2]
      {
        new List<Vector3>(verticesNum),
        new List<Vector3>(verticesNum)
      };
      this.normals = new List<Vector3>[2]
      {
        new List<Vector3>(verticesNum),
        new List<Vector3>(verticesNum)
      };
      this.uvs = new List<Vector2>[2]
      {
        new List<Vector2>(verticesNum),
        new List<Vector2>(verticesNum)
      };
      if (useMeshTangents)
        this.tangents = new List<Vector4>[2]
        {
          new List<Vector4>(verticesNum),
          new List<Vector4>(verticesNum)
        };
      else
        this.tangents = new List<Vector4>[2]
        {
          new List<Vector4>(0),
          new List<Vector4>(0)
        };
      if (useVertexColors)
        this.vertexColors = new List<Color32>[2]
        {
          new List<Color32>(verticesNum),
          new List<Color32>(verticesNum)
        };
      else
        this.vertexColors = new List<Color32>[2]
        {
          new List<Color32>(0),
          new List<Color32>(0)
        };
      this.centroid = new Vector3[2];
      this.triCache = new int[verticesNum + 1];
      this.triCounter = new int[2];
      this.cutTris = new List<int>(verticesNum / 3);
    }
    else
    {
      for (int index = 0; index < 2; ++index)
      {
        this.vertices[index].Clear();
        this.normals[index].Clear();
        this.uvs[index].Clear();
        this.tangents[index].Clear();
        this.vertexColors[index].Clear();
        this.centroid[index] = Vector3.zero;
        this.triCounter[index] = 0;
      }
      this.cutTris.Clear();
      for (int index = 0; index < this.triCache.Length; ++index)
        this.triCache[index] = 0;
    }
    if (this.polygonIndicesArray != null)
      return;
    this.polygonIndicesArray = new Array<int>(1024 /*0x0400*/);
  }

  private void AllocateContours(int cutTrianglesNum)
  {
    if (this.contour == null)
    {
      this.contour = new Contour(cutTrianglesNum);
      this.cutVertCache = new Dictionary<long, int>[2]
      {
        new Dictionary<long, int>(cutTrianglesNum * 2),
        new Dictionary<long, int>(cutTrianglesNum * 2)
      };
      this.cornerVertCache = new Dictionary<int, int>[2]
      {
        new Dictionary<int, int>(cutTrianglesNum),
        new Dictionary<int, int>(cutTrianglesNum)
      };
      this.contourBufferSize = cutTrianglesNum;
    }
    else
    {
      if (this.contourBufferSize < cutTrianglesNum)
      {
        this.cutVertCache = new Dictionary<long, int>[2]
        {
          new Dictionary<long, int>(cutTrianglesNum * 2),
          new Dictionary<long, int>(cutTrianglesNum * 2)
        };
        this.cornerVertCache = new Dictionary<int, int>[2]
        {
          new Dictionary<int, int>(cutTrianglesNum),
          new Dictionary<int, int>(cutTrianglesNum)
        };
        this.contourBufferSize = cutTrianglesNum;
      }
      else
      {
        for (int index = 0; index < 2; ++index)
        {
          this.cutVertCache[index].Clear();
          this.cornerVertCache[index].Clear();
        }
      }
      this.contour.AllocateBuffers(cutTrianglesNum);
    }
  }

  public float Cut(
    ExploderMesh mesh,
    ExploderTransform meshTransform,
    Plane plane,
    bool triangulateHoles,
    bool allowOpenMesh,
    ref List<ExploderMesh> meshes,
    Color crossSectionVertexColor,
    Vector4 crossUV)
  {
    this.crossSectionVertexColour = crossSectionVertexColor;
    this.crossSectionUV = crossUV;
    return this.Cut(mesh, meshTransform, plane, triangulateHoles, allowOpenMesh, ref meshes);
  }

  private float Cut(
    ExploderMesh mesh,
    ExploderTransform meshTransform,
    Plane plane,
    bool triangulateHoles,
    bool allowOpenMesh,
    ref List<ExploderMesh> meshes)
  {
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    int length1 = mesh.triangles.Length;
    int length2 = mesh.vertices.Length;
    int[] triangles1 = mesh.triangles;
    Vector4[] tangents = mesh.tangents;
    Color32[] colors32 = mesh.colors32;
    Vector3[] vertices = mesh.vertices;
    Vector3[] normals = mesh.normals;
    Vector2[] uv = mesh.uv;
    bool flag1 = tangents != null && tangents.Length != 0;
    bool flag2 = colors32 != null && colors32.Length != 0;
    bool useNormals = normals != null && normals.Length != 0;
    this.AllocateBuffers(length1, length2, flag1, flag2);
    for (int index1 = 0; index1 < length1; index1 += 3)
    {
      Vector3 n1 = vertices[triangles1[index1]];
      Vector3 n2 = vertices[triangles1[index1 + 1]];
      Vector3 n3 = vertices[triangles1[index1 + 2]];
      bool sideFix1 = plane.GetSideFix(ref n1);
      bool sideFix2 = plane.GetSideFix(ref n2);
      bool sideFix3 = plane.GetSideFix(ref n3);
      vertices[triangles1[index1]] = n1;
      vertices[triangles1[index1 + 1]] = n2;
      vertices[triangles1[index1 + 2]] = n3;
      if (sideFix1 == sideFix2 && sideFix2 == sideFix3)
      {
        int index2 = sideFix1 ? 0 : 1;
        int num = triangles1[index1];
        int length3 = this.triCache.Length;
        if (this.triCache[triangles1[index1]] == 0)
        {
          this.triangles[index2].Add(this.triCounter[index2]);
          this.vertices[index2].Add(vertices[triangles1[index1]]);
          this.uvs[index2].Add(uv[triangles1[index1]]);
          if (useNormals)
            this.normals[index2].Add(normals[triangles1[index1]]);
          if (flag1)
            this.tangents[index2].Add(tangents[triangles1[index1]]);
          if (flag2)
            this.vertexColors[index2].Add(colors32[triangles1[index1]]);
          this.centroid[index2] += vertices[triangles1[index1]];
          this.triCache[triangles1[index1]] = this.triCounter[index2] + 1;
          ++this.triCounter[index2];
        }
        else
          this.triangles[index2].Add(this.triCache[triangles1[index1]] - 1);
        if (this.triCache[triangles1[index1 + 1]] == 0)
        {
          this.triangles[index2].Add(this.triCounter[index2]);
          this.vertices[index2].Add(vertices[triangles1[index1 + 1]]);
          this.uvs[index2].Add(uv[triangles1[index1 + 1]]);
          if (useNormals)
            this.normals[index2].Add(normals[triangles1[index1 + 1]]);
          if (flag1)
            this.tangents[index2].Add(tangents[triangles1[index1 + 1]]);
          if (flag2)
            this.vertexColors[index2].Add(colors32[triangles1[index1 + 1]]);
          this.centroid[index2] += vertices[triangles1[index1 + 1]];
          this.triCache[triangles1[index1 + 1]] = this.triCounter[index2] + 1;
          ++this.triCounter[index2];
        }
        else
          this.triangles[index2].Add(this.triCache[triangles1[index1 + 1]] - 1);
        if (this.triCache[triangles1[index1 + 2]] == 0)
        {
          this.triangles[index2].Add(this.triCounter[index2]);
          this.vertices[index2].Add(vertices[triangles1[index1 + 2]]);
          this.uvs[index2].Add(uv[triangles1[index1 + 2]]);
          if (useNormals)
            this.normals[index2].Add(normals[triangles1[index1 + 2]]);
          if (flag1)
            this.tangents[index2].Add(tangents[triangles1[index1 + 2]]);
          if (flag2)
            this.vertexColors[index2].Add(colors32[triangles1[index1 + 2]]);
          this.centroid[index2] += vertices[triangles1[index1 + 2]];
          this.triCache[triangles1[index1 + 2]] = this.triCounter[index2] + 1;
          ++this.triCounter[index2];
        }
        else
          this.triangles[index2].Add(this.triCache[triangles1[index1 + 2]] - 1);
      }
      else
        this.cutTris.Add(index1);
    }
    if (this.vertices[0].Count == 0)
      this.centroid[0] = vertices[0];
    else
      this.centroid[0] /= (float) this.vertices[0].Count;
    if (this.vertices[1].Count == 0)
      this.centroid[1] = vertices[1];
    else
      this.centroid[1] /= (float) this.vertices[1].Count;
    if (this.cutTris.Count < 1)
    {
      stopwatch.Stop();
      return (float) stopwatch.ElapsedMilliseconds;
    }
    this.AllocateContours(this.cutTris.Count);
    foreach (int cutTri in this.cutTris)
    {
      MeshCutter.Triangle triangle = new MeshCutter.Triangle();
      triangle.ids = new int[3]
      {
        triangles1[cutTri],
        triangles1[cutTri + 1],
        triangles1[cutTri + 2]
      };
      triangle.pos = new Vector3[3]
      {
        vertices[triangles1[cutTri]],
        vertices[triangles1[cutTri + 1]],
        vertices[triangles1[cutTri + 2]]
      };
      ref MeshCutter.Triangle local1 = ref triangle;
      Vector3[] vector3Array;
      if (!useNormals)
        vector3Array = new Vector3[3]
        {
          Vector3.zero,
          Vector3.zero,
          Vector3.zero
        };
      else
        vector3Array = new Vector3[3]
        {
          normals[triangles1[cutTri]],
          normals[triangles1[cutTri + 1]],
          normals[triangles1[cutTri + 2]]
        };
      local1.normal = vector3Array;
      triangle.uvs = new Vector2[3]
      {
        uv[triangles1[cutTri]],
        uv[triangles1[cutTri + 1]],
        uv[triangles1[cutTri + 2]]
      };
      ref MeshCutter.Triangle local2 = ref triangle;
      Vector4[] vector4Array;
      if (!flag1)
        vector4Array = new Vector4[3]
        {
          Vector4.zero,
          Vector4.zero,
          Vector4.zero
        };
      else
        vector4Array = new Vector4[3]
        {
          tangents[triangles1[cutTri]],
          tangents[triangles1[cutTri + 1]],
          tangents[triangles1[cutTri + 2]]
        };
      local2.tangents = vector4Array;
      ref MeshCutter.Triangle local3 = ref triangle;
      Color32[] color32Array;
      if (!flag2)
        color32Array = new Color32[3]
        {
          (Color32) Color.white,
          (Color32) Color.white,
          (Color32) Color.white
        };
      else
        color32Array = new Color32[3]
        {
          colors32[triangles1[cutTri]],
          colors32[triangles1[cutTri + 1]],
          colors32[triangles1[cutTri + 2]]
        };
      local3.colors = color32Array;
      MeshCutter.Triangle tri = triangle;
      bool side1 = plane.GetSide(tri.pos[0]);
      bool side2 = plane.GetSide(tri.pos[1]);
      bool side3 = plane.GetSide(tri.pos[2]);
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      int index3 = side1 ? 0 : 1;
      int index4 = 1 - index3;
      float t1;
      float t2;
      if (side1 == side2)
      {
        plane.IntersectSegment(tri.pos[2], tri.pos[0], out t1, ref zero1);
        plane.IntersectSegment(tri.pos[2], tri.pos[1], out t2, ref zero2);
        int id0_1 = this.AddIntersectionPoint(zero1, tri, tri.ids[2], tri.ids[0], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int id1_1 = this.AddIntersectionPoint(zero2, tri, tri.ids[2], tri.ids[1], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int num1 = this.AddTrianglePoint(tri.pos[0], tri.normal[0], tri.uvs[0], tri.tangents[0], tri.colors[0], tri.ids[0], this.triCache, this.cornerVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int num2 = this.AddTrianglePoint(tri.pos[1], tri.normal[1], tri.uvs[1], tri.tangents[1], tri.colors[1], tri.ids[1], this.triCache, this.cornerVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        this.triangles[index3].Add(id0_1);
        this.triangles[index3].Add(num1);
        this.triangles[index3].Add(id1_1);
        this.triangles[index3].Add(id1_1);
        this.triangles[index3].Add(num1);
        this.triangles[index3].Add(num2);
        int id0_2 = this.AddIntersectionPoint(zero1, tri, tri.ids[2], tri.ids[0], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int id1_2 = this.AddIntersectionPoint(zero2, tri, tri.ids[2], tri.ids[1], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int num3 = this.AddTrianglePoint(tri.pos[2], tri.normal[2], tri.uvs[2], tri.tangents[2], tri.colors[2], tri.ids[2], this.triCache, this.cornerVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        this.triangles[index4].Add(num3);
        this.triangles[index4].Add(id0_2);
        this.triangles[index4].Add(id1_2);
        if (triangulateHoles)
        {
          if (index3 == 0)
            this.contour.AddTriangle(cutTri, id0_1, id1_1, zero1, zero2);
          else
            this.contour.AddTriangle(cutTri, id0_2, id1_2, zero1, zero2);
        }
      }
      else if (side1 == side3)
      {
        plane.IntersectSegment(tri.pos[1], tri.pos[0], out t1, ref zero2);
        plane.IntersectSegment(tri.pos[1], tri.pos[2], out t2, ref zero1);
        int id0_3 = this.AddIntersectionPoint(zero1, tri, tri.ids[1], tri.ids[2], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int id1_3 = this.AddIntersectionPoint(zero2, tri, tri.ids[1], tri.ids[0], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int num4 = this.AddTrianglePoint(tri.pos[0], tri.normal[0], tri.uvs[0], tri.tangents[0], tri.colors[0], tri.ids[0], this.triCache, this.cornerVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int num5 = this.AddTrianglePoint(tri.pos[2], tri.normal[2], tri.uvs[2], tri.tangents[2], tri.colors[2], tri.ids[2], this.triCache, this.cornerVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        this.triangles[index3].Add(num5);
        this.triangles[index3].Add(id1_3);
        this.triangles[index3].Add(id0_3);
        this.triangles[index3].Add(num5);
        this.triangles[index3].Add(num4);
        this.triangles[index3].Add(id1_3);
        int id0_4 = this.AddIntersectionPoint(zero1, tri, tri.ids[1], tri.ids[2], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int id1_4 = this.AddIntersectionPoint(zero2, tri, tri.ids[1], tri.ids[0], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int num6 = this.AddTrianglePoint(tri.pos[1], tri.normal[1], tri.uvs[1], tri.tangents[1], tri.colors[1], tri.ids[1], this.triCache, this.cornerVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        this.triangles[index4].Add(id0_4);
        this.triangles[index4].Add(id1_4);
        this.triangles[index4].Add(num6);
        if (triangulateHoles)
        {
          if (index3 == 0)
            this.contour.AddTriangle(cutTri, id0_3, id1_3, zero1, zero2);
          else
            this.contour.AddTriangle(cutTri, id0_4, id1_4, zero1, zero2);
        }
      }
      else
      {
        plane.IntersectSegment(tri.pos[0], tri.pos[1], out t1, ref zero1);
        plane.IntersectSegment(tri.pos[0], tri.pos[2], out t2, ref zero2);
        int id0_5 = this.AddIntersectionPoint(zero1, tri, tri.ids[0], tri.ids[1], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int id1_5 = this.AddIntersectionPoint(zero2, tri, tri.ids[0], tri.ids[2], this.cutVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int num7 = this.AddTrianglePoint(tri.pos[1], tri.normal[1], tri.uvs[1], tri.tangents[1], tri.colors[1], tri.ids[1], this.triCache, this.cornerVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        int num8 = this.AddTrianglePoint(tri.pos[2], tri.normal[2], tri.uvs[2], tri.tangents[2], tri.colors[2], tri.ids[2], this.triCache, this.cornerVertCache[index4], this.vertices[index4], this.normals[index4], this.uvs[index4], this.tangents[index4], this.vertexColors[index4], flag1, flag2, useNormals);
        this.triangles[index4].Add(num8);
        this.triangles[index4].Add(id1_5);
        this.triangles[index4].Add(num7);
        this.triangles[index4].Add(id1_5);
        this.triangles[index4].Add(id0_5);
        this.triangles[index4].Add(num7);
        int id0_6 = this.AddIntersectionPoint(zero1, tri, tri.ids[0], tri.ids[1], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int id1_6 = this.AddIntersectionPoint(zero2, tri, tri.ids[0], tri.ids[2], this.cutVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        int num9 = this.AddTrianglePoint(tri.pos[0], tri.normal[0], tri.uvs[0], tri.tangents[0], tri.colors[0], tri.ids[0], this.triCache, this.cornerVertCache[index3], this.vertices[index3], this.normals[index3], this.uvs[index3], this.tangents[index3], this.vertexColors[index3], flag1, flag2, useNormals);
        this.triangles[index3].Add(id1_6);
        this.triangles[index3].Add(num9);
        this.triangles[index3].Add(id0_6);
        if (triangulateHoles)
        {
          if (index3 == 0)
            this.contour.AddTriangle(cutTri, id0_6, id1_6, zero1, zero2);
          else
            this.contour.AddTriangle(cutTri, id0_5, id1_5, zero1, zero2);
        }
      }
    }
    if (triangulateHoles)
    {
      this.contour.FindContours();
      if (this.contour.contour.Count == 0 || this.contour.contour[0].Count < 3)
      {
        if (allowOpenMesh)
        {
          triangulateHoles = false;
        }
        else
        {
          stopwatch.Stop();
          return (float) stopwatch.ElapsedMilliseconds;
        }
      }
    }
    List<int>[] triangles2 = (List<int>[]) null;
    Vector3 zero3 = Vector3.zero;
    Vector3 zero4 = Vector3.zero;
    Vector3 zero5 = Vector3.zero;
    Vector3 zero6 = Vector3.zero;
    Vector3 zero7 = Vector3.zero;
    Vector3 zero8 = Vector3.zero;
    ExploderMesh.CalculateCentroid(this.vertices[0], ref zero3, ref zero5, ref zero6);
    ExploderMesh.CalculateCentroid(this.vertices[1], ref zero4, ref zero7, ref zero8);
    if (triangulateHoles)
    {
      triangles2 = new List<int>[2]
      {
        new List<int>(this.contour.MidPointsCount),
        new List<int>(this.contour.MidPointsCount)
      };
      this.Triangulate(this.contour.contour, plane, this.vertices, this.normals, this.uvs, this.tangents, this.vertexColors, triangles2, true, flag1, flag2, useNormals);
    }
    if (this.vertices[0].Count > 3 && this.vertices[1].Count > 3)
    {
      ExploderMesh exploderMesh1 = new ExploderMesh();
      ExploderMesh exploderMesh2 = new ExploderMesh();
      Vector3[] array1 = this.vertices[0].ToArray();
      Vector3[] array2 = this.vertices[1].ToArray();
      exploderMesh1.vertices = array1;
      exploderMesh1.uv = this.uvs[0].ToArray();
      exploderMesh2.vertices = array2;
      exploderMesh2.uv = this.uvs[1].ToArray();
      if (useNormals)
      {
        exploderMesh1.normals = this.normals[0].ToArray();
        exploderMesh2.normals = this.normals[1].ToArray();
      }
      if (flag1)
      {
        exploderMesh1.tangents = this.tangents[0].ToArray();
        exploderMesh2.tangents = this.tangents[1].ToArray();
      }
      if (flag2)
      {
        exploderMesh1.colors32 = this.vertexColors[0].ToArray();
        exploderMesh2.colors32 = this.vertexColors[1].ToArray();
      }
      if (triangles2 != null && triangles2[0].Count > 3)
      {
        this.triangles[0].AddRange((IEnumerable<int>) triangles2[0]);
        this.triangles[1].AddRange((IEnumerable<int>) triangles2[1]);
      }
      exploderMesh1.triangles = this.triangles[0].ToArray();
      exploderMesh2.triangles = this.triangles[1].ToArray();
      exploderMesh1.centroid = zero3;
      exploderMesh1.min = zero5;
      exploderMesh1.max = zero6;
      exploderMesh2.centroid = zero4;
      exploderMesh2.min = zero7;
      exploderMesh2.max = zero8;
      meshes = new List<ExploderMesh>()
      {
        exploderMesh1,
        exploderMesh2
      };
      stopwatch.Stop();
      return (float) stopwatch.ElapsedMilliseconds;
    }
    stopwatch.Stop();
    return (float) stopwatch.ElapsedMilliseconds;
  }

  private int AddIntersectionPoint(
    Vector3 pos,
    MeshCutter.Triangle tri,
    int edge0,
    int edge1,
    Dictionary<long, int> cache,
    List<Vector3> vertices,
    List<Vector3> normals,
    List<Vector2> uvs,
    List<Vector4> tangents,
    List<Color32> colors32,
    bool useTangents,
    bool useColors,
    bool useNormals)
  {
    int key = edge0 < edge1 ? (edge0 << 16 /*0x10*/) + edge1 : (edge1 << 16 /*0x10*/) + edge0;
    int num1;
    if (cache.TryGetValue((long) key, out num1))
      return num1;
    Vector3 barycentricCoordinates = MeshUtils.ComputeBarycentricCoordinates(tri.pos[0], tri.pos[1], tri.pos[2], pos);
    vertices.Add(pos);
    if (useNormals)
      normals.Add(new Vector3((float) ((double) barycentricCoordinates.x * (double) tri.normal[0].x + (double) barycentricCoordinates.y * (double) tri.normal[1].x + (double) barycentricCoordinates.z * (double) tri.normal[2].x), (float) ((double) barycentricCoordinates.x * (double) tri.normal[0].y + (double) barycentricCoordinates.y * (double) tri.normal[1].y + (double) barycentricCoordinates.z * (double) tri.normal[2].y), (float) ((double) barycentricCoordinates.x * (double) tri.normal[0].z + (double) barycentricCoordinates.y * (double) tri.normal[1].z + (double) barycentricCoordinates.z * (double) tri.normal[2].z)));
    uvs.Add(new Vector2((float) ((double) barycentricCoordinates.x * (double) tri.uvs[0].x + (double) barycentricCoordinates.y * (double) tri.uvs[1].x + (double) barycentricCoordinates.z * (double) tri.uvs[2].x), (float) ((double) barycentricCoordinates.x * (double) tri.uvs[0].y + (double) barycentricCoordinates.y * (double) tri.uvs[1].y + (double) barycentricCoordinates.z * (double) tri.uvs[2].y)));
    if (useTangents)
      tangents.Add(new Vector4((float) ((double) barycentricCoordinates.x * (double) tri.tangents[0].x + (double) barycentricCoordinates.y * (double) tri.tangents[1].x + (double) barycentricCoordinates.z * (double) tri.tangents[2].x), (float) ((double) barycentricCoordinates.x * (double) tri.tangents[0].y + (double) barycentricCoordinates.y * (double) tri.tangents[1].y + (double) barycentricCoordinates.z * (double) tri.tangents[2].y), (float) ((double) barycentricCoordinates.x * (double) tri.tangents[0].z + (double) barycentricCoordinates.y * (double) tri.tangents[1].z + (double) barycentricCoordinates.z * (double) tri.tangents[2].z), (float) ((double) barycentricCoordinates.x * (double) tri.tangents[0].w + (double) barycentricCoordinates.y * (double) tri.tangents[1].w + (double) barycentricCoordinates.z * (double) tri.tangents[2].z)));
    if (useColors)
      colors32.Add(tri.colors[0]);
    int num2 = vertices.Count - 1;
    cache.Add((long) key, num2);
    return num2;
  }

  private int AddTrianglePoint(
    Vector3 pos,
    Vector3 normal,
    Vector2 uv,
    Vector4 tangent,
    Color32 color,
    int idx,
    int[] triCache,
    Dictionary<int, int> cache,
    List<Vector3> vertices,
    List<Vector3> normals,
    List<Vector2> uvs,
    List<Vector4> tangents,
    List<Color32> colors,
    bool useTangents,
    bool useColors,
    bool useNormals)
  {
    if (triCache[idx] != 0)
      return triCache[idx] - 1;
    int num1;
    if (cache.TryGetValue(idx, out num1))
      return num1;
    vertices.Add(pos);
    if (useNormals)
      normals.Add(normal);
    uvs.Add(uv);
    if (useTangents)
      tangents.Add(tangent);
    if (useColors)
      colors.Add(color);
    int num2 = vertices.Count - 1;
    cache.Add(idx, num2);
    return num2;
  }

  private void Triangulate(
    List<Dictionary<int, int>> contours,
    Plane plane,
    List<Vector3>[] vertices,
    List<Vector3>[] normals,
    List<Vector2>[] uvs,
    List<Vector4>[] tangents,
    List<Color32>[] colors,
    List<int>[] triangles,
    bool uvCutMesh,
    bool useTangents,
    bool useColors,
    bool useNormals)
  {
    if (contours.Count == 0 || contours[0].Count < 3)
      return;
    Matrix4x4 planeMatrix = plane.GetPlaneMatrix();
    Matrix4x4 inverse = planeMatrix.inverse;
    float z = 0.0f;
    List<Polygon> polygonList1 = new List<Polygon>(contours.Count);
    Polygon polygon1 = (Polygon) null;
    foreach (Dictionary<int, int> contour in contours)
    {
      Vector2[] pnts = new Vector2[contour.Count];
      int num = 0;
      foreach (int index in contour.Values)
      {
        Vector4 vector4 = inverse * (Vector4) vertices[0][index];
        pnts[num++] = (Vector2) vector4;
        z = vector4.z;
      }
      Polygon polygon2 = new Polygon(pnts);
      polygonList1.Add(polygon2);
      if (polygon1 == null || (double) Mathf.Abs(polygon1.Area) < (double) Mathf.Abs(polygon2.Area))
        polygon1 = polygon2;
    }
    if (polygonList1.Count > 0)
    {
      List<Polygon> polygonList2 = new List<Polygon>();
      foreach (Polygon polygon3 in polygonList1)
      {
        if (polygon3 != polygon1 && polygon1.IsPointInside((Vector3) polygon3.Points[0]))
        {
          polygon1.AddHole(polygon3);
          polygonList2.Add(polygon3);
        }
      }
      foreach (Polygon polygon4 in polygonList2)
        polygonList1.Remove(polygon4);
    }
    int count1 = vertices[0].Count;
    int count2 = vertices[1].Count;
    foreach (Polygon polygon5 in polygonList1)
    {
      if (polygon5.Triangulate(this.polygonIndicesArray))
      {
        float num1 = Mathf.Min(polygon5.Min.x, polygon5.Min.y);
        float num2 = Mathf.Max(polygon5.Max.x, polygon5.Max.y) - num1;
        foreach (Vector2 point in polygon5.Points)
        {
          Vector4 vector4_1 = planeMatrix * (Vector4) new Vector3(point.x, point.y, z);
          vertices[0].Add((Vector3) vector4_1);
          vertices[1].Add((Vector3) vector4_1);
          if (useNormals)
          {
            normals[0].Add(-plane.Normal);
            normals[1].Add(plane.Normal);
          }
          if (uvCutMesh)
          {
            Vector2 vector2_1 = new Vector2((point.x - num1) / num2, (point.y - num1) / num2);
            Vector2 vector2_2 = new Vector2((point.x - num1) / num2, (point.y - num1) / num2);
            float num3 = this.crossSectionUV.z - this.crossSectionUV.x;
            float num4 = this.crossSectionUV.w - this.crossSectionUV.y;
            vector2_1.x = this.crossSectionUV.x + vector2_1.x * num3;
            vector2_1.y = this.crossSectionUV.y + vector2_1.y * num4;
            vector2_2.x = this.crossSectionUV.x + vector2_2.x * num3;
            vector2_2.y = this.crossSectionUV.y + vector2_2.y * num4;
            uvs[0].Add(vector2_1);
            uvs[1].Add(vector2_2);
          }
          else
          {
            uvs[0].Add(Vector2.zero);
            uvs[1].Add(Vector2.zero);
          }
          if (useTangents)
          {
            Vector3 normal = plane.Normal;
            MeshUtils.Swap<float>(ref normal.x, ref normal.y);
            MeshUtils.Swap<float>(ref normal.y, ref normal.z);
            Vector4 vector4_2 = (Vector4) Vector3.Cross(plane.Normal, normal) with
            {
              w = 1f
            };
            tangents[0].Add(vector4_2);
            vector4_2.w = -1f;
            tangents[1].Add(vector4_2);
          }
          if (useColors)
          {
            colors[0].Add((Color32) this.crossSectionVertexColour);
            colors[1].Add((Color32) this.crossSectionVertexColour);
          }
        }
        int count3 = this.polygonIndicesArray.Count;
        int key1 = count3 - 1;
        for (int key2 = 0; key2 < count3; ++key2)
        {
          triangles[0].Add(count1 + this.polygonIndicesArray[key2]);
          triangles[1].Add(count2 + this.polygonIndicesArray[key1]);
          --key1;
        }
        count1 += polygon5.Points.Length;
        count2 += polygon5.Points.Length;
      }
    }
  }

  private struct Triangle
  {
    public int[] ids;
    public Vector3[] pos;
    public Vector3[] normal;
    public Vector2[] uvs;
    public Vector4[] tangents;
    public Color32[] colors;
  }
}
