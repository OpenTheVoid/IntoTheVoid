// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyBodyTilt
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyBodyTilt : MonoBehaviour
{
  [Header("Settings")]
  public SpineboyFootplanter planter;
  [SpineBone("", "", true, false)]
  public string hip = nameof (hip);
  [SpineBone("", "", true, false)]
  public string head = nameof (head);
  public float hipTiltScale = 7f;
  public float headTiltScale = 0.7f;
  public float hipRotationMoveScale = 60f;
  [Header("Debug")]
  public float hipRotationTarget;
  public float hipRotationSmoothed;
  public float baseHeadRotation;
  private Bone hipBone;
  private Bone headBone;

  private void Start()
  {
    SkeletonAnimation component = this.GetComponent<SkeletonAnimation>();
    Skeleton skeleton = component.Skeleton;
    this.hipBone = skeleton.FindBone(this.hip);
    this.headBone = skeleton.FindBone(this.head);
    this.baseHeadRotation = this.headBone.Rotation;
    component.UpdateLocal += new UpdateBonesDelegate(this.UpdateLocal);
  }

  private void UpdateLocal(ISkeletonAnimation animated)
  {
    this.hipRotationTarget = this.planter.Balance * this.hipTiltScale;
    this.hipRotationSmoothed = Mathf.MoveTowards(this.hipRotationSmoothed, this.hipRotationTarget, Time.deltaTime * this.hipRotationMoveScale * Mathf.Abs(2f * this.planter.Balance / this.planter.offBalanceThreshold));
    this.hipBone.Rotation = this.hipRotationSmoothed;
    this.headBone.Rotation = this.baseHeadRotation + -this.hipRotationSmoothed * this.headTiltScale;
  }
}
