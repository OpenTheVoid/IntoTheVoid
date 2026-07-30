// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.ConstraintPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[Serializable]
public class ConstraintPosition : Constraint
{
  public Vector3 position;

  public override void UpdateConstraint()
  {
    if ((double) this.weight <= 0.0 || !this.isValid)
      return;
    this.transform.position = Vector3.Lerp(this.transform.position, this.position, this.weight);
  }

  public ConstraintPosition()
  {
  }

  public ConstraintPosition(Transform transform) => this.transform = transform;
}
