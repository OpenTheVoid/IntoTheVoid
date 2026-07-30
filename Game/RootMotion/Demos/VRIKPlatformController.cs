// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.VRIKPlatformController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class VRIKPlatformController : MonoBehaviour
{
  public VRIK ik;
  public Transform trackingSpace;
  public Transform platform;
  public bool moveToPlatform = true;
  private Transform lastPlatform;
  private Vector3 lastPosition;
  private Quaternion lastRotation = Quaternion.identity;

  private void LateUpdate()
  {
    if ((Object) this.platform != (Object) this.lastPlatform)
    {
      if ((Object) this.platform != (Object) null)
      {
        if (this.moveToPlatform)
        {
          this.lastPosition = this.ik.transform.position;
          this.lastRotation = this.ik.transform.rotation;
          this.ik.transform.position = this.platform.position;
          this.ik.transform.rotation = this.platform.rotation;
          this.trackingSpace.position = this.platform.position;
          this.trackingSpace.rotation = this.platform.rotation;
          this.ik.solver.AddPlatformMotion(this.platform.position - this.lastPosition, this.platform.rotation * Quaternion.Inverse(this.lastRotation), this.platform.position);
        }
        this.lastPosition = this.platform.position;
        this.lastRotation = this.platform.rotation;
      }
      this.ik.transform.parent = this.platform;
      this.trackingSpace.parent = this.platform;
      this.lastPlatform = this.platform;
    }
    if (!((Object) this.platform != (Object) null))
      return;
    this.ik.solver.AddPlatformMotion(this.platform.position - this.lastPosition, this.platform.rotation * Quaternion.Inverse(this.lastRotation), this.platform.position);
    this.lastRotation = this.platform.rotation;
    this.lastPosition = this.platform.position;
  }
}
