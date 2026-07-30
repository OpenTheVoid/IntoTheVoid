// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonUtilityBone
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[AddComponentMenu("Spine/SkeletonGameObjectsBone")]
public class SkeletonUtilityBone : MonoBehaviour
{
  public string boneName;
  public Transform parentReference;
  public SkeletonUtilityBone.Mode mode;
  public bool position;
  public bool rotation;
  public bool scale;
  public bool zPosition = true;
  [Range(0.0f, 1f)]
  public float overrideAlpha = 1f;
  [NonSerialized]
  public SkeletonUtility hierarchy;
  [NonSerialized]
  public Bone bone;
  [NonSerialized]
  public bool transformLerpComplete;
  [NonSerialized]
  public bool valid;
  private Transform cachedTransform;
  private Transform skeletonTransform;
  private bool incompatibleTransformMode;

  public bool IncompatibleTransformMode => this.incompatibleTransformMode;

  public void Reset()
  {
    this.bone = (Bone) null;
    this.cachedTransform = this.transform;
    this.valid = (UnityEngine.Object) this.hierarchy != (UnityEngine.Object) null && (UnityEngine.Object) this.hierarchy.skeletonRenderer != (UnityEngine.Object) null && this.hierarchy.skeletonRenderer.valid;
    if (!this.valid)
      return;
    this.skeletonTransform = this.hierarchy.transform;
    this.hierarchy.OnReset -= new SkeletonUtility.SkeletonUtilityDelegate(this.HandleOnReset);
    this.hierarchy.OnReset += new SkeletonUtility.SkeletonUtilityDelegate(this.HandleOnReset);
    this.DoUpdate(SkeletonUtilityBone.UpdatePhase.Local);
  }

  private void OnEnable()
  {
    this.hierarchy = this.transform.GetComponentInParent<SkeletonUtility>();
    if ((UnityEngine.Object) this.hierarchy == (UnityEngine.Object) null)
      return;
    this.hierarchy.RegisterBone(this);
    this.hierarchy.OnReset += new SkeletonUtility.SkeletonUtilityDelegate(this.HandleOnReset);
  }

