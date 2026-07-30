// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_ObstacleBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_ObstacleBounds
{
  public Bounds Bounds;
  public Vector3 Normal;
  public Vector3 CastDirection;

  public Optimizers_ObstacleBounds(RaycastHit hit, Vector3 castDirection)
  {
    this.Bounds = hit.collider.bounds;
    this.Normal = hit.normal;
    this.CastDirection = castDirection;
  }
}
