// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.VRIKPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class VRIKPlatform : MonoBehaviour
{
  public VRIK ik;
  private Vector3 lastPosition;
  private Quaternion lastRotation = Quaternion.identity;

  private void OnEnable()
  {
    this.lastPosition = this.transform.position;
    this.lastRotation = this.transform.rotation;
  }

  private void LateUpdate()
  {
    this.ik.solver.AddPlatformMotion(this.transform.position - this.lastPosition, this.transform.rotation * Quaternion.Inverse(this.lastRotation), this.transform.position);
    this.lastRotation = this.transform.rotation;
    this.lastPosition = this.transform.position;
  }
}
