// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.HandleEventWithAudioExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class HandleEventWithAudioExample : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  [SpineEvent("", "skeletonAnimation", true, true, false)]
  public string eventName;
  [Space]
  public AudioSource audioSource;
  public AudioClip audioClip;
  public float basePitch = 1f;
  public float randomPitchOffset = 0.1f;
  [Space]
  public bool logDebugMessage;
  private EventData eventData;

  private void OnValidate()
  {
    if ((Object) this.skeletonAnimation == (Object) null)
      this.GetComponent<SkeletonAnimation>();
    if (!((Object) this.audioSource == (Object) null))
      return;
    this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    if ((Object) this.audioSource == (Object) null || (Object) this.skeletonAnimation == (Object) null)
      return;
    this.skeletonAnimation.Initialize(false);
    if (!this.skeletonAnimation.valid)
      return;
    this.eventData = this.skeletonAnimation.Skeleton.Data.FindEvent(this.eventName);
    this.skeletonAnimation.AnimationState.Event += new Spine.AnimationState.TrackEntryEventDelegate(this.HandleAnimationStateEvent);
  }

  private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
  {
    if (this.logDebugMessage)
      Debug.Log((object) ("Event fired! " + e.Data.Name));
    if (this.eventData != e.Data)
      return;
    this.Play();
  }

  public void Play()
  {
    this.audioSource.pitch = this.basePitch + Random.Range(-this.randomPitchOffset, this.randomPitchOffset);
    this.audioSource.clip = this.audioClip;
    this.audioSource.Play();
  }
}
