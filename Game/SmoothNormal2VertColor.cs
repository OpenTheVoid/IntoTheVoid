// Decompiled with JetBrains decompiler
// Type: SmoothNormal2VertColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SmoothNormal2VertColor : MonoBehaviour
{
  private static Vector3[] GenerateSmoothNormals(Mesh srcMesh)
  {
    Vector3[] vertices = srcMesh.vertices;
    Vector3[] normals = srcMesh.normals;
    Vector3[] smoothedNormals = normals;
    Dictionary<Vector3, Vector3> dictionary = new Dictionary<Vector3, Vector3>();
    for (int index = 0; index < vertices.Length; ++index)
    {
      if (!dictionary.ContainsKey(vertices[index]))
        dictionary.Add(vertices[index], normals[index]);
      else
        dictionary[vertices[index]] = (dictionary[vertices[index]] + normals[index]).normalized;
    }
    for (int index = 0; index < smoothedNormals.Length; ++index)
      smoothedNormals[index] = dictionary[vertices[index]];
    return SmoothNormal2VertColor.GetTangentSpaceNormal(smoothedNormals, srcMesh);
  }

  private static Vector3[] GetTangentSpaceNormal(Vector3[] smoothedNormals, Mesh srcMesh)
  {
    Vector3[] normals = srcMesh.normals;
    Vector4[] tangents = srcMesh.tangents;
    Vector3[] tangentSpaceNormal = new Vector3[smoothedNormals.Length];
    for (int index = 0; index < tangentSpaceNormal.Length; ++index)
    {
      Vector3 vector3_1 = normals[index];
      Vector4 vector4 = tangents[index];
      Vector3 vector3_2 = new Vector3(vector4.x, vector4.y, vector4.z);
      Vector3 column1 = Vector3.Cross(vector3_1, vector3_2) * vector4.w;
      column1 = column1.normalized;
      Matrix4x4 matrix4x4 = new Matrix4x4((Vector4) vector3_2, (Vector4) column1, (Vector4) vector3_1, Vector4.zero);
      matrix4x4 = matrix4x4.transpose;
      Vector3 normalized = matrix4x4.MultiplyVector(smoothedNormals[index]).normalized;
      tangentSpaceNormal[index] = normalized;
    }
    return tangentSpaceNormal;
  }

  private static Color[] ConvertV3ToColor(Vector3[] v_Array)
  {
    Color[] color1 = new Color[v_Array.Length];
    for (int index = 0; index < color1.Length; ++index)
    {
      Color color2 = new Color();
      Vector3 v = v_Array[index];
      color2.r = v.x;
      color2.g = v.y;
      color2.b = v.z;
      color2.a = 1f;
      color1[index] = color2;
    }
    return color1;
  }

  private void Awake()
  {
    SkinnedMeshRenderer[] componentsInChildren = this.GetComponentsInChildren<SkinnedMeshRenderer>();
    this.GetComponentsInChildren<MeshFilter>();
    foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
      skinnedMeshRenderer.sharedMesh.colors = SmoothNormal2VertColor.ConvertV3ToColor(SmoothNormal2VertColor.GenerateSmoothNormals(skinnedMeshRenderer.sharedMesh));
  }
}
