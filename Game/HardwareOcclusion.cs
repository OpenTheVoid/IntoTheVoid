// Decompiled with JetBrains decompiler
// Type: HardwareOcclusion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
public class HardwareOcclusion : MonoBehaviour
{
  public GameObject[] Targets;
  public Shader HardwareOcclusionShader;
  public ComputeShader IntersectionShader;
  public bool Intersection = true;
  public bool Dynamic;
  public uint Delay = 1;
  public bool Debug;
  private Material _Material;
  private ComputeBuffer _Reader;
  private ComputeBuffer _Writer;
  private Vector4[] _Elements;
  private Vector4[] _Cache;
  private List<List<MeshRenderer>> _MeshRenderers;
  private List<Vector4> _Vertices;
  private ComputeBuffer _AABB;
  private ComputeBuffer _Intersection;
  private HardwareOcclusion.Cuboid[] _Cuboids;
  private int[] _Reset;
  private int _CellIndex = -1;
  private Coroutine _Coroutine;

  private Vector3 GetCenterFromCubeVertices(Vector4[] verts)
  {
    Vector3 zero = Vector3.zero;
    int length = verts.Length;
    for (int index = 0; index < length; ++index)
      zero += new Vector3(verts[index].x, verts[index].y, verts[index].z);
    return zero / (float) length;
  }

  private Vector3 GetScaleFromCubeVertices(Vector4[] verts)
  {
    Vector3 lhs1 = Vector3.positiveInfinity;
    Vector3 lhs2 = Vector3.negativeInfinity;
    for (int index = 0; index < verts.Length; ++index)
    {
      Vector3 rhs = new Vector3(verts[index].x, verts[index].y, verts[index].z);
      lhs1 = Vector3.Min(lhs1, rhs);
      lhs2 = Vector3.Max(lhs2, rhs);
    }
    return (lhs2 - lhs1) * 0.5f;
  }

  private Vector4[] GenerateCell(GameObject parent, int index)
  {
    BoxCollider boxCollider = parent.AddComponent<BoxCollider>();
    Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
    bool flag = false;
    MeshRenderer[] componentsInChildren = parent.GetComponentsInChildren<MeshRenderer>();
    for (int index1 = 0; index1 < componentsInChildren.Length; ++index1)
    {
      if (flag)
      {
        bounds.Encapsulate(componentsInChildren[index1].bounds);
      }
      else
      {
        bounds = componentsInChildren[index1].bounds;
        flag = true;
      }
    }
    if (flag)
    {
      boxCollider.center = bounds.center - parent.transform.position;
      boxCollider.size = bounds.size;
    }
    else
    {
      boxCollider.size = boxCollider.center = Vector3.zero;
      boxCollider.size = Vector3.zero;
    }
    boxCollider.size = Vector3.Scale(boxCollider.size, new Vector3(1.01f, 1.01f, 1.01f));
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
    primitive.transform.position = parent.transform.position + boxCollider.center;
    primitive.transform.localScale = boxCollider.size;
    Mesh sharedMesh = primitive.GetComponent<MeshFilter>().sharedMesh;
    Vector4[] cell = new Vector4[sharedMesh.triangles.Length];
    for (int index2 = 0; index2 < cell.Length; ++index2)
    {
      Vector3 vector3 = primitive.transform.TransformPoint(sharedMesh.vertices[sharedMesh.triangles[index2]]);
      cell[index2] = new Vector4(vector3.x, vector3.y, vector3.z, (float) index);
    }
    UnityEngine.Object.Destroy((UnityEngine.Object) boxCollider);
    UnityEngine.Object.Destroy((UnityEngine.Object) primitive);
    return cell;
  }

  private void GenerateMap()
  {
    this._Vertices.Clear();
    this._Vertices.TrimExcess();
    for (int index = 0; index < this.Targets.Length; ++index)
    {
      Vector4[] cell = this.GenerateCell(this.Targets[index], index);
      this._Cuboids[index].Center = this.GetCenterFromCubeVertices(cell);
      this._Cuboids[index].Scale = this.GetScaleFromCubeVertices(cell);
      this._Vertices.AddRange((IEnumerable<Vector4>) cell);
    }
    this._Reader.SetData((Array) this._Vertices.ToArray());
  }

  private bool ArrayState(Vector4[] a, Vector4[] b)
  {
    for (int index = 0; index < a.Length; ++index)
    {
      if ((double) Vector4.Dot(a[index], a[index]) > 0.0 != (double) Vector4.Dot(b[index], b[index]) > 0.0)
        return false;
    }
    return true;
  }

  private void ArrayCopy(Vector4[] source, Vector4[] destination)
  {
    for (int index = 0; index < source.Length; ++index)
      destination[index] = source[index];
  }

