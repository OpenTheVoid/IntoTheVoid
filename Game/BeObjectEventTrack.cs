// Decompiled with JetBrains decompiler
// Type: BeObjectEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.58f, 0.8f, 0.8f)]
[TrackClipType(typeof (BeObjectEventPlayable))]
[TrackBindingType(typeof (BeObject))]
public class BeObjectEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<BeObjectEventBehaviour> playable = ScriptPlayable<BeObjectEventBehaviour>.Create(graph, inputCount);
    PlayableExtensions.SetInputCount<ScriptPlayable<BeObjectEventBehaviour>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
    {
      if (clip.asset is BeObjectEventPlayable asset)
        asset.track = this;
    }
    return (Playable) playable;
  }
}
