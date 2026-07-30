// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.PenetrationAvoidance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public class PenetrationAvoidance : OffsetModifier
{
  [Tooltip("Definitions of penetration avoidances.")]
  public PenetrationAvoidance.Avoider[] avoiders;

  protected override void OnModifyOffset()
  {
    foreach (PenetrationAvoidance.Avoider avoider in this.avoiders)
      avoider.Solve(this.ik.solver, this.weight);
  }

  [Serializable]
  public class Avoider
  {
    [Tooltip("Bones to start the raycast from. Multiple raycasts can be used by assigning more than 1 bone.")]
    public Transform[] raycastFrom;
    [Tooltip("The Transform to raycast towards. Usually the body part that you want to keep from penetrating.")]
    public Transform raycastTo;
    [Tooltip("If 0, will use simple raycasting, if > 0, will use sphere casting (better, but slower).")]
    [Range(0.0f, 1f)]
    public float raycastRadius;
    [Tooltip("Linking this to FBBIK effectors.")]
    public PenetrationAvoidance.Avoider.EffectorLink[] effectors;
    [Tooltip("The time of smooth interpolation of the offset value to avoid penetration.")]
    public float smoothTimeIn = 0.1f;
    [Tooltip("The time of smooth interpolation of the offset value blending out of penetration avoidance.")]
    public float smoothTimeOut = 0.3f;
    [Tooltip("Layers to keep penetrating from.")]
    public LayerMask layers;
    private Vector3 offset;
    private Vector3 offsetTarget;
    private Vector3 offsetV;

    public void Solve(IKSolverFullBodyBiped solver, float weight)
    {
      this.offsetTarget = this.GetOffsetTarget(solver);
      this.offset = Vector3.SmoothDamp(this.offset, this.offsetTarget, ref this.offsetV, (double) this.offsetTarget.sqrMagnitude > (double) this.offset.sqrMagnitude ? this.smoothTimeIn : this.smoothTimeOut);
      foreach (PenetrationAvoidance.Avoider.EffectorLink effector in this.effectors)
        solver.GetEffector(effector.effector).positionOffset += this.offset * weight * effector.weight;
    }

    private Vector3 GetOffsetTarget(IKSolverFullBodyBiped solver)
    {
      Vector3 zero = Vector3.zero;
      foreach (Transform transform in this.raycastFrom)
        zero += this.Raycast(transform.position, this.raycastTo.position + zero);
      return zero;
    }

    private Vector3 Raycast(Vector3 from, Vector3 to)
    {
      Vector3 direction = to - from;
      float magnitude = direction.magnitude;
      RaycastHit hitInfo;
      if ((double) this.raycastRadius <= 0.0)
        Physics.Raycast(from, direction, out hitInfo, magnitude, (int) this.layers);
      else
        Physics.SphereCast(from, this.raycastRadius, direction, out hitInfo, magnitude, (int) this.layers);
      return (UnityEngine.Object) hitInfo.collider == (UnityEngine.Object) null ? Vector3.zero : Vector3.Project(-direction.normalized * (magnitude - hitInfo.distance), hitInfo.normal);
    }

    [Serializable]
    public class EffectorLink
    {
      [Tooltip("Effector to apply the offset to.")]
      public FullBodyBipedEffector effector;
      [Tooltip("Multiplier of the offset value, can be negative.")]
      public float weight;
    }
  }
}
