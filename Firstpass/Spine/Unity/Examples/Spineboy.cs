// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.Spineboy
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class Spineboy : MonoBehaviour
{
  private SkeletonAnimation skeletonAnimation;

  public void Start()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    Spine.AnimationState animationState = this.skeletonAnimation.AnimationState;
    animationState.Event += new Spine.AnimationState.TrackEntryEventDelegate(this.HandleEvent);
    animationState.End += (Spine.AnimationState.TrackEntryDelegate) (entry => Debug.Log((object) ("start: " + entry.TrackIndex.ToString())));
    animationState.AddAnimation(0, "jump", false, 2f);
    animationState.AddAnimation(0, "run", true, 0.0f);
  }

  private void HandleEvent(TrackEntry trackEntry, Spine.Event e)
  {
    Debug.Log((object) $"{trackEntry.TrackIndex.ToString()} {trackEntry.Animation.Name}: event {e?.ToString()}, {e.Int.ToString()}");
  }

  public void OnMouseDown()
  {
    this.skeletonAnimation.AnimationState.SetAnimation(0, "jump", false);
    this.skeletonAnimation.AnimationState.AddAnimation(0, "run", true, 0.0f);
  }
}
