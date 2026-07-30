// Decompiled with JetBrains decompiler
// Type: GameObjectEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class GameObjectEventPlayable : PlayableAsset
{
  private GameObjectEventBehaviour _gameObjectEventBehaviour;
  public GameObjectEventEnum mode;
  [DisplayCondition("mode", GameObjectEventEnum.Custom, ConditionType.Equal, DisplayType.Hidden, null)]
  public Vector3 position;
  [DisplayCondition("mode", GameObjectEventEnum.Custom, ConditionType.Equal, DisplayType.Hidden, null)]
  public Quaternion rotation;
  [DisplayCondition("mode", GameObjectEventEnum.Enemy, ConditionType.Equal, DisplayType.Hidden, null)]
  public string enemyUID;
  public bool isActive = true;
  [NonSerialized]
  public GameObjectEventTrack track;
  public bool findChildByPath;
  [DisplayCondition("findChildByPath", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public string path;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<GameObjectEventBehaviour> playable = ScriptPlayable<GameObjectEventBehaviour>.Create(graph);
    GameObjectEventBehaviour behaviour = playable.GetBehaviour();
    this._gameObjectEventBehaviour = behaviour;
    behaviour.Target = this.GetTargetGameObject(graph, this.findChildByPath, this.path);
    behaviour.Mode = this.mode;
    behaviour.Position = this.position;
    behaviour.Rotation = this.rotation;
    behaviour.EnemyUID = this.enemyUID;
    behaviour.IsActive = this.isActive;
    return (Playable) playable;
  }

  private GameObject GetTargetGameObject(PlayableGraph graph, bool findChild, string childPath)
  {
    if (!graph.IsValid())
      return (GameObject) null;
    PlayableDirector resolver = graph.GetResolver() as PlayableDirector;
    if (!((UnityEngine.Object) resolver != (UnityEngine.Object) null) || !((UnityEngine.Object) this.track != (UnityEngine.Object) null) || !(resolver.GetGenericBinding((UnityEngine.Object) this.track) is GameObject genericBinding))
      return (GameObject) null;
    if (!findChild)
      return genericBinding;
    return genericBinding.transform.Find(childPath)?.gameObject;
  }
}
