// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.OptimizersReference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Hidden/Optimizers Reference")]
public class OptimizersReference : MonoBehaviour
{
  public Optimizer_Base Parent;
  [Tooltip("If Occlusion Culling Rays should stop on this collider, should be untoggled on lights / particle systems cause you can see them throught (transparent). Also untoggle it on models with transparent materials!")]
  public bool IsObstacle = true;
}
