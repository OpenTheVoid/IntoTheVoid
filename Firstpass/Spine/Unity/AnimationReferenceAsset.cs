// Decompiled with JetBrains decompiler
// Type: Spine.Unity.AnimationReferenceAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/Animation Reference Asset", order = 100)]
public class AnimationReferenceAsset : ScriptableObject, IHasSkeletonDataAsset
{
  private const bool QuietSkeletonData = true;
  [SerializeField]
  protected SkeletonDataAsset skeletonDataAsset;
  [SerializeField]
  [SpineAnimation("", "", true, false)]
  protected string animationName;
  private Spine.Animation animation;

  public SkeletonDataAsset SkeletonDataAsset => this.skeletonDataAsset;

  public Spine.Animation Animation
  {
    get
    {
      if (this.animation == null)
        this.Initialize();
      return this.animation;
    }
  }

  public void Initialize()
  {
    if ((Object) this.skeletonDataAsset == (Object) null)
      return;
    this.animation = this.skeletonDataAsset.GetSkeletonData(true).FindAnimation(this.animationName);
    if (this.animation != null)
      return;
    Debug.LogWarningFormat("Animation '{0}' not found in SkeletonData : {1}.", new object[2]
    {
      (object) this.animationName,
      (object) this.skeletonDataAsset.name
    });
  }

  public static implicit operator Spine.Animation(AnimationReferenceAsset asset) => asset.Animation;
}
