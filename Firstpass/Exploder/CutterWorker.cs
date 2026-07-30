// Decompiled with JetBrains decompiler
// Type: Exploder.CutterWorker
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class CutterWorker
{
  private readonly HashSet<MeshObject> newFragments;
  private readonly HashSet<MeshObject> meshToRemove;
  private readonly HashSet<MeshObject> meshSet;
  private readonly MeshCutter cutter;
  private readonly CuttingPlane cuttingPlane;
  private readonly Core core;
  private volatile bool running;
  private int cutAttempt;
  private readonly ManualResetEvent mre = new ManualResetEvent(false);
  private Thread thread;

  public CutterWorker(Core core, CuttingPlane cuttingPlane)
  {
    this.cutter = new MeshCutter();
    this.cutter.Init(512 /*0x0200*/, 512 /*0x0200*/);
    this.newFragments = new HashSet<MeshObject>();
    this.meshToRemove = new HashSet<MeshObject>();
    this.meshSet = new HashSet<MeshObject>();
    this.cuttingPlane = cuttingPlane;
    this.core = core;
    this.thread = new Thread(new ThreadStart(this.ThreadRun));
    this.thread.IsBackground = true;
    this.thread.Start();
  }

  public void Init()
  {
    this.meshSet.Clear();
    this.running = false;
    this.cutAttempt = 0;
  }

  public void AddMesh(MeshObject meshObject) => this.meshSet.Add(meshObject);

  public void Run()
  {
    this.running = true;
    Thread.MemoryBarrier();
    this.mre.Set();
  }

  private void ThreadRun()
  {
    this.mre.WaitOne();
    try
    {
      this.Cut();
    }
    finally
    {
      this.running = false;
      Thread.MemoryBarrier();
      this.mre.Reset();
      this.thread = new Thread(new ThreadStart(this.ThreadRun));
      this.thread.IsBackground = true;
      this.thread.Start();
    }
  }

  public bool IsFinished() => !this.running;

  public HashSet<MeshObject> GetResults() => this.meshSet;

  public void Terminate() => this.mre.Close();

  private void Cut()
  {
    bool flag = true;
    int num1 = 0;
    this.cutAttempt = 0;
    while (flag)
    {
      ++num1;
      if (num1 > this.core.parameters.TargetFragments)
        break;
      this.newFragments.Clear();
      this.meshToRemove.Clear();
      flag = false;
      foreach (MeshObject mesh in this.meshSet)
      {
        if (this.core.targetFragments[mesh.id] > 1)
        {
          Plane plane = this.cuttingPlane.GetPlane(mesh.mesh, this.cutAttempt);
          bool triangulateHoles = true;
          Color crossSectionVertexColor = Color.white;
          Vector4 crossUV = new Vector4(0.0f, 0.0f, 1f, 1f);
          if ((bool) (Object) mesh.option)
          {
            triangulateHoles = !mesh.option.Plane2D;
            crossSectionVertexColor = mesh.option.CrossSectionVertexColor;
            crossUV = mesh.option.CrossSectionUV;
            this.core.splitMeshIslands |= mesh.option.SplitMeshIslands;
          }
          if (this.core.parameters.Use2DCollision)
            triangulateHoles = false;
          List<ExploderMesh> meshes = (List<ExploderMesh>) null;
          double num2 = (double) this.cutter.Cut(mesh.mesh, mesh.transform, plane, triangulateHoles, this.core.parameters.DisableTriangulation, ref meshes, crossSectionVertexColor, crossUV);
          flag = true;
          if (meshes != null)
          {
            foreach (ExploderMesh exploderMesh in meshes)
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
          }
          else
            ++this.cutAttempt;
        }
      }
      this.meshSet.ExceptWith((IEnumerable<MeshObject>) this.meshToRemove);
      this.meshSet.UnionWith((IEnumerable<MeshObject>) this.newFragments);
    }
  }
}
