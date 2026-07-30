// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.FPSAiming
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class FPSAiming : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float aimWeight = 1f;
  [Range(0.0f, 1f)]
  public float sightWeight = 1f;
  [Range(0.0f, 180f)]
  public float maxAngle = 80f;
  public Vector3 aimOffset;
  public bool animatePhysics;
  public Transform gun;
  public Transform gunTarget;
  public FullBodyBipedIK ik;
  public AimIK gunAim;
  public CameraControllerFPS cam;
  public Recoil recoil;
  [Range(0.0f, 1f)]
  public float cameraRecoilWeight = 0.5f;
  public Vector3 gunTargetDefaultLocalPosition;
  public Vector3 gunTargetDefaultLocalRotation;
  private Vector3 camDefaultLocalPosition;
  private Vector3 camRelativeToGunTarget;
  private bool updateFrame;

  private void Start()
  {
    this.gunTargetDefaultLocalPosition = this.gunTarget.localPosition;
    this.gunTargetDefaultLocalRotation = this.gunTarget.localEulerAngles;
    this.camDefaultLocalPosition = this.cam.transform.localPosition;
    this.cam.enabled = false;
    this.gunAim.enabled = false;
    this.ik.enabled = false;
    if (!((Object) this.recoil != (Object) null) || this.ik.solver.iterations != 0)
      return;
    Debug.LogWarning((object) "FPSAiming with Recoil needs FBBIK solver iteration count to be at least 1 to maintain accuracy.");
  }

  private void FixedUpdate() => this.updateFrame = true;

  private void LateUpdate()
  {
    if (!this.animatePhysics)
      this.updateFrame = true;
    if (!this.updateFrame)
      return;
    this.updateFrame = false;
    this.cam.transform.localPosition = this.camDefaultLocalPosition;
    this.camRelativeToGunTarget = this.gunTarget.InverseTransformPoint(this.cam.transform.position);
    this.cam.LateUpdate();
    this.RotateCharacter();
    this.Aiming();
    this.LookDownTheSight();
  }

  private void Aiming()
  {
    if ((double) this.aimWeight <= 0.0)
      return;
    Quaternion rotation = this.cam.transform.rotation;
    this.gunAim.solver.IKPosition = this.cam.transform.position + this.cam.transform.forward * 10f + this.cam.transform.rotation * this.aimOffset;
    this.gunAim.solver.IKPositionWeight = this.aimWeight;
    this.gunAim.solver.Update();
    this.cam.transform.rotation = rotation;
  }

  private void LookDownTheSight()
  {
    float t = this.aimWeight * this.sightWeight;
    this.gunTarget.position = Vector3.Lerp(this.gun.position, this.gunTarget.parent.TransformPoint(this.gunTargetDefaultLocalPosition), t);
    this.gunTarget.rotation = Quaternion.Lerp(this.gun.rotation, this.gunTarget.parent.rotation * Quaternion.Euler(this.gunTargetDefaultLocalRotation), t);
    Vector3 position1 = this.gun.InverseTransformPoint(this.ik.solver.leftHandEffector.bone.position);
    Vector3 position2 = this.gun.InverseTransformPoint(this.ik.solver.rightHandEffector.bone.position);
    Quaternion quaternion1 = Quaternion.Inverse(this.gun.rotation) * this.ik.solver.leftHandEffector.bone.rotation;
    Quaternion quaternion2 = Quaternion.Inverse(this.gun.rotation) * this.ik.solver.rightHandEffector.bone.rotation;
    float num = 1f;
    this.ik.solver.leftHandEffector.positionOffset += (this.gunTarget.TransformPoint(position1) - (this.ik.solver.leftHandEffector.bone.position + this.ik.solver.leftHandEffector.positionOffset)) * num;
    this.ik.solver.rightHandEffector.positionOffset += (this.gunTarget.TransformPoint(position2) - (this.ik.solver.rightHandEffector.bone.position + this.ik.solver.rightHandEffector.positionOffset)) * num;
    this.ik.solver.headMapping.maintainRotationWeight = 1f;
    if ((Object) this.recoil != (Object) null)
      this.recoil.SetHandRotations(this.gunTarget.rotation * quaternion1, this.gunTarget.rotation * quaternion2);
    this.ik.solver.Update();
    if ((Object) this.recoil != (Object) null)
    {
      this.ik.references.leftHand.rotation = this.recoil.rotationOffset * (this.gunTarget.rotation * quaternion1);
      this.ik.references.rightHand.rotation = this.recoil.rotationOffset * (this.gunTarget.rotation * quaternion2);
    }
    else
    {
      this.ik.references.leftHand.rotation = this.gunTarget.rotation * quaternion1;
      this.ik.references.rightHand.rotation = this.gunTarget.rotation * quaternion2;
    }
    this.cam.transform.position = Vector3.Lerp(this.cam.transform.position, Vector3.Lerp(this.gunTarget.TransformPoint(this.camRelativeToGunTarget), this.gun.transform.TransformPoint(this.camRelativeToGunTarget), this.cameraRecoilWeight), t);
  }

  private void RotateCharacter()
  {
    if ((double) this.maxAngle >= 180.0)
      return;
    if ((double) this.maxAngle <= 0.0)
    {
      this.transform.rotation = Quaternion.LookRotation(new Vector3(this.cam.transform.forward.x, 0.0f, this.cam.transform.forward.z));
    }
    else
    {
      Vector3 vector3 = this.transform.InverseTransformDirection(this.cam.transform.forward);
      float f = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
      if ((double) Mathf.Abs(f) <= (double) Mathf.Abs(this.maxAngle))
        return;
      float angle = f - this.maxAngle;
      if ((double) f < 0.0)
        angle = f + this.maxAngle;
      this.transform.rotation = Quaternion.AngleAxis(angle, this.transform.up) * this.transform.rotation;
    }
  }
}
