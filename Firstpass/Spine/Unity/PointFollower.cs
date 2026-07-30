// Decompiled with JetBrains decompiler
// Type: Spine.Unity.PointFollower
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[AddComponentMenu("Spine/Point Follower")]
public class PointFollower : MonoBehaviour, IHasSkeletonRenderer, IHasSkeletonComponent
{
  [SerializeField]
  public SkeletonRenderer skeletonRenderer;
  [SpineSlot("", "skeletonRenderer", false, true, false)]
  public string slotName;
  [SpineAttachment(true, false, false, "slotName", "skeletonRenderer", "", true, true)]
  public string pointAttachmentName;
  public bool followRotation = true;
  public bool followSkeletonFlip = true;
  public bool followSkeletonZPosition;
  private Transform skeletonTransform;
  private bool skeletonTransformIsParent;
  private PointAttachment point;
  private Bone bone;
  private bool valid;

  public SkeletonRenderer SkeletonRenderer => this.skeletonRenderer;

  public ISkeletonComponent SkeletonComponent => (ISkeletonComponent) this.skeletonRenderer;

  public bool IsValid => this.valid;

  public void Initialize()
  {
    this.valid = (UnityEngine.Object) this.skeletonRenderer != (UnityEngine.Object) null && this.skeletonRenderer.valid;
    if (!this.valid)
      return;
    this.UpdateReferences();
  }

  private void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer) => this.Initialize();

  private void UpdateReferences()
  {
    this.skeletonTransform = this.skeletonRenderer.transform;
    this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuildRenderer);
    this.skeletonRenderer.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuildRenderer);
    this.skeletonTransformIsParent = this.skeletonTransform == this.transform.parent;
    this.bone = (Bone) null;
    this.point = (PointAttachment) null;
    if (string.IsNullOrEmpty(this.pointAttachmentName))
      return;
    Skeleton skeleton = this.skeletonRenderer.Skeleton;
    int slotIndex = skeleton.FindSlotIndex(this.slotName);
    if (slotIndex < 0)
      return;
    this.bone = skeleton.slots.Items[slotIndex].bone;
    this.point = skeleton.GetAttachment(slotIndex, this.pointAttachmentName) as PointAttachment;
  }

  public void LateUpdate()
  {
    if (this.point == null)
    {
      if (string.IsNullOrEmpty(this.pointAttachmentName))
        return;
      this.UpdateReferences();
      if (this.point == null)
        return;
    }
    Vector2 vector2;
    this.point.ComputeWorldPosition(this.bone, out vector2.x, out vector2.y);
    float num = this.point.ComputeWorldRotation(this.bone);
    Transform transform = this.transform;
    if (this.skeletonTransformIsParent)
    {
      transform.localPosition = new Vector3(vector2.x, vector2.y, this.followSkeletonZPosition ? 0.0f : transform.localPosition.z);
      if (this.followRotation)
      {
        float f = (float) ((double) num * 0.5 * (Math.PI / 180.0));
        transform.localRotation = new Quaternion()
        {
          z = Mathf.Sin(f),
          w = Mathf.Cos(f)
        };
      }
    }
    else
    {
      Vector3 position = this.skeletonTransform.TransformPoint(new Vector3(vector2.x, vector2.y, 0.0f));
      if (!this.followSkeletonZPosition)
        position.z = transform.position.z;
      Transform parent = transform.parent;
      if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
      {
        Matrix4x4 localToWorldMatrix = parent.localToWorldMatrix;
        if ((double) localToWorldMatrix.m00 * (double) localToWorldMatrix.m11 - (double) localToWorldMatrix.m01 * (double) localToWorldMatrix.m10 < 0.0)
          num = -num;
      }
      if (this.followRotation)
      {
        Vector3 eulerAngles = this.skeletonTransform.rotation.eulerAngles;
        transform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + num));
      }
      else
        transform.position = position;
    }
    if (!this.followSkeletonFlip)
      return;
    Vector3 localScale = transform.localScale;
    localScale.y = Mathf.Abs(localScale.y) * Mathf.Sign(this.bone.skeleton.scaleX * this.bone.skeleton.scaleY);
    transform.localScale = localScale;
  }
}
