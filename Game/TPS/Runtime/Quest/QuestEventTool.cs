// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestEventTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestEventTool
{
  public static readonly Dictionary<ActionTag, ActionConfig> ACITIONMAPPING = new Dictionary<ActionTag, ActionConfig>()
  {
    {
      ActionTag.Victory,
      new ActionConfig(new QuestActionDelegate(QuestEvent.Victory), ActionExecuteType.Immediate)
    },
    {
      ActionTag.EndlessLevelVictory,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessVictory))
    },
    {
      ActionTag.EndlessPassSelectVictory,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessPassSelectVictory))
    },
    {
      ActionTag.DirectEvacuation,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessDirectEvacuation))
    },
    {
      ActionTag.ShowUIEvent,
      new ActionConfig(new QuestActionDelegate(QuestEvent.Show3DUI), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.HideUIEvent,
      new ActionConfig(new QuestActionDelegate(QuestEvent.Hide3DUI))
    },
    {
      ActionTag.Defeat,
      new ActionConfig(new QuestActionDelegate(QuestEvent.Defeat))
    },
    {
      ActionTag.ShadowWay,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowMaskUI))
    },
    {
      ActionTag.CreateScarecrow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CreateEnemy))
    },
    {
      ActionTag.CloseShadow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CloseShadowMask))
    },
    {
      ActionTag.PlayTutorialVedio,
      new ActionConfig(new QuestActionDelegate(QuestEvent.PlayTutorialVideo))
    },
    {
      ActionTag.EnemySpawn,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EnemySpawn))
    },
    {
      ActionTag.TurnOffAlwaysLight,
      new ActionConfig(new QuestActionDelegate(QuestEvent.TurnOffAlwaysLight))
    },
    {
      ActionTag.GuideSkillFlag,
      new ActionConfig(new QuestActionDelegate(QuestEvent.GuideSkillFlag))
    },
    {
      ActionTag.DoubleJumpFlag,
      new ActionConfig(new QuestActionDelegate(QuestEvent.GuideJumpFlag))
    },
    {
      ActionTag.BlockSkillRePlace,
      new ActionConfig(new QuestActionDelegate(QuestEvent.BlockSkillRePlace))
    },
    {
      ActionTag.AddScore,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddScore))
    },
    {
      ActionTag.PlayInkDog,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EnterDogDialog))
    },
    {
      ActionTag.EntityUniversalEvent1,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent1), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent2,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent2), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent3,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent3), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent4,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent4), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent5,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent5), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent6,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent6), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent7,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent7), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.EntityUniversalEvent8,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EntityUniversalEvent8), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.HideUILevel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.HideUILevel))
    },
    {
      ActionTag.ShowUILevel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowUILevel))
    },
    {
      ActionTag.PlayCutscene,
      new ActionConfig(new QuestActionDelegate(QuestEvent.PlayCutscene))
    },
    {
      ActionTag.PlayRealtimeCutscene,
      new ActionConfig(new QuestActionDelegate(QuestEvent.PlayRealtimeCutscene))
    },
    {
      ActionTag.ShowNavigationPath,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowNavigationPath))
    },
    {
      ActionTag.PlayVideo,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EnterSystemCutscene))
    },
    {
      ActionTag.AwakeInteraction,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AwakeInteraction))
    },
    {
      ActionTag.StartNextLevel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.StartNextLevel))
    },
    {
      ActionTag.OpenRoleItemMask,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MaskRoleWindowCharacter))
    },
    {
      ActionTag.OpenFrameItemMask,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MaskFrameItem))
    },
    {
      ActionTag.OpenCraftItemMask,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MaskCraftWindowItem))
    },
    {
      ActionTag.OpenTeamChooseItemMask,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MaskTeamChooseWindowItem))
    },
    {
      ActionTag.ShowBattleTip,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowBattleSkillTip))
    },
    {
      ActionTag.ShowBaseControlTip,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowMoveTips))
    },
    {
      ActionTag.GetTeamInfo,
      new ActionConfig(new QuestActionDelegate(QuestEvent.GetTeamInfo))
    },
    {
      ActionTag.GetInLevelNow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EnterBattle))
    },
    {
      ActionTag.QuestStartLevel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestStartLevel))
    },
    {
      ActionTag.NPCMove,
      new ActionConfig(new QuestActionDelegate(QuestEvent.NpcMove))
    },
    {
      ActionTag.NPCFollow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.NpcFollow))
    },
    {
      ActionTag.NPCStopFollow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.NpcStopFollow))
    },
    {
      ActionTag.AddCharInTeam,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddCharInTeam))
    },
    {
      ActionTag.SkipCheckPage,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CalculateToMapWindow))
    },
    {
      ActionTag.HideEscapeButton,
      new ActionConfig(new QuestActionDelegate(QuestEvent.HideExitBattleButton))
    },
    {
      ActionTag.SwitchRoom,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchRoom))
    },
    {
      ActionTag.SwitchRogueRoom,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ChangeRogueRoom))
    },
    {
      ActionTag.SpawnRoguePortal,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SpawnRoguePortal))
    },
    {
      ActionTag.SetBaseThreat,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ChangeInteractionUtilThreatBase))
    },
    {
      ActionTag.LookAtNode,
      new ActionConfig(new QuestActionDelegate(QuestEvent.LookAtNode))
    },
    {
      ActionTag.EnemyLevelAdd,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessEnemyLevelAdd))
    },
    {
      ActionTag.UpdateEnemySpawn,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessUpdateEnemySpawn))
    },
    {
      ActionTag.ReadySpawn,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessReadySpawn))
    },
    {
      ActionTag.SpawnInteraction,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SpawnInteraction))
    },
    {
      ActionTag.ActivateInteractionGroup,
      new ActionConfig(new QuestActionDelegate(QuestEvent.OnActivateInteractionGroup))
    },
    {
      ActionTag.CancelStep,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CancelStep))
    },
    {
      ActionTag.CancelStepDelay0,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CancelStepDelay0))
    },
    {
      ActionTag.RefreshSpawnArea,
      new ActionConfig(new QuestActionDelegate(QuestEvent.RefreshSpawnArea))
    },
    {
      ActionTag.ActivateEnemyGroup,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EndlessActivateEnemyGroup))
    },
    {
      ActionTag.BuffAdd,
      new ActionConfig(new QuestActionDelegate(QuestEvent.FightBuffAdd))
    },
    {
      ActionTag.BuffUniversalEvent1,
      new ActionConfig(new QuestActionDelegate(QuestEvent.BuffUniversalEvent1))
    },
    {
      ActionTag.BuffUniversalEvent2,
      new ActionConfig(new QuestActionDelegate(QuestEvent.BuffUniversalEvent2))
    },
    {
      ActionTag.BuffUniversalEvent3,
      new ActionConfig(new QuestActionDelegate(QuestEvent.BuffUniversalEvent3))
    },
    {
      ActionTag.CloseMapStageInfoPanel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SetMapStageInfoPanelActive))
    },
    {
      ActionTag.OpenGuideImage,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ExamAvailable))
    },
    {
      ActionTag.CalculateAddTeam,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CalculateAddTeam))
    },
    {
      ActionTag.RogueReward,
      new ActionConfig(new QuestActionDelegate(QuestEvent.RogueReward))
    },
    {
      ActionTag.SwitchCharacter,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchCharacter))
    },
    {
      ActionTag.ClearEnemy,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ClearEnemy))
    },
    {
      ActionTag.SwitchNavmesh,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchNavmesh))
    },
    {
      ActionTag.MuteWeaknessSFX,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MuteWeaknessSFX))
    },
    {
      ActionTag.AlliedUniversalEvent1,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AlliedUniversalEvent1), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.AlliedUniversalEvent2,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AlliedUniversalEvent2), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.ShowNPCDialogue,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddInteractionBubble))
    },
    {
      ActionTag.SwitchInteractionLinkEntity,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchInteractionLinkEntity))
    },
    {
      ActionTag.StateChange,
      new ActionConfig(new QuestActionDelegate(QuestEvent.InteractionStateChange))
    },
    {
      ActionTag.StateAdd,
      new ActionConfig(new QuestActionDelegate(QuestEvent.InteractionStateChange))
    },
    {
      ActionTag.StateDelete,
      new ActionConfig(new QuestActionDelegate(QuestEvent.InteractionStateChange))
    },
    {
      ActionTag.StopRogueSpawner,
      new ActionConfig(new QuestActionDelegate(QuestEvent.StopRogueSpawner))
    },
    {
      ActionTag.UnlockRole,
      new ActionConfig(new QuestActionDelegate(QuestEvent.UnlockRole))
    },
    {
      ActionTag.OpenDialogue,
      new ActionConfig(new QuestActionDelegate(QuestEvent.OpenDialogue))
    },
    {
      ActionTag.AddNPCDialogue,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddNPCDialogue))
    },
    {
      ActionTag.RemoveNPCDialogue,
      new ActionConfig(new QuestActionDelegate(QuestEvent.RemoveNPCDialogue))
    },
    {
      ActionTag.ShowRuntimeNavigationPath,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowRuntimeNavigationPath))
    },
    {
      ActionTag.CreatAllied,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CreatAllied))
    },
    {
      ActionTag.SetMRTag,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SetMRTag))
    },
    {
      ActionTag.SwitchCHRAnimation,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchCHRAnimation))
    },
    {
      ActionTag.MiniMapShow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MiniMapShow))
    },
    {
      ActionTag.CharacterPanelShow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CharacterPanelShow))
    },
    {
      ActionTag.ShowOrHideUI,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowOrHideUI))
    },
    {
      ActionTag.CHRBodyTilt,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CHRBodyTilt))
    },
    {
      ActionTag.SetCityLevelTag,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SetCityLevelTag))
    },
    {
      ActionTag.ChangeCountdown,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ChangeCountdown))
    },
    {
      ActionTag.ResetCountdown,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ResetCountdown))
    },
    {
      ActionTag.ChangeQuestStepTimeRate,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ChangeQuestStepTimeRate))
    },
    {
      ActionTag.AddGold,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddGold))
    },
    {
      ActionTag.AddFuelSwitchMecha,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AddFuelSwitchMecha))
    },
    {
      ActionTag.SwitchMecha,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchMecha))
    },
    {
      ActionTag.SwitchMechaSkipEntry,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchMechaSkipEntry))
    },
    {
      ActionTag.PlayLevelTimeline,
      new ActionConfig(new QuestActionDelegate(QuestEvent.PlayLevelTimeline))
    },
    {
      ActionTag.CloseWindow,
      new ActionConfig(new QuestActionDelegate(QuestEvent.CloseWindow))
    },
    {
      ActionTag.SceneAnimationParametersChange,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ChangeSceneAnimation))
    },
    {
      ActionTag.AimAssistOption,
      new ActionConfig(new QuestActionDelegate(QuestEvent.AimAssistOptionEvent))
    },
    {
      ActionTag.PlayLevelCinemachine,
      new ActionConfig(new QuestActionDelegate(QuestEvent.PlayLevelCinemachineEvent))
    },
    {
      ActionTag.SwitchLevelDropPool,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SwitchLevelDropPool))
    },
    {
      ActionTag.SoftTutorial,
      new ActionConfig(new QuestActionDelegate(QuestEvent.SoftTutorialEvent))
    },
    {
      ActionTag.RogueRoomFinished,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestRogueRoomFinish))
    },
    {
      ActionTag.DispatchQuestEvent,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestDispatchQuestEvent))
    },
    {
      ActionTag.ShowSubTitleUI,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ShowSubTitleUI))
    },
    {
      ActionTag.GetLevelMod,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestGetLevelMod))
    },
    {
      ActionTag.ForceEnterExamLevel,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestForceEnterExamLevel))
    },
    {
      ActionTag.GlobalLevelEvent,
      new ActionConfig(new QuestActionDelegate(QuestEvent.GlobalLevelEvent))
    },
    {
      ActionTag.EntityEvaluatedEvent,
      new ActionConfig(new QuestActionDelegate(QuestEvent.TagEvaluated1), ActionExecuteType.WaitForLoad)
    },
    {
      ActionTag.MarkQuestTimerValue,
      new ActionConfig(new QuestActionDelegate(QuestEvent.MarkQuestTimerValueEvent))
    },
    {
      ActionTag.ClearEmyGroupByIndex,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ClearGroupEnemyByIndex))
    },
    {
      ActionTag.GetRandomUpgrade,
      new ActionConfig(new QuestActionDelegate(QuestEvent.QuestGetRandomUpgrade))
    },
    {
      ActionTag.TransformationTrial,
      new ActionConfig(new QuestActionDelegate(QuestEvent.EnterTransformation))
    },
    {
      ActionTag.ExitTransformation,
      new ActionConfig(new QuestActionDelegate(QuestEvent.ExitTransformation))
    }
  };

  public static int GetSpecificTag(ActionTag actionTag, ValuePars paramValuePars)
  {
    int specificTag = 0;
    switch (actionTag)
    {
      case ActionTag.SetDamageStatisticsTag:
        switch (paramValuePars.val1)
        {
          case 0:
            long num = (long) GameRecordManager.GetIntRecord(GameEventCharacterRecord.str_quest_cat, GameEventCharacterRecord.int_任务机甲累计对敌人造成伤害, 0) + (long) GameRecordManager.GetIntRecord(GameEventCharacterRecord.str_quest_cat, GameEventCharacterRecord.int_任务非机甲累计对敌人造成伤害, 0);
            specificTag = num > (long) int.MaxValue ? int.MaxValue : (int) num;
            break;
          case 1:
            specificTag = GameRecordManager.GetIntRecord(GameEventCharacterRecord.str_quest_cat, GameEventCharacterRecord.int_任务机甲累计对敌人造成伤害, 0);
            break;
        }
        break;
      case ActionTag.SetPickupDropTag:
        specificTag = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) FightDataManager.TmpDroppedAwardItems, paramValuePars.val1, 0);
        break;
      case ActionTag.SetGoldTag:
        specificTag = FightDataManager.accumulateGoldCount;
        break;
    }
    return specificTag;
  }
}
