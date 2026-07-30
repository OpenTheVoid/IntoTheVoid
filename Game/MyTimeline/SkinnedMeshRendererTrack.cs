// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMeshRendererTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.6f, 0.4f, 0.7f)]
[TrackClipType(typeof (SkinnedMeshRendererClip))]
[TrackBindingType(typeof (SkinnedMeshRenderer))]
public class SkinnedMeshRendererTrack : TrackAsset
{
  public string objectReferencePath;

  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    return (Playable) ScriptPlayable<SkinnedMeshRendererMixerBehaviour>.Create(graph, inputCount);
  }
}
