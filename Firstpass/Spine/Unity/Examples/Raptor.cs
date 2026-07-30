// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.Raptor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class Raptor : MonoBehaviour
{
  public AnimationReferenceAsset walk;
  public AnimationReferenceAsset gungrab;
  public AnimationReferenceAsset gunkeep;
  private SkeletonAnimation skeletonAnimation;

  private void Start()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    this.StartCoroutine(this.GunGrabRoutine());
  }

  private IEnumerator GunGrabRoutine()
  {
    this.skeletonAnimation.AnimationState.SetAnimation(0, (Spine.Animation) this.walk, true);
    while (true)
    {
      yield return (object) new WaitForSeconds(Random.Range(0.5f, 3f));
      this.skeletonAnimation.AnimationState.SetAnimation(1, (Spine.Animation) this.gungrab, false);
      yield return (object) new WaitForSeconds(Random.Range(0.5f, 3f));
      this.skeletonAnimation.AnimationState.SetAnimation(1, (Spine.Animation) this.gunkeep, false);
    }
  }
}
