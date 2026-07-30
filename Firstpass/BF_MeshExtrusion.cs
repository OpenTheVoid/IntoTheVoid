// Decompiled with JetBrains decompiler
// Type: BF_MeshExtrusion
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class BF_MeshExtrusion : MonoBehaviour
{
  public Mesh originalMesh;
  private MeshFilter meshFilter;
  public float offsetValue = 1f;
  private float offsetValueMem = 1f;
  public int numberOfStacks = 1;
  private int numberOfStacksMem = 1;
  private int[] oldTri;
  private Vector3[] oldVert;
  private Vector3[] oldNorm;
  private Vector2[] oldUV;
  private List<int> triangles = new List<int>();
  private List<Vector3> vertexs = new List<Vector3>();
  private List<Vector2> uvs = new List<Vector2>();
  private List<Color> cols = new List<Color>();

  private void Awake()
  {
    this.CheckValues();
    this.BuildGeometry();
  }

  private void OnEnable() => this.CheckValues();

  private void Update()
  {
    if ((double) this.offsetValueMem == (double) this.offsetValue && this.numberOfStacks == this.numberOfStacksMem)
      return;
    this.ClearGeometry();
    this.BuildGeometry();
    this.offsetValueMem = this.offsetValue;
    this.numberOfStacksMem = this.numberOfStacks;
  }

  private void CheckValues()
  {
    this.offsetValueMem = this.offsetValue;
    this.numberOfStacksMem = this.numberOfStacks;
    this.meshFilter = this.gameObject.GetComponent<MeshFilter>();
    this.oldTri = this.originalMesh.triangles;
    this.oldVert = this.originalMesh.vertices;
    this.oldNorm = this.originalMesh.normals;
    this.oldUV = this.originalMesh.uv;
  }

  private void ClearGeometry()
  {
    this.triangles.Clear();
    this.triangles.TrimExcess();
    this.vertexs.Clear();
    this.vertexs.TrimExcess();
    this.uvs.Clear();
    this.uvs.TrimExcess();
    this.cols.Clear();
    this.cols.TrimExcess();
  }

  private void BuildGeometry()
  {
    if ((Object) this.meshFilter == (Object) null)
      this.meshFilter = this.gameObject.GetComponent<MeshFilter>();
    Mesh mesh = new Mesh();
    this.meshFilter.mesh = mesh;
    int num1 = Mathf.Min(this.numberOfStacks, 100);
    for (int index1 = 0; index1 < num1; ++index1)
    {
      int num2 = index1 * this.oldVert.Length;
      int index2 = 0;
      foreach (Vector3 vector3 in this.oldVert)
      {
        this.vertexs.Add(vector3 + this.oldNorm[index2] * this.offsetValue * 0.01f * (float) index1);
        this.uvs.Add(this.oldUV[index2]);
        this.cols.Add(new Color((float) (1.0 * ((double) index1 / (double) (num1 - 1))), (float) (1.0 * ((double) index1 / (double) (num1 - 1))), (float) (1.0 * ((double) index1 / (double) (num1 - 1)))));
        ++index2;
      }
      int index3 = 0;
      foreach (int num3 in this.oldTri)
      {
        this.triangles.Add(this.oldTri[index3] + num2);
        ++index3;
      }
    }
    mesh.vertices = this.vertexs.ToArray();
    mesh.triangles = this.triangles.ToArray();
    mesh.uv = this.uvs.ToArray();
    mesh.colors = this.cols.ToArray();
    mesh.RecalculateNormals();
    mesh.RecalculateBounds();
    mesh.Optimize();
  }
}
