// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.FBIKHandsOnProp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class FBIKHandsOnProp : MonoBehaviour
{
  public FullBodyBipedIK ik;
  public bool leftHanded;

  private void Awake()
  {
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPreRead = solver.OnPreRead + new IKSolver.UpdateDelegate(this.OnPreRead);
  }

  private void OnPreRead()
  {
    if (this.leftHanded)
      this.HandsOnProp(this.ik.solver.leftHandEffector, this.ik.solver.rightHandEffector);
    else
      this.HandsOnProp(this.ik.solver.rightHandEffector, this.ik.solver.leftHandEffector);
  }

  private void HandsOnProp(IKEffector mainHand, IKEffector otherHand)
  {
    Vector3 fromDirection = otherHand.bone.position - mainHand.bone.position;
    Vector3 vector3_1 = Quaternion.Inverse(mainHand.bone.rotation) * fromDirection;
    Vector3 vector3_2 = mainHand.bone.position + fromDirection * 0.5f;
    Quaternion quaternion = Quaternion.Inverse(mainHand.bone.rotation) * otherHand.bone.rotation;
    Vector3 toDirection = otherHand.bone.position + otherHand.positionOffset - (mainHand.bone.position + mainHand.positionOffset);
    Vector3 vector3_3 = mainHand.bone.position + mainHand.positionOffset + fromDirection * 0.5f;
    mainHand.position = mainHand.bone.position + mainHand.positionOffset + (vector3_3 - vector3_2);
    mainHand.positionWeight = 1f;
    Quaternion rotation = Quaternion.FromToRotation(fromDirection, toDirection);
    mainHand.bone.rotation = rotation * mainHand.bone.rotation;
    otherHand.position = mainHand.position + mainHand.bone.rotation * vector3_1;
    otherHand.positionWeight = 1f;
    otherHand.bone.rotation = mainHand.bone.rotation * quaternion;
    this.ik.solver.leftArmMapping.maintainRotationWeight = 1f;
    this.ik.solver.rightArmMapping.maintainRotationWeight = 1f;
  }

  private void OnDestroy()
  {
    if (!((Object) this.ik != (Object) null))
      return;
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPreRead = solver.OnPreRead - new IKSolver.UpdateDelegate(this.OnPreRead);
  }
}
