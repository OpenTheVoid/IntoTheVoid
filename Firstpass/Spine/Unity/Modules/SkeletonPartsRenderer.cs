// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonPartsRenderer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

[RequireComponent(typeof (MeshRenderer), typeof (MeshFilter))]
public class SkeletonPartsRenderer : MonoBehaviour
{
  private MeshGenerator meshGenerator;
  private MeshRenderer meshRenderer;
  private MeshFilter meshFilter;
  private MeshRendererBuffers buffers;
  private SkeletonRendererInstruction currentInstructions = new SkeletonRendererInstruction();

  public MeshGenerator MeshGenerator
  {
    get
    {
      this.LazyIntialize();
      return this.meshGenerator;
    }
  }

  public MeshRenderer MeshRenderer
  {
    get
    {
      this.LazyIntialize();
      return this.meshRenderer;
    }
  }

  public MeshFilter MeshFilter
  {
    get
    {
      this.LazyIntialize();
      return this.meshFilter;
    }
  }

  private void LazyIntialize()
  {
    if (this.buffers != null)
      return;
    this.buffers = new MeshRendererBuffers();
    this.buffers.Initialize();
    if (this.meshGenerator != null)
      return;
    this.meshGenerator = new MeshGenerator();
    this.meshFilter = this.GetComponent<MeshFilter>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.currentInstructions.Clear();
  }

  public void ClearMesh()
  {
    this.LazyIntialize();
    this.meshFilter.sharedMesh = (Mesh) null;
  }

  public void RenderParts(
    ExposedList<SubmeshInstruction> instructions,
    int startSubmesh,
    int endSubmesh)
  {
    this.LazyIntialize();
    MeshRendererBuffers.SmartMesh nextMesh = this.buffers.GetNextMesh();
    this.currentInstructions.SetWithSubset(instructions, startSubmesh, endSubmesh);
    bool updateTriangles = SkeletonRendererInstruction.GeometryNotEqual(this.currentInstructions, nextMesh.instructionUsed);
    SubmeshInstruction[] items = this.currentInstructions.submeshInstructions.Items;
    this.meshGenerator.Begin();
    if (this.currentInstructions.hasActiveClipping)
    {
      for (int index = 0; index < this.currentInstructions.submeshInstructions.Count; ++index)
        this.meshGenerator.AddSubmesh(items[index], updateTriangles);
    }
    else
      this.meshGenerator.BuildMeshWithArrays(this.currentInstructions, updateTriangles);
    this.buffers.UpdateSharedMaterials(this.currentInstructions.submeshInstructions);
    Mesh mesh = nextMesh.mesh;
    if (this.meshGenerator.VertexCount <= 0)
    {
      mesh.Clear();
    }
    else
    {
      this.meshGenerator.FillVertexData(mesh);
      if (updateTriangles)
      {
        this.meshGenerator.FillTriangles(mesh);
        this.meshRenderer.sharedMaterials = this.buffers.GetUpdatedSharedMaterialsArray();
      }
      else if (this.buffers.MaterialsChangedInLastUpdate())
        this.meshRenderer.sharedMaterials = this.buffers.GetUpdatedSharedMaterialsArray();
      this.meshGenerator.FillLateVertexData(mesh);
    }
    this.meshFilter.sharedMesh = mesh;
    nextMesh.instructionUsed.Set(this.currentInstructions);
  }

  public void SetPropertyBlock(MaterialPropertyBlock block)
  {
    this.LazyIntialize();
    this.meshRenderer.SetPropertyBlock(block);
  }

  public static SkeletonPartsRenderer NewPartsRendererGameObject(
    Transform parent,
    string name,
    int sortingOrder = 0)
  {
    GameObject gameObject = new GameObject(name, new System.Type[2]
    {
      typeof (MeshFilter),
      typeof (MeshRenderer)
    });
    gameObject.transform.SetParent(parent, false);
    SkeletonPartsRenderer skeletonPartsRenderer = gameObject.AddComponent<SkeletonPartsRenderer>();
    skeletonPartsRenderer.MeshRenderer.sortingOrder = sortingOrder;
    return skeletonPartsRenderer;
  }
}
