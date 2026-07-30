// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.AimSwing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class AimSwing : MonoBehaviour
{
  public AimIK ik;
  [Tooltip("The direction of the animated weapon swing in character space. Tweak this value to adjust the aiming.")]
  public Vector3 animatedSwingDirection = Vector3.forward;

  private void LateUpdate()
  {
    if (!((Object) this.ik != (Object) null) || this.ik.solver == null || !((Object) this.ik.solver.transform != (Object) null))
      return;
    this.ik.solver.axis = this.ik.solver.transform.InverseTransformVector(this.ik.transform.rotation * this.animatedSwingDirection);
  }
}
