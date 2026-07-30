// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonAnimationMulti
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class SkeletonAnimationMulti : MonoBehaviour
{
  private const int MainTrackIndex = 0;
  public bool initialFlipX;
  public bool initialFlipY;
  public string initialAnimation;
  public bool initialLoop;
  [Space]
  public List<SkeletonDataAsset> skeletonDataAssets = new List<SkeletonDataAsset>();
  [Header("Settings")]
  public MeshGenerator.Settings meshGeneratorSettings = MeshGenerator.Settings.Default;
  private readonly List<SkeletonAnimation> skeletonAnimations = new List<SkeletonAnimation>();
  private readonly Dictionary<string, Spine.Animation> animationNameTable = new Dictionary<string, Spine.Animation>();
  private readonly Dictionary<Spine.Animation, SkeletonAnimation> animationSkeletonTable = new Dictionary<Spine.Animation, SkeletonAnimation>();
  private SkeletonAnimation currentSkeletonAnimation;

  private void Clear()
  {
    foreach (Component skeletonAnimation in this.skeletonAnimations)
      Object.Destroy((Object) skeletonAnimation.gameObject);
    this.skeletonAnimations.Clear();
    this.animationNameTable.Clear();
    this.animationSkeletonTable.Clear();
  }

  private void SetActiveSkeleton(SkeletonAnimation skeletonAnimation)
  {
    foreach (SkeletonAnimation skeletonAnimation1 in this.skeletonAnimations)
      skeletonAnimation1.gameObject.SetActive((Object) skeletonAnimation1 == (Object) skeletonAnimation);
    this.currentSkeletonAnimation = skeletonAnimation;
  }

  private void Awake() => this.Initialize(false);

  public Dictionary<Spine.Animation, SkeletonAnimation> AnimationSkeletonTable
  {
    get => this.animationSkeletonTable;
  }

  public Dictionary<string, Spine.Animation> AnimationNameTable => this.animationNameTable;

  public SkeletonAnimation CurrentSkeletonAnimation => this.currentSkeletonAnimation;

  public void Initialize(bool overwrite)
  {
    if (this.skeletonAnimations.Count != 0 && !overwrite)
      return;
    this.Clear();
    MeshGenerator.Settings generatorSettings = this.meshGeneratorSettings;
    Transform transform = this.transform;
    foreach (SkeletonDataAsset skeletonDataAsset in this.skeletonDataAssets)
    {
      SkeletonAnimation skeletonAnimation = SkeletonAnimation.NewSkeletonAnimationGameObject(skeletonDataAsset);
      skeletonAnimation.transform.SetParent(transform, false);
      skeletonAnimation.SetMeshSettings(generatorSettings);
      skeletonAnimation.initialFlipX = this.initialFlipX;
      skeletonAnimation.initialFlipY = this.initialFlipY;
      Skeleton skeleton = skeletonAnimation.skeleton;
      skeleton.ScaleX = this.initialFlipX ? -1f : 1f;
      skeleton.ScaleY = this.initialFlipY ? -1f : 1f;
      skeletonAnimation.Initialize(false);
      this.skeletonAnimations.Add(skeletonAnimation);
    }
    Dictionary<string, Spine.Animation> animationNameTable = this.animationNameTable;
    Dictionary<Spine.Animation, SkeletonAnimation> animationSkeletonTable = this.animationSkeletonTable;
    foreach (SkeletonAnimation skeletonAnimation in this.skeletonAnimations)
    {
      foreach (Spine.Animation animation in skeletonAnimation.Skeleton.Data.Animations)
      {
        animationNameTable[animation.Name] = animation;
        animationSkeletonTable[animation] = skeletonAnimation;
      }
    }
    this.SetActiveSkeleton(this.skeletonAnimations[0]);
    this.SetAnimation(this.initialAnimation, this.initialLoop);
  }

  public Spine.Animation FindAnimation(string animationName)
  {
    Spine.Animation animation;
    this.animationNameTable.TryGetValue(animationName, out animation);
    return animation;
  }

  public TrackEntry SetAnimation(string animationName, bool loop)
  {
    return this.SetAnimation(this.FindAnimation(animationName), loop);
  }

  public TrackEntry SetAnimation(Spine.Animation animation, bool loop)
  {
    if (animation == null)
      return (TrackEntry) null;
    SkeletonAnimation skeletonAnimation;
    this.animationSkeletonTable.TryGetValue(animation, out skeletonAnimation);
    if (!((Object) skeletonAnimation != (Object) null))
      return (TrackEntry) null;
    this.SetActiveSkeleton(skeletonAnimation);
    skeletonAnimation.skeleton.SetToSetupPose();
    return skeletonAnimation.state.SetAnimation(0, animation, loop);
  }

  public void SetEmptyAnimation(float mixDuration)
  {
    this.currentSkeletonAnimation.state.SetEmptyAnimation(0, mixDuration);
  }

  public void ClearAnimation() => this.currentSkeletonAnimation.state.ClearTrack(0);

  public TrackEntry GetCurrent() => this.currentSkeletonAnimation.state.GetCurrent(0);
}
