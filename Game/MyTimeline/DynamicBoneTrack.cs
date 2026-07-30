// Decompiled with JetBrains decompiler
// Type: MyTimeline.DynamicBoneTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof (DynamicBoneClip))]
[TrackBindingType(typeof (DynamicBone))]
public class DynamicBoneTrack : TrackAsset
{
  public string objectReferencePath;

  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    return (Playable) ScriptPlayable<DynamicBoneMixerBehaviour>.Create(graph, inputCount);
  }
}
