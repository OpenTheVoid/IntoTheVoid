// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.PickUpSphere
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class PickUpSphere : PickUp2Handed
{
  protected override void RotatePivot()
  {
    this.pivot.rotation = Quaternion.LookRotation(this.obj.transform.position - Vector3.Lerp(this.interactionSystem.ik.solver.leftHandEffector.bone.position, this.interactionSystem.ik.solver.rightHandEffector.bone.position, 0.5f));
  }
}
