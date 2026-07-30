// Decompiled with JetBrains decompiler
// Type: HeightFogEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AtmosphericHeightFog;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class HeightFogEventPlayable : PlayableAsset
{
  private HeightFogEventBehavior _heightFogEventBehavior;
  [NonSerialized]
  public HeightFogEventTrack track;
  public bool isActive;
  public bool setAdvanced;
  [DisplayCondition("setAdvanced", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool manualPositionAndScale;
  [DisplayCondition("setAdvanced", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public int renderPriority;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<HeightFogEventBehavior> playable = ScriptPlayable<HeightFogEventBehavior>.Create(graph);
    HeightFogEventBehavior behaviour = playable.GetBehaviour();
    this._heightFogEventBehavior = behaviour;
    HeightFogGlobal heightFogGlobal;
    if (this.TryGetHeightFogGlobal(graph, out heightFogGlobal))
    {
      behaviour.IsDefault = false;
      behaviour.HeightFogGlobal = heightFogGlobal;
    }
    else
    {
      behaviour.IsDefault = true;
      behaviour.HeightFogGlobal = Singleton<MapManager>.instance.activeRoom?.DefaultFogGlobal;
    }
    behaviour.IsActive = this.isActive;
    behaviour.SetAdvanced = this.setAdvanced;
    behaviour.ManualPositionAndScale = this.manualPositionAndScale;
    behaviour.RenderPriority = this.renderPriority;
    return (Playable) playable;
  }

  private bool TryGetHeightFogGlobal(PlayableGraph graph, out HeightFogGlobal heightFogGlobal)
  {
    heightFogGlobal = (HeightFogGlobal) null;
    if (!graph.IsValid())
      return false;
    PlayableDirector resolver = graph.GetResolver() as PlayableDirector;
    if ((UnityEngine.Object) resolver == (UnityEngine.Object) null || (UnityEngine.Object) this.track == (UnityEngine.Object) null)
      return false;
    UnityEngine.Object genericBinding = resolver.GetGenericBinding((UnityEngine.Object) this.track);
    if (genericBinding == (UnityEngine.Object) null)
      return false;
    heightFogGlobal = genericBinding as HeightFogGlobal;
    return true;
  }
}
