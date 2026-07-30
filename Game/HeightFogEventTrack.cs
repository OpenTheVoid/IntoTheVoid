// Decompiled with JetBrains decompiler
// Type: HeightFogEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AtmosphericHeightFog;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.0f, 0.0f, 0.0f)]
[TrackClipType(typeof (HeightFogEventPlayable))]
[TrackBindingType(typeof (HeightFogGlobal))]
public class HeightFogEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<HeightFogEventBehavior> playable = ScriptPlayable<HeightFogEventBehavior>.Create(graph, inputCount);
    PlayableExtensions.SetInputCount<ScriptPlayable<HeightFogEventBehavior>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
    {
      if (clip.asset is HeightFogEventPlayable asset)
        asset.track = this;
    }
    return (Playable) playable;
  }
}
