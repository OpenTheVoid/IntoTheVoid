// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepListenerEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public static class StepListenerEX
{
  public static Dictionary<string, Type> STEPDIC = new Dictionary<string, Type>()
  {
    {
      "WaitTime",
      typeof (WaitTimeListener)
    },
    {
      "ServerDriven_WaitTime",
      typeof (WaitTimeListener)
    },
    {
      "CharacterStayTime",
      typeof (CharacterStayTime)
    },
    {
      "CharacterStayTotalTime",
      typeof (CharacterStayTotalTime)
    },
    {
      "RemoveBuffAndCalScore",
      typeof (RemoveBuffAndCalScore)
    },
    {
      "ServerDriven_RemoveBuffAndCalScore",
      typeof (RemoveBuffAndCalScore)
    },
    {
      "DestroyInteraction",
      typeof (DestroyInteraction)
    },
    {
      "ServerDriven_DestroyInteraction",
      typeof (DestroyInteraction)
    },
    {
      "DestroyAnyInteractions",
      typeof (DestroyAnyInteraction)
    },
    {
      "DistanceCheck",
      typeof (DistanceCheck)
    },
    {
      "GetAnyItem",
      typeof (GetAnyItem)
    },
    {
      "DestructibleMod",
      typeof (DestructibleMod)
    },
    {
      "Score",
      typeof (Score)
    },
    {
      "InteractEntity",
      typeof (InteractEntity)
    },
    {
      "ServerDriven_TagThresholdAnalyzer",
      typeof (ServerDrivenTagThresholdAnalyzer)
    },
    {
      "AirStayKill",
      typeof (StayAirKill)
    },
    {
      "AirStay",
      typeof (Value1NotLess)
    },
    {
      "CaptureCompletePercentage",
      typeof (CaptureCompletePercentage)
    },
    {
      "CharacterEnter",
      typeof (OR_Listener)
    },
    {
      "KillEnemyLevelID",
      typeof (OR_Listener)
    },
    {
      "TagThresholdAnalyzer",
      typeof (TagThresholdAnalyzer)
    },
    {
      "RapidKill",
      typeof (RapidKillListener)
    },
    {
      "RapidKillWeaponType",
      typeof (RapidWeaponKillListener)
    },
    {
      "KillEnemyType",
      typeof (OR_Listener)
    },
    {
      "ServerDriven_KillEnemyType",
      typeof (OR_Listener)
    },
    {
      "QuestBuffLayerChange",
      typeof (QuestBuffLayerChangeListener)
    },
    {
      "QuestBuffTierChange",
      typeof (QuestBuffTierChangeListener)
    },
    {
      "WindowOnStackTop",
      typeof (WindowOnStackTopListener)
    },
    {
      "SpecificQuestFinish",
      typeof (SpecificQuestFinishListener)
    },
    {
      "ExamAvailable",
      typeof (ExamAvailableListener)
    },
    {
      "LoadFinish",
      typeof (LoadFinishListener)
    },
    {
      "EntityPointFinish",
      typeof (EntityPointFinishListener)
    },
    {
      "IsPossessingItem",
      typeof (IsPossessingItemListener)
    },
    {
      "UnlockCharacter",
      typeof (UnlockCharacterListener)
    },
    {
      "MRNotLess",
      typeof (MRNotLessListener)
    },
    {
      "RRNotLess",
      typeof (CurrentRRListener)
    },
    {
      "ItemLevelCheck",
      typeof (ItemLevelCheckListener)
    },
    {
      "HaveInteractionState",
      typeof (HaveInteractionStateListener)
    },
    {
      "DeleteInteractionState",
      typeof (DeleteInteractionStateListener)
    },
    {
      "StateNotIncludeInteractor",
      typeof (StateNotIncludeInteractorListener)
    },
    {
      "ConnectNode",
      typeof (ConnectNodeListener)
    },
    {
      "AtModLevel",
      typeof (AtModLevelListener)
    },
    {
      "GuildLevel",
      typeof (GuildLevelListener)
    },
    {
      "GuildGeneratorLevel",
      typeof (GuildGeneratorLevelListener)
    }
  };

  public static IStepListenerInterface CreateListener(
    IStepInfo stepInfo,
    StepMonitorSht _data,
    StepAction listenerEvent)
  {
    Type type;
    IStepListenerInterface listener = StepListenerEX.STEPDIC.TryGetValue(_data.MonitorName, out type) ? (IStepListenerInterface) ReferencePool.Acquire(type) : (_data.MonitorName.Contains("Any_") ? (IStepListenerInterface) ReferencePool.Acquire<OR_Listener>() : (IStepListenerInterface) ReferencePool.Acquire<DefaultListener>());
    listener.Init(stepInfo, _data, listenerEvent);
    return listener;
  }
}
