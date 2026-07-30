// Decompiled with JetBrains decompiler
// Type: MyTimeline.DepthOfFieldEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.485f, 0.25f, 0.117f)]
[TrackClipType(typeof (DepthOfFieldEventPlayable))]
public class DepthOfFieldEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<DepthOfFieldEventBehaviour> playable = ScriptPlayable<DepthOfFieldEventBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<DepthOfFieldEventBehaviour>>(playable, inputCount);
    DepthOfField depthOfField = DepthOfFieldEventTrack.GetDepthOfField();
    foreach (TimelineClip clip in this.GetClips())
    {
      DepthOfFieldEventPlayable asset = clip.asset as DepthOfFieldEventPlayable;
      if ((bool) (Object) asset)
        asset.depthOfField = depthOfField;
    }
    return (Playable) playable;
  }

  private static DepthOfField GetDepthOfField()
  {
    Volume volume = Singleton<CutSceneManager>.GetInstance().Volume;
    if ((Object) volume == (Object) null || (Object) volume.profile == (Object) null)
      return (DepthOfField) null;
    DepthOfField component;
    volume.profile.TryGet<DepthOfField>(out component);
    return component;
  }
}
