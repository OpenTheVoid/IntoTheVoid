// Decompiled with JetBrains decompiler
// Type: Spine.Unity.BoneFollowerGraphic
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Spine/UI/BoneFollowerGraphic")]
public class BoneFollowerGraphic : MonoBehaviour
{
  public SkeletonGraphic skeletonGraphic;
  public bool initializeOnAwake = true;
  [SpineBone("", "skeletonGraphic", true, false)]
  [SerializeField]
  public string boneName;
  public bool followBoneRotation = true;
  [Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
  public bool followSkeletonFlip = true;
  [Tooltip("Follows the target bone's local scale. BoneFollower cannot inherit world/skewed scale because of UnityEngine.Transform property limitations.")]
  public bool followLocalScale;
  public bool followZPosition = true;
  [NonSerialized]
  public Bone bone;
  private Transform skeletonTransform;
  private bool skeletonTransformIsParent;
  [NonSerialized]
  public bool valid;

  public SkeletonGraphic SkeletonGraphic
  {
    get => this.skeletonGraphic;
    set
    {
      this.skeletonGraphic = value;
      this.Initialize();
    }
  }

  public bool SetBone(string name)
  {
    this.bone = this.skeletonGraphic.Skeleton.FindBone(name);
    if (this.bone == null)
    {
      Debug.LogError((object) ("Bone not found: " + name), (UnityEngine.Object) this);
      return false;
    }
    this.boneName = name;
    return true;
  }

  public void Awake()
  {
    if (!this.initializeOnAwake)
      return;
    this.Initialize();
  }

  public void Initialize()
  {
    this.bone = (Bone) null;
    this.valid = (UnityEngine.Object) this.skeletonGraphic != (UnityEngine.Object) null && this.skeletonGraphic.IsValid;
    if (!this.valid)
      return;
    this.skeletonTransform = this.skeletonGraphic.transform;
    this.skeletonTransformIsParent = this.skeletonTransform == this.transform.parent;
    if (string.IsNullOrEmpty(this.boneName))
      return;
    this.bone = this.skeletonGraphic.Skeleton.FindBone(this.boneName);
  }

  public void LateUpdate()
  {
    if (!this.valid)
    {
      this.Initialize();
    }
    else
    {
      if (this.bone == null)
      {
        if (string.IsNullOrEmpty(this.boneName))
          return;
        this.bone = this.skeletonGraphic.Skeleton.FindBone(this.boneName);
        if (!this.SetBone(this.boneName))
          return;
      }
      RectTransform transform = this.transform as RectTransform;
      if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
        return;
      Canvas canvas = this.skeletonGraphic.canvas;
      if ((UnityEngine.Object) canvas == (UnityEngine.Object) null)
        canvas = this.skeletonGraphic.GetComponentInParent<Canvas>();
      float referencePixelsPerUnit = canvas.referencePixelsPerUnit;
      if (this.skeletonTransformIsParent)
      {
        transform.localPosition = new Vector3(this.bone.worldX * referencePixelsPerUnit, this.bone.worldY * referencePixelsPerUnit, this.followZPosition ? 0.0f : transform.localPosition.z);
        if (this.followBoneRotation)
          transform.localRotation = this.bone.GetQuaternion();
      }
      else
      {
        Vector3 vector3 = this.skeletonTransform.TransformPoint(new Vector3(this.bone.worldX * referencePixelsPerUnit, this.bone.worldY * referencePixelsPerUnit, 0.0f));
        if (!this.followZPosition)
          vector3.z = transform.position.z;
        float num = this.bone.WorldRotationX;
        Transform parent = transform.parent;
        if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
        {
          Matrix4x4 localToWorldMatrix = parent.localToWorldMatrix;
          if ((double) localToWorldMatrix.m00 * (double) localToWorldMatrix.m11 - (double) localToWorldMatrix.m01 * (double) localToWorldMatrix.m10 < 0.0)
            num = -num;
        }
        if (this.followBoneRotation)
        {
          Quaternion rotation1 = this.skeletonTransform.rotation;
          Vector3 eulerAngles = rotation1.eulerAngles;
          RectTransform rectTransform = transform;
          Vector3 position = vector3;
          double x = (double) eulerAngles.x;
          double y = (double) eulerAngles.y;
          rotation1 = this.skeletonTransform.rotation;
          double z = (double) rotation1.eulerAngles.z + (double) num;
          Quaternion rotation2 = Quaternion.Euler((float) x, (float) y, (float) z);
          rectTransform.SetPositionAndRotation(position, rotation2);
        }
        else
          transform.position = vector3;
      }
      Vector3 vector3_1 = this.followLocalScale ? new Vector3(this.bone.scaleX, this.bone.scaleY, 1f) : new Vector3(1f, 1f, 1f);
      if (this.followSkeletonFlip)
        vector3_1.y *= Mathf.Sign(this.bone.skeleton.scaleX * this.bone.skeleton.scaleY);
      transform.localScale = vector3_1;
    }
  }
}
