// Decompiled with JetBrains decompiler
// Type: Pathfinding.Examples.LocalSpaceRichAI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding.Util;
using UnityEngine;

#nullable disable
namespace Pathfinding.Examples;

[HelpURL("https://arongranberg.com/astar/documentation/stable/localspacerichai.html")]
public class LocalSpaceRichAI : RichAI
{
  public LocalSpaceGraph graph;

  protected override Vector3 ClampPositionToGraph(Vector3 newPosition)
  {
    this.RefreshTransform();
    NNInfo nnInfo = (Object) AstarPath.active != (Object) null ? AstarPath.active.GetNearest(this.graph.transformation.InverseTransform(newPosition)) : new NNInfo();
    float num;
    (this.movementPlane).ToPlane(newPosition, out num);
    return (this.movementPlane).ToWorld((this.movementPlane).ToPlane(nnInfo.node != null ? this.graph.transformation.Transform(nnInfo.position) : newPosition), num);
  }

  private void RefreshTransform()
  {
    this.graph.Refresh();
    this.richPath.transform = (ITransform) this.graph.transformation;
    this.movementPlane = this.graph.transformation.ToSimpleMovementPlane();
  }

  protected override void Start()
  {
    this.RefreshTransform();
    base.Start();
  }

  protected virtual void CalculatePathRequestEndpoints(out Vector3 start, out Vector3 end)
  {
    this.RefreshTransform();
    base.CalculatePathRequestEndpoints(out start, out end);
    start = this.graph.transformation.InverseTransform(start);
    end = this.graph.transformation.InverseTransform(end);
  }

  protected override void OnUpdate(float dt)
  {
    this.RefreshTransform();
    base.OnUpdate(dt);
  }
}
