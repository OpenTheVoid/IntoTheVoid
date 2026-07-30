// Decompiled with JetBrains decompiler
// Type: LightmapEventTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[TrackColor(0.0f, 0.0f, 0.0f)]
[TrackClipType(typeof (LightmapEventPlayable))]
[TrackBindingType(typeof (PrefabLightmapData))]
public class LightmapEventTrack : TrackAsset
{
  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    ScriptPlayable<LightmapEventBehavior> playable = ScriptPlayable<LightmapEventBehavior>.Create(graph, inputCount);
    PlayableExtensions.SetInputCount<ScriptPlayable<LightmapEventBehavior>>(playable, inputCount);
    foreach (TimelineClip clip in this.GetClips())
    {
      if (clip.asset is LightmapEventPlayable asset)
        asset.track = this;
    }
    return (Playable) playable;
  }
}
