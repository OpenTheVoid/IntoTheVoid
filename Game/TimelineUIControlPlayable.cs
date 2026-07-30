// Decompiled with JetBrains decompiler
// Type: TimelineUIControlPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TimelineUIControlPlayable : PlayableAsset
{
  public bool closeUI;
  public bool openUI;
  public bool closeCF2UI;
  public bool openCF2UI;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<TimelineUIControlBehaviour> playable = ScriptPlayable<TimelineUIControlBehaviour>.Create(graph);
    TimelineUIControlBehaviour behaviour = playable.GetBehaviour();
    behaviour.closeUI = this.closeUI;
    behaviour.openUI = this.openUI;
    behaviour.closeCF2UI = this.closeCF2UI;
    behaviour.openCF2UI = this.openCF2UI;
    return (Playable) playable;
  }
}
