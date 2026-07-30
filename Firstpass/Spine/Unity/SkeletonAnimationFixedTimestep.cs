// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonAnimationFixedTimestep
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

[DisallowMultipleComponent]
public sealed class SkeletonAnimationFixedTimestep : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  [Tooltip("The duration of each frame in seconds. For 12 fps: enter '1/12' in the Unity inspector.")]
  public float frameDeltaTime = 0.06666667f;
  [Header("Advanced")]
  [Tooltip("The maximum number of fixed timesteps. If the game framerate drops below the If the framerate is consistently faster than the limited frames, this does nothing.")]
  public int maxFrameSkip = 4;
  [Tooltip("If enabled, the Skeleton mesh will be updated only on the same frame when the animation and skeleton are updated. Disable this or call SkeletonAnimation.LateUpdate yourself if you are modifying the Skeleton using other components that don't run in the same fixed timestep.")]
  public bool frameskipMeshUpdate = true;
  [Tooltip("This is the amount the internal accumulator starts with. Set it to some fraction of your frame delta time if you want to stagger updates between multiple skeletons.")]
  public float timeOffset;
  private float accumulatedTime;
  private bool requiresNewMesh;

  private void OnValidate()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    if ((double) this.frameDeltaTime <= 0.0)
      this.frameDeltaTime = 0.0166666675f;
    if (this.maxFrameSkip >= 1)
      return;
    this.maxFrameSkip = 1;
  }

  private void Awake()
  {
    this.requiresNewMesh = true;
    this.accumulatedTime = this.timeOffset;
  }

  private void Update()
  {
    if (this.skeletonAnimation.enabled)
      this.skeletonAnimation.enabled = false;
    this.accumulatedTime += Time.deltaTime;
    float num = 0.0f;
    for (; (double) this.accumulatedTime >= (double) this.frameDeltaTime; this.accumulatedTime -= this.frameDeltaTime)
    {
      ++num;
      if ((double) num > (double) this.maxFrameSkip)
        break;
    }
    if ((double) num <= 0.0)
      return;
    this.skeletonAnimation.Update(num * this.frameDeltaTime);
    this.requiresNewMesh = true;
  }

  private void LateUpdate()
  {
    if (this.frameskipMeshUpdate && !this.requiresNewMesh)
      return;
    this.skeletonAnimation.LateUpdate();
    this.requiresNewMesh = false;
  }
}
