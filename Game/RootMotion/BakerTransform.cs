// Decompiled with JetBrains decompiler
// Type: RootMotion.BakerTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion;

[Serializable]
public class BakerTransform
{
  public Transform transform;
  public AnimationCurve posX;
  public AnimationCurve posY;
  public AnimationCurve posZ;
  public AnimationCurve rotX;
  public AnimationCurve rotY;
  public AnimationCurve rotZ;
  public AnimationCurve rotW;
  private string relativePath;
  private bool recordPosition;
  private Vector3 relativePosition;
  private bool isRootNode;
  private Quaternion relativeRotation;

  public BakerTransform(Transform transform, Transform root, bool recordPosition, bool isRootNode)
  {
    this.transform = transform;
    this.recordPosition = recordPosition | isRootNode;
    this.isRootNode = isRootNode;
    this.relativePath = string.Empty;
    this.Reset();
  }

  public void SetRelativeSpace(Vector3 position, Quaternion rotation)
  {
    this.relativePosition = position;
    this.relativeRotation = rotation;
  }

  public void SetCurves(ref AnimationClip clip)
  {
    if (this.recordPosition)
    {
      clip.SetCurve(this.relativePath, typeof (Transform), "localPosition.x", this.posX);
      clip.SetCurve(this.relativePath, typeof (Transform), "localPosition.y", this.posY);
      clip.SetCurve(this.relativePath, typeof (Transform), "localPosition.z", this.posZ);
    }
    clip.SetCurve(this.relativePath, typeof (Transform), "localRotation.x", this.rotX);
    clip.SetCurve(this.relativePath, typeof (Transform), "localRotation.y", this.rotY);
    clip.SetCurve(this.relativePath, typeof (Transform), "localRotation.z", this.rotZ);
    clip.SetCurve(this.relativePath, typeof (Transform), "localRotation.w", this.rotW);
    if (this.isRootNode)
      this.AddRootMotionCurves(ref clip);
    clip.EnsureQuaternionContinuity();
  }

  private void AddRootMotionCurves(ref AnimationClip clip)
  {
    if (this.recordPosition)
    {
      clip.SetCurve("", typeof (Animator), "MotionT.x", this.posX);
      clip.SetCurve("", typeof (Animator), "MotionT.y", this.posY);
      clip.SetCurve("", typeof (Animator), "MotionT.z", this.posZ);
    }
    clip.SetCurve("", typeof (Animator), "MotionQ.x", this.rotX);
    clip.SetCurve("", typeof (Animator), "MotionQ.y", this.rotY);
    clip.SetCurve("", typeof (Animator), "MotionQ.z", this.rotZ);
    clip.SetCurve("", typeof (Animator), "MotionQ.w", this.rotW);
  }

  public void Reset()
  {
    this.posX = new AnimationCurve();
    this.posY = new AnimationCurve();
    this.posZ = new AnimationCurve();
    this.rotX = new AnimationCurve();
    this.rotY = new AnimationCurve();
    this.rotZ = new AnimationCurve();
    this.rotW = new AnimationCurve();
  }

  public void ReduceKeyframes(float maxError)
  {
    BakerUtilities.ReduceKeyframes(this.rotX, maxError);
    BakerUtilities.ReduceKeyframes(this.rotY, maxError);
    BakerUtilities.ReduceKeyframes(this.rotZ, maxError);
    BakerUtilities.ReduceKeyframes(this.rotW, maxError);
    BakerUtilities.ReduceKeyframes(this.posX, maxError);
    BakerUtilities.ReduceKeyframes(this.posY, maxError);
    BakerUtilities.ReduceKeyframes(this.posZ, maxError);
  }

  public void SetKeyframes(float time)
  {
    if (this.recordPosition)
    {
      Vector3 vector3 = this.transform.localPosition;
      if (this.isRootNode)
        vector3 = this.transform.position - this.relativePosition;
      this.posX.AddKey(time, vector3.x);
      this.posY.AddKey(time, vector3.y);
      this.posZ.AddKey(time, vector3.z);
    }
    Quaternion quaternion = this.transform.localRotation;
    if (this.isRootNode)
      quaternion = Quaternion.Inverse(this.relativeRotation) * this.transform.rotation;
    this.rotX.AddKey(time, quaternion.x);
    this.rotY.AddKey(time, quaternion.y);
    this.rotZ.AddKey(time, quaternion.z);
    this.rotW.AddKey(time, quaternion.w);
  }

  public void AddLoopFrame(float time)
  {
    if (this.recordPosition && !this.isRootNode)
    {
      this.posX.AddKey(time, this.posX.keys[0].value);
      this.posY.AddKey(time, this.posY.keys[0].value);
      this.posZ.AddKey(time, this.posZ.keys[0].value);
    }
    this.rotX.AddKey(time, this.rotX.keys[0].value);
    this.rotY.AddKey(time, this.rotY.keys[0].value);
    this.rotZ.AddKey(time, this.rotZ.keys[0].value);
    this.rotW.AddKey(time, this.rotW.keys[0].value);
  }
}
