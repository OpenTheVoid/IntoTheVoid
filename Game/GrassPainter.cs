// Decompiled with JetBrains decompiler
// Type: GrassPainter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshFilter))]
[ExecuteInEditMode]
public class GrassPainter : MonoBehaviour
{
  public Mesh mesh;
  private MeshFilter filter;
  public Color AdjustedColor = Color.white;
  [Range(1f, 10000f)]
  public int grassLimit = 10000;
  private Vector3 lastPosition = Vector3.zero;
  public int toolbarInt;
  public int toolbarIntEdit;
  [SerializeField]
  private List<Vector3> positions = new List<Vector3>();
  [SerializeField]
  private List<Color> colors = new List<Color>();
  [SerializeField]
  private List<int> indicies = new List<int>();
  [SerializeField]
  private List<Vector3> normals = new List<Vector3>();
  [SerializeField]
  private List<Vector2> length = new List<Vector2>();
  public int i;
  public float sizeWidth = 1f;
  public float sizeLength = 1f;
  public float density = 1f;
  public float normalLimit = 1f;
  public float rangeR;
  public float rangeG;
  public float rangeB;
  public LayerMask hitMask = (LayerMask) 1;
  public LayerMask paintMask = (LayerMask) 1;
  public float brushSize;
  public float brushFalloffSize;
  public float Flow;
  private int flowTimer;
  private Vector3 mousePos;
  [HideInInspector]
  public Vector3 hitPosGizmo;
  private Vector3 hitPos;
  [HideInInspector]
  public Vector3 hitNormal;
  private int[] indi;

  public Mesh GenMesh()
  {
    this.mesh = new Mesh();
    this.mesh.SetVertices(this.positions);
    this.indi = this.indicies.ToArray();
    this.mesh.SetIndices(this.indi, MeshTopology.Points, 0);
    this.mesh.SetUVs(0, this.length);
    this.mesh.SetColors(this.colors);
    this.mesh.SetNormals(this.normals);
    return this.mesh;
  }
}