  private void Init()
  {
    if ((UnityEngine.Object) this._Material == (UnityEngine.Object) null)
      this._Material = new Material(this.HardwareOcclusionShader);
    this._MeshRenderers = new List<List<MeshRenderer>>();
    this._Writer = new ComputeBuffer(this.Targets.Length, 16 /*0x10*/, ComputeBufferType.Default);
    this._Elements = new Vector4[this.Targets.Length];
    this._Cache = new Vector4[this.Targets.Length];
    this._Cuboids = new HardwareOcclusion.Cuboid[this.Targets.Length];
    if (this._Cache.Length != 0)
      this._Cache[0] = Vector4.one;
    this._Vertices = new List<Vector4>();
    Graphics.ClearRandomWriteTargets();
    Graphics.SetRandomWriteTarget(1, this._Writer, false);
    for (int index = 0; index < this.Targets.Length; ++index)
    {
      this._MeshRenderers.Add(((IEnumerable<MeshRenderer>) this.Targets[index].GetComponentsInChildren<MeshRenderer>()).ToList<MeshRenderer>());
      Vector4[] cell = this.GenerateCell(this.Targets[index], index);
      this._Cuboids[index].Center = this.GetCenterFromCubeVertices(cell);
      this._Cuboids[index].Scale = this.GetScaleFromCubeVertices(cell);
      this._Vertices.AddRange((IEnumerable<Vector4>) cell);
    }
    this._Reader = new ComputeBuffer(this._Vertices.Count, 16 /*0x10*/, ComputeBufferType.Default);
    this._Reader.SetData((Array) this._Vertices.ToArray());
    this._Material.SetBuffer("_Reader", this._Reader);
    this._Material.SetBuffer("_Writer", this._Writer);
    this._Material.SetInt("_Debug", Convert.ToInt32(this.Debug));
    this._AABB = new ComputeBuffer(this._Cuboids.Length, 24, ComputeBufferType.Default);
    this._Intersection = new ComputeBuffer(1, 4, ComputeBufferType.Default);
    this.IntersectionShader.SetBuffer(0, "_AABB", this._AABB);
    this.IntersectionShader.SetBuffer(0, "_Intersection", this._Intersection);
    this._AABB.SetData((Array) this._Cuboids);
    this._Reset = new int[1]{ -1 };
    this._Coroutine = this.Intersection ? this.StartCoroutine(this.UpdateAsync()) : (Coroutine) null;
  }

  public void InitOcclusion(GameObject root)
  {
    this.Targets = new GameObject[this.Targets.Length + 1];
    this.Targets[this.Targets.Length - 1] = root;
    this.Init();
  }

  public void InitOcclusion(GameObject[] root)
  {
    this.Targets = root;
    this.Init();
  }

  private void OnEnable()
  {
    if (this.Targets.Length == 0)
      return;
    this.Init();
  }

  private void Update()
  {
    if (this.Targets.Length == 0)
      return;
    if (this.Dynamic)
      this.GenerateMap();
    if ((long) Time.frameCount % (long) this.Delay != 0L)
      return;
    this._Writer.GetData((Array) this._Elements);
    if (!this.ArrayState(this._Elements, this._Cache))
    {
      for (int index1 = 0; index1 < this._MeshRenderers.Count; ++index1)
      {
        for (int index2 = 0; index2 < this._MeshRenderers[index1].Count; ++index2)
        {
          if (index1 == this._CellIndex)
            this._MeshRenderers[index1][index2].enabled = true;
          else
            this._MeshRenderers[index1][index2].enabled = (double) Vector4.Dot(this._Elements[index1], this._Elements[index1]) > 0.0;
        }
      }
      this.ArrayCopy(this._Elements, this._Cache);
    }
    Array.Clear((Array) this._Elements, 0, this._Elements.Length);
    this._Writer.SetData((Array) this._Elements);
  }

  private IEnumerator UpdateAsync()
  {
    while (true)
    {
      Vector3 position = Camera.main.transform.position;
      this.IntersectionShader.SetVector("_Point", new Vector4(position.x, position.y, position.z, 0.0f));
      this._Intersection.SetData((Array) this._Reset);
      this.IntersectionShader.Dispatch(0, (int) Mathf.Ceil((float) this._Cuboids.Length / 8f), 1, 1);
      AsyncGPUReadbackRequest request = AsyncGPUReadback.Request(this._Intersection);
      yield return (object) new WaitUntil((Func<bool>) (() => request.done));
      this._CellIndex = request.GetData<int>()[0];
    }
  }

  private void OnRenderObject()
  {
    if (this._Vertices == null)
      return;
    this._Material.SetPass(0);
    Graphics.DrawProceduralNow(MeshTopology.Triangles, this._Vertices.Count);
  }

  private void OnDisable()
  {
    if (this.Targets.Length == 0)
      return;
    if (this._Coroutine != null)
      this.StopCoroutine(this._Coroutine);
    this._Reader.Release();
    this._Writer.Release();
    this._AABB.Release();
    this._Intersection.Release();
    for (int index1 = 0; index1 < this._MeshRenderers.Count; ++index1)
    {
      for (int index2 = 0; index2 < this._MeshRenderers[index1].Count; ++index2)
        this._MeshRenderers[index1][index2].enabled = true;
    }
  }

  private struct Cuboid
  {
    public Vector3 Center;
    public Vector3 Scale;
  }
}
