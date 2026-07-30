// Decompiled with JetBrains decompiler
// Type: FullBodyIKJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public struct FullBodyIKJob : IAnimationJob
{
  public FullBodyIKJob.EffectorHandle leftFootEffector;
  public FullBodyIKJob.EffectorHandle rightFootEffector;
  public FullBodyIKJob.EffectorHandle leftHandEffector;
  public FullBodyIKJob.EffectorHandle rightHandEffector;
  public FullBodyIKJob.HintEffectorHandle leftKneeHintEffector;
  public FullBodyIKJob.HintEffectorHandle rightKneeHintEffector;
  public FullBodyIKJob.HintEffectorHandle leftElbowHintEffector;
  public FullBodyIKJob.HintEffectorHandle rightElbowHintEffector;
  public FullBodyIKJob.LookEffectorHandle lookAtEffector;
  public FullBodyIKJob.BodyEffectorHandle bodyEffector;
  public Vector3 bodyPosition;
  public FullBodyIKJob.IKLimbHandle leftArm;
  public FullBodyIKJob.IKLimbHandle rightArm;
  public FullBodyIKJob.IKLimbHandle leftLeg;
  public FullBodyIKJob.IKLimbHandle rightLeg;
  public float stiffness;
  public int maxPullIteration;

  private FullBodyIKJob.EffectorHandle GetEffectorHandle(AvatarIKGoal goal)
  {
    switch (goal)
    {
      case AvatarIKGoal.RightFoot:
        return this.rightFootEffector;
      case AvatarIKGoal.LeftHand:
        return this.leftHandEffector;
      case AvatarIKGoal.RightHand:
        return this.rightHandEffector;
      default:
        return this.leftFootEffector;
    }
  }

  private FullBodyIKJob.IKLimbHandle GetIKLimbHandle(AvatarIKGoal goal)
  {
    switch (goal)
    {
      case AvatarIKGoal.RightFoot:
        return this.rightLeg;
      case AvatarIKGoal.LeftHand:
        return this.leftArm;
      case AvatarIKGoal.RightHand:
        return this.rightArm;
      default:
        return this.leftLeg;
    }
  }

  private void SetEffector(
    AnimationStream stream,
    AvatarIKGoal goal,
    ref FullBodyIKJob.EffectorHandle handle)
  {
    if (!handle.effector.IsValid(stream) || !handle.positionWeight.IsValid(stream) || !handle.rotationWeight.IsValid(stream))
      return;
    AnimationHumanStream animationHumanStream = stream.AsHuman();
    animationHumanStream.SetGoalPosition(goal, handle.effector.GetPosition(stream));
    animationHumanStream.SetGoalRotation(goal, handle.effector.GetRotation(stream));
    animationHumanStream.SetGoalWeightPosition(goal, handle.positionWeight.GetFloat(stream));
    animationHumanStream.SetGoalWeightRotation(goal, handle.rotationWeight.GetFloat(stream));
  }

  private void SetHintEffector(
    AnimationStream stream,
    AvatarIKHint goal,
    ref FullBodyIKJob.HintEffectorHandle handle)
  {
    if (!handle.hint.IsValid(stream) || !handle.weight.IsValid(stream))
      return;
    AnimationHumanStream animationHumanStream = stream.AsHuman();
    animationHumanStream.SetHintPosition(goal, handle.hint.GetPosition(stream));
    animationHumanStream.SetHintWeightPosition(goal, handle.weight.GetFloat(stream));
  }

  private void SetLookAtEffector(
    AnimationStream stream,
    ref FullBodyIKJob.LookEffectorHandle handle)
  {
    if (!handle.lookAt.IsValid(stream))
      return;
    AnimationHumanStream animationHumanStream = stream.AsHuman();
    animationHumanStream.SetLookAtPosition(handle.lookAt.GetPosition(stream));
    animationHumanStream.SetLookAtEyesWeight(handle.eyesWeight.GetFloat(stream));
    animationHumanStream.SetLookAtHeadWeight(handle.headWeight.GetFloat(stream));
    animationHumanStream.SetLookAtBodyWeight(handle.bodyWeight.GetFloat(stream));
    animationHumanStream.SetLookAtClampWeight(handle.clampWeight.GetFloat(stream));
  }

  private void SetBodyEffector(AnimationStream stream, ref FullBodyIKJob.BodyEffectorHandle handle)
  {
    if (!handle.body.IsValid(stream))
      return;
    stream.AsHuman().bodyRotation = handle.body.GetRotation(stream);
  }

  private void SetMaximumExtension(AnimationStream stream, ref FullBodyIKJob.IKLimbHandle handle)
  {
    if ((double) handle.maximumExtension != 0.0)
      return;
    Vector3 position1 = handle.top.GetPosition(stream);
    Vector3 position2 = handle.middle.GetPosition(stream);
    Vector3 position3 = handle.end.GetPosition(stream);
    Vector3 vector3_1 = position2 - position1;
    Vector3 vector3_2 = position2;
    Vector3 vector3_3 = position3 - vector3_2;
    handle.maximumExtension = vector3_1.magnitude + vector3_3.magnitude;
  }

  private void PrepareSolvePull(
    AnimationStream stream,
    NativeArray<FullBodyIKJob.LimbPart> limbParts)
  {
    AnimationHumanStream animationHumanStream = stream.AsHuman();
    Vector3 bodyPosition = animationHumanStream.bodyPosition;
    for (int index = 0; index < 4; ++index)
    {
      FullBodyIKJob.EffectorHandle effectorHandle = this.GetEffectorHandle((AvatarIKGoal) index);
      FullBodyIKJob.IKLimbHandle ikLimbHandle = this.GetIKLimbHandle((AvatarIKGoal) index);
      Vector3 position = ikLimbHandle.top.GetPosition(stream);
      limbParts[index] = (new FullBodyIKJob.LimbPart()
      {
        localPosition = position - bodyPosition,
        goalPosition = animationHumanStream.GetGoalPosition((AvatarIKGoal) index),
        goalWeight = animationHumanStream.GetGoalWeightPosition((AvatarIKGoal) index),
        goalPullWeight = effectorHandle.pullWeight.GetFloat(stream),
        maximumExtension = ikLimbHandle.maximumExtension,
        stiffness = this.stiffness
      });
    }
  }

  private Vector3 SolvePull(AnimationStream stream)
  {
    Vector3 bodyPosition = stream.AsHuman().bodyPosition;
    Vector3 vector3_1 = bodyPosition;
    NativeArray<FullBodyIKJob.LimbPart> limbParts = new NativeArray<FullBodyIKJob.LimbPart>(4, Allocator.Temp);
    this.PrepareSolvePull(stream, limbParts);
    for (int index1 = 0; index1 < this.maxPullIteration; ++index1)
    {
      Vector3 zero = Vector3.zero;
      for (int index2 = 0; index2 < 4; ++index2)
      {
        Vector3 vector3_2 = vector3_1 + limbParts[index2].localPosition;
        Vector3 vector3_3 = limbParts[index2].goalPosition - vector3_2;
        float maximumExtension = limbParts[index2].maximumExtension;
        float magnitude = vector3_3.magnitude;
        vector3_3.Normalize();
        float num = Mathf.Max(limbParts[index2].stiffness * (magnitude - maximumExtension), 0.0f);
        zero += vector3_3 * num * limbParts[index2].goalPullWeight * limbParts[index2].goalWeight;
      }
      Vector3 vector3_4 = zero / (float) (this.maxPullIteration - index1);
      vector3_1 += vector3_4;
    }
    limbParts.Dispose();
    return vector3_1 - bodyPosition;
  }

  private void Solve(AnimationStream stream)
  {
    AnimationHumanStream animationHumanStream = stream.AsHuman();
    this.bodyPosition = animationHumanStream.bodyPosition;
    this.bodyPosition += this.SolvePull(stream);
    animationHumanStream.bodyPosition = this.bodyPosition;
    animationHumanStream.SolveIK();
  }

  public void ProcessRootMotion(AnimationStream stream)
  {
  }

  public void ProcessAnimation(AnimationStream stream)
  {
    this.SetMaximumExtension(stream, ref this.leftArm);
    this.SetMaximumExtension(stream, ref this.rightArm);
    this.SetMaximumExtension(stream, ref this.leftLeg);
    this.SetMaximumExtension(stream, ref this.rightLeg);
    this.SetEffector(stream, AvatarIKGoal.LeftFoot, ref this.leftFootEffector);
    this.SetEffector(stream, AvatarIKGoal.RightFoot, ref this.rightFootEffector);
    this.SetEffector(stream, AvatarIKGoal.LeftHand, ref this.leftHandEffector);
    this.SetEffector(stream, AvatarIKGoal.RightHand, ref this.rightHandEffector);
    this.SetHintEffector(stream, AvatarIKHint.LeftKnee, ref this.leftKneeHintEffector);
    this.SetHintEffector(stream, AvatarIKHint.RightKnee, ref this.rightKneeHintEffector);
    this.SetHintEffector(stream, AvatarIKHint.LeftElbow, ref this.leftElbowHintEffector);
    this.SetHintEffector(stream, AvatarIKHint.RightElbow, ref this.rightElbowHintEffector);
    this.SetLookAtEffector(stream, ref this.lookAtEffector);
    this.SetBodyEffector(stream, ref this.bodyEffector);
    this.Solve(stream);
  }

  public struct EffectorHandle
  {
    public TransformSceneHandle effector;
    public PropertySceneHandle positionWeight;
    public PropertySceneHandle rotationWeight;
    public PropertySceneHandle pullWeight;
  }

  public struct HintEffectorHandle
  {
    public TransformSceneHandle hint;
    public PropertySceneHandle weight;
  }

  public struct LookEffectorHandle
  {
    public TransformSceneHandle lookAt;
    public PropertySceneHandle eyesWeight;
    public PropertySceneHandle headWeight;
    public PropertySceneHandle bodyWeight;
    public PropertySceneHandle clampWeight;
  }

  public struct BodyEffectorHandle
  {
    public TransformSceneHandle body;
  }

  public struct IKLimbHandle
  {
    public TransformStreamHandle top;
    public TransformStreamHandle middle;
    public TransformStreamHandle end;
    public float maximumExtension;
  }

  private struct LimbPart
  {
    public Vector3 localPosition;
    public Vector3 goalPosition;
    public float goalWeight;
    public float goalPullWeight;
    public float maximumExtension;
    public float stiffness;
  }
}
