// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.PickUpBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class PickUpBox : PickUp2Handed
{
  protected override void RotatePivot()
  {
    this.pivot.localRotation = Quaternion.LookRotation(QuaTools.GetAxis(this.obj.transform.InverseTransformDirection((this.pivot.position - this.interactionSystem.transform.position).normalized with
    {
      y = 0.0f
    })), QuaTools.GetAxis(this.obj.transform.InverseTransformDirection(this.interactionSystem.transform.up)));
  }
}
