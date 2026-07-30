// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMaterialsEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
namespace MyTimeline;

public class SkinnedMaterialsEventPlayable : PlayableAsset
{
  public SerializedDictionary<int, Material> materials = new SerializedDictionary<int, Material>();
  [NonSerialized]
  public SkinnedMaterialsEventTrack Track;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<SkinnedMaterialsEventBehaviour> playable = ScriptPlayable<SkinnedMaterialsEventBehaviour>.Create(graph);
    SkinnedMaterialsEventBehaviour behaviour = playable.GetBehaviour();
    SkinnedMeshRenderer skinnedMeshRenderer = SkinnedMaterialsEventPlayable.GetSkinnedMeshRenderer(graph, this.Track);
    if ((bool) (UnityEngine.Object) skinnedMeshRenderer)
    {
      behaviour.SkinnedMeshRenderer = skinnedMeshRenderer;
      behaviour.FaceTransForm = SkinnedMaterialsEventPlayable.GetFaceTransForm(skinnedMeshRenderer.gameObject);
    }
    behaviour.Materials = (Dictionary<int, Material>) this.materials;
    return (Playable) playable;
  }

  private static SkinnedMeshRenderer GetSkinnedMeshRenderer(
    PlayableGraph graph,
    SkinnedMaterialsEventTrack track)
  {
    if (!graph.IsValid())
      return (SkinnedMeshRenderer) null;
    PlayableDirector resolver = graph.GetResolver() as PlayableDirector;
    return (UnityEngine.Object) resolver == (UnityEngine.Object) null || (UnityEngine.Object) track == (UnityEngine.Object) null ? (SkinnedMeshRenderer) null : resolver.GetGenericBinding((UnityEngine.Object) track) as SkinnedMeshRenderer;
  }

  private static FaceTransForm GetFaceTransForm(GameObject gameObject)
  {
    return (bool) (UnityEngine.Object) gameObject ? GameObjectExtensions.GetCachedComponent<FaceTransForm>(gameObject) : (FaceTransForm) null;
  }
}
