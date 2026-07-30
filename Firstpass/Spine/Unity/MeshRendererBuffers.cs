// Decompiled with JetBrains decompiler
// Type: Spine.Unity.MeshRendererBuffers
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class MeshRendererBuffers : IDisposable
{
  private DoubleBuffered<MeshRendererBuffers.SmartMesh> doubleBufferedMesh;
  internal readonly ExposedList<Material> submeshMaterials = new ExposedList<Material>();
  internal Material[] sharedMaterials = new Material[0];

  public void Initialize()
  {
    if (this.doubleBufferedMesh != null)
    {
      this.doubleBufferedMesh.GetNext().Clear();
      this.doubleBufferedMesh.GetNext().Clear();
      this.submeshMaterials.Clear();
    }
    else
      this.doubleBufferedMesh = new DoubleBuffered<MeshRendererBuffers.SmartMesh>();
  }

  public Material[] GetUpdatedSharedMaterialsArray()
  {
    if (this.submeshMaterials.Count == this.sharedMaterials.Length)
      this.submeshMaterials.CopyTo(this.sharedMaterials);
    else
      this.sharedMaterials = this.submeshMaterials.ToArray();
    return this.sharedMaterials;
  }

  public bool MaterialsChangedInLastUpdate()
  {
    int count = this.submeshMaterials.Count;
    Material[] sharedMaterials = this.sharedMaterials;
    if (count != sharedMaterials.Length)
      return true;
    Material[] items = this.submeshMaterials.Items;
    for (int index = 0; index < count; ++index)
    {
      if (items[index] != sharedMaterials[index])
        return true;
    }
    return false;
  }

  public void UpdateSharedMaterials(ExposedList<SubmeshInstruction> instructions)
  {
    int count = instructions.Count;
    if (count > this.submeshMaterials.Items.Length)
      Array.Resize<Material>(ref this.submeshMaterials.Items, count);
    this.submeshMaterials.Count = count;
    Material[] items1 = this.submeshMaterials.Items;
    SubmeshInstruction[] items2 = instructions.Items;
    for (int index = 0; index < count; ++index)
      items1[index] = items2[index].material;
  }

  public MeshRendererBuffers.SmartMesh GetNextMesh() => this.doubleBufferedMesh.GetNext();

  public void Clear()
  {
    this.sharedMaterials = new Material[0];
    this.submeshMaterials.Clear();
  }

  public void Dispose()
  {
    if (this.doubleBufferedMesh == null)
      return;
    this.doubleBufferedMesh.GetNext().Dispose();
    this.doubleBufferedMesh.GetNext().Dispose();
    this.doubleBufferedMesh = (DoubleBuffered<MeshRendererBuffers.SmartMesh>) null;
  }

  public class SmartMesh : IDisposable
  {
    public Mesh mesh = SpineMesh.NewSkeletonMesh();
    public SkeletonRendererInstruction instructionUsed = new SkeletonRendererInstruction();

    public void Clear()
    {
      this.mesh.Clear();
      this.instructionUsed.Clear();
    }

    public void Dispose()
    {
      if ((UnityEngine.Object) this.mesh != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) this.mesh);
      this.mesh = (Mesh) null;
    }
  }
}
