// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.AimBoxing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class AimBoxing : MonoBehaviour
{
  public AimIK aimIK;
  public Transform pin;

  private void LateUpdate()
  {
    this.aimIK.solver.transform.LookAt(this.pin.position);
    this.aimIK.solver.IKPosition = this.transform.position;
  }
}
