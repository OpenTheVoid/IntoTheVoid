// Decompiled with JetBrains decompiler
// Type: Exploder.CutterST
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class CutterST : ExploderTask
{
  protected readonly HashSet<MeshObject> newFragments;
  protected readonly HashSet<MeshObject> meshToRemove;
  protected readonly MeshCutter cutter;
  protected readonly CuttingPlane cuttingPlane;
  private int cutAttempt;

  public CutterST(Core Core)
    : base(Core)
  {
    this.cutter = new MeshCutter();
    this.cutter.Init(512 /*0x0200*/, 512 /*0x0200*/);
    this.newFragments = new HashSet<MeshObject>();
    this.meshToRemove = new HashSet<MeshObject>();
    this.cuttingPlane = new CuttingPlane(Core);
  }

  public override TaskType Type => TaskType.ProcessCutter;

  public override void Init()
  {
    base.Init();
    this.newFragments.Clear();
    this.meshToRemove.Clear();
    this.cutAttempt = 0;
  }

  public override bool Run(float frameBudget)
  {
    if (!this.Cut(frameBudget))
      return false;
    this.Watch.Stop();
    return true;
  }

  protected virtual bool Cut(float frameBudget)
  {
    bool flag1 = true;
    int num = 0;
    bool flag2 = false;
    this.cutAttempt = 0;
    while (flag1)
    {
      ++num;
      if (num > this.core.parameters.TargetFragments)
        return true;
      this.newFragments.Clear();
      this.meshToRemove.Clear();
      flag1 = false;
      foreach (MeshObject mesh in this.core.meshSet)
      {
        this.core.targetFragments.ContainsKey(mesh.id);
        if (this.core.targetFragments[mesh.id] > 1)
        {
          List<ExploderMesh> exploderMeshList = this.CutSingleMesh(mesh);
          flag1 = true;
          if (exploderMeshList != null)
          {
            foreach (ExploderMesh exploderMesh in exploderMeshList)
              this.newFragments.Add(new MeshObject()
              {
                mesh = exploderMesh,
                material = mesh.material,
                transform = mesh.transform,
                id = mesh.id,
                original = mesh.original,
                skinnedOriginal = mesh.skinnedOriginal,
                bakeObject = mesh.bakeObject,
                parent = mesh.transform.parent,
                position = mesh.transform.position,
                rotation = mesh.transform.rotation,
                localScale = mesh.transform.localScale,
                option = mesh.option
              });
            this.meshToRemove.Add(mesh);
            --this.core.targetFragments[mesh.id];
            if ((double) this.Watch.ElapsedMilliseconds > (double) frameBudget && num > 2)
            {
              flag2 = true;
              break;
            }
          }
        }
      }
      this.core.meshSet.ExceptWith((IEnumerable<MeshObject>) this.meshToRemove);
      this.core.meshSet.UnionWith((IEnumerable<MeshObject>) this.newFragments);
      if (flag2)
        break;
    }
    return !flag2;
  }

  protected List<ExploderMesh> CutSingleMesh(MeshObject mesh)
  {
    Plane plane = this.cuttingPlane.GetPlane(mesh.mesh, this.cutAttempt);
    bool flag = true;
    Color crossSectionVertexColor = Color.white;
    Vector4 crossUV = new Vector4(0.0f, 0.0f, 1f, 1f);
    if ((bool) (Object) mesh.option)
    {
      flag = !mesh.option.Plane2D;
      crossSectionVertexColor = mesh.option.CrossSectionVertexColor;
      crossUV = mesh.option.CrossSectionUV;
      this.core.splitMeshIslands |= mesh.option.SplitMeshIslands;
    }
    if (this.core.parameters.Use2DCollision)
      flag = false;
    bool triangulateHoles = flag & !this.core.parameters.DisableTriangulation;
    List<ExploderMesh> meshes = (List<ExploderMesh>) null;
    double num = (double) this.cutter.Cut(mesh.mesh, mesh.transform, plane, triangulateHoles, this.core.parameters.DisableTriangulation, ref meshes, crossSectionVertexColor, crossUV);
    if (meshes == null)
      ++this.cutAttempt;
    return meshes;
  }
}
