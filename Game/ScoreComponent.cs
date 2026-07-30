// Decompiled with JetBrains decompiler
// Type: ScoreComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Guirao.UltimateTextDamage;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ScoreComponent : InteractionComponentBase
{
  [SerializeField]
  private int score = 1;
  [SerializeField]
  private ScoreComponent.ScoreTriggerEvent triggerEvent;
  [SerializeField]
  private List<ScoreComponent.HurtBoxScore> HurtBoxScores;
  private Dictionary<BeUnit, Action> OnUnitDieAction;

  private static string TriggerEventNameToString(ScoreComponent.ScoreTriggerEvent e)
  {
    if (e == ScoreComponent.ScoreTriggerEvent.OnCreate)
      return "OnEntityCreate";
    return e == ScoreComponent.ScoreTriggerEvent.OnDestroy ? "OnEntityDestroy" : "";
  }

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (this.triggerEvent == ScoreComponent.ScoreTriggerEvent.None)
    {
      LogManager.LogError("@策划 ScoreComponent：未设置触发事件");
    }
    else
    {
      if (this.triggerEvent == ScoreComponent.ScoreTriggerEvent.OnCreate)
      {
        Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) beUnit, ScoreComponent.TriggerEventNameToString(this.triggerEvent), new Action<EntityUnit>(this.AddScore));
      }
      else
      {
        if (this.OnUnitDieAction == null)
          this.OnUnitDieAction = new Dictionary<BeUnit, Action>();
        this.OnUnitDieAction[beUnit] = (Action) (() =>
        {
          this.AddScore(beUnit);
          Opsive.Shared.Events.EventHandler.UnregisterEvent((object) beUnit, "OnDeath", this.OnUnitDieAction[beUnit]);
          this.OnUnitDieAction.Remove(beUnit);
        });
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) beUnit, "OnDeath", this.OnUnitDieAction[beUnit]);
      }
      if (this.HurtBoxScores == null || this.HurtBoxScores.Count <= 0)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) beUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
    }
  }

  public override void UnInit(BeUnit beUnit)
  {
    if (this.triggerEvent == ScoreComponent.ScoreTriggerEvent.None)
      return;
    if (this.triggerEvent == ScoreComponent.ScoreTriggerEvent.OnCreate)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) beUnit, ScoreComponent.TriggerEventNameToString(this.triggerEvent), new Action<EntityUnit>(this.AddScore));
    else if (this.OnUnitDieAction.ContainsKey(beUnit))
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) beUnit, "OnDeath", this.OnUnitDieAction[beUnit]);
      this.OnUnitDieAction.Remove(beUnit);
    }
    if (this.HurtBoxScores == null || this.HurtBoxScores.Count <= 0)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) beUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
  }

  private void WeaknessBreakEventFun(BeAttachPointUnit weakUnit)
  {
    BeUnit attacker = weakUnit.LastDamageInfo.Attacker;
    if ((attacker != null ? attacker.UID : 0) != Singleton<CharacterManager>.instance.Character.UID)
      return;
    string name = weakUnit.BeHitBox.name;
    ScoreComponent.HurtBoxScore hurtBoxScore = this.HurtBoxScores.Find((Predicate<ScoreComponent.HurtBoxScore>) (x => x.hurtBoxName == name));
    if (hurtBoxScore.hurtBoxScore == 0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Score", hurtBoxScore.hurtBoxScore, 1, 0, 0, 0);
    Vector3 textPos = weakUnit.BeHitBox.GetPosition() + new Vector3(0.0f, 0.8f, 0.0f);
    if (hurtBoxScore.hurtBoxScore > 0)
      UltimateTextDamageManager.ShowOnceScore(textPos, (float) hurtBoxScore.hurtBoxScore, "scoreCritical");
    else
      UltimateTextDamageManager.ShowOnceScore(textPos, (float) hurtBoxScore.hurtBoxScore, "scoreWarning");
  }

  private void AddScore(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Score", this.score, 0, 0, 0, 0);
    if ((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || (UnityEngine.Object) beUnit.beObject.HurtBox == (UnityEngine.Object) null)
      return;
    Vector3 textPos = beUnit.beObject.HurtBox.GetPosition() + new Vector3(0.0f, 0.8f, 0.0f);
    if (this.score > 0)
      UltimateTextDamageManager.ShowOnceScore(textPos, (float) this.score, "scoreNormal");
    else
      UltimateTextDamageManager.ShowOnceScore(textPos, (float) this.score, "scoreWarning");
  }

  public enum ScoreTriggerEvent
  {
    None,
    OnCreate,
    OnDestroy,
  }

  [Serializable]
  private struct HurtBoxScore
  {
    [SerializeField]
    public int hurtBoxScore;
    [SerializeField]
    public string hurtBoxName;
  }
}
