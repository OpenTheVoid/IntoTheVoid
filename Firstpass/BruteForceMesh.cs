// Decompiled with JetBrains decompiler
// Type: BruteForceMesh
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshCollider))]
public class BruteForceMesh : MonoBehaviour
{
  private int triangleCount;
  private Vector3[] vertices;
  private int[] tris;
  private Vector3[] triangleNormals;
  private Mesh mesh;

  private void Awake()
  {
    this.mesh = this.GetComponent<MeshCollider>().sharedMesh;
    this.tris = this.mesh.triangles;
    this.vertices = this.mesh.vertices;
    this.triangleCount = this.mesh.triangles.Length / 3;
    this.triangleNormals = new Vector3[this.triangleCount];
    for (int index = 0; index < this.tris.Length; index += 3)
    {
      Vector3 normalized = Vector3.Cross((this.vertices[this.tris[index + 1]] - this.vertices[this.tris[index]]).normalized, (this.vertices[this.tris[index + 2]] - this.vertices[this.tris[index]]).normalized).normalized;
      this.triangleNormals[index / 3] = normalized;
    }
  }

  public Vector3 ClosestPointOn(Vector3 to)
  {
    to = this.transform.InverseTransformPoint(to);
    return this.transform.TransformPoint(this.ClosestPointOnTriangle(this.tris, to));
  }

  private Vector3 ClosestPointOnTriangle(int[] triangles, Vector3 to)
  {
    float num = float.MaxValue;
    Vector3 vector3 = Vector3.zero;
    for (int index1 = 0; index1 < triangles.Length; index1 += 3)
    {
      int index2 = index1;
      Vector3 vertex1 = this.vertices[this.tris[index2]];
      Vector3 vertex2 = this.vertices[this.tris[index2 + 1]];
      Vector3 vertex3 = this.vertices[this.tris[index2 + 2]];
      Vector3 result;
      this.ClosestPointOnTriangleToPoint(ref vertex1, ref vertex2, ref vertex3, ref to, out result);
      float sqrMagnitude = (to - result).sqrMagnitude;
      if ((double) sqrMagnitude <= (double) num)
      {
        num = sqrMagnitude;
        vector3 = result;
      }
    }
    return vector3;
  }

  private void ClosestPointOnTriangleToPoint(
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
}
