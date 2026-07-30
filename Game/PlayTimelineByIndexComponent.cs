// Decompiled with JetBrains decompiler
// Type: PlayTimelineByIndexComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
public class PlayTimelineByIndexComponent : EntityComponentBase
{
  public SharedPInt Index;
  public SharedPBool Loop;
  public SharedPInt LoopStartTime;
  public SharedPInt LoopEndTime;
  protected CoroutineHandle timer;
  private static float TICK_TIME = 100f;

  public override void OnAwake(int uid) => this.Index?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PlayTimelineByIndexComponent byIndexComponent = ReferencePool.Acquire<PlayTimelineByIndexComponent>();
    byIndexComponent.Index = this.Index?.Copy();
    byIndexComponent.Loop = this.Loop?.Copy();
    byIndexComponent.LoopStartTime = this.LoopStartTime?.Copy();
    byIndexComponent.LoopEndTime = this.LoopEndTime?.Copy();
    return (IComponent) byIndexComponent;
  }

  public override void Clear()
  {
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool loop = this.Loop;
    if (loop != null)
      ((IReference) loop).Release();
    SharedPInt loopStartTime = this.LoopStartTime;
    if (loopStartTime != null)
      ((IReference) loopStartTime).Release();
    SharedPInt loopEndTime = this.LoopEndTime;
    if (loopEndTime == null)
      return;
    ((IReference) loopEndTime).Release();
  }

  public override bool OnEnter()
  {
    if (this.Index == null)
      return false;
    PlayableDirector timeline;
    if (Singleton<CutSceneManager>.instance.TryGetPlayable(this.Index.GetValue(), out timeline))
    {
      timeline.timeUpdateMode = DirectorUpdateMode.GameTime;
      SharedPBool loop = this.Loop;
      if ((loop != null ? (loop.Value ? 1 : 0) : 0) != 0)
      {
        timeline.time = (double) this.LoopStartTime.Value / 1000.0;
        this.timer = Timing.CallPeriodicallyAwake((float) int.MaxValue, PlayTimelineByIndexComponent.TICK_TIME / 1000f, (Action) (() =>
        {
          if (timeline.time <= (double) this.LoopEndTime.Value / 1000.0)
            return;
          timeline.time = (double) this.LoopStartTime.Value / 1000.0;
        }), segmen: MEC.Segment.LateUpdate);
      }
      List<string> enemyUIDs = new List<string>();
      SpawnerPerformerGroup performerGroup = Singleton<MapManager>.instance.activeRoom.performerGroup;
      foreach (PlayableBinding output in timeline.playableAsset.outputs)
      {
        if (output.streamName == "Camera Control Track")
        {
          foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
          {
            if (clip.asset is CameraControlPlayable)
              (clip.asset as CameraControlPlayable).thirdPerson = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
          }
        }
        if (output.streamName == "Playable Track")
        {
          foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
          {
            if (clip.asset is CharacterEventPlayable)
            {
              (clip.asset as CharacterEventPlayable).characterObject = (CharacterObject) Singleton<CharacterManager>.instance.CharacterObj;
              break;
            }
          }
        }
        if (output.streamName.StartsWith("P_") && (bool) (UnityEngine.Object) performerGroup)
        {
          string streamName = output.streamName;
          int length1 = streamName.Length;
          int startIndex = 2;
          int num = startIndex;
          int length2 = length1 - num;
          string uid = streamName.Substring(startIndex, length2);
          BeObject objectById = performerGroup.GetObjectById(uid);
          performerGroup.ShowObjectByID(uid);
          if ((bool) (UnityEngine.Object) objectById)
          {
            Animator component = objectById.transform.GetComponent<Animator>();
            timeline.SetGenericBinding(output.sourceObject, (UnityEngine.Object) component);
            enemyUIDs.Add(uid);
          }
          foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
          {
            if (clip.asset is CharacterEventPlayable)
              (clip.asset as CharacterEventPlayable).beObject = objectById;
          }
          Animator component1;
          if (objectById.transform.TryGetComponent<Animator>(out component1))
            TimelineManager.SetAnimatorCullingMode(component1, AnimatorCullingMode.AlwaysAnimate);
        }
        if (output.streamName == "Half Tone Event Track")
        {
          Volume volume = Singleton<CutSceneManager>.instance.Volume;
          if ((bool) (UnityEngine.Object) volume)
          {
            HalfTone component2;
            volume.profile.TryGet<HalfTone>(out component2);
            ColorAdjustments component3;
            volume.profile.TryGet<ColorAdjustments>(out component3);
            if ((bool) (UnityEngine.Object) component2 && (bool) (UnityEngine.Object) component3)
            {
              foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
              {
                if (clip.asset is HalfToneEventAsset)
                {
                  HalfToneEventAsset asset = clip.asset as HalfToneEventAsset;
                  asset.halfTone = component2;
                  asset.colorAdjustments = component3;
                }
              }
            }
          }
        }
      }
      timeline.stopped += (Action<PlayableDirector>) (temp =>
      {
        foreach (string uid in enemyUIDs)
          performerGroup.ShowObjectByID(uid, true);
        enemyUIDs.Clear();
        enemyUIDs = (List<string>) null;
      });
      timeline.Play();
    }
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool loop = this.Loop;
    if ((loop != null ? (loop.Value ? 1 : 0) : 0) != 0)
      Timing.KillCoroutines(this.timer);
    return true;
  }
}
