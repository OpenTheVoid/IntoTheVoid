// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonUtilityConstraint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof (SkeletonUtilityBone))]
public abstract class SkeletonUtilityConstraint : MonoBehaviour
{
  protected SkeletonUtilityBone bone;
  protected SkeletonUtility hierarchy;

  protected virtual void OnEnable()
  {
    this.bone = this.GetComponent<SkeletonUtilityBone>();
    this.hierarchy = this.transform.GetComponentInParent<SkeletonUtility>();
    this.hierarchy.RegisterConstraint(this);
  }

  protected virtual void OnDisable() => this.hierarchy.UnregisterConstraint(this);

  public abstract void DoUpdate();
}
