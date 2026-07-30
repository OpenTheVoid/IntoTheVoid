// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMaterialsEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.58f, 0.8f, 0.8f)]
[TrackClipType(typeof (SkinnedMaterialsEventPlayable))]
[TrackBindingType(typeof (SkinnedMeshRenderer))]
public class SkinnedMaterialsEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<SkinnedMaterialsEventBehaviour> playable = ScriptPlayable<SkinnedMaterialsEventBehaviour>.Create(graph, inputCount);
    PlayableExtensions.SetInputCount<ScriptPlayable<SkinnedMaterialsEventBehaviour>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
    {
      if (clip.asset is SkinnedMaterialsEventPlayable asset)
        asset.Track = this;
    }
    return (Playable) playable;
  }
}
