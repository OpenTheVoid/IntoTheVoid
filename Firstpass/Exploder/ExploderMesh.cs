// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderMesh
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

public class ExploderMesh
{
  public int[] triangles;
  public Vector3[] vertices;
  public Vector3[] normals;
  public Vector2[] uv;
  public Vector4[] tangents;
  public Color32[] colors32;
  public Vector3 centroid;
  public Vector3 min;
  public Vector3 max;

  public ExploderMesh()
  {
  }

  public ExploderMesh(Mesh unityMesh)
  {
    this.triangles = unityMesh.triangles;
    this.vertices = unityMesh.vertices;
    this.normals = unityMesh.normals;
    this.uv = unityMesh.uv;
    this.tangents = unityMesh.tangents;
    this.colors32 = unityMesh.colors32;
    ExploderMesh.CalculateCentroid(new List<Vector3>((IEnumerable<Vector3>) this.vertices), ref this.centroid, ref this.min, ref this.max);
  }

  public static void CalculateCentroid(
    List<Vector3> vertices,
    ref Vector3 ctr,
    ref Vector3 min,
    ref Vector3 max)
  {
    ctr = Vector3.zero;
    int count = vertices.Count;
    min.Set(float.MaxValue, float.MaxValue, float.MaxValue);
    max.Set(float.MinValue, float.MinValue, float.MinValue);
    for (int index = 0; index < count; ++index)
    {
      if ((double) min.x > (double) vertices[index].x)
        min.x = vertices[index].x;
      if ((double) min.y > (double) vertices[index].y)
        min.y = vertices[index].y;
      if ((double) min.z > (double) vertices[index].z)
        min.z = vertices[index].z;
      if ((double) max.x < (double) vertices[index].x)
        max.x = vertices[index].x;
      if ((double) max.y < (double) vertices[index].y)
        max.y = vertices[index].y;
      if ((double) max.z < (double) vertices[index].z)
        max.z = vertices[index].z;
      ctr += vertices[index];
    }
    ctr /= (float) count;
  }

  public Mesh ToUnityMesh()
  {
    return new Mesh()
    {
      vertices = this.vertices,
      normals = this.normals,
      uv = this.uv,
      tangents = this.tangents,
      colors32 = this.colors32,
      triangles = this.triangles
    };
  }
}
