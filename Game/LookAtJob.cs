// Decompiled with JetBrains decompiler
// Type: LookAtJob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public struct LookAtJob : IAnimationJob
{
  public TransformStreamHandle joint;
  public TransformSceneHandle target;
  public Vector3 axis;
  public float minAngle;
  public float maxAngle;

  public void ProcessRootMotion(AnimationStream stream)
  {
  }

  public void ProcessAnimation(AnimationStream stream)
  {
    LookAtJob.Solve(stream, this.joint, this.target, this.axis, this.minAngle, this.maxAngle);
  }

  private static void Solve(
    AnimationStream stream,
    TransformStreamHandle joint,
    TransformSceneHandle target,
    Vector3 jointAxis,
    float minAngle,
    float maxAngle)
  {
    Vector3 position1 = joint.GetPosition(stream);
    Quaternion rotation1 = joint.GetRotation(stream);
    Vector3 position2 = target.GetPosition(stream);
    Vector3 vector3_1 = rotation1 * jointAxis;
    Vector3 vector3_2 = position1;
    Vector3 vector3_3 = position2 - vector3_2;
    Vector3 normalized = Vector3.Cross(vector3_1, vector3_3).normalized;
    Quaternion rotation2 = Quaternion.AngleAxis(Mathf.Clamp(Vector3.Angle(vector3_1, vector3_3), minAngle, maxAngle), normalized) * rotation1;
    joint.SetRotation(stream, rotation2);
  }
}
