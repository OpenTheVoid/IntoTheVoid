// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.VolumeTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class VolumeTrackHandler : BaseTrackBindingHandler
{
  private static readonly HashSet<string> SupportedTracks = new HashSet<string>()
  {
    "Half Tone Event Track",
    "Radial Blur Event Track",
    "Post Out Line Event Track",
    "Bloom Event Track"
  };

  public override bool CanHandle(string streamName)
  {
    return VolumeTrackHandler.SupportedTracks.Contains(streamName);
  }

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    Volume volume = Singleton<CutSceneManager>.instance.Volume;
    if ((Object) volume == (Object) null || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    VolumeProfile profile = volume.profile;
    HalfTone component1;
    bool flag1 = profile.TryGet<HalfTone>(out component1);
    ColorAdjustments component2;
    bool flag2 = profile.TryGet<ColorAdjustments>(out component2);
    RadialBlur component3;
    bool flag3 = profile.TryGet<RadialBlur>(out component3);
    PostOutLine component4;
    bool flag4 = profile.TryGet<PostOutLine>(out component4);
    foreach (TimelineClip clip in sourceObject.GetClips())
    {
      switch (clip.asset)
      {
        case HalfToneEventAsset halfToneEventAsset:
          if (flag1 | flag2)
          {
            if (flag1)
              halfToneEventAsset.halfTone = component1;
            if (flag2)
            {
              halfToneEventAsset.colorAdjustments = component2;
              continue;
            }
            continue;
          }
          continue;
        case RadialBlurEventPlayable blurEventPlayable:
          if (flag3)
          {
            blurEventPlayable.radialBlur = component3;
            continue;
          }
          continue;
        case PostOutLineEventPlayable lineEventPlayable:
          if (flag4)
          {
            lineEventPlayable.postOutLine = component4;
            continue;
          }
          continue;
        default:
          continue;
      }
    }
    if (playable.GetGenericBinding(bind.sourceObject) == (Object) null)
      playable.SetGenericBinding(bind.sourceObject, (Object) volume);
    return true;
  }
}
