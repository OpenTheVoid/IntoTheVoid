// Decompiled with JetBrains decompiler
// Type: LightmapEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using System;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class LightmapEventPlayable : PlayableAsset
{
  private LightmapEventBehavior _lightmapEventBehavior;
  [NonSerialized]
  public LightmapEventTrack track;
  public bool isActive;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<LightmapEventBehavior> playable = ScriptPlayable<LightmapEventBehavior>.Create(graph);
    LightmapEventBehavior behaviour = playable.GetBehaviour();
    this._lightmapEventBehavior = behaviour;
    behaviour.PrefabLightmapData = this.GetPrefabLightmapData(graph);
    behaviour.IsActive = this.isActive;
    return (Playable) playable;
  }

  private PrefabLightmapData GetPrefabLightmapData(PlayableGraph graph)
  {
    if (!graph.IsValid())
      return (PrefabLightmapData) null;
    PlayableDirector resolver = graph.GetResolver() as PlayableDirector;
    return (UnityEngine.Object) resolver == (UnityEngine.Object) null || (UnityEngine.Object) this.track == (UnityEngine.Object) null ? (PrefabLightmapData) null : resolver.GetGenericBinding((UnityEngine.Object) this.track) as PrefabLightmapData;
  }
}
