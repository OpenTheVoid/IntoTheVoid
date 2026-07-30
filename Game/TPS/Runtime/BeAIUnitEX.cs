// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeAIUnitEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class BeAIUnitEX
{
  public static SkillUnitBase lastSkillUnit;

  public static BeAIUnit Create(
    int id,
    Vector3 spawnerPos,
    bool isEliteEnemy = false,
    RoomBase roomBase = null,
    object userdata = null,
    CreateBeObjectSuccessCallback CallBack = null,
    int enemyLv = 1)
  {
    System.Type levelIdType = Singleton<ExcelDataLoader>.GetInstance().GetLevelIDType(id);
    if (levelIdType == typeof (EnemyLevelSht))
      return (BeAIUnit) Singleton<EnemyManager>.GetInstance().CreateEnemyAsync(id, spawnerPos, CallBack: (CreateBeObjectSuccessCallback) (beObject =>
      {
        CreateBeObjectSuccessCallback objectSuccessCallback = CallBack;
        if (objectSuccessCallback == null)
          return;
        objectSuccessCallback(beObject);
      }), enemyLv: enemyLv);
    if (levelIdType == typeof (InteractionLevelSht))
      return (BeAIUnit) Singleton<InteractiveManager>.GetInstance().Create(id, spawnerPos, Quaternion.identity, callBack: (CreateBeObjectSuccessCallback) (beObject =>
      {
        CreateBeObjectSuccessCallback objectSuccessCallback = CallBack;
        if (objectSuccessCallback == null)
          return;
        objectSuccessCallback(beObject);
      }));
    return levelIdType == typeof (AlliedLevelSht) ? (BeAIUnit) Singleton<AlliedManager>.GetInstance().Create(id, spawnerPos, Quaternion.identity, callBack: (CreateBeObjectSuccessCallback) (beObject =>
    {
      CreateBeObjectSuccessCallback objectSuccessCallback = CallBack;
      if (objectSuccessCallback == null)
        return;
      objectSuccessCallback(beObject);
    })) : (BeAIUnit) null;
  }

  public static void ActionSkill(this BeAIUnit beAiUnit, int skillIndex, int skillSubIndex = 0)
  {
    if (beAiUnit.IsDead || beAiUnit.isDestroyed)
    {
      LogManager.LogError("[ActionSkill] Error 怪物已死亡!");
    }
    else
    {
      int[] skills = beAiUnit.GetSKills();
      if (skills == null)
        return;
      if (skillIndex >= skills.Length)
      {
        LogManager.LogError($"[ActionSkill] Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
      }
      else
      {
        int id = skills[skillIndex];
        if (BeAIUnitEX.lastSkillUnit != null && BeAIUnitEX.lastSkillUnit.SkillRunning)
          BeAIUnitEX.lastSkillUnit.StopSkill();
        Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) beAiUnit, out BeAIUnitEX.lastSkillUnit);
        beAiUnit.SetStateMachine("STATE_AIM8DIR");
        if (skillSubIndex != 0)
        {
          BeAIUnitEX.lastSkillUnit.StartSkillSwitchGroupIndex(skillSubIndex);
        }
        else
        {
          BeAIUnitEX.lastSkillUnit.StartSkillSwitchGroupIndex(0);
          BeAIUnitEX.lastSkillUnit.StartSkill();
        }
      }
    }
  }

  public static void ActionSkill(this EnemyUnit enemyUnit, int skillIndex)
  {
    if (enemyUnit.IsDead || enemyUnit.isDestroyed)
    {
      LogManager.LogError("[ActionSkill] Error 怪物已死亡!");
    }
    else
    {
      int[] skills = enemyUnit.GetSKills();
      if (skills == null)
        return;
      if (skillIndex >= skills.Length)
      {
        LogManager.LogError($"[ActionSkill] Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
      }
      else
      {
        int id = skills[skillIndex];
        if (BeAIUnitEX.lastSkillUnit != null && BeAIUnitEX.lastSkillUnit.SkillRunning)
          BeAIUnitEX.lastSkillUnit.StopSkill();
        Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) enemyUnit, out BeAIUnitEX.lastSkillUnit);
        enemyUnit.SetStateMachine("STATE_AIM8DIR");
        BeAIUnitEX.lastSkillUnit.StartSkill();
      }
    }
  }

  public static void ActionSkill(this InteractiveUnit interactiveUnit, int skillIndex)
  {
    if (interactiveUnit.IsDead || interactiveUnit.isDestroyed)
    {
      LogManager.LogError("[ActionSkill] Error 怪物已死亡!");
    }
    else
    {
      int[] skills = interactiveUnit.GetSKills();
      if (skills == null)
        return;
      if (skillIndex >= skills.Length)
      {
        LogManager.LogError($"[ActionSkill] Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
      }
      else
      {
        int id = skills[skillIndex];
        Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) interactiveUnit, out BeAIUnitEX.lastSkillUnit);
        interactiveUnit.SetStateMachine("STATE_AIM8DIR");
        BeAIUnitEX.lastSkillUnit.StartSkill();
      }
    }
  }

  public static void ActionSkill(this AlliedUnit interactiveUnit, int skillIndex)
  {
    if (interactiveUnit.IsDead || interactiveUnit.isDestroyed)
    {
      LogManager.LogError("[ActionSkill] Error 怪物已死亡!");
    }
    else
    {
      int[] skills = interactiveUnit.GetSKills();
      if (skills == null)
        return;
      if (skillIndex >= skills.Length)
      {
        LogManager.LogError($"[ActionSkill] Error : @SkillIndex{skillIndex} 超出配置技能数量 {skills.Length}");
      }
      else
      {
        int id = skills[skillIndex];
        Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) interactiveUnit, out BeAIUnitEX.lastSkillUnit);
        interactiveUnit.SetStateMachine("STATE_AIM8DIR");
        BeAIUnitEX.lastSkillUnit.StartSkill();
      }
    }
  }
}
