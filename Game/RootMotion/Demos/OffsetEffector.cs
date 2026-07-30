// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.OffsetEffector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class OffsetEffector : OffsetModifier
{
  public OffsetEffector.EffectorLink[] effectorLinks;

  protected override void Start()
  {
    base.Start();
    foreach (OffsetEffector.EffectorLink effectorLink in this.effectorLinks)
    {
      effectorLink.localPosition = this.transform.InverseTransformPoint(this.ik.solver.GetEffector(effectorLink.effectorType).bone.position);
      if (effectorLink.effectorType == FullBodyBipedEffector.Body)
        this.ik.solver.bodyEffector.effectChildNodes = false;
    }
  }

  protected override void OnModifyOffset()
  {
    foreach (OffsetEffector.EffectorLink effectorLink in this.effectorLinks)
    {
      Vector3 vector3 = this.transform.TransformPoint(effectorLink.localPosition);
      this.ik.solver.GetEffector(effectorLink.effectorType).positionOffset += (vector3 - (this.ik.solver.GetEffector(effectorLink.effectorType).bone.position + this.ik.solver.GetEffector(effectorLink.effectorType).positionOffset)) * this.weight * effectorLink.weightMultiplier;
    }
  }

  [Serializable]
  public class EffectorLink
  {
    public FullBodyBipedEffector effectorType;
    public float weightMultiplier = 1f;
    [HideInInspector]
    public Vector3 localPosition;
  }
}
