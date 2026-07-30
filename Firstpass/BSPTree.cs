// Decompiled with JetBrains decompiler
// Type: BSPTree
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshCollider))]
public class BSPTree : MonoBehaviour
{
  [SerializeField]
  private bool drawMeshTreeOnStart;
  private int triangleCount;
  private int vertexCount;
  private Vector3[] vertices;
  private int[] tris;
  private Vector3[] triangleNormals;
  private Mesh mesh;
  private BSPTree.Node tree;

  private void Awake()
  {
    this.mesh = this.GetComponent<MeshCollider>().sharedMesh;
    this.tris = this.mesh.triangles;
    this.vertices = this.mesh.vertices;
    this.vertexCount = this.mesh.vertices.Length;
    this.triangleCount = this.mesh.triangles.Length / 3;
    this.triangleNormals = new Vector3[this.triangleCount];
    for (int index = 0; index < this.tris.Length; index += 3)
    {
      Vector3 vector3 = this.vertices[this.tris[index + 1]] - this.vertices[this.tris[index]];
      Vector3 normalized1 = vector3.normalized;
      vector3 = this.vertices[this.tris[index + 2]] - this.vertices[this.tris[index]];
      Vector3 normalized2 = vector3.normalized;
      vector3 = Vector3.Cross(normalized1, normalized2);
      Vector3 normalized3 = vector3.normalized;
      this.triangleNormals[index / 3] = normalized3;
    }
    if (this.drawMeshTreeOnStart)
      return;
    this.BuildTriangleTree();
  }

  private void Start()
  {
    if (!this.drawMeshTreeOnStart)
      return;
    this.BuildTriangleTree();
  }

  public Vector3 ClosestPointOn(Vector3 to, float radius)
  {
    to = this.transform.InverseTransformPoint(to);
    List<int> triangles = new List<int>();
    this.FindClosestTriangles(this.tree, to, radius, triangles);
    return this.transform.TransformPoint(this.ClosestPointOnTriangle(triangles.ToArray(), to));
  }

  private void FindClosestTriangles(
    BSPTree.Node node,
    Vector3 to,
    float radius,
    List<int> triangles)
  {
    if (node.triangles == null)
    {
      if ((double) this.PointDistanceFromPlane(node.partitionPoint, node.partitionNormal, to) <= (double) radius)
      {
        this.FindClosestTriangles(node.positiveChild, to, radius, triangles);
        this.FindClosestTriangles(node.negativeChild, to, radius, triangles);
      }
      else if (this.PointAbovePlane(node.partitionPoint, node.partitionNormal, to))
        this.FindClosestTriangles(node.positiveChild, to, radius, triangles);
      else
        this.FindClosestTriangles(node.negativeChild, to, radius, triangles);
    }
    else
      triangles.AddRange((IEnumerable<int>) node.triangles);
  }

  private Vector3 ClosestPointOnTriangle(int[] triangles, Vector3 to)
  {
    float num = float.MaxValue;
    Vector3 vector3 = Vector3.zero;
    foreach (int triangle in triangles)
    {
      Vector3 vertex1 = this.vertices[this.tris[triangle]];
      Vector3 vertex2 = this.vertices[this.tris[triangle + 1]];
      Vector3 vertex3 = this.vertices[this.tris[triangle + 2]];
      Vector3 result;
      BSPTree.ClosestPointOnTriangleToPoint(ref vertex1, ref vertex2, ref vertex3, ref to, out result);
      float sqrMagnitude = (to - result).sqrMagnitude;
      if ((double) sqrMagnitude <= (double) num)
      {
        num = sqrMagnitude;
        vector3 = result;
      }
    }
    return vector3;
  }

  private void BuildTriangleTree()
  {
    List<int> triangles = new List<int>();
    for (int index = 0; index < this.tris.Length; index += 3)
      triangles.Add(index);
    this.tree = new BSPTree.Node();
    this.RecursivePartition(triangles, 0, this.tree);
  }

