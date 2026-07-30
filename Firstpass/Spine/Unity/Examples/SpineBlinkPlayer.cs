// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineBlinkPlayer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineBlinkPlayer : MonoBehaviour
{
  private const int BlinkTrack = 1;
  public AnimationReferenceAsset blinkAnimation;
  public float minimumDelay = 0.15f;
  public float maximumDelay = 3f;

  private IEnumerator Start()
  {
    SpineBlinkPlayer spineBlinkPlayer = this;
    SkeletonAnimation skeletonAnimation = spineBlinkPlayer.GetComponent<SkeletonAnimation>();
    if (!((Object) skeletonAnimation == (Object) null))
    {
      while (true)
      {
        skeletonAnimation.AnimationState.SetAnimation(1, (Spine.Animation) spineBlinkPlayer.blinkAnimation, false);
        yield return (object) new WaitForSeconds(Random.Range(spineBlinkPlayer.minimumDelay, spineBlinkPlayer.maximumDelay));
      }
    }
  }
}
