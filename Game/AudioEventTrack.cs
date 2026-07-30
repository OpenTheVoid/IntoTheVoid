// Decompiled with JetBrains decompiler
// Type: AudioEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.78f, 0.88f, 0.27f)]
[TrackClipType(typeof (AudioEventAsset))]
[TrackBindingType(typeof (GameObject))]
public class AudioEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<AudioEventBehaviour> playable = ScriptPlayable<AudioEventBehaviour>.Create(graph);
    PlayableExtensions.SetInputCount<ScriptPlayable<AudioEventBehaviour>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
      (clip.asset as AudioEventAsset).owningClip = clip;
    return (Playable) playable;
  }
}
