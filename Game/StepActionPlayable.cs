// Decompiled with JetBrains decompiler
// Type: StepActionPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class StepActionPlayable : PlayableAsset
{
  public ActionTag actionTag;
  public int val1;
  public int val2;
  public int val3;
  public int val4;
  public int val5;
  public int val6;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<StepActionBehaviour> playable = ScriptPlayable<StepActionBehaviour>.Create(graph);
    StepActionBehaviour behaviour = playable.GetBehaviour();
    behaviour.Tag = this.actionTag;
    behaviour.Val1 = this.val1;
    behaviour.Val2 = this.val2;
    behaviour.Val3 = this.val3;
    behaviour.Val4 = this.val4;
    behaviour.Val5 = this.val5;
    behaviour.Val6 = this.val6;
    return (Playable) playable;
  }
}
