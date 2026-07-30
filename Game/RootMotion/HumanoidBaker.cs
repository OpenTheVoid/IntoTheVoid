// Decompiled with JetBrains decompiler
// Type: RootMotion.HumanoidBaker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace RootMotion;

public class HumanoidBaker : Baker
{
  [Tooltip("Should the hand IK curves be added to the animation? Disable this if the original hand positions are not important when using the clip on another character via Humanoid retargeting.")]
  public bool bakeHandIK = true;
  [Tooltip("Max keyframe reduction error for the Root.Q/T, LeftFoot IK and RightFoot IK channels. Having a larger error value for 'Key Reduction Error' and a smaller one for this enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
  [Range(0.0f, 0.1f)]
  public float IKKeyReductionError;
  [Tooltip("Frame rate divider for the muscle curves. If you have 'Frame Rate' set to 30, and this value set to 3, the muscle curves will be baked at 10 fps. Only the Root Q/T and Hand and Foot IK curves will be baked at 30. This enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
  [Range(1f, 9f)]
  public int muscleFrameRateDiv = 1;
  private BakerMuscle[] bakerMuscles;
  private BakerHumanoidQT rootQT;
  private BakerHumanoidQT leftFootQT;
  private BakerHumanoidQT rightFootQT;
  private BakerHumanoidQT leftHandQT;
  private BakerHumanoidQT rightHandQT;
  private float[] muscles = new float[0];
  private HumanPose pose;
  private HumanPoseHandler handler;
  private Vector3 bodyPosition;
  private Quaternion bodyRotation = Quaternion.identity;
  private int mN;
  private Quaternion lastBodyRotation = Quaternion.identity;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.director = this.GetComponent<PlayableDirector>();
    if (this.mode == Baker.Mode.AnimationStates || this.mode == Baker.Mode.AnimationClips)
    {
      if ((Object) this.animator == (Object) null || !this.animator.isHuman)
      {
        Debug.LogError((object) "HumanoidBaker GameObject does not have a Humanoid Animator component, can not bake.");
        this.enabled = false;
        return;
      }
      this.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    }
    else if (this.mode == Baker.Mode.PlayableDirector && (Object) this.director == (Object) null)
      Debug.LogError((object) "HumanoidBaker GameObject does not have a PlayableDirector component, can not bake.");
    this.muscles = new float[HumanTrait.MuscleCount];
    this.bakerMuscles = new BakerMuscle[HumanTrait.MuscleCount];
    for (int muscleIndex = 0; muscleIndex < this.bakerMuscles.Length; ++muscleIndex)
      this.bakerMuscles[muscleIndex] = new BakerMuscle(muscleIndex);
    this.rootQT = new BakerHumanoidQT("Root");
    this.leftFootQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.LeftFoot), AvatarIKGoal.LeftFoot, "LeftFoot");
    this.rightFootQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.RightFoot), AvatarIKGoal.RightFoot, "RightFoot");
    this.leftHandQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.LeftHand), AvatarIKGoal.LeftHand, "LeftHand");
    this.rightHandQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.RightHand), AvatarIKGoal.RightHand, "RightHand");
    this.handler = new HumanPoseHandler(this.animator.avatar, this.animator.transform);
  }

  protected override Transform GetCharacterRoot() => this.animator.transform;

  protected override void OnStartBaking()
  {
    this.rootQT.Reset();
    this.leftFootQT.Reset();
    this.rightFootQT.Reset();
    this.leftHandQT.Reset();
    this.rightHandQT.Reset();
    for (int index = 0; index < this.bakerMuscles.Length; ++index)
      this.bakerMuscles[index].Reset();
    this.mN = this.muscleFrameRateDiv;
    this.lastBodyRotation = Quaternion.identity;
  }

  protected override void OnSetLoopFrame(float time)
  {
    for (int index = 0; index < this.bakerMuscles.Length; ++index)
      this.bakerMuscles[index].SetLoopFrame(time);
    this.rootQT.MoveLastKeyframes(time);
    this.leftFootQT.SetLoopFrame(time);
    this.rightFootQT.SetLoopFrame(time);
    this.leftHandQT.SetLoopFrame(time);
    this.rightHandQT.SetLoopFrame(time);
  }

  protected override void OnSetCurves(ref AnimationClip clip)
  {
    float time = this.bakerMuscles[0].curve.keys[this.bakerMuscles[0].curve.keys.Length - 1].time;
    float lengthMlp = this.mode != Baker.Mode.Realtime ? this.clipLength / time : 1f;
    for (int index = 0; index < this.bakerMuscles.Length; ++index)
      this.bakerMuscles[index].SetCurves(ref clip, this.keyReductionError, lengthMlp);
    this.rootQT.SetCurves(ref clip, this.IKKeyReductionError, lengthMlp);
    this.leftFootQT.SetCurves(ref clip, this.IKKeyReductionError, lengthMlp);
    this.rightFootQT.SetCurves(ref clip, this.IKKeyReductionError, lengthMlp);
    if (!this.bakeHandIK)
      return;
    this.leftHandQT.SetCurves(ref clip, this.IKKeyReductionError, lengthMlp);
    this.rightHandQT.SetCurves(ref clip, this.IKKeyReductionError, lengthMlp);
  }

  protected override void OnSetKeyframes(float time, bool lastFrame)
  {
    ++this.mN;
    bool flag = true;
    if (this.mN < this.muscleFrameRateDiv && !lastFrame)
      flag = false;
    if (this.mN >= this.muscleFrameRateDiv)
      this.mN = 0;
    this.UpdateHumanPose();
    if (flag)
    {
      for (int index = 0; index < this.bakerMuscles.Length; ++index)
        this.bakerMuscles[index].SetKeyframe(time, this.muscles);
    }
    this.rootQT.SetKeyframes(time, this.bodyPosition, this.bodyRotation);
    Vector3 bodyPosition = this.bodyPosition * this.animator.humanScale;
    this.leftFootQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, bodyPosition, this.bodyRotation);
    this.rightFootQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, bodyPosition, this.bodyRotation);
    this.leftHandQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, bodyPosition, this.bodyRotation);
    this.rightHandQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, bodyPosition, this.bodyRotation);
  }

  private void UpdateHumanPose()
  {
    this.handler.GetHumanPose(ref this.pose);
    this.bodyPosition = this.pose.bodyPosition;
    this.bodyRotation = this.pose.bodyRotation;
    this.bodyRotation = BakerUtilities.EnsureQuaternionContinuity(this.lastBodyRotation, this.bodyRotation);
    this.lastBodyRotation = this.bodyRotation;
    for (int index = 0; index < this.pose.muscles.Length; ++index)
      this.muscles[index] = this.pose.muscles[index];
  }
}