  private void RecursivePartition(List<int> triangles, int depth, BSPTree.Node parent)
  {
    Vector3 zero = Vector3.zero;
    Vector3 vector3_1 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
    Vector3 vector3_2 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
    foreach (int triangle in triangles)
    {
      zero += this.vertices[this.tris[triangle]] + this.vertices[this.tris[triangle + 1]] + this.vertices[this.tris[triangle + 2]];
      vector3_2.x = Mathf.Min(new float[4]
      {
        vector3_2.x,
        this.vertices[this.tris[triangle]].x,
        this.vertices[this.tris[triangle + 1]].x,
        this.vertices[this.tris[triangle + 2]].x
      });
      vector3_2.y = Mathf.Min(new float[4]
      {
        vector3_2.y,
        this.vertices[this.tris[triangle]].y,
        this.vertices[this.tris[triangle + 1]].y,
        this.vertices[this.tris[triangle + 2]].y
      });
      vector3_2.z = Mathf.Min(new float[4]
      {
        vector3_2.z,
        this.vertices[this.tris[triangle]].z,
        this.vertices[this.tris[triangle + 1]].z,
        this.vertices[this.tris[triangle + 2]].z
      });
      vector3_1.x = Mathf.Max(new float[4]
      {
        vector3_1.x,
        this.vertices[this.tris[triangle]].x,
        this.vertices[this.tris[triangle + 1]].x,
        this.vertices[this.tris[triangle + 2]].x
      });
      vector3_1.y = Mathf.Max(new float[4]
      {
        vector3_1.y,
        this.vertices[this.tris[triangle]].y,
        this.vertices[this.tris[triangle + 1]].y,
        this.vertices[this.tris[triangle + 2]].y
      });
      vector3_1.z = Mathf.Max(new float[4]
      {
        vector3_1.z,
        this.vertices[this.tris[triangle]].z,
        this.vertices[this.tris[triangle + 1]].z,
        this.vertices[this.tris[triangle + 2]].z
      });
    }
    Vector3 vector3_3 = zero / (float) this.vertexCount;
    Vector3 partitionPoint = vector3_2 + Math3d.SetVectorLength(vector3_1 - vector3_2, (vector3_1 - vector3_2).magnitude * 0.5f);
    Vector3 vector3_4 = new Vector3(Mathf.Abs(vector3_1.x - vector3_2.x), Mathf.Abs(vector3_1.y - vector3_2.y), Mathf.Abs(vector3_1.z - vector3_2.z));
    Vector3 partitionNormal = (double) vector3_4.x < (double) vector3_4.y || (double) vector3_4.x < (double) vector3_4.z ? ((double) vector3_4.y < (double) vector3_4.x || (double) vector3_4.y < (double) vector3_4.z ? Vector3.forward : Vector3.up) : Vector3.right;
    List<int> positiveTriangles;
    List<int> negativeTriangles;
    this.Split(triangles, partitionPoint, partitionNormal, out positiveTriangles, out negativeTriangles);
    parent.partitionNormal = partitionNormal;
    parent.partitionPoint = partitionPoint;
    BSPTree.Node parent1 = new BSPTree.Node();
    parent.positiveChild = parent1;
    BSPTree.Node parent2 = new BSPTree.Node();
    parent.negativeChild = parent2;
    if (positiveTriangles.Count < triangles.Count && positiveTriangles.Count > 3)
    {
      this.RecursivePartition(positiveTriangles, depth + 1, parent1);
    }
    else
    {
      parent1.triangles = positiveTriangles.ToArray();
      if (this.drawMeshTreeOnStart)
        this.DrawTriangleSet(parent1.triangles, DebugDraw.RandomColor());
    }
    if (negativeTriangles.Count < triangles.Count && negativeTriangles.Count > 3)
    {
      this.RecursivePartition(negativeTriangles, depth + 1, parent2);
    }
    else
    {
      parent2.triangles = negativeTriangles.ToArray();
      if (!this.drawMeshTreeOnStart)
        return;
      this.DrawTriangleSet(parent2.triangles, DebugDraw.RandomColor());
    }
  }

