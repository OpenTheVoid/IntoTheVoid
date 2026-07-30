// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CityInteractants.Dialogue;
using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.BeginnerGuidance;
using GameFramework;
using Google.Protobuf;
using Google.Protobuf.Collections;
using JahroConsole;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Pathfinding;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime.Battle;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public static class QuestEvent
{
  public static QuestActionResult Victory(ValuePars pars)
  {
    Singleton<TeamManager>.instance.TeamInvincible(true);
    int levelId = Singleton<LevelManager>.GetInstance().levelID;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", levelId, 0, 0, 0, 0);
    if (Singleton<LevelManager>.instance.levelSht.IsAsynchronousEvacuation == 0)
      GlobalEvent.DispatchEvent("LevelQuestVictory");
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250259);
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250264);
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameVictoryCameraMove);
    QuestEvent.VictoryProcess();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("QuestVictory", levelId, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  private static QuestActionResult VictoryProcess()
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht != null)
    {
      switch (levelSht.WinContinue)
      {
        case LevelContinue.Null:
        case LevelContinue.WinAutoContinue:
          break;
        default:
          Timing.CallDelayed(1f, (Action) (() => FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass)));
          goto label_4;
      }
    }
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass);
label_4:
    return QuestActionResult.Successes();
  }

  public static QuestActionResult Defeat(ValuePars pars)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return QuestActionResult.Successes();
    if (Singleton<LevelManager>.instance.levelSht.LevelType == LevelType.StoryKilled)
    {
      QuestEvent.Victory(new ValuePars());
      return QuestActionResult.Failure("");
    }
    Singleton<TeamManager>.instance.TeamInvincible(true);
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250260, gameObject: Singleton<CharacterManager>.GetInstance().Character.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250265);
    Timing.CallDelayed(1f, (Action) (() => QuestEvent.DefeatProcess()));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("QuestDefeat", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DefeatByServer(ValuePars pars)
  {
    Singleton<TeamManager>.instance.TeamInvincible(true);
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250260, gameObject: Singleton<CharacterManager>.GetInstance().Character.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250265);
    Timing.CallDelayed(1f, (Action) (() => QuestEvent.DefeatProcess()));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("QuestDefeat", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  private static QuestActionResult DefeatProcess()
  {
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (LuaCSharpBridgeUtil.GetEnterFightPort() != "NormalEnter")
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameDefeat);
    else
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameDefeat);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchLevelDropPool(ValuePars pars)
  {
    Singleton<LevelManager>.instance.levelDropIndex = pars.val1;
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SoftTutorialEvent(ValuePars pars)
  {
    int val1 = pars.val1;
    var valueTuple = (Singleton<ExcelDataLoader>.GetInstance().Get<LibrarySht>(val1));
    GlobalEvent.DispatchEvent("LuaOpenWindow", (object) LuaWindowConfig.SoftTutorialWindow, (object) valueTuple);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowSystemTipEvent(ValuePars pars)
  {
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessVictory(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    Timing.CallDelayed(0.5f, (Action) (() => FightDataManager.SetEndlessWaveContinue(EndlessWaveCalculateType.Normal)));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessPassSelectVictory(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    Timing.CallDelayed(0.5f, (Action) (() => FightDataManager.SetEndlessWaveContinue(EndlessWaveCalculateType.DirectlyToNextWave)));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessDirectEvacuation(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Any_FinishLevel", Singleton<LevelManager>.GetInstance().levelID, 0, 0, 0, 0);
    Timing.CallDelayed(0.5f, (Action) (() => FightDataManager.SetEndlessWaveContinue(EndlessWaveCalculateType.EndWaveLevel)));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RefreshSpawnArea(ValuePars pars)
  {
    Singleton<MapManager>.instance.activeRoom?.areaCtrl.ResetSpawnerWeightData();
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FightBuffAdd(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int>("QuestLevelBuffAdd", pars.val1, pars.val2, pars.val3);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BuffUniversalEvent1(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("QuestBuffUniversalEvent1");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BuffUniversalEvent2(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("QuestBuffUniversalEvent2");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BuffUniversalEvent3(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("QuestBuffUniversalEvent3");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult Show3DUI(ValuePars pars)
  {
    int val1 = pars.val1;
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) unitListByExcelId))
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<int>(" 未找到实体{0}", val1));
    foreach (EntityUnit entityUnit in unitListByExcelId)
    {
      if (entityUnit != null)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, "EntityUI", 0, 0, 0, 0, 0);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("MonitorEntity", entityUnit.ExcelID, 0, 0, 0, 0);
        if (Singleton<LevelManager>.instance.levelSht.NodeType == TPSData.NodeType.Normal)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Normal_MonitorEntity", entityUnit.ExcelID, 0, 0, 0, 0);
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult Hide3DUI(ValuePars pars)
  {
    int val1 = pars.val1;
    foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) Singleton<EntityManager>.GetInstance().GetAllUnit())
    {
      if (entityUnit != null && entityUnit.ExcelID == val1)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, "HideEntityUI", 0, 0, 0, 0, 0);
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowMaskUI(ValuePars pars)
  {
    Singleton<GuideManager>.instance.EnterMask(Singleton<ExcelDataLoader>.GetInstance().Get<ShadowWaySht>(pars.val1));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CreateEnemy(ValuePars pars)
  {
    for (int index = 0; index < pars.val1; ++index)
      CheatCommandManager.Instance.Execute("创建木桩单位", (ICommandParameter) new IntParameterCase(pars.val2));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CloseShadowMask(ValuePars pars)
  {
    Singleton<GuideManager>.instance.ExitMask();
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PlayTutorialVideo(ValuePars pars)
  {
    Singleton<VideoManager>.instance.PlayTutorialMedia(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnemySpawn(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", (SpawnerIncident) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult TurnOffAlwaysLight(ValuePars pars)
  {
    GuideAlwaysLightMask.ExitOnlyButtonMask();
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GuideSkillFlag(ValuePars pars)
  {
    bool shouldActive = pars.val2 == 1;
    SkillIndex indexBySkillType = Singleton<SkillManager>.instance.GetSkillIndexBySkillType((SkillType) pars.val1);
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(indexBySkillType, shouldActive, SkillUIManager.ActiveControlFlag.Config);
    SkillIndex skillIndex = indexBySkillType;
    if (indexBySkillType == SkillIndex.Skill_R1 || indexBySkillType == SkillIndex.Skill_R2)
      skillIndex = SkillIndex.Skill_R;
    if (indexBySkillType == SkillIndex.Skill_Team_QTE1 || indexBySkillType == SkillIndex.Skill_Team_QTE2)
      skillIndex = SkillIndex.Skill_QTE;
    IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.instance.GetAllUnit();
    if (allUnit != null)
    {
      foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allUnit)
      {
        if (characterUnit != null)
        {
          SkillAbility skillAbility = characterUnit.GetSkillAbility(skillIndex);
          if (shouldActive)
            skillAbility?.RemoveFlag(SkillFlag.BlockSkill);
          else
            skillAbility?.AddFlag(SkillFlag.BlockSkill);
        }
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GuideJumpFlag(ValuePars pars)
  {
    if (pars.val1 == 1)
      Singleton<CharacterManager>.instance.Character.RemoveState(StateFlag.BlockInputJumpApplied);
    else
      Singleton<CharacterManager>.instance.Character.AddState(StateFlag.BlockInputJumpApplied);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BlockSkillRePlace(ValuePars pars)
  {
    if (pars.val1 == -1)
    {
      IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.GetInstance().GetAllUnit();
      for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allUnit).Count; ++index)
      {
        CharacterUnit self = allUnit[index];
        if (self != null && self != Singleton<CharacterManager>.GetInstance().Character)
        {
          if (pars.val2 == 1)
            self.RemoveState(StateFlag.BlockSkillRePlace);
          else
            self.AddState(StateFlag.BlockSkillRePlace);
        }
      }
    }
    else
    {
      CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(pars.val1, true);
      if (unitByExcelId != null)
      {
        if (pars.val2 == 1)
          unitByExcelId.RemoveState(StateFlag.BlockSkillRePlace);
        else
          unitByExcelId.AddState(StateFlag.BlockSkillRePlace);
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddScore(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (AddScore), pars.val1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PuzzleSolved(int puzzleId)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (PuzzleSolved), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CaptureComplete(int entityId)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CaptureComplete), entityId, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DiggingComplete(int entityId)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DiggingComplete), entityId, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CaptureFailed(int entityId)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CaptureFailed), entityId, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CaptureCompletePercentage(int entityId, int percentage)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CaptureCompletePercentage), entityId, percentage, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DiggingCompletePercentage(int entityId, int percentage)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DiggingCompletePercentage), entityId, percentage, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterDogDialog(ValuePars pars)
  {
    if (pars.val1 == 0)
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<int>(" 进入狗子对话错误,参数值未配置>>>>>>>{0}", pars.val1));
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(pars.val1, (Action) null);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterNpcDialog(ValuePars pars)
  {
    if (pars.val1 == 0 || pars.val2 == 0)
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<int, int>(" 进入NPC对话错误,参数值未配置>>>>>>>pars.val1{0} pars.val2{1}", pars.val1, pars.val2));
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(pars.val1, (Action) null);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AlliedUniversalEvent1(ValuePars pars)
  {
    int val1 = pars.val1;
    List<AlliedUnit> unitListByExcelId = Singleton<AlliedManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<AlliedUnit>((IList<AlliedUnit>) unitListByExcelId))
      return QuestActionResult.Failure($"@quest, AlliedUniversalEvent1 entityID:{val1} 不存在");
    foreach (AlliedUnit alliedUnit in unitListByExcelId)
    {
      if (alliedUnit != null)
      {
        if ((UnityEngine.Object) alliedUnit.beObject != (UnityEngine.Object) null)
        {
          alliedUnit.Visible = false;
          alliedUnit.beObject.Visible = false;
        }
        else
          alliedUnit.Visible = false;
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AlliedUniversalEvent2(ValuePars pars)
  {
    int val1 = pars.val1;
    List<AlliedUnit> unitListByExcelId = Singleton<AlliedManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<AlliedUnit>((IList<AlliedUnit>) unitListByExcelId))
    {
      LogManager.LogError($"@quest, AlliedUniversalEvent2 entityID:{val1} 不存在");
    }
    else
    {
      foreach (AlliedUnit alliedUnit in unitListByExcelId)
      {
        if (alliedUnit != null)
        {
          if ((UnityEngine.Object) alliedUnit.beObject != (UnityEngine.Object) null)
          {
            alliedUnit.Visible = true;
            alliedUnit.beObject.Visible = true;
          }
          else
            alliedUnit.Visible = true;
        }
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddInteractionBubble(ValuePars pars)
  {
    LogManager.LogError("@quest, 废弃的Action: ShowNPCDialogue");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DispatchEntityUniversalEvent(string eventName, ValuePars pars)
  {
    int val1 = pars.val1;
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) unitListByExcelId))
      return QuestActionResult.Successes();
    foreach (object obj in unitListByExcelId)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(obj, eventName, 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EntityUniversalEvent1(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent1), pars);
  }

  public static QuestActionResult EntityUniversalEvent2(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent2), pars);
  }

  public static QuestActionResult EntityUniversalEvent3(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent3), pars);
  }

  public static QuestActionResult EntityUniversalEvent4(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent4), pars);
  }

  public static QuestActionResult EntityUniversalEvent5(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent5), pars);
  }

  public static QuestActionResult EntityUniversalEvent6(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent6), pars);
  }

  public static QuestActionResult EntityUniversalEvent7(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent7), pars);
  }

  public static QuestActionResult EntityUniversalEvent8(ValuePars pars)
  {
    return QuestEvent.DispatchEntityUniversalEvent(nameof (EntityUniversalEvent8), pars);
  }

  public static QuestActionResult HideUILevel(ValuePars pars)
  {
    LuaCSharpBridgeUtil.HideUILevel(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowUILevel(ValuePars pars)
  {
    LuaCSharpBridgeUtil.ShowUILevel(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PlayCutscene(ValuePars pars)
  {
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.DogGuide);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.SimpleBattle);
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    int battleCutscenes = LevelParameterData.GetBattleCutscenes(pars.val1);
    if (battleCutscenes <= 0)
      return QuestActionResult.Failure($"[PlayCutscene]=>播放失败, cutSceneID={battleCutscenes}");
    ResourceSht resourceSht = Singleton<ExcelDataLoader>.instance.Get<ResourceSht>(battleCutscenes);
    if (resourceSht == null)
      return QuestActionResult.Failure($"[PlayCutscene]=>播放失败, cutSceneID={battleCutscenes}");
    Singleton<CutSceneManager>.GetInstance().LoadCutScene(battleCutscenes, (Action) (() =>
    {
      if (resourceSht.ResourceType != ResourceType.Cutscene)
        return;
      TimelineManager.TimelineBlock();
    }), (Action) (() =>
    {
      if (resourceSht.ResourceType == ResourceType.Cutscene)
        TimelineManager.TimelineResume();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", pars.val1, 0, 0, 0, 0);
    }), pars.val2 == 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PlayRealtimeCutscene(ValuePars pars)
  {
    Singleton<TimelineManager>.instance.EnterRealTimeline(LevelParameterData.GetBattleCutscenes(pars.val1), pars.val2 == 0, stopped: (Action) (() => Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", pars.val1, 0, 0, 0, 0)));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowNavigationPath(ValuePars pars)
  {
    Singleton<RoomNavigationManager>.GetInstance().Create(pars.val1, pars.val2 == 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowRuntimeNavigationPath(ValuePars pars)
  {
    if (pars.val3 == 1)
    {
      Singleton<AutoNavigationManager>.instance.ShowNavigationPath(Singleton<GameGlobalManager>.instance.areaCtrl.GetSpawnerGroupByName(((AreaName) pars.val1).ToString()).allSpanwers[pars.val2].GetLocation().SpawnPosition);
      return QuestActionResult.Successes();
    }
    Singleton<AutoNavigationManager>.instance.HideNavigationPath();
    return QuestActionResult.Successes();
  }

  public static void SkillUse(SkillIndex index)
  {
    switch (index)
    {
      case SkillIndex.Skill_R:
      case SkillIndex.Skill_A1:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (SkillUse), 0, 0, 0, 0, 0);
        break;
      case SkillIndex.Skill_A5:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("A5SkillUse", 0, 0, 0, 0, 0);
        break;
    }
  }

  public static void BuildTower()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (BuildTower), 0, 0, 0, 0, 0);
  }

  public static QuestActionResult CreatAllied(ValuePars pars)
  {
    int val2 = pars.val2;
    SpawnerAreaInter spawnerGroupByName = Singleton<GameGlobalManager>.instance.areaCtrl.GetSpawnerGroupByName("Allied");
    if (spawnerGroupByName == null)
      return QuestActionResult.Failure(" CreatAllied spawnerAreaInter == null");
    if (spawnerGroupByName.allSpanwers == null || spawnerGroupByName.allSpanwers.Length <= val2)
      return QuestActionResult.Failure("  Allied的生成点位越界>>>>>>>>>>>>>>>>");
    SpawnLocation location = spawnerGroupByName.allSpanwers[val2].GetLocation();
    Vector3 vector3 = (Vector3)(AstarPath.active.GetNearest(location.SpawnPosition, NNConstraint.None).node.position);
    Vector3 spawnPosition = location.SpawnPosition with
    {
      y = vector3.y + 0.2f
    };
    int level = Singleton<MapManager>.instance.activeRoom == null || Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0] == 0 ? 1 : Singleton<MapManager>.instance.activeRoom.roomSht.EnemyLevel[0];
    switch (Singleton<MapManager>.instance.activeRoom)
    {
      case EndlessRoom _:
        level = EndlessRoom.multiWaveRoomSpawnerData.GetCurrentWaveEmyLv();
        break;
      case FixedRoom fixedRoom:
        level = fixedRoom.GetCurrentEmyLv();
        break;
      default:
        Debug.LogError((object) "当前房间不是endlessroom也不是fixedroom，通知策划处理！");
        break;
    }
    Singleton<AlliedManager>.instance.Create(pars.val1, spawnPosition, location.SpawnRotation, level: level);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SetMRTag(ValuePars pars)
  {
    TagHandle.ChangeTag(Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(pars.val1).QuestTag, GameEntry.Lua.GetMRRank(), ActionTag.UpdateSynchronizeTag);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AwakeInteraction(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int>("QuestAwakeInteraction", pars.val1, pars.val2, pars.val3, pars.val4);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StartNextLevel(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (StartNextLevel), (object) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterBattle(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (EnterBattle), (object) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestStartLevel(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("TipEnterBattle", (object) pars.val1, (object) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestGetLevelMod(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>(nameof (QuestGetLevelMod), pars.val1, pars.val2, pars.val3, pars.val4, pars.val5, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestGetRandomUpgrade(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>(nameof (QuestGetRandomUpgrade), pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterTransformation(ValuePars pars)
  {
    int val1 = pars.val1;
    List<CharacterPreinstallSht> transformableCharacterShts = Singleton<LevelManager>.instance.transformableCharacterShts;
    if (transformableCharacterShts == null)
      return QuestActionResult.Failure("此关卡没有找到可变身角色数据");
    if (transformableCharacterShts.Count <= val1)
      return QuestActionResult.Failure($"此关卡:{Singleton<LevelManager>.instance.levelID} 变身角色数据越界, index:{val1}");
    Singleton<TeamManager>.instance.ChangeTempCharacter(transformableCharacterShts[val1].ID);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ExitTransformation(ValuePars pars)
  {
    Singleton<TeamManager>.instance.ExitTempCharacter(pars.val1 == 0, pars.val2 == 1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddCharInTeam(ValuePars pars)
  {
    return QuestActionResult.Failure("废弃的Action:AddCharInTeam");
  }

  public static QuestActionResult CalculateAddTeam(ValuePars pars)
  {
    return QuestActionResult.Failure("废弃的Action:CalculateAddTeam");
  }

  public static QuestActionResult CalculateToMapWindow(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (CalculateToMapWindow));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult HideExitBattleButton(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (HideExitBattleButton));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MaskRoleWindowCharacter(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (MaskRoleWindowCharacter), (object) pars.val1, (object) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MaskFrameItem(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (MaskFrameItem), (object) pars.val1, (object) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MaskCraftWindowItem(ValuePars pars)
  {
    return QuestActionResult.Failure("废弃的Action:OpenCraftItemMask");
  }

  public static QuestActionResult MaskTeamChooseWindowItem(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("MaskTeamChooseWindowCharacter", (object) pars.val1, (object) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult LookAtNode(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (LookAtNode), (object) pars.val1, (object) pars.val2, (object) pars.val3, (object) pars.val4);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ShowBattleSkillTip(ValuePars pars)
  {
    SkillIndex indexBySkillType = Singleton<SkillManager>.instance.GetSkillIndexBySkillType((SkillType) pars.val1);
    switch (indexBySkillType)
    {
      case SkillIndex.Skill_Fixed_joy:
      case SkillIndex.Skill_LookTrackpad:
        return QuestActionResult.Successes();
      default:
        Singleton<SkillTipsManager>.instance.ShowCommonTips(pars.val2, indexBySkillType);
        return QuestActionResult.Successes();
    }
  }

  public static QuestActionResult ShowMoveTips(ValuePars pars)
  {
    Singleton<SkillTipsManager>.instance.ShowMoveTips(pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetTeamInfo(ValuePars pars)
  {
    NetworkManager.SendProtoMessage((IMessage) new CharacterSquadInfoRequest());
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessReadySpawn(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("EndlessEvent_ReadySpawn", pars.val1, pars.val2, pars.val3, pars.val4, pars.val5);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SpawnInteraction(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int>("QuestSpawnInteraction", pars.val1, pars.val2, pars.val3, pars.val4);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OnActivateInteractionGroup(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestActivateInteractionGroup", pars.val1, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchInteractionLinkEntity(ValuePars pars)
  {
    InteractiveUnit unitByLevelId = Singleton<InteractiveManager>.GetInstance().GetUnitByLevelID(pars.val1);
    int val2 = pars.val2;
    if (unitByLevelId == null || unitByLevelId.IsDead)
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<int>(" 未找到交互物{0}", pars.val1));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) unitByLevelId, "OnInteractionChangeEntity", val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult InteractionStateChange(ValuePars pars)
  {
    return QuestActionResult.Failure("废弃的请求:InteractionStateChangeRequest>>>>>>>>>>>>>>>>>>>>>>");
  }

  public static QuestActionResult StopRogueSpawner(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("QuestStopRogueSpawner");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UnlockRole(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("UnlockCharacterRequest", (object) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OpenDialogue(ValuePars pars)
  {
    MonoSingleton<DialogueManager>.GetInstance().EnterDialogue(pars.val1, (Action) null);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddNPCDialogue(ValuePars pars)
  {
    NpcDialogueManager.AddNPCDialogue(pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RemoveNPCDialogue(ValuePars pars)
  {
    NpcDialogueManager.RemoveNPCDialogue(pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchCharacter(ValuePars pars)
  {
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(pars.val1, true);
    // ISSUE: explicit non-virtual call
    if ((unitByExcelId != null ? ((unitByExcelId.IsDead) ? 1 : 0) : 0) != 0)
      Singleton<TeamManager>.instance.ResurrectCharacter(pars.val1);
    if (unitByExcelId == Singleton<CharacterManager>.instance.Character || Singleton<TeamManager>.instance.NormalChangeCharacter(pars.val1))
      return QuestActionResult.Successes();
    LogManager.LogError("QuestEvent.SwitchCharacter失败，找程序断点查具体原因");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CallMecha(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CallMecha), pars.val1, pars.val2, pars.val3, pars.val4, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchCHRAnimation(ValuePars pars)
  {
    int val1 = pars.val1;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(val1, true);
    if (unitByExcelId != null && (bool) (UnityEngine.Object) unitByExcelId.beObject && (bool) (UnityEngine.Object) unitByExcelId.beObject.AnimatorMonitor)
    {
      if (pars.val2 == 0)
        unitByExcelId.beObject.AnimatorMonitor.m_LayerState = AnimatorMonitor.LayerState.Base;
      else if (pars.val2 == 1)
        unitByExcelId.beObject.AnimatorMonitor.m_LayerState = AnimatorMonitor.LayerState.State1;
      else if (pars.val2 == 2)
        unitByExcelId.beObject.AnimatorMonitor.m_LayerState = AnimatorMonitor.LayerState.State2;
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MiniMapShow(ValuePars pars)
  {
    Singleton<MapManager>.instance.SetMapCanvasUIActive(pars.val1 == 1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CharacterPanelShow(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("CharacterPanelActive", (object) (pars.val1 == 1));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NpcMove(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (NpcMove), pars.val1, pars.val2, pars.val3, pars.val4, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NpcFollow(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (NpcFollow), pars.val1, pars.val2, pars.val3, pars.val4, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NpcStopFollow(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (NpcStopFollow), pars.val1, pars.val2, pars.val3, pars.val4, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RogueReward(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>("QuestRogueReward", pars.val1, pars.val2, pars.val3, pars.val4, pars.val5, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ClearEnemy(ValuePars pars)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return QuestActionResult.Successes();
    Singleton<EnemyManager>.instance.DoDieNoReward((Func<EnemyUnit, bool>) (emy => emy != null && (bool) (UnityEngine.Object) emy.beObject && emy.GetComp<StalkerComp>(out StalkerComp _)));
    Singleton<RORSpawnManager>.instance.EndAll();
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ClearGroupEnemyByIndex(ValuePars pars)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return QuestActionResult.Successes();
    Singleton<RORSpawnManager>.instance.EndGroupSpawnerWithClearEmyByIndex(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchNavmesh(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestSwitchMesh", pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MuteWeaknessSFX(ValuePars pars)
  {
    Singleton<AudioManager>.instance.disEnableWeakVoice = true;
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessEnemyLevelAdd(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>("EndlessEvent_EnemyLevelAdd", pars.val1, pars.val2, pars.val3, pars.val4, pars.val5, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessUpdateEnemySpawn(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>("UpdateEnemySpawn", pars.val1, pars.val2, pars.val3, pars.val4, pars.val5, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessActivateEnemyGroup(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>("ActivateEnemyGroup", pars.val1, pars.val2, pars.val3, pars.val4, pars.val5, pars.val6);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SwitchRoom(ValuePars pars)
  {
    if (Singleton<MapManager>.instance.curRoomIndex != pars.val1)
      UniRx.Async.UniTaskExtensions.Forget(Singleton<MapManager>.instance.CharacterEnterRoom(pars.val1, new Action<bool>(EnterCompleteFun), true, pars.val2, pars.val3));
    else
      UniRx.Async.UniTaskExtensions.Forget(Singleton<MapManager>.instance.ReStartEnterCurrentRoom(new Action<bool>(EnterCompleteFun), true, pars.val2, pars.val3));
    return QuestActionResult.Successes();

    static void EnterCompleteFun(bool isSuccess)
    {
      if (!isSuccess)
        return;
      Singleton<MapManager>.instance.DispatchRegisterObjectEvent();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("SwitchRoomFinish", 0, 0, 0, 0, 0);
    }
  }

  public static QuestActionResult ChangeRogueRoom(ValuePars pars)
  {
    if (!(Singleton<MapManager>.instance.activeRoom is RogueRoom))
    {
      LogManager.LogError("@策划 非rogue却接受到了ChangeRogueRoom Action");
      return QuestActionResult.Failure("非rogue却接受到了ChangeRogueRoom Action");
    }
    UniRx.Async.UniTaskExtensions.Forget(Singleton<MapManager>.instance.CharacterEnterRoom(pars.val1, new Action<bool>(EnterCompleteFun), true, pars.val2, pars.val3));
    return QuestActionResult.Successes();

    static void EnterCompleteFun(bool isSuccess)
    {
      if (!isSuccess)
        return;
      Singleton<MapManager>.instance.DispatchRegisterObjectEvent();
    }
  }

  public static QuestActionResult ChangeInteractionUtilThreatBase(ValuePars pars)
  {
    InteractiveUnit unitByLevelId = Singleton<InteractiveManager>.GetInstance().GetUnitByLevelID(pars.val1);
    if (unitByLevelId == null || unitByLevelId.Invalid())
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<int, bool>(" InteractionUtil 失效 id={0},isFind={1}", pars.val1, unitByLevelId != null));
    Singleton<ThreatManager>.instance.ChangeUnitThreatBase((BeUnit) unitByLevelId, (float) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PlayLevelCinemachineEvent(ValuePars pars)
  {
    int val1 = pars.val1;
    bool flag = pars.val2 != 0;
    float num1 = (float) pars.val3 / 1000f;
    int num2 = flag ? 1 : 0;
    double existTime = (double) num1;
    (bool, string) tuple = SwitchCinemachineComponent.Play(val1, num2 != 0, 0.0f, 0.0f, (float) existTime);
    return !tuple.Item1 ? QuestActionResult.Failure(tuple.Item2) : QuestActionResult.Successes();
  }

  public static QuestActionResult EnterFirstQuestNavigation(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (EnterFirstQuestNavigation));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterFirstActive(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (EnterFirstActive));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult WindowOnStackTop(string name)
  {
    foreach (WindowPrefabSht windowPrefabSht in Singleton<ExcelDataLoader>.GetInstance().GetList<WindowPrefabSht>())
    {
      if (windowPrefabSht.Name == name)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (WindowOnStackTop), windowPrefabSht.ID, 0, 0, 0, 0);
        break;
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AimAssistOptionClosed()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (AimAssistOptionClosed), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult WindowClose(string name)
  {
    foreach (WindowPrefabSht windowPrefabSht in Singleton<ExcelDataLoader>.GetInstance().GetList<WindowPrefabSht>())
    {
      if (windowPrefabSht.Name == name)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (WindowClose), windowPrefabSht.ID, 0, 0, 0, 0);
        break;
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult LoginFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (LoginFinish), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BackendSquadFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (BackendSquadFinish), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GuideRestSkillState(int val1, int val2, int val3, int val4)
  {
    CharacterUnit beUnit = Singleton<GameGlobalManager>.GetInstance().Character.beUnit;
    foreach (KeyValuePair<SkillIndex, int> keyValuePair in Singleton<CharacterManager>.instance.Character.GetAllSkill())
    {
      if (keyValuePair.Value != 0 && keyValuePair.Key != SkillIndex.Null)
      {
        SkillUnitBase outSkillUnit;
        Singleton<SkillManager>.GetInstance().TryGetSkill(keyValuePair.Value, (BeUnit) beUnit, out outSkillUnit);
        if (outSkillUnit != null)
          outSkillUnit.RemoveFlag(SkillFlag.BlockSkill);
        if (outSkillUnit != null)
          outSkillUnit.RemoveFlag(SkillFlag.SkillNoConsume);
        if (outSkillUnit != null)
          outSkillUnit.RemoveFlag(SkillFlag.SkillCDOneSecond);
      }
    }
    foreach (SkillUnitBase self in Singleton<TeamManager>.instance.TeamUnit.GetAllSkillUnit())
    {
      if (self != null)
        self.RemoveFlag(SkillFlag.BlockSkill);
      if (self != null)
        self.RemoveFlag(SkillFlag.SkillNoConsume);
      if (self != null)
        self.RemoveFlag(SkillFlag.SkillCDOneSecond);
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetItem(int ItemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("IsPossessingItem", 1, ItemID, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetItem), ItemID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetContractExp(int exp)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetContractExp), exp, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NamingSuccess()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (NamingSuccess), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetAnyItem(
    int typeIndex,
    int categoryIndex,
    int rareLv,
    int amount)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetAnyItem), typeIndex, categoryIndex, rareLv, amount, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OpenRewardBox(int boxNum)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (OpenRewardBox), boxNum, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult InstallMod(int modID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (InstallMod), modID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult WeaponInstallMod(int typeIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (WeaponInstallMod), typeIndex, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FrameInstallMod()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FrameInstallMod), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SellAnyItem()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (SellAnyItem), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UpgradeWeapon()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (UpgradeWeapon), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UpgradeMod()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (UpgradeMod), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UpgradeFrame()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (UpgradeFrame), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MasteryRankUp()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (MasteryRankUp), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CurrentMR(int mrLevel)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CurrentMR), mrLevel, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("MRNotLess", mrLevel, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static void CurrentRR(int mrLevel)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("RRNotLess", mrLevel, 0, 0, 0, 0);
  }

  public static QuestActionResult DailySign()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DailySign), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UIPanelActive(string name, bool active)
  {
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UILevelPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (UILevelPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RoleEquipPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (RoleEquipPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CraftDoubleCheckPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CraftDoubleCheckPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RoleMRLimitPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (RoleMRLimitPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MapStageInfoPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (MapStageInfoPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NavigationBarActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (NavigationBarActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult TeamChooseCharacterDetailPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (TeamChooseCharacterDetailPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RoleModPanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (RoleModPanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RoleExchangePanelActive(bool active)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (RoleExchangePanelActive), active ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ItemFinish_RoleChara(int winNameSht, int charaID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ItemFinish_RoleChara), winNameSht, charaID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ItemFinish_CraftBluePrint(int winNameSht, int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ItemFinish_CraftBluePrint), winNameSht, itemID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ItemFinish_Frame(int winNameSht, int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ItemFinish_Frame), winNameSht, itemID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ItemFinish_TeamChooseChara(int winNameSht, int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ItemFinish_TeamChooseChara), winNameSht, itemID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GameEndDataExist()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GameEndDataExist), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SpawnerClear()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (SpawnerClear), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult WaitTime()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (WaitTime), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DestroyEntity(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DestroyEntity), entityUnit.ExcelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult InteractEntity(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (InteractEntity), entityUnit.ExcelID, 0, 0, 0, 0);
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureCity) && entityUnit.linkInteractiveUnit != null && entityUnit.linkInteractiveUnit.InteractionSht != null)
      Singleton<AudioManager>.instance.PlayBeUnitInteractiveVoice(61250285, entityUnit.linkInteractiveUnit.InteractionSht.InteractorType, gameObject: entityUnit.beObject.gameObject);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult InteractEnd(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (InteractEnd), entityUnit.ExcelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PickUpEnergy()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (PickUpEnergy), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static void KillEnemyEarlier(EnemyUnit enemyUnit, DamageProcessInfo damageInfo)
  {
    if (damageInfo == null || !(damageInfo.Attacker is CharacterUnit attacker) || attacker.weaponSht == null || !enemyUnit.HasState(StateFlag.ElemDot))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("KillElementAffectedEnemy", Singleton<LevelManager>.instance.chapterID, attacker.weaponSht.ItemId, 0, 0, 0);
  }

  public static QuestActionResult KillEnemy(EnemyUnit enemyUnit, DamageProcessInfo damageInfo)
  {
    if (Singleton<LevelManager>.instance.levelSht.LevelType == LevelType.Training)
      return QuestActionResult.Successes();
    if (enemyUnit?.EnemySht == null)
      return QuestActionResult.Failure(" KillEnemy enemyUnit 无效");
    QuestEvent.KillSpecific(enemyUnit);
    QuestEvent.KillEnemyWithSummoned();
    QuestEvent.KillEnemyLevelID(enemyUnit);
    QuestEvent.KillEnemyByCamp(enemyUnit, damageInfo?.Attacker?.Camp ?? default);
    QuestEvent.KillCityEnemy(Singleton<LevelManager>.instance.chapterID, enemyUnit.EnemySht.ID);
    bool flag = enemyUnit.EnemyLevelSht.IsSummoned == 1;
    if (!flag)
    {
      switch (enemyUnit.EnemyLevelSht.EnmType)
      {
        case EnmType.Ordinary:
          QuestEvent.KillOrdinary(enemyUnit);
          break;
        case EnmType.Elite:
          QuestEvent.KillElite(enemyUnit);
          break;
        case EnmType.Epic:
          QuestEvent.KillEpic(enemyUnit);
          break;
      }
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillEnemy), 0, 0, 0, 0, 0);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("KillEnemyType", (int) enemyUnit.EnemyLevelSht.EnmType, 0, 0, 0, 0);
    }
    if (damageInfo != null)
    {
      if (damageInfo.Attacker is CharacterUnit attacker && attacker.weaponSht != null)
      {
        foreach (int num in attacker.weaponSht.ModType)
        {
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("SpecificWeaponKill", num, Singleton<LevelManager>.instance.chapterID, 0, 0, 0);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("RapidKillWeaponType", num, 0, 0, 0, 0);
        }
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("RapidKill", 0, 0, 0, 0, 0);
        if (damageInfo.hitWeakness)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("CriticalKill", attacker.weaponSht.ItemId, 0, 0, 0, 0);
        if (!flag && attacker.characterSht.CampType == CampType.Mecha)
        {
          SkillType skillType = SkillType.Null;
          if (damageInfo.originalSkillOrBuff is NormalSkill originalSkillOrBuff && damageInfo.isNoWeaponSkill)
            skillType = CollectionExtensions.GetValueOrDefault<SkillIndex, SkillType>((IReadOnlyDictionary<SkillIndex, SkillType>) SkillConfig.GetSkillIndexToSkillTypeCache(), originalSkillOrBuff.RuntimeType, SkillType.Null);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("KillEnemyInMecha", (int) skillType, 0, 0, 0, 0);
        }
      }
      if (!flag && damageInfo.originalSkillOrBuff is SkillUnitBase)
      {
        SkillType skillType = SkillType.Null;
        if (damageInfo.originalSkillOrBuff is NormalSkill originalSkillOrBuff && damageInfo.isNoWeaponSkill)
          skillType = CollectionExtensions.GetValueOrDefault<SkillIndex, SkillType>((IReadOnlyDictionary<SkillIndex, SkillType>) SkillConfig.GetSkillIndexToSkillTypeCache(), originalSkillOrBuff.RuntimeType, SkillType.Null);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(damageInfo.isShootSkill || damageInfo.isReloadSkill ? "KillEnemyByAttack" : "KillEnemyBySkill", Singleton<LevelManager>.instance.chapterID, (int) skillType, 0, 0, 0);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("AllSkillKill", 0, 0, 0, 0, 0);
      }
      if (damageInfo.elementInfo.Elements != null)
      {
        for (int index = 0; index < ((IReadOnlyCollection<OneElement>) damageInfo.elementInfo.Elements).Count; ++index)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("ElementKill", (int) Math.Log((double) damageInfo.elementInfo.Elements[index].ElementFlag, 2.0), Singleton<LevelManager>.instance.chapterID, 0, 0, 0);
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillOrdinary(EnemyUnit enemyUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillOrdinary), Singleton<LevelManager>.instance.chapterID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillElite(EnemyUnit enemyUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillElite), Singleton<LevelManager>.instance.chapterID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillEpic(EnemyUnit enemyUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillEpic), Singleton<LevelManager>.instance.chapterID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillSpecific(EnemyUnit enemyUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillSpecific), enemyUnit.ExcelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillEnemyWithSummoned()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillEnemyWithSummoned), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillEnemyLevelID(EnemyUnit enemyUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillEnemyLevelID), enemyUnit.EnemyLevelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillEnemyByCamp(EnemyUnit enemyUnit, CampType attackerCampType)
  {
    if (enemyUnit == null)
      return QuestActionResult.Failure("enemyUnit is null");
    EnemyLevelSht enemyLevelSht = enemyUnit.EnemyLevelSht;
    EnmType enmType = enemyLevelSht != null ? enemyLevelSht.EnmType : EnmType.Null;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KillEnemyByCamp), enemyUnit.EnemyLevelID, (int) enmType, 0, 0, (int) attackerCampType);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult Jump()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (Jump), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetBox(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetBox), entityUnit.ExcelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KeepMoving(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (KeepMoving), entityUnit.ExcelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CharacterEnter(EntityUnit entityUnit)
  {
    for (int index = 0; index < GameConfigUtilities.PortalChromaticAberrationEntities.Length; ++index)
    {
      if (entityUnit.ExcelID == GameConfigUtilities.PortalChromaticAberrationEntities[index])
        Singleton<VolumeManager>.GetInstance().EnterCrossDoor();
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CharacterEnter), entityUnit.ExcelID, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>("EntityCharacterEnter", entityUnit);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CharacterExit(EntityUnit entityUnit)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CharacterExit), entityUnit.ExcelID, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>("EntityCharacterExit", entityUnit);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ClearWave(int index)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ClearWave), index + 1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DestroyInteraction(int levelID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DestroyInteraction), levelID, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("DestroyAnyInteractions", levelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult LoadFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (LoadFinish), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BeforeEnterRoom()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (BeforeEnterRoom), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StartBattleCameraMove()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("StartCameraMove", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EntityPointFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (EntityPointFinish), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NormalLoadFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Normal_LoadFinish", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult LoadStart()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (LoadStart), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NormalLoadStart()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Normal_LoadStart", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DialogueEvent(int index)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DialogueEvent), index, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DialogueEndEvent(int id)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("FungusDialogueEnd", id, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RemoveBuff(int val1, int val2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("RemoveBuffAndCalScore", val1, val2, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FinishQuest()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FinishQuest), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CancelStep(ValuePars pars)
  {
    Singleton<QuestManager>.instance.CancelStep(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CancelStepDelay0(ValuePars pars)
  {
    Timing.CallDelayed(0.0f, (Action) (() => Singleton<QuestManager>.instance.CancelStep(pars.val1)));
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SetMapStageInfoPanelActive(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("CloseMapStageInfoPanel");
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterWinCalculate()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("CalculateWin", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessWaveCalculate(int wave)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("EndlessLevelFinishWave", Singleton<LevelManager>.instance.levelSht.ID, wave, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterLoseCalculate()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("CalculateLose", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult NormalCalculateLose()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("Normal_CalculateLose", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StartCraft(int typeIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (StartCraft), typeIndex, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetCraft(int typeIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetCraft), typeIndex, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FinishCraft(int weaponID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FinishCraft), weaponID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MainSceneBuildComplete(int interactionLevelID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (MainSceneBuildComplete), 0, 0, 0, 0, 0);
    if (interactionLevelID != 0)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (MainSceneBuildComplete), interactionLevelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ClickShadowWay(int uid)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ClickShadowWay), uid, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ClickCloseButton()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ClickCloseButton), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CutCameraFinish()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CutCameraFinish), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SpecificLevelLoadFinish(int levelID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (SpecificLevelLoadFinish), levelID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RunePuzzleSolved()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("OnRunePuzzleSolved", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult RunePuzzleReset()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("OnRunePuzzleReset", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EndlessContinue()
  {
    if (Singleton<LevelManager>.instance.levelSht.LevelType != LevelType.Endless)
      return QuestActionResult.Failure (GameFramework.Utility.Text.Format<LevelType, int>(" @正康  当前关卡非${0}无尽模式，levelID={1}，不能派发 EndlessContinue", LevelType.Endless, Singleton<LevelManager>.instance.levelSht.ID));
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.GameBattle_ToWaveWindow);
      Singleton<RoomManagerDemo>.instance.HasEndlessContinue = false;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent("AddEndlessWave");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (EndlessContinue), 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterRoom(int val1, int val2, int val3, int val4, int val5)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("QuestEnterRoom", val1, val2, val3, val4, val5);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CutsceneEnd(int cutSceneID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CutsceneEnd), cutSceneID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ExamAvailable(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ExamAvailable), pars.val1, pars.val2, pars.val3, pars.val4, pars.val5);
    GlobalEvent.DispatchEvent(nameof (ExamAvailable), (object) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CalculateWindowWinActive(bool bActive)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CalculateWindowWinActive), bActive ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult BreakAttachPoint(int id)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (BreakAttachPoint), id, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SelectLevelModMonitor()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("SelectLevelMod", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult InstallModIntoAnItem(int val)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (InstallModIntoAnItem), val, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FinishNode()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FinishNode), 1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ConnectNode(int node)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ConnectNode), node, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UnlockCity(int cityID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("UnLockCity", cityID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OwnFrameLevel(int level)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (OwnFrameLevel), level, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OwnWeaponLevel(int level)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (OwnWeaponLevel), level, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ReachModLevel(int level, int id)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ReachModLevel), level, id, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("AtModLevel", level, id, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OwnDifferentMod()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (OwnDifferentMod), 1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DestructibleMod(int num)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DestructibleMod), num, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult OwnDifferentMaterial()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (OwnDifferentMaterial), 1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CurrentCityLevelFinish(int cityID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (CurrentCityLevelFinish), cityID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SetCityLevelTag(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("UpdateCityQuestTag", (object) Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(pars.val1).QuestTag, (object) pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PassFightWithNoDead()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("FinishLevelAlive", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PassFightTimeEvent(int fightTime)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("FinishLevelTimeLimit", fightTime, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PassFightWithOneChara(CharacterUnit chara)
  {
    int index = 0;
    while (true)
    {
      int num = index;
      int? length = chara.weaponSht?.ModType.Length;
      int valueOrDefault = length ?? default;
      if (num < valueOrDefault & length.HasValue)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("FinishLevelWithShotgun", chara.weaponSht.ModType[index].GetHashCode(), 0, 0, 0, 0);
        ++index;
      }
      else
        break;
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StayInAirOfTimeEvent(int time)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("AirStay", time, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StayInAirOfKillEmyEvent(int emyCount)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("AirStayKill", emyCount, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult HeadshotEmy()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("HeadShot", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GetRogueBuildAward()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("GetRogueReward", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestRogueRoomFinish(ValuePars valuePars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("RogueRoomFinish", 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestDispatchQuestEvent(ValuePars valuePars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (QuestEvent), valuePars.val1, valuePars.val2, valuePars.val3, valuePars.val4, valuePars.val5);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SpawnRoguePortal(ValuePars valuePars)
  {
    int val1 = valuePars.val1;
    int val2 = valuePars.val2;
    if (val2 <= 0 || val1 <= 0)
      return QuestActionResult.Failure($"SpawnRoguePortalFail PoolID={val1} ,count={val2}");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("SpawnRougePortal ", val1, val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult KillCityEnemy(int cityID, int emyShtID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("KillEnemyInCity", cityID, emyShtID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FinishLevelType(int nodeType)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FinishLevelType), nodeType, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EquipItem(int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (EquipItem), itemID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult UnlockCharacter(int ID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (UnlockCharacter), ID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult DispatchClickChoiceEvent(int fungusID, int choiceIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("DispatchClickChoice", fungusID, choiceIndex, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult TeamChooseWindowCharPanelActive(bool bActive)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (TeamChooseWindowCharPanelActive), bActive ? 1 : 0, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FungusOpenQuestComplete(int fungusID, int poolID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FungusOpenQuestComplete), fungusID, poolID, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult EnterSystemCutscene(ValuePars pars)
  {
    if (pars.val1 <= 0)
      return QuestActionResult.Failure(" @wsy 进入狗子对话错误,ResID非法>>>>>>>");
    Singleton<CutSceneManager>.instance.LoadVideoClip(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SpecificQuestFinish(int questID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (SpecificQuestFinish), questID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestEnterRogueRoom(int rogueRoomType)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("EnterRougeRoom", rogueRoomType, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static void QuesInteractionStateDispatch(InteractionState InteractionState)
  {
    RepeatedField<int> repeatedField = (RepeatedField<int>) null;
    NPCStateData npcStateData;
    if (Singleton<NPCStateDataService>.instance.interactionAllMap.TryGetValue(InteractionState.InteractionID, out npcStateData))
      repeatedField = npcStateData.StateIDList;
    if (repeatedField != null)
    {
      IEnumerable<int> ints1 = ((IEnumerable<int>) InteractionState.StateIDList).Except<int>((IEnumerable<int>) repeatedField);
      IEnumerable<int> ints2 = ((IEnumerable<int>) repeatedField).Except<int>((IEnumerable<int>) InteractionState.StateIDList);
      foreach (int stateID in ints1)
        QuestEvent.QuestHaveInteractionState(InteractionState.InteractionID, stateID);
      foreach (int stateID in ints2)
        QuestEvent.QuestDeleteInteractionState(InteractionState.InteractionID, stateID);
      if (InteractionState.StateIDList.Count != 0)
        return;
      QuestEvent.QuestStateNotIncludeInteractor(InteractionState.InteractionID);
    }
    else
    {
      foreach (int stateId in InteractionState.StateIDList)
        QuestEvent.QuestHaveInteractionState(InteractionState.InteractionID, stateId);
    }
  }

  public static void QuestHaveInteractionState(int interactionID, int stateID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("HaveInteractionState", interactionID, stateID, 0, 0, 0);
  }

  public static void QuestDeleteInteractionState(int interactionID, int stateID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("DeleteInteractionState", interactionID, stateID, 0, 0, 0);
  }

  public static void QuestStateNotIncludeInteractor(int interactionID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("StateNotIncludeInteractor", interactionID, 0, 0, 0, 0);
  }

  public static void BuffLayerChange(BuffUnit unit)
  {
    if (unit.Target is PlayerUnit)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("QuestBuffLayerChange", unit.ExcelID, unit.buffLayer, 0, 0, 0);
  }

  public static void QuestBuffTierChange(int buffID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (QuestBuffTierChange), buffID, 0, 0, 0, 0);
  }

  public static void GetRogueGold(int goldValue)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GetRogueGold), goldValue, 0, 0, 0, 0);
  }

  public static QuestActionResult ShowOrHideUI(ValuePars pars)
  {
    CheatCommands.CommandSetQuest(pars.val1 == 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CHRBodyTilt(ValuePars pars)
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      characterUnit.beObject.SetBodyTiltActive(pars.val1 == 1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ChangeCountdown(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestStepChangeCountdown", pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ResetCountdown(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestStepResetCountdown", pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ChangeQuestStepTimeRate(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestStepChangeProgressValue", pars.val1, pars.val2);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddGold(ValuePars pars)
  {
    if (pars.val1 >= 0)
    {
      Singleton<TeamManager>.instance.TeamUnit.AddAttrValue(AttributeType.Gold, (float) pars.val1);
    }
    else
    {
      int rogueGoldNum = LuaCSharpBridgeUtil.GetRogueGoldNum();
      Singleton<TeamManager>.instance.TeamUnit.AddAttrValue(AttributeType.Gold, rogueGoldNum + pars.val1 < 0 ? (float) -rogueGoldNum : (float) pars.val1);
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AddFuelSwitchMecha(ValuePars pars)
  {
    CharacterUnit mechaUnit = Singleton<TeamManager>.GetInstance().GetMechaUnit();
    if (mechaUnit != null)
    {
      float attrValue = mechaUnit.GetAttrValue(AttributeType.MaxFuel, AttributeStateType.Final, false);
      mechaUnit.AddAttrValue(AttributeType.CurFuel, attrValue);
    }
    Singleton<TeamManager>.GetInstance().SkillChangeCharacter(Singleton<TeamManager>.GetInstance().MechaID, SkillIndex.Skill_Replace);
    return QuestActionResult.Successes();
  }

  [JahroCommand("切换机甲", "", "任务")]
  public static QuestActionResult SwitchMecha(ValuePars pars)
  {
    TeamManager instance = Singleton<TeamManager>.GetInstance();
    CharacterUnit mechaUnit = instance.GetMechaUnit();
    if (mechaUnit == null)
      return QuestActionResult.Successes();
    if (pars.val2 == 1)
    {
      GameEventMechaDuration.SetUnlimited(mechaUnit.ExcelID, false);
      instance.MechaExit();
      return QuestActionResult.Successes();
    }
    instance.SkillChangeCharacter(instance.MechaID, SkillIndex.Skill_Replace);
    GameEventMechaDuration.SetUnlimited(mechaUnit.ExcelID, pars.val1 == 1);
    return QuestActionResult.Successes();
  }

  [JahroCommand("切换机甲并且不播动画", "", "任务")]
  public static QuestActionResult SwitchMechaSkipEntry(ValuePars pars)
  {
    TeamManager instance = Singleton<TeamManager>.GetInstance();
    CharacterUnit mechaUnit = instance.GetMechaUnit();
    if (mechaUnit == null || (double) mechaUnit.GetAttrValue(AttributeType.CurFuel, AttributeStateType.Final, false) < (double) mechaUnit.GetAttrValue(AttributeType.HenshinFuel, AttributeStateType.Final, false))
      return QuestActionResult.Successes();
    if (pars.val2 == 1)
    {
      Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) mechaUnit, BuffConfig.MechReplaceBuff);
      GameEventMechaDuration.SetUnlimited(mechaUnit.ExcelID, false);
      instance.MechaExit();
      return QuestActionResult.Successes();
    }
    instance.SkillChangeCharacter(instance.MechaID);
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) mechaUnit, BuffConfig.MechReplaceBuff);
    GameEventMechaDuration.SetUnlimited(mechaUnit.ExcelID, pars.val1 == 1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult PlayLevelTimeline(ValuePars pars)
  {
    return Singleton<CutSceneManager>.GetInstance().TryPlayTimeline(pars.val1, pars) || Singleton<TimelineManager>.GetInstance().TryEnterTimeline(pars.val1, pars) ? QuestActionResult.Successes() : QuestActionResult.Failure($"PlayLevelTimeline播放失败, Val1={pars.val1}既无法找到对应TimelineRegister，也无法加载资源");
  }

  public static QuestActionResult ChangeSceneAnimation(ValuePars pars)
  {
    Singleton<CutSceneManager>.instance.TryPlayAnimator(pars.val1, pars);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult AimAssistOptionEvent(ValuePars pars)
  {
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.OptonChooseWindow);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult CloseWindow(ValuePars pars)
  {
    WindowPrefabSht windowPrefabSht = Singleton<ExcelDataLoader>.instance.Get<WindowPrefabSht>(pars.val1);
    if (windowPrefabSht == null)
      return QuestActionResult.Failure($"@任务系统, 正康, WindowPrefabSht没有找到{pars.val1}的ID");
    int winID;
    LuaWindowConfig.GetWindowIDByName(windowPrefabSht.Name, out winID);
    GameEntry.Lua.CloseUIWindow(winID);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult ItemLevelCheck(int val1, int val2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (ItemLevelCheck), val1, val2, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MakeChoice(int val1, int val2)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (MakeChoice), val1, val2, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult FakeSlotNumber(int val1)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (FakeSlotNumber), val1, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult SetCameraFov(ValuePars pars)
  {
    Singleton<CameraManager>.instance.SetCamFovOverride((float) pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult StayOnCity(int cityID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (StayOnCity), cityID, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static void AlliedCreateFinish(int alliedID, int typeIndex)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (AlliedCreateFinish), alliedID, typeIndex, 0, 0, 0);
  }

  public static QuestActionResult ShowSubTitleUI(ValuePars pars)
  {
    GlobalEvent.DispatchEvent("OpenShootingTipUI", (object) pars.val1, (object) pars.val2, (object) pars.val3);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult QuestForceEnterExamLevel(ValuePars pars)
  {
    GlobalEvent.DispatchEvent(nameof (QuestForceEnterExamLevel), (object) pars.val1, (object) pars.val2, (object) pars.val3);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GlobalLevelEvent(ValuePars pars)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("QuestGlobalLevelEvent", pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult TagEvaluated1(ValuePars pars)
  {
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(pars.val1);
    if (unitListByExcelId == null)
      return QuestActionResult.Successes();
    foreach (EntityUnit entityUnit in unitListByExcelId)
    {
      if (entityUnit == null || (UnityEngine.Object) entityUnit.beObject == (UnityEngine.Object) null || !entityUnit.isReadyInit)
      {
        Debug.LogError((object) "[任务系统], 实体未生成, 找Lqh>>>>>>>>>>>>>>>>");
      }
      else
      {
        switch (pars.val2)
        {
          case 1:
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object) entityUnit, "EntityEvaluatedEvent1");
            continue;
          case 2:
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object) entityUnit, "EntityEvaluatedEvent2");
            continue;
          case 3:
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object) entityUnit, "EntityEvaluatedEvent3");
            continue;
          case 4:
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object) entityUnit, "EntityEvaluatedEvent4");
            continue;
          case 5:
            Opsive.Shared.Events.EventHandler.ExecuteEvent((object) entityUnit, "EntityEvaluatedEvent5");
            continue;
          default:
            continue;
        }
      }
    }
    return QuestActionResult.Successes();
  }

  public static QuestActionResult MarkQuestTimerValueEvent(ValuePars pars)
  {
    if (FightDataManager.questTimerData == null)
      return QuestActionResult.Failure("[任务系统], MarkQuestTimerValueEvent, QuestTimerData为null");
    FightDataManager.questTimerData.SetMonitorID(pars.val1);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GuildLevel(int level)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GuildLevel), level, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static QuestActionResult GuildGeneratorLevel(int level)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (GuildGeneratorLevel), level, 0, 0, 0, 0);
    return QuestActionResult.Successes();
  }

  public static void DispatchInteractHpChange(
    int levelID,
    int curHp,
    int maxHp,
    int maxShd,
    int curShd)
  {
    GlobalEvent.DispatchEvent("QuestInteractiveHpChange", (object) levelID, (object) curHp, (object) maxHp, (object) maxShd, (object) curShd);
  }

  public static void OnPickupDrop(int itemID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("PickupDrop", itemID, 0, 0, 0, 0);
  }

  public static void DamageStatistics()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (DamageStatistics), 0, 0, 0, 0, 0);
  }

  public static void AirStayInMecha()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(nameof (AirStayInMecha), 0, 0, 0, 0, 0);
  }
}
