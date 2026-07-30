// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyBeginnerView
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyBeginnerView : MonoBehaviour
{
  [Header("Components")]
  public SpineboyBeginnerModel model;
  public SkeletonAnimation skeletonAnimation;
  public AnimationReferenceAsset run;
  public AnimationReferenceAsset idle;
  public AnimationReferenceAsset shoot;
  public AnimationReferenceAsset jump;
  public EventDataReferenceAsset footstepEvent;
  [Header("Audio")]
  public float footstepPitchOffset = 0.2f;
  public float gunsoundPitchOffset = 0.13f;
  public AudioSource footstepSource;
  public AudioSource gunSource;
  public AudioSource jumpSource;
  [Header("Effects")]
  public ParticleSystem gunParticles;
  private SpineBeginnerBodyState previousViewState;

  private void Start()
  {
    if ((UnityEngine.Object) this.skeletonAnimation == (UnityEngine.Object) null)
      return;
    this.model.ShootEvent += new Action(this.PlayShoot);
    this.skeletonAnimation.AnimationState.Event += new Spine.AnimationState.TrackEntryEventDelegate(this.HandleEvent);
  }

  private void HandleEvent(TrackEntry trackEntry, Spine.Event e)
  {
    if (e.Data != this.footstepEvent.EventData)
      return;
    this.PlayFootstepSound();
  }

  private void Update()
  {
    if ((UnityEngine.Object) this.skeletonAnimation == (UnityEngine.Object) null || (UnityEngine.Object) this.model == (UnityEngine.Object) null)
      return;
    if ((double) this.skeletonAnimation.skeleton.ScaleX < 0.0 != this.model.facingLeft)
      this.Turn(this.model.facingLeft);
    SpineBeginnerBodyState state = this.model.state;
    if (this.previousViewState != state)
      this.PlayNewStableAnimation();
    this.previousViewState = state;
  }

  private void PlayNewStableAnimation()
  {
    SpineBeginnerBodyState state = this.model.state;
    if (this.previousViewState == SpineBeginnerBodyState.Jumping && state != SpineBeginnerBodyState.Jumping)
      this.PlayFootstepSound();
    Spine.Animation animation;
    if (state == SpineBeginnerBodyState.Jumping)
    {
      this.jumpSource.Play();
      animation = (Spine.Animation) this.jump;
    }
    else
      animation = state != SpineBeginnerBodyState.Running ? (Spine.Animation) this.idle : (Spine.Animation) this.run;
    this.skeletonAnimation.AnimationState.SetAnimation(0, animation, true);
  }

  private void PlayFootstepSound()
  {
    this.footstepSource.Play();
    this.footstepSource.pitch = this.GetRandomPitch(this.footstepPitchOffset);
  }

  [ContextMenu("Check Tracks")]
  private void CheckTracks()
  {
    Spine.AnimationState animationState = this.skeletonAnimation.AnimationState;
    Debug.Log((object) animationState.GetCurrent(0));
    Debug.Log((object) animationState.GetCurrent(1));
  }

  public void PlayShoot()
  {
    TrackEntry trackEntry = this.skeletonAnimation.AnimationState.SetAnimation(1, (Spine.Animation) this.shoot, false);
    trackEntry.AttachmentThreshold = 1f;
    trackEntry.MixDuration = 0.0f;
    this.skeletonAnimation.state.AddEmptyAnimation(1, 0.5f, 0.1f).AttachmentThreshold = 1f;
    this.gunSource.pitch = this.GetRandomPitch(this.gunsoundPitchOffset);
    this.gunSource.Play();
    this.gunParticles.Play();
  }

  public void Turn(bool facingLeft)
  {
    this.skeletonAnimation.Skeleton.ScaleX = facingLeft ? -1f : 1f;
  }

  public float GetRandomPitch(float maxPitchOffset)
  {
    return 1f + UnityEngine.Random.Range(-maxPitchOffset, maxPitchOffset);
  }
}
