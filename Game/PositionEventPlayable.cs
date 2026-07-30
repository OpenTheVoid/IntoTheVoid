// Decompiled with JetBrains decompiler
// Type: PositionEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
public class PositionEventPlayable : PlayableAsset
{
  [SerializeField]
  private ExposedReference<GameObject> targetObj;
  public TargetEnum mode;
  [DisplayCondition("mode", TargetEnum.Custom, ConditionType.Equal, DisplayType.Hidden, null)]
  public Vector3 position;
  [DisplayCondition("mode", TargetEnum.Custom, ConditionType.Equal, DisplayType.Hidden, null)]
  public Quaternion rotation;
  [DisplayCondition("mode", TargetEnum.Enemy, ConditionType.Equal, DisplayType.Hidden, null)]
  public string enemyUID;
  public bool isActive;
  [NonSerialized]
  public TimelineClip owningClip;
  public bool findChildByPath;
  [DisplayCondition("findChildByPath", true, ConditionType.Equal, DisplayType.Hidden, null)]
  public string path;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<PositionEventBehaviour> playable = ScriptPlayable<PositionEventBehaviour>.Create(graph);
    PositionEventBehaviour behaviour = playable.GetBehaviour();
    if (this.findChildByPath)
    {
      GameObject gameObject = this.targetObj.Resolve(graph.GetResolver());
      if ((bool) (UnityEngine.Object) gameObject)
        behaviour.targetObj = gameObject.transform.Find("path")?.gameObject;
    }
    else
      behaviour.targetObj = this.targetObj.Resolve(graph.GetResolver());
    behaviour.mode = this.mode;
    behaviour.position = this.position;
    behaviour.rotation = this.rotation;
    behaviour.enemyUID = this.enemyUID;
    behaviour.isActive = this.isActive;
    return (Playable) playable;
  }
}
