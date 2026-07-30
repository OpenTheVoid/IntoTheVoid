// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.UserControlAI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class UserControlAI : UserControlThirdPerson
{
  public Transform moveTarget;
  public float stoppingDistance = 0.5f;
  public float stoppingThreshold = 1.5f;
  public Navigator navigator;

  protected override void Start()
  {
    base.Start();
    this.navigator.Initiate(this.transform);
  }

  protected override void Update()
  {
    float num1 = this.walkByDefault ? 0.5f : 1f;
    if (this.navigator.activeTargetSeeking)
    {
      this.navigator.Update(this.moveTarget.position);
      this.state.move = this.navigator.normalizedDeltaPosition * num1;
    }
    else
    {
      Vector3 tangent = this.moveTarget.position - this.transform.position;
      float magnitude = tangent.magnitude;
      Vector3 up = this.transform.up;
      Vector3.OrthoNormalize(ref up, ref tangent);
      float num2 = this.state.move != Vector3.zero ? this.stoppingDistance : this.stoppingDistance * this.stoppingThreshold;
      this.state.move = (double) magnitude > (double) num2 ? tangent * num1 : Vector3.zero;
      this.state.lookPos = this.moveTarget.position;
    }
  }

  private void OnDrawGizmos()
  {
    if (!this.navigator.activeTargetSeeking)
      return;
    this.navigator.Visualize();
  }
}
