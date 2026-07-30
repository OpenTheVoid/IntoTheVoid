// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpawnFromSkeletonDataExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpawnFromSkeletonDataExample : MonoBehaviour
{
  public SkeletonDataAsset skeletonDataAsset;
  [Range(0.0f, 100f)]
  public int count = 20;
  [SpineAnimation("", "skeletonDataAsset", true, false)]
  public string startingAnimation;

  private IEnumerator Start()
  {
    if (!((Object) this.skeletonDataAsset == (Object) null))
    {
      this.skeletonDataAsset.GetSkeletonData(false);
      yield return (object) new WaitForSeconds(1f);
      Spine.Animation spineAnimation = this.skeletonDataAsset.GetSkeletonData(false).FindAnimation(this.startingAnimation);
      for (int i = 0; i < this.count; ++i)
      {
        SkeletonAnimation sa = SkeletonAnimation.NewSkeletonAnimationGameObject(this.skeletonDataAsset);
        this.DoExtraStuff(sa, spineAnimation);
        sa.gameObject.name = i.ToString();
        yield return (object) new WaitForSeconds(0.125f);
      }
    }
  }

  private void DoExtraStuff(SkeletonAnimation sa, Spine.Animation spineAnimation)
  {
    sa.transform.localPosition = (Vector3) (Random.insideUnitCircle * 6f);
    sa.transform.SetParent(this.transform, false);
    if (spineAnimation == null)
      return;
    sa.Initialize(false);
    sa.AnimationState.SetAnimation(0, spineAnimation, true);
  }
}