  private void HandleOnReset() => this.Reset();

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.hierarchy != (UnityEngine.Object) null))
      return;
    this.hierarchy.OnReset -= new SkeletonUtility.SkeletonUtilityDelegate(this.HandleOnReset);
    this.hierarchy.UnregisterBone(this);
  }

  public void DoUpdate(SkeletonUtilityBone.UpdatePhase phase)
  {
    if (!this.valid)
    {
      this.Reset();
    }
    else
    {
      Skeleton skeleton = this.hierarchy.skeletonRenderer.skeleton;
      if (this.bone == null)
      {
        if (string.IsNullOrEmpty(this.boneName))
          return;
        this.bone = skeleton.FindBone(this.boneName);
        if (this.bone == null)
        {
          Debug.LogError((object) ("Bone not found: " + this.boneName), (UnityEngine.Object) this);
          return;
        }
      }
      Transform cachedTransform = this.cachedTransform;
      float num1 = Mathf.Sign(skeleton.scaleX * skeleton.scaleY);
      if (this.mode == SkeletonUtilityBone.Mode.Follow)
      {
        switch (phase)
        {
          case SkeletonUtilityBone.UpdatePhase.Local:
            if (this.position)
              cachedTransform.localPosition = new Vector3(this.bone.x, this.bone.y, 0.0f);
            if (this.rotation)
            {
              if (this.bone.data.transformMode.InheritsRotation())
              {
                cachedTransform.localRotation = Quaternion.Euler(0.0f, 0.0f, this.bone.rotation);
              }
              else
              {
                Vector3 eulerAngles = this.skeletonTransform.rotation.eulerAngles;
                cachedTransform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + this.bone.WorldRotationX * num1);
              }
            }
            if (!this.scale)
              break;
            cachedTransform.localScale = new Vector3(this.bone.scaleX, this.bone.scaleY, 1f);
            this.incompatibleTransformMode = SkeletonUtilityBone.BoneTransformModeIncompatible(this.bone);
            break;
          case SkeletonUtilityBone.UpdatePhase.World:
          case SkeletonUtilityBone.UpdatePhase.Complete:
            if (!this.bone.appliedValid)
              this.bone.UpdateAppliedTransform();
            if (this.position)
              cachedTransform.localPosition = new Vector3(this.bone.ax, this.bone.ay, 0.0f);
            if (this.rotation)
            {
              if (this.bone.data.transformMode.InheritsRotation())
              {
                cachedTransform.localRotation = Quaternion.Euler(0.0f, 0.0f, this.bone.AppliedRotation);
              }
              else
              {
                Vector3 eulerAngles = this.skeletonTransform.rotation.eulerAngles;
                cachedTransform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + this.bone.WorldRotationX * num1);
              }
            }
            if (!this.scale)
              break;
            cachedTransform.localScale = new Vector3(this.bone.ascaleX, this.bone.ascaleY, 1f);
            this.incompatibleTransformMode = SkeletonUtilityBone.BoneTransformModeIncompatible(this.bone);
            break;
        }
      }
      else
      {
        if (this.mode != SkeletonUtilityBone.Mode.Override || this.transformLerpComplete)
          return;
        if ((UnityEngine.Object) this.parentReference == (UnityEngine.Object) null)
        {
          if (this.position)
          {
            Vector3 localPosition = cachedTransform.localPosition;
            this.bone.x = Mathf.Lerp(this.bone.x, localPosition.x, this.overrideAlpha);
            this.bone.y = Mathf.Lerp(this.bone.y, localPosition.y, this.overrideAlpha);
          }
          if (this.rotation)
          {
            float num2 = Mathf.LerpAngle(this.bone.Rotation, cachedTransform.localRotation.eulerAngles.z, this.overrideAlpha);
            this.bone.Rotation = num2;
            this.bone.AppliedRotation = num2;
          }
          if (this.scale)
          {
            Vector3 localScale = cachedTransform.localScale;
            this.bone.scaleX = Mathf.Lerp(this.bone.scaleX, localScale.x, this.overrideAlpha);
            this.bone.scaleY = Mathf.Lerp(this.bone.scaleY, localScale.y, this.overrideAlpha);
          }
        }
        else
        {
          if (this.transformLerpComplete)
            return;
          if (this.position)
          {
            Vector3 vector3 = this.parentReference.InverseTransformPoint(cachedTransform.position);
            this.bone.x = Mathf.Lerp(this.bone.x, vector3.x, this.overrideAlpha);
            this.bone.y = Mathf.Lerp(this.bone.y, vector3.y, this.overrideAlpha);
          }
          if (this.rotation)
          {
            float num3 = Mathf.LerpAngle(this.bone.Rotation, Quaternion.LookRotation(Vector3.forward, this.parentReference.InverseTransformDirection(cachedTransform.up)).eulerAngles.z, this.overrideAlpha);
            this.bone.Rotation = num3;
            this.bone.AppliedRotation = num3;
          }
          if (this.scale)
          {
            Vector3 localScale = cachedTransform.localScale;
            this.bone.scaleX = Mathf.Lerp(this.bone.scaleX, localScale.x, this.overrideAlpha);
            this.bone.scaleY = Mathf.Lerp(this.bone.scaleY, localScale.y, this.overrideAlpha);
          }
          this.incompatibleTransformMode = SkeletonUtilityBone.BoneTransformModeIncompatible(this.bone);
        }
        this.transformLerpComplete = true;
      }
    }
  }

  public static bool BoneTransformModeIncompatible(Bone bone)
  {
    return !bone.data.transformMode.InheritsScale();
  }

  public void AddBoundingBox(string skinName, string slotName, string attachmentName)
  {
    SkeletonUtility.AddBoneRigidbody2D(this.transform.gameObject);
    SkeletonUtility.AddBoundingBoxGameObject(this.bone.skeleton, skinName, slotName, attachmentName, this.transform);
  }

  public enum Mode
  {
    Follow,
    Override,
  }

  public enum UpdatePhase
  {
    Local,
    World,
    Complete,
  }
}
