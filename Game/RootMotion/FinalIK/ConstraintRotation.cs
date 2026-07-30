// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.ConstraintRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[Serializable]
public class ConstraintRotation : Constraint
{
  public Quaternion rotation;

  public override void UpdateConstraint()
  {
    if ((double) this.weight <= 0.0 || !this.isValid)
      return;
    this.transform.rotation = Quaternion.Slerp(this.transform.rotation, this.rotation, this.weight);
  }

  public ConstraintRotation()
  {
  }

  public ConstraintRotation(Transform transform) => this.transform = transform;
}
