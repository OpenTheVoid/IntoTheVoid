// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.Goblins
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class Goblins : MonoBehaviour
{
  private SkeletonAnimation skeletonAnimation;
  private Bone headBone;
  private bool girlSkin;
  [Range(-360f, 360f)]
  public float extraRotation;

  public void Start()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    this.headBone = this.skeletonAnimation.Skeleton.FindBone("head");
    this.skeletonAnimation.UpdateLocal += new UpdateBonesDelegate(this.UpdateLocal);
  }

  public void UpdateLocal(ISkeletonAnimation skeletonRenderer)
  {
    this.headBone.Rotation += this.extraRotation;
  }

  public void OnMouseDown()
  {
    this.skeletonAnimation.Skeleton.SetSkin(this.girlSkin ? "goblin" : "goblingirl");
    this.skeletonAnimation.Skeleton.SetSlotsToSetupPose();
    this.girlSkin = !this.girlSkin;
    if (this.girlSkin)
    {
      this.skeletonAnimation.Skeleton.SetAttachment("right hand item", (string) null);
      this.skeletonAnimation.Skeleton.SetAttachment("left hand item", "spear");
    }
    else
      this.skeletonAnimation.Skeleton.SetAttachment("left hand item", "dagger");
  }
}
