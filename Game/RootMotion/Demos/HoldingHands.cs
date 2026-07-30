// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.HoldingHands
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class HoldingHands : MonoBehaviour
{
  public FullBodyBipedIK rightHandChar;
  public FullBodyBipedIK leftHandChar;
  public Transform rightHandTarget;
  public Transform leftHandTarget;
  public float crossFade;
  public float speed = 10f;
  private Quaternion rightHandRotation;
  private Quaternion leftHandRotation;

  private void Start()
  {
    this.rightHandRotation = Quaternion.Inverse(this.rightHandChar.solver.rightHandEffector.bone.rotation) * this.transform.rotation;
    this.leftHandRotation = Quaternion.Inverse(this.leftHandChar.solver.leftHandEffector.bone.rotation) * this.transform.rotation;
  }

  private void LateUpdate()
  {
    this.transform.position = Vector3.Lerp(this.transform.position, Vector3.Lerp(this.rightHandChar.solver.rightHandEffector.bone.position, this.leftHandChar.solver.leftHandEffector.bone.position, this.crossFade), Time.deltaTime * this.speed);
    this.transform.rotation = Quaternion.Slerp(this.rightHandChar.solver.rightHandEffector.bone.rotation * this.rightHandRotation, this.leftHandChar.solver.leftHandEffector.bone.rotation * this.leftHandRotation, this.crossFade);
    this.rightHandChar.solver.rightHandEffector.position = this.rightHandTarget.position;
    this.rightHandChar.solver.rightHandEffector.rotation = this.rightHandTarget.rotation;
    this.leftHandChar.solver.leftHandEffector.position = this.leftHandTarget.position;
    this.leftHandChar.solver.leftHandEffector.rotation = this.leftHandTarget.rotation;
  }
}
