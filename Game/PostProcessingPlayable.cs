// Decompiled with JetBrains decompiler
// Type: PostProcessingPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyTimeline;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
public class PostProcessingPlayable : PlayableAsset
{
  [SerializeField]
  private List<PostProcessingProperty> postProcessing;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<PostProcessingBehavior> playable = ScriptPlayable<PostProcessingBehavior>.Create(graph);
    PostProcessingBehavior behaviour = playable.GetBehaviour();
    behaviour.postProcessingProperty = this.SettleData();
    Volume volume = Singleton<CutSceneManager>.instance.Volume;
    if ((bool) (Object) volume)
      behaviour.volume = volume;
    return (Playable) playable;
  }

  private Dictionary<string, Dictionary<string, FieldInfoProperty>> SettleData()
  {
    Dictionary<string, Dictionary<string, FieldInfoProperty>> dictionary1 = new Dictionary<string, Dictionary<string, FieldInfoProperty>>();
    if (this.postProcessing == null || this.postProcessing.Count == 0)
      return dictionary1;
    foreach (PostProcessingProperty processingProperty in this.postProcessing)
    {
      Dictionary<string, FieldInfoProperty> dictionary2 = new Dictionary<string, FieldInfoProperty>();
      foreach (FieldInfoProperty field in processingProperty.Fields)
        dictionary2.TryAdd(field.Name, field);
      dictionary1.TryAdd(processingProperty.VolumeComponent, dictionary2);
    }
    return dictionary1;
  }
}
