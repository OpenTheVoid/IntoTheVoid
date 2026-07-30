// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyAttacking
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyAttacking : IGameEvent
{
  private EnemyUnit enemyUnit;

  public override string GameEventTag => nameof (GameEventEnemyAttacking);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.enemyUnit = baseUnit as EnemyUnit;
    if (this.enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) this.enemyUnit, "OnSkillStart", new Action<SkillUnitBase>(this.EnemySkillStart));
  }

  public override void UnInit()
  {
    if (this.enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) this.enemyUnit, "OnSkillStart", new Action<SkillUnitBase>(this.EnemySkillStart));
  }

  private void EnemySkillStart(SkillUnitBase skillUnit)
  {
    BeUnit beUnit = this.enemyUnit?.beObject.GetAttackTarget();
    if (beUnit == null)
      return;
    if (beUnit is CharacterUnit)
      beUnit = (BeUnit) Singleton<TeamManager>.instance.TeamUnit;
    if (!(beUnit is TeamUnit))
      return;
    float num = (float) Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillUnit.ExcelID).WeakSkillTime / 1000f;
    if ((double) num == 0.0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, this.GameEventTag, skillUnit, num);
  }
}
