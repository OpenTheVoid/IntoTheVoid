// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MechSpiderController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MechSpiderController : MonoBehaviour
{
  public MechSpider mechSpider;
  public Transform cameraTransform;
  public float speed = 6f;
  public float turnSpeed = 30f;

  public Vector3 inputVector
  {
    get => new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));
  }

  private void Update()
  {
    Vector3 forward = this.cameraTransform.forward;
    Vector3 up = this.transform.up;
    Vector3.OrthoNormalize(ref up, ref forward);
    Quaternion to = Quaternion.LookRotation(forward, this.transform.up);
    this.transform.Translate(to * this.inputVector.normalized * Time.deltaTime * this.speed * this.mechSpider.scale, Space.World);
    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, to, Time.deltaTime * this.turnSpeed);
  }
}
