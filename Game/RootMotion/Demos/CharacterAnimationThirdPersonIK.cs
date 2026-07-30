// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.CharacterAnimationThirdPersonIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (FullBodyBipedIK))]
public class CharacterAnimationThirdPersonIK : CharacterAnimationThirdPerson
{
  private FullBodyBipedIK ik;

  protected override void Start()
  {
    base.Start();
    this.ik = this.GetComponent<FullBodyBipedIK>();
  }

  protected override void LateUpdate()
  {
    base.LateUpdate();
    if ((double) Vector3.Angle(this.transform.up, Vector3.up) <= 0.0099999997764825821)
      return;
    Quaternion rotation = Quaternion.FromToRotation(this.transform.up, Vector3.up);
    this.RotateEffector(this.ik.solver.bodyEffector, rotation, 0.1f);
    this.RotateEffector(this.ik.solver.leftShoulderEffector, rotation, 0.2f);
    this.RotateEffector(this.ik.solver.rightShoulderEffector, rotation, 0.2f);
    this.RotateEffector(this.ik.solver.leftHandEffector, rotation, 0.1f);
    this.RotateEffector(this.ik.solver.rightHandEffector, rotation, 0.1f);
  }

  private void RotateEffector(IKEffector effector, Quaternion rotation, float mlp)
  {
    Vector3 vector3_1 = effector.bone.position - this.transform.position;
    Vector3 vector3_2 = rotation * vector3_1 - vector3_1;
    effector.positionOffset += vector3_2 * mlp;
  }
}
