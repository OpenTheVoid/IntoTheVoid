// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineGauge
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

[ExecuteInEditMode]
[RequireComponent(typeof (SkeletonRenderer))]
public class SpineGauge : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float fillPercent;
  public AnimationReferenceAsset fillAnimation;
  private SkeletonRenderer skeletonRenderer;

  private void Awake() => this.skeletonRenderer = this.GetComponent<SkeletonRenderer>();

  private void Update() => this.SetGaugePercent(this.fillPercent);

  public void SetGaugePercent(float percent)
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    Skeleton skeleton = this.skeletonRenderer.skeleton;
    if (skeleton == null)
      return;
    this.fillAnimation.Animation.PoseSkeleton(skeleton, percent);
    skeleton.Update(Time.deltaTime);
    skeleton.UpdateWorldTransform();
  }
}
