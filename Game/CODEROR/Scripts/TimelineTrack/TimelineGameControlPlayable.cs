// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TimelineTrack.TimelineGameControlPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace CODEROR.Scripts.TimelineTrack;

public class TimelineGameControlPlayable : PlayableAsset
{
  public bool globalPause;
  public bool globalResume;
  public bool cameraResume;
  public bool charaPause;
  [DisplayCondition("charaPause", false, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool charaResume;
  public bool enemyBTPause;
  [DisplayCondition("enemyBTPause", false, ConditionType.Equal, DisplayType.Hidden, null)]
  public bool enemyBTResume;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<TimelineGameControlBehaviour> playable = ScriptPlayable<TimelineGameControlBehaviour>.Create(graph);
    TimelineGameControlBehaviour behaviour = playable.GetBehaviour();
    behaviour.GlobalPause = this.globalPause;
    behaviour.GlobalResume = this.globalResume;
    behaviour.CameraResume = this.cameraResume;
    behaviour.CharaPause = this.charaPause;
    behaviour.CharaResume = this.charaResume;
    behaviour.EnemyBTPause = this.enemyBTPause;
    behaviour.EnemyBTResume = this.enemyBTResume;
    behaviour.PlayableDirector = GameObjectExtensions.GetCachedComponent<PlayableDirector>(owner);
    return (Playable) playable;
  }
}
