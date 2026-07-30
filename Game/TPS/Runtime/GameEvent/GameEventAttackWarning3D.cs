// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAttackWarning3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;



#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventAttackWarning3D : IGameEvent
{
  private const int resID = 61232508;
  private BeUnit _beUnit;
  private List<GameEventAttackWarning3D.AttackWarning> attackWarningData;
  private CoroutineHandle handle;

  public override string GameEventTag => nameof (GameEventAttackWarning3D);

  public override void Init(BaseUnit receiver)
  {
    this.target = receiver;
    this._beUnit = receiver as BeUnit;
    if (this._beUnit == null)
      return;
    this.attackWarningData = new List<GameEventAttackWarning3D.AttackWarning>();
    if (!LevelManager.InCity)
    {
      for (int index = 0; index < 5; ++index)
        EntityExtension.PreloadCommonEntity(61232508);
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase, float>((object) this._beUnit, "GameEventEnemyAttacking", new Action<SkillUnitBase, float>(this.EventListenImplement));
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateAttackWarningData), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    if (this._beUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase, float>((object) this._beUnit, "GameEventEnemyAttacking", new Action<SkillUnitBase, float>(this.EventListenImplement));
    this.RemoveAllAttackWarningData();
    Timing.KillCoroutines(this.handle);
  }

  private void EventListenImplement(SkillUnitBase skillUnit, float duration)
  {
    this.TakeAttackWarning(skillUnit, duration);
  }

  private void TakeAttackWarning(SkillUnitBase skillUnit, float duration)
  {
    EntityExtension.ShowCommonEntity(61232508, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      this.ResetEntity(entity);
      this.AddAttackWarningData(entity, skillUnit, duration);
    }));
  }

  private void EnemySkillComplete(SkillUnitBase skillUnit)
  {
    for (int index = 0; index < this.attackWarningData.Count; ++index)
    {
      if (skillUnit == this.attackWarningData[index].skillUnit)
      {
        GameEventAttackWarning3D.AttackWarning attackWarning = this.attackWarningData[index] with
        {
          duration = 0.0f
        };
        this.attackWarningData[index] = attackWarning;
      }
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillComplete", new Action<SkillUnitBase>(this.EnemySkillComplete));
  }

  private void ResetEntity(CommonEntityObject entity)
  {
    entity.transform.localPosition = new Vector3(0.0f, 9999f, 0.0f);
    entity.gameObject.CustomActive(false);
  }

  private void AddAttackWarningData(
    CommonEntityObject entity,
    SkillUnitBase skillUnit,
    float duration)
  {
    Transform child = entity.transform.GetChild(0);
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
    {
      LogManager.LogError("来袭预警特效：@策划 检测不到子物体，请检查预制体");
    }
    else
    {
      float num = duration;
      if ((double) num < 0.0)
      {
        num = (float) int.MaxValue;
        Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillComplete", new Action<SkillUnitBase>(this.EnemySkillComplete));
      }
      this.attackWarningData.Add(new GameEventAttackWarning3D.AttackWarning()
      {
        entity = entity,
        child = child,
        caster = skillUnit.OriginalCreator,
        skillUnit = skillUnit,
        duration = num
      });
    }
  }

  private void UpdateAttackWarningData()
  {
    TeamUnit teamUnit = Singleton<TeamManager>.GetInstance().TeamUnit;
    if ((UnityEngine.Object) teamUnit?.beObject == (UnityEngine.Object) null)
      return;
    Vector3 position = teamUnit.beObject.gameObject.transform.position;
    for (int index = this.attackWarningData.Count - 1; index >= 0; --index)
    {
      if ((double) this.attackWarningData[index].duration <= 0.0)
      {
        this.RemoveAttackWarningData(index);
      }
      else
      {
        GameEventAttackWarning3D.AttackWarning attackWarning = this.attackWarningData[index];
        attackWarning.duration -= Time.deltaTime;
        this.attackWarningData[index] = attackWarning;
        if (!((UnityEngine.Object) this.attackWarningData[index].entity == (UnityEngine.Object) null))
        {
          BeUnit caster = this.attackWarningData[index].caster;
          if (caster == null || caster.Invalid())
          {
            this.RemoveAttackWarningData(index);
          }
          else
          {
            GameObject pointGameObject = caster.beObject.GetPointGameObject(TPSData.PointType.chest);
            Vector3 worldPosition = (bool) (UnityEngine.Object) pointGameObject ? pointGameObject.transform.position : caster.beObject.transform.position;
            if (Utility.IsPossiblyVisible(worldPosition))
            {
              this.attackWarningData[index].entity.gameObject.CustomActive(false);
            }
            else
            {
              this.attackWarningData[index].entity.gameObject.CustomActive(true);
              Vector3 forward = worldPosition - this.attackWarningData[index].child.transform.position;
              this.attackWarningData[index].entity.transform.localPosition = position;
              this.attackWarningData[index].child.transform.localRotation = Quaternion.LookRotation(forward, Vector3.up);
            }
          }
        }
      }
    }
  }

  private void RemoveAttackWarningData(int index)
  {
    if (this.attackWarningData.Count < index)
      return;
    EntityExtension.HideEntityWithLoading(this.attackWarningData[index].entity.Id);
    this.attackWarningData.RemoveAt(index);
  }

  private void RemoveAllAttackWarningData()
  {
    for (int index = this.attackWarningData.Count - 1; index >= 0; --index)
      EntityExtension.HideEntityWithLoading(this.attackWarningData[index].entity.Id);
    this.attackWarningData?.Clear();
    this.attackWarningData = (List<GameEventAttackWarning3D.AttackWarning>) null;
  }

  private struct AttackWarning
  {
    public CommonEntityObject entity;
    public BeUnit caster;
    public SkillUnitBase skillUnit;
    public float duration;
    public Transform child;
  }
}
