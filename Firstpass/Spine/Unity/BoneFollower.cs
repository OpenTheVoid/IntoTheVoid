// Decompiled with JetBrains decompiler
// Type: Spine.Unity.BoneFollower
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[AddComponentMenu("Spine/BoneFollower")]
public class BoneFollower : MonoBehaviour
{
  public SkeletonRenderer skeletonRenderer;
  [SpineBone("", "skeletonRenderer", true, false)]
  [SerializeField]
  public string boneName;
  public bool followZPosition = true;
  public bool followBoneRotation = true;
  [Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
  public bool followSkeletonFlip = true;
  [Tooltip("Follows the target bone's local scale. BoneFollower cannot inherit world/skewed scale because of UnityEngine.Transform property limitations.")]
  public bool followLocalScale;
  [FormerlySerializedAs("resetOnAwake")]
  public bool initializeOnAwake = true;
  [NonSerialized]
  public bool valid;
  [NonSerialized]
  public Bone bone;
  private Transform skeletonTransform;
  private bool skeletonTransformIsParent;

  public SkeletonRenderer SkeletonRenderer
  {
    get => this.skeletonRenderer;
    set
    {
      this.skeletonRenderer = value;
      this.Initialize();
    }
  }

  public bool SetBone(string name)
  {
    this.bone = this.skeletonRenderer.skeleton.FindBone(name);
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

  public void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer) => this.Initialize();

  public void Initialize()
  {
    this.bone = (Bone) null;
    this.valid = (UnityEngine.Object) this.skeletonRenderer != (UnityEngine.Object) null && this.skeletonRenderer.valid;
    if (!this.valid)
      return;
    this.skeletonTransform = this.skeletonRenderer.transform;
    this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuildRenderer);
    this.skeletonRenderer.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuildRenderer);
    this.skeletonTransformIsParent = this.skeletonTransform == this.transform.parent;
    if (string.IsNullOrEmpty(this.boneName))
      return;
    this.bone = this.skeletonRenderer.skeleton.FindBone(this.boneName);
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) this.skeletonRenderer != (UnityEngine.Object) null))
      return;
    this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuildRenderer);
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
        this.bone = this.skeletonRenderer.skeleton.FindBone(this.boneName);
        if (!this.SetBone(this.boneName))
          return;
      }
      Transform transform = this.transform;
      if (this.skeletonTransformIsParent)
      {
        transform.localPosition = new Vector3(this.bone.worldX, this.bone.worldY, this.followZPosition ? 0.0f : transform.localPosition.z);
        if (this.followBoneRotation)
        {
          float f = Mathf.Atan2(this.bone.c, this.bone.a) * 0.5f;
          if (this.followLocalScale && (double) this.bone.scaleX < 0.0)
            f += 1.57079637f;
          transform.localRotation = new Quaternion()
          {
            z = Mathf.Sin(f),
            w = Mathf.Cos(f)
          };
        }
      }
      else
      {
        Vector3 position = this.skeletonTransform.TransformPoint(new Vector3(this.bone.worldX, this.bone.worldY, 0.0f));
        if (!this.followZPosition)
          position.z = transform.position.z;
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
          Vector3 eulerAngles = this.skeletonTransform.rotation.eulerAngles;
          if (this.followLocalScale && (double) this.bone.scaleX < 0.0)
            num += 180f;
          transform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + num));
        }
        else
          transform.position = position;
      }
      Vector3 vector3 = this.followLocalScale ? new Vector3(this.bone.scaleX, this.bone.scaleY, 1f) : new Vector3(1f, 1f, 1f);
      if (this.followSkeletonFlip)
        vector3.y *= Mathf.Sign(this.bone.skeleton.scaleX * this.bone.skeleton.scaleY);
      transform.localScale = vector3;
    }
  }
}
