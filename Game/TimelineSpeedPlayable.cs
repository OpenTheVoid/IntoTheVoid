// Decompiled with JetBrains decompiler
// Type: TimelineSpeedPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TimelineSpeedPlayable : PlayableAsset
{
  [Header("QTE通用参数")]
  public QTEType qteType;
  public SkillType skillType;
  public float timeScale;
  public int iconID;
  public Vector2 iconPos;
  [Tooltip("持续时间(小于等于0则不限时)")]
  public float lastTime;
  [DisplayCondition("qteType", QTEType.MultipleClick, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("连点模式中每次点击增加的量")]
  public int clickSpeed;
  [DisplayCondition("qteType", QTEType.MultipleClick, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("连点模式中每帧减少的量")]
  public int reduceSpeed;
  [DisplayCondition("qteType", QTEType.Hold, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("长按持续时间")]
  public float holdTime;
  [DisplayCondition("qteType", QTEType.Hold, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("长按时Timeline播放速度")]
  public float holdSpeed = 1f;
  [DisplayCondition("qteType", QTEType.Hold, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("松开时Timeline回退速度")]
  public float invertSpeed = 1f;
  [Tooltip("是否显示限时条)")]
  public bool showLimit;

  private void OnValidate()
  {
    this.iconPos.x = Mathf.Clamp(this.iconPos.x, -1f, 1f);
    this.iconPos.y = Mathf.Clamp(this.iconPos.y, -1f, 1f);
    if ((double) this.holdTime != 0.0)
      return;
    this.holdTime = 0.01f;
  }

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<TimelineSpeedBehaviour> playable = ScriptPlayable<TimelineSpeedBehaviour>.Create(graph);
    TimelineSpeedBehaviour behaviour = playable.GetBehaviour();
    behaviour.QteType = this.qteType;
    behaviour.SkillType = this.skillType;
    behaviour.TimeScale = this.timeScale;
    behaviour.IconID = this.iconID;
    behaviour.IconPos = this.iconPos;
    behaviour.LastTime = this.lastTime;
    behaviour.ClickSpeed = this.clickSpeed;
    behaviour.ReduceSpeed = this.reduceSpeed;
    behaviour.HoldTime = this.holdTime;
    behaviour.HoldSpeed = this.holdSpeed;
    behaviour.InvertSpeed = this.invertSpeed;
    behaviour.ShowLimit = this.showLimit;
    return (Playable) playable;
  }
}
