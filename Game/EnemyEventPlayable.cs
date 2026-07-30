// Decompiled with JetBrains decompiler
// Type: EnemyEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class EnemyEventPlayable : PlayableAsset
{
  public string enemyUID;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<EnemyEventBehaviour> playable = ScriptPlayable<EnemyEventBehaviour>.Create(graph);
    EnemyEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.enemyUID = this.enemyUID;
    behaviour.playableDirector = owner.transform.GetComponentInChildren<PlayableDirector>();
    return (Playable) playable;
  }
}
