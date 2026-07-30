// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonGraphicMirror
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

public class SkeletonGraphicMirror : MonoBehaviour
{
  public SkeletonRenderer source;
  public bool mirrorOnStart = true;
  public bool restoreOnDisable = true;
  private SkeletonGraphic skeletonGraphic;
  private Skeleton originalSkeleton;
  private bool originalFreeze;
  private Texture2D overrideTexture;

  private void Awake() => this.skeletonGraphic = this.GetComponent<SkeletonGraphic>();

  private void Start()
  {
    if (!this.mirrorOnStart)
      return;
    this.StartMirroring();
  }

  private void LateUpdate() => this.skeletonGraphic.UpdateMesh();

  private void OnDisable()
  {
    if (!this.restoreOnDisable)
      return;
    this.RestoreIndependentSkeleton();
  }

  public void StartMirroring()
  {
    if ((Object) this.source == (Object) null || (Object) this.skeletonGraphic == (Object) null)
      return;
    this.skeletonGraphic.startingAnimation = string.Empty;
    if (this.originalSkeleton == null)
    {
      this.originalSkeleton = this.skeletonGraphic.Skeleton;
      this.originalFreeze = this.skeletonGraphic.freeze;
    }
    this.skeletonGraphic.Skeleton = this.source.skeleton;
    this.skeletonGraphic.freeze = true;
    if (!((Object) this.overrideTexture != (Object) null))
      return;
    this.skeletonGraphic.OverrideTexture = (Texture) this.overrideTexture;
  }

  public void UpdateTexture(Texture2D newOverrideTexture)
  {
    this.overrideTexture = newOverrideTexture;
    if (!((Object) newOverrideTexture != (Object) null))
      return;
    this.skeletonGraphic.OverrideTexture = (Texture) this.overrideTexture;
  }

  public void RestoreIndependentSkeleton()
  {
    if (this.originalSkeleton == null)
      return;
    this.skeletonGraphic.Skeleton = this.originalSkeleton;
    this.skeletonGraphic.freeze = this.originalFreeze;
    this.skeletonGraphic.OverrideTexture = (Texture) null;
    this.originalSkeleton = (Skeleton) null;
  }
}
