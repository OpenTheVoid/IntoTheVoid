// Decompiled with JetBrains decompiler
// Type: HalfToneEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.485f, 0.0f, 0.485f)]
[TrackClipType(typeof (HalfToneEventAsset))]
[TrackBindingType(typeof (GameObject))]
public class HalfToneEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<HalfToneEventBehavior> playable = ScriptPlayable<HalfToneEventBehavior>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<HalfToneEventBehavior>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
      (clip.asset as HalfToneEventAsset).owningClip = clip;
    return (Playable) playable;
  }
}