  private void Split(
    List<int> triangles,
    Vector3 partitionPoint,
    Vector3 partitionNormal,
    out List<int> positiveTriangles,
    out List<int> negativeTriangles)
  {
    positiveTriangles = new List<int>();
    negativeTriangles = new List<int>();
    foreach (int triangle in triangles)
    {
      bool flag1 = this.PointAbovePlane(partitionPoint, partitionNormal, this.vertices[this.tris[triangle]]);
      bool flag2 = this.PointAbovePlane(partitionPoint, partitionNormal, this.vertices[this.tris[triangle + 1]]);
      bool flag3 = this.PointAbovePlane(partitionPoint, partitionNormal, this.vertices[this.tris[triangle + 2]]);
      if (flag1 & flag2 & flag3)
        positiveTriangles.Add(triangle);
      else if (!flag1 && !flag2 && !flag3)
      {
        negativeTriangles.Add(triangle);
      }
      else
      {
        positiveTriangles.Add(triangle);
        negativeTriangles.Add(triangle);
      }
    }
  }

  private bool PointAbovePlane(Vector3 planeOrigin, Vector3 planeNormal, Vector3 point)
  {
    return (double) Vector3.Dot(point - planeOrigin, planeNormal) >= 0.0;
  }

  private float PointDistanceFromPlane(Vector3 planeOrigin, Vector3 planeNormal, Vector3 point)
  {
    return Mathf.Abs(Vector3.Dot(point - planeOrigin, planeNormal));
  }

  public static void ClosestPointOnTriangleToPoint(
    ref Vector3 vertex1,
    ref Vector3 vertex2,
    ref Vector3 vertex3,
    ref Vector3 point,
    out Vector3 result)
  {
    Vector3 lhs1 = vertex2 - vertex1;
    Vector3 lhs2 = vertex3 - vertex1;
    Vector3 rhs1 = point - vertex1;
    float num1 = Vector3.Dot(lhs1, rhs1);
    float num2 = Vector3.Dot(lhs2, rhs1);
    if ((double) num1 <= 0.0 && (double) num2 <= 0.0)
    {
      result = vertex1;
    }
    else
    {
      Vector3 rhs2 = point - vertex2;
      float num3 = Vector3.Dot(lhs1, rhs2);
      float num4 = Vector3.Dot(lhs2, rhs2);
      if ((double) num3 >= 0.0 && (double) num4 <= (double) num3)
      {
        result = vertex2;
      }
      else
      {
        float num5 = (float) ((double) num1 * (double) num4 - (double) num3 * (double) num2);
        if ((double) num5 <= 0.0 && (double) num1 >= 0.0 && (double) num3 <= 0.0)
        {
          float num6 = num1 / (num1 - num3);
          result = vertex1 + num6 * lhs1;
        }
        else
        {
          Vector3 rhs3 = point - vertex3;
          float num7 = Vector3.Dot(lhs1, rhs3);
          float num8 = Vector3.Dot(lhs2, rhs3);
          if ((double) num8 >= 0.0 && (double) num7 <= (double) num8)
          {
            result = vertex3;
          }
          else
          {
            float num9 = (float) ((double) num7 * (double) num2 - (double) num1 * (double) num8);
            if ((double) num9 <= 0.0 && (double) num2 >= 0.0 && (double) num8 <= 0.0)
            {
              float num10 = num2 / (num2 - num8);
              result = vertex1 + num10 * lhs2;
            }
            else
            {
              float num11 = (float) ((double) num3 * (double) num8 - (double) num7 * (double) num4);
              if ((double) num11 <= 0.0 && (double) num4 - (double) num3 >= 0.0 && (double) num7 - (double) num8 >= 0.0)
              {
                float num12 = (float) (((double) num4 - (double) num3) / ((double) num4 - (double) num3 + ((double) num7 - (double) num8)));
                result = vertex2 + num12 * (vertex3 - vertex2);
              }
              else
              {
                float num13 = (float) (1.0 / ((double) num11 + (double) num9 + (double) num5));
                float num14 = num9 * num13;
                float num15 = num5 * num13;
                result = vertex1 + lhs1 * num14 + lhs2 * num15;
              }
            }
          }
        }
      }
    }
  }

  private void DrawTriangleSet(int[] triangles, Color color)
  {
    foreach (int triangle in triangles)
      DebugDraw.DrawTriangle(this.vertices[this.tris[triangle]], this.vertices[this.tris[triangle + 1]], this.vertices[this.tris[triangle + 2]], color, this.transform);
  }

  public class Node
  {
    public Vector3 partitionPoint;
    public Vector3 partitionNormal;
    public BSPTree.Node positiveChild;
    public BSPTree.Node negativeChild;
    public int[] triangles;
  }
}
