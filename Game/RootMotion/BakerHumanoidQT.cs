// Decompiled with JetBrains decompiler
// Type: RootMotion.BakerHumanoidQT
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion;

[Serializable]
public class BakerHumanoidQT
{
  private Transform transform;
  private string Qx;
  private string Qy;
  private string Qz;
  private string Qw;
  private string Tx;
  private string Ty;
  private string Tz;
  public AnimationCurve rotX;
  public AnimationCurve rotY;
  public AnimationCurve rotZ;
  public AnimationCurve rotW;
  public AnimationCurve posX;
  public AnimationCurve posY;
  public AnimationCurve posZ;
  private AvatarIKGoal goal;
  private Quaternion lastQ;
  private bool lastQSet;

  public BakerHumanoidQT(string name)
  {
    this.Qx = name + "Q.x";
    this.Qy = name + "Q.y";
    this.Qz = name + "Q.z";
    this.Qw = name + "Q.w";
    this.Tx = name + "T.x";
    this.Ty = name + "T.y";
    this.Tz = name + "T.z";
    this.Reset();
  }

  public BakerHumanoidQT(Transform transform, AvatarIKGoal goal, string name)
  {
    this.transform = transform;
    this.goal = goal;
    this.Qx = name + "Q.x";
    this.Qy = name + "Q.y";
    this.Qz = name + "Q.z";
    this.Qw = name + "Q.w";
    this.Tx = name + "T.x";
    this.Ty = name + "T.y";
    this.Tz = name + "T.z";
    this.Reset();
  }

  public void Reset()
  {
    this.rotX = new AnimationCurve();
    this.rotY = new AnimationCurve();
    this.rotZ = new AnimationCurve();
    this.rotW = new AnimationCurve();
    this.posX = new AnimationCurve();
    this.posY = new AnimationCurve();
    this.posZ = new AnimationCurve();
    this.lastQ = Quaternion.identity;
    this.lastQSet = false;
  }

  public void SetIKKeyframes(
    float time,
    Avatar avatar,
    float humanScale,
    Vector3 bodyPosition,
    Quaternion bodyRotation)
  {
    TQ ikGoalTq = AvatarUtility.GetIKGoalTQ(avatar, humanScale, this.goal, new TQ(bodyPosition, bodyRotation), new TQ(this.transform.position, this.transform.rotation));
    Quaternion quaternion = ikGoalTq.q;
    if (this.lastQSet)
      quaternion = BakerUtilities.EnsureQuaternionContinuity(this.lastQ, ikGoalTq.q);
    this.lastQ = quaternion;
    this.lastQSet = true;
    this.rotX.AddKey(time, quaternion.x);
    this.rotY.AddKey(time, quaternion.y);
    this.rotZ.AddKey(time, quaternion.z);
    this.rotW.AddKey(time, quaternion.w);
    Vector3 t = ikGoalTq.t;
    this.posX.AddKey(time, t.x);
    this.posY.AddKey(time, t.y);
    this.posZ.AddKey(time, t.z);
  }

  public void SetKeyframes(float time, Vector3 pos, Quaternion rot)
  {
    this.rotX.AddKey(time, rot.x);
    this.rotY.AddKey(time, rot.y);
    this.rotZ.AddKey(time, rot.z);
    this.rotW.AddKey(time, rot.w);
    this.posX.AddKey(time, pos.x);
    this.posY.AddKey(time, pos.y);
    this.posZ.AddKey(time, pos.z);
  }

  public void MoveLastKeyframes(float time)
  {
    this.MoveLastKeyframe(time, this.rotX);
    this.MoveLastKeyframe(time, this.rotY);
    this.MoveLastKeyframe(time, this.rotZ);
    this.MoveLastKeyframe(time, this.rotW);
    this.MoveLastKeyframe(time, this.posX);
    this.MoveLastKeyframe(time, this.posY);
    this.MoveLastKeyframe(time, this.posZ);
  }

  public void SetLoopFrame(float time)
  {
    BakerUtilities.SetLoopFrame(time, this.rotX);
    BakerUtilities.SetLoopFrame(time, this.rotY);
    BakerUtilities.SetLoopFrame(time, this.rotZ);
    BakerUtilities.SetLoopFrame(time, this.rotW);
    BakerUtilities.SetLoopFrame(time, this.posX);
    BakerUtilities.SetLoopFrame(time, this.posY);
    BakerUtilities.SetLoopFrame(time, this.posZ);
  }

  private void MoveLastKeyframe(float time, AnimationCurve curve)
  {
    Keyframe[] keys = curve.keys;
    keys[keys.Length - 1].time = time;
    curve.keys = keys;
  }

  public void MultiplyLength(AnimationCurve curve, float mlp)
  {
    Keyframe[] keys = curve.keys;
    for (int index = 0; index < keys.Length; ++index)
      keys[index].time *= mlp;
    curve.keys = keys;
  }

  public void SetCurves(ref AnimationClip clip, float maxError, float lengthMlp)
  {
    this.MultiplyLength(this.rotX, lengthMlp);
    this.MultiplyLength(this.rotY, lengthMlp);
    this.MultiplyLength(this.rotZ, lengthMlp);
    this.MultiplyLength(this.rotW, lengthMlp);
    this.MultiplyLength(this.posX, lengthMlp);
    this.MultiplyLength(this.posY, lengthMlp);
    this.MultiplyLength(this.posZ, lengthMlp);
    BakerUtilities.ReduceKeyframes(this.rotX, maxError);
    BakerUtilities.ReduceKeyframes(this.rotY, maxError);
    BakerUtilities.ReduceKeyframes(this.rotZ, maxError);
    BakerUtilities.ReduceKeyframes(this.rotW, maxError);
    BakerUtilities.ReduceKeyframes(this.posX, maxError);
    BakerUtilities.ReduceKeyframes(this.posY, maxError);
    BakerUtilities.ReduceKeyframes(this.posZ, maxError);
    BakerUtilities.SetTangentMode(this.rotX);
    BakerUtilities.SetTangentMode(this.rotY);
    BakerUtilities.SetTangentMode(this.rotZ);
    BakerUtilities.SetTangentMode(this.rotW);
    clip.SetCurve(string.Empty, typeof (Animator), this.Qx, this.rotX);
    clip.SetCurve(string.Empty, typeof (Animator), this.Qy, this.rotY);
    clip.SetCurve(string.Empty, typeof (Animator), this.Qz, this.rotZ);
    clip.SetCurve(string.Empty, typeof (Animator), this.Qw, this.rotW);
    clip.SetCurve(string.Empty, typeof (Animator), this.Tx, this.posX);
    clip.SetCurve(string.Empty, typeof (Animator), this.Ty, this.posY);
    clip.SetCurve(string.Empty, typeof (Animator), this.Tz, this.posZ);
  }
}
