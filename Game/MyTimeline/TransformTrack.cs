// Decompiled with JetBrains decompiler
// Type: MyTimeline.TransformTrack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
namespace MyTimeline;

[TrackColor(0.2f, 0.8f, 0.2f)]
[TrackClipType(typeof (TransformClip))]
[TrackBindingType(typeof (Transform))]
public class TransformTrack : TrackAsset
{
  public string objectReferencePath;

  public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
  {
    if (!string.IsNullOrEmpty(this.objectReferencePath) && (Object) go != (Object) null)
    {
      PlayableDirector component = go.GetComponent<PlayableDirector>();
      if ((Object) component != (Object) null && component.GetGenericBinding((Object) this) == (Object) null)
      {
        Transform parent = go.transform.parent;
        if ((bool) (Object) parent)
        {
          Transform transform = parent.Find(this.objectReferencePath);
          if ((bool) (Object) transform)
            component.SetGenericBinding((Object) this, (Object) transform);
        }
      }
    }
    return (Playable) ScriptPlayable<TransformMixerBehaviour>.Create(graph, inputCount);
  }
}
