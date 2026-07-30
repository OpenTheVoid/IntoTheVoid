// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.SimpleAimingSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class SimpleAimingSystem : MonoBehaviour
{
  [Tooltip("AimPoser is a tool that returns an animation name based on direction.")]
  public AimPoser aimPoser;
  [Tooltip("Reference to the AimIK component.")]
  public AimIK aim;
  [Tooltip("Reference to the LookAt component (only used for the head in this instance).")]
  public LookAtIK lookAt;
  [Tooltip("Reference to the Animator component.")]
  public Animator animator;
  [Tooltip("Time of cross-fading from pose to pose.")]
  public float crossfadeTime = 0.2f;
  [Tooltip("Will keep the aim target at a distance.")]
  public float minAimDistance = 0.5f;
  private AimPoser.Pose aimPose;
  private AimPoser.Pose lastPose;

  private void Start()
  {
    this.aim.enabled = false;
    this.lookAt.enabled = false;
  }

  private void LateUpdate()
  {
    if ((Object) this.aim.solver.target == (Object) null)
      Debug.LogWarning((object) "AimIK and LookAtIK need to have their 'Target' value assigned.", (Object) this.transform);
    this.Pose();
    this.aim.solver.Update();
    if (!((Object) this.lookAt != (Object) null))
      return;
    this.lookAt.solver.Update();
  }

  private void Pose()
  {
    this.LimitAimTarget();
    this.aimPose = this.aimPoser.GetPose(this.transform.InverseTransformDirection(this.aim.solver.target.position - this.aim.solver.bones[0].transform.position));
    if (this.aimPose != this.lastPose)
    {
      this.aimPoser.SetPoseActive(this.aimPose);
      this.lastPose = this.aimPose;
    }
    foreach (AimPoser.Pose pose in this.aimPoser.poses)
    {
      if (pose == this.aimPose)
        this.DirectCrossFade(pose.name, 1f);
      else
        this.DirectCrossFade(pose.name, 0.0f);
    }
  }

  private void LimitAimTarget()
  {
    Vector3 position = this.aim.solver.bones[0].transform.position;
    Vector3 vector3 = this.aim.solver.target.position - position;
    vector3 = vector3.normalized * Mathf.Max(vector3.magnitude, this.minAimDistance);
    this.aim.solver.target.position = position + vector3;
  }

  private void DirectCrossFade(string state, float target)
  {
    float num = Mathf.MoveTowards(this.animator.GetFloat(state), target, Time.deltaTime * (1f / this.crossfadeTime));
    this.animator.SetFloat(state, num);
  }
}
