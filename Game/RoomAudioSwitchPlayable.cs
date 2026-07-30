// Decompiled with JetBrains decompiler
// Type: RoomAudioSwitchPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class RoomAudioSwitchPlayable : PlayableAsset
{
  public RoomType setLevelState;
  public int stateIndex;
  public bool playBool;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<RoomAudioSwitchBehavior> playable = ScriptPlayable<RoomAudioSwitchBehavior>.Create(graph);
    RoomAudioSwitchBehavior behaviour = playable.GetBehaviour();
    behaviour.SetLevelState = this.setLevelState;
    behaviour.StateIndex = this.stateIndex;
    behaviour.PlayBool = this.playBool;
    return (Playable) playable;
  }
}
