// Decompiled with JetBrains decompiler
// Type: AudioEventAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
public class AudioEventAsset : PlayableAsset
{
  public int voiceResID;
  public ExposedReference<GameObject> musicEmitter;
  [NonSerialized]
  public TimelineClip owningClip;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<AudioEventBehaviour> playable = ScriptPlayable<AudioEventBehaviour>.Create(graph);
    AudioEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.voiceResID = this.voiceResID;
    behaviour.musicEmitter = this.musicEmitter.Resolve(graph.GetResolver());
    return (Playable) playable;
  }

  private static IEnumerable GetAudioID()
  {
    ValueDropdownList<int> audioId = new ValueDropdownList<int>();
    foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
    {
      if (resourceSht.ResourceType == ResourceType.Audio)
        audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
    }
    return (IEnumerable) audioId;
  }
}
