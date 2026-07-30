// Decompiled with JetBrains decompiler
// Type: TPS.Runtime.EnterPlayTimelineTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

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
namespace TPS.Runtime;

public class EnterPlayTimelineTrigger : MonoBehaviour
{
  [SerializeField]
  private PlayableDirector _timelineDirector;
  private bool _hasTriggered;

  public void OnTriggerEnter(Collider other)
  {
    if (this._hasTriggered || !(bool) (UnityEngine.Object) this._timelineDirector)
      return;
    HurtBox component1 = other.GetComponent<HurtBox>();
    if ((UnityEngine.Object) component1 == (UnityEngine.Object) null || !(component1.TryGetOwnerBeObject()?.beUnit is CharacterUnit))
      return;
    List<string> enemyUIDs = new List<string>();
    SpawnerPerformerGroup performerGroup = Singleton<MapManager>.instance.activeRoom.performerGroup;
    foreach (PlayableBinding output in this._timelineDirector.playableAsset.outputs)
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
          Animator component2 = objectById.transform.GetComponent<Animator>();
          this._timelineDirector.SetGenericBinding(output.sourceObject, (UnityEngine.Object) component2);
          enemyUIDs.Add(uid);
        }
        foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
        {
          if (clip.asset is CharacterEventPlayable)
            (clip.asset as CharacterEventPlayable).beObject = objectById;
        }
        Animator component3;
        if (objectById.transform.TryGetComponent<Animator>(out component3))
          TimelineManager.SetAnimatorCullingMode(component3, AnimatorCullingMode.AlwaysAnimate);
      }
      if (output.streamName == "Half Tone Event Track")
      {
        Volume volume = Singleton<CutSceneManager>.instance.Volume;
        if ((bool) (UnityEngine.Object) volume)
        {
          HalfTone component4;
          volume.profile.TryGet<HalfTone>(out component4);
          ColorAdjustments component5;
          volume.profile.TryGet<ColorAdjustments>(out component5);
          if ((bool) (UnityEngine.Object) component4 && (bool) (UnityEngine.Object) component5)
          {
            foreach (TimelineClip clip in (output.sourceObject as TrackAsset).GetClips())
            {
              if (clip.asset is HalfToneEventAsset)
              {
                HalfToneEventAsset asset = clip.asset as HalfToneEventAsset;
                asset.halfTone = component4;
                asset.colorAdjustments = component5;
              }
            }
          }
        }
      }
    }
    this._timelineDirector.stopped += (Action<PlayableDirector>) (temp =>
    {
      foreach (string uid in enemyUIDs)
        performerGroup.ShowObjectByID(uid, true);
      enemyUIDs.Clear();
      enemyUIDs = (List<string>) null;
    });
    this._timelineDirector.Play();
    this._hasTriggered = true;
  }
}
