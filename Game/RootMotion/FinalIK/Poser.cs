// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.Poser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public abstract class Poser : SolverManager
{
  public Transform poseRoot;
  [Range(0.0f, 1f)]
  public float weight = 1f;
  [Range(0.0f, 1f)]
  public float localRotationWeight = 1f;
  [Range(0.0f, 1f)]
  public float localPositionWeight;
  private bool initiated;

  public abstract void AutoMapping();

  public void UpdateManual() => this.UpdatePoser();

  protected abstract void InitiatePoser();

  protected abstract void UpdatePoser();

  protected abstract void FixPoserTransforms();

  protected override void UpdateSolver()
  {
    if (!this.initiated)
      this.InitiateSolver();
    if (!this.initiated)
      return;
    this.UpdatePoser();
  }

  protected override void InitiateSolver()
  {
    if (this.initiated)
      return;
    this.InitiatePoser();
    this.initiated = true;
  }

  protected override void FixTransforms()
  {
    if (!this.initiated)
      return;
    this.FixPoserTransforms();
  }
}
