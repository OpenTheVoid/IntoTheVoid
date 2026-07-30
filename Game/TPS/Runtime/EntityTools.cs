// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public static class EntityTools
{
  public static readonly Dictionary<EntityTriggerType, string> NoArgsEventsDictionary = new Dictionary<EntityTriggerType, string>()
  {
    {
      EntityTriggerType.OnCharacterAimLockEnter,
      "OnAimLockEnter"
    },
    {
      EntityTriggerType.OnCharacterAimLockStay,
      "OnAimLockStay"
    },
    {
      EntityTriggerType.OnCharacterAimLockExit,
      "OnAimLockExit"
    },
    {
      EntityTriggerType.OnIngamePuzzleSolved,
      "OnIngamePuzzleSolved"
    },
    {
      EntityTriggerType.RequestCustomInteractButton,
      "RequestCustomInteractButton"
    },
    {
      EntityTriggerType.OnCharacterTrans,
      "OnCharacterTrans"
    }
  };
  public static readonly Dictionary<EntitySubTriggerEventType, string> NoArgsSubEventsDictionary = new Dictionary<EntitySubTriggerEventType, string>()
  {
    {
      EntitySubTriggerEventType.OnCatchUpWithUnit,
      "OnCatchUpWithUnit"
    },
    {
      EntitySubTriggerEventType.OnEntityMoveEnd,
      "OnEntityMoveEnd"
    },
    {
      EntitySubTriggerEventType.OnRunePuzzleReset,
      "OnRunePuzzleReset"
    },
    {
      EntitySubTriggerEventType.OnRunePuzzleSolved,
      "OnRunePuzzleSolved"
    },
    {
      EntitySubTriggerEventType.ElevatorAtStart,
      "ElevatorAtStart"
    },
    {
      EntitySubTriggerEventType.ElevatorAtEnd,
      "ElevatorAtEnd"
    },
    {
      EntitySubTriggerEventType.OnCaptureComplete,
      "OnCaptureCompleted"
    },
    {
      EntitySubTriggerEventType.OnDiggingPause,
      "OnDigginPause"
    },
    {
      EntitySubTriggerEventType.OnDiggingResume,
      "OnDiggingResume"
    },
    {
      EntitySubTriggerEventType.OnDiggingComplete,
      "OnDiggingComplete"
    },
    {
      EntitySubTriggerEventType.OnCharaExitBattle,
      "OnCharacterExitBattle"
    },
    {
      EntitySubTriggerEventType.ServerDrivenAnyCharEnter,
      "ServerDrivenAnyCharEnter"
    },
    {
      EntitySubTriggerEventType.EventTrriger_EnemyArchwingComplete,
      "EventTrriger_EnemyArchwingComplete"
    },
    {
      EntitySubTriggerEventType.EventTrriger_PlayerArchwingComplete,
      "EventTrriger_PlayerArchwingComplete"
    },
    {
      EntitySubTriggerEventType.EventTrriger_PlayerTryArchwing,
      "EventTrriger_PlayerTryArchwing"
    }
  };

  public static bool IsDrop(EntityTriggerType eventType)
  {
    return eventType == EntityTriggerType.OnDropTriggerEnter || eventType == EntityTriggerType.OnDropTriggerExit;
  }

  public static bool IsCollisionEventType(EntityTriggerType eventType)
  {
    return eventType == EntityTriggerType.OnEnter || eventType == EntityTriggerType.OnStay || eventType == EntityTriggerType.OnLeave || eventType == EntityTriggerType.OnCollision;
  }

  public static bool IsCharacterEventType(EntityTriggerType eventType)
  {
    return eventType == EntityTriggerType.OnCharacterEnter || eventType == EntityTriggerType.OnCharacterEnterImmediate || eventType == EntityTriggerType.OnCharacterStay || eventType == EntityTriggerType.OnCharacterExit;
  }

  public static string GetEventName(EntityTriggerType eventType)
  {
    switch (eventType)
    {
      case EntityTriggerType.OnEnter:
        return "OnEntityTriggerEnter";
      case EntityTriggerType.OnCollision:
        return "OnEntityCollision";
      case EntityTriggerType.OnLeave:
        return "OnEntityTriggerExit";
      case EntityTriggerType.OnStay:
        return "OnEntityTriggerStay";
      case EntityTriggerType.OnCharacterEnter:
        return "OnCharacterEnter";
      case EntityTriggerType.OnCharacterStay:
        return "OnCharacterStay";
      case EntityTriggerType.OnCharacterExit:
        return "OnCharacterExit";
      case EntityTriggerType.OnCharacterAimLockEnter:
        return "OnAimLockEnter";
      case EntityTriggerType.OnCharacterAimLockStay:
        return "OnAimLockStay";
      case EntityTriggerType.OnCharacterAimLockExit:
        return "OnAimLockExit";
      case EntityTriggerType.OnIngamePuzzleSolved:
        return "OnIngamePuzzleSolved";
      case EntityTriggerType.OnCharacterEnterImmediate:
        return "OnCharacterEnterImmediate";
      case EntityTriggerType.RequestCustomInteractButton:
        return "RequestCustomInteractButton";
      case EntityTriggerType.OnDropTriggerEnter:
        return "OnDropTriggerEnter";
      case EntityTriggerType.OnDropTriggerExit:
        return "OnDropTriggerExit";
      case EntityTriggerType.OnCharacterTrans:
        return "OnCharacterTrans";
      case EntityTriggerType.OnHitOtherAfter:
        return "OnHitOtherAfter";
      case EntityTriggerType.CalculateGiveDamageAfter:
        return "CalculateGiveDamageAfter";
      default:
        return string.Empty;
    }
  }

  public static string GetSubEventName(EntitySubTriggerEventType eventType)
  {
    switch (eventType)
    {
      case EntitySubTriggerEventType.OnRoomEnemyClear:
        return "RoomEnemyClear";
      case EntitySubTriggerEventType.OnRoomStateChange:
        return "UIRoomStateEvent";
      case EntitySubTriggerEventType.OnRoomEventEnd:
        return "RoomEventEnd";
      case EntitySubTriggerEventType.OnCatchUpWithUnit:
        return "OnCatchUpWithUnit";
      case EntitySubTriggerEventType.OnCharaExitBattle:
        return "OnCharacterExitBattle";
      case EntitySubTriggerEventType.OnEntityMoveEnd:
        return "OnEntityMoveEnd";
      case EntitySubTriggerEventType.OnRoomEmyWaveChange:
        return "SpawnerEmyWaveChange";
      case EntitySubTriggerEventType.OnEntityUniversalEvent1:
        return "EntityUniversalEvent1";
      case EntitySubTriggerEventType.OnEntityUniversalEvent2:
        return "EntityUniversalEvent2";
      case EntitySubTriggerEventType.OnEntityUniversalEvent3:
        return "EntityUniversalEvent3";
      case EntitySubTriggerEventType.OnEntityUniversalEvent4:
        return "EntityUniversalEvent4";
      case EntitySubTriggerEventType.OnRuneActivate:
        return "OnRuneActivate";
      case EntitySubTriggerEventType.OnRunePuzzleReset:
        return "OnRunePuzzleReset";
      case EntitySubTriggerEventType.OnRunePuzzleSolved:
        return "OnRunePuzzleSolved";
      case EntitySubTriggerEventType.ElevatorAtStart:
        return "ElevatorAtStart";
      case EntitySubTriggerEventType.ElevatorAtEnd:
        return "ElevatorAtEnd";
      case EntitySubTriggerEventType.OnCaptureComplete:
        return "OnCaptureCompleted";
      case EntitySubTriggerEventType.OnRuneActivateSuccess:
        return "OnRuneActivateSuccess";
      case EntitySubTriggerEventType.OnRuneActivateFail:
        return "OnRuneActivateFail";
      case EntitySubTriggerEventType.OnDiggingPause:
        return "OnDigginPause";
      case EntitySubTriggerEventType.OnDiggingResume:
        return "OnDiggingResume";
      case EntitySubTriggerEventType.OnDiggingComplete:
        return "OnDiggingComplete";
      case EntitySubTriggerEventType.OnEntityUniversalEvent5:
        return "EntityUniversalEvent5";
      case EntitySubTriggerEventType.OnEntityUniversalEvent6:
        return "EntityUniversalEvent6";
      case EntitySubTriggerEventType.OnEntityUniversalEvent7:
        return "EntityUniversalEvent7";
      case EntitySubTriggerEventType.OnEntityUniversalEvent8:
        return "EntityUniversalEvent8";
      case EntitySubTriggerEventType.OnEntityEvaluatedEvent1:
        return "EntityEvaluatedEvent1";
      case EntitySubTriggerEventType.OnEntityEvaluatedEvent2:
        return "EntityEvaluatedEvent2";
      case EntitySubTriggerEventType.OnEntityEvaluatedEvent3:
        return "EntityEvaluatedEvent3";
      case EntitySubTriggerEventType.OnEntityEvaluatedEvent4:
        return "EntityEvaluatedEvent4";
      case EntitySubTriggerEventType.OnEntityEvaluatedEvent5:
        return "EntityEvaluatedEvent5";
      case EntitySubTriggerEventType.ServerDrivenAnyCharEnter:
        return "ServerDrivenAnyCharEnter";
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent1:
        return SpawnerEvent.EntitySpawnerEvent1.ToString();
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent2:
        return SpawnerEvent.EntitySpawnerEvent2.ToString();
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent3:
        return SpawnerEvent.EntitySpawnerEvent3.ToString();
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent4:
        return SpawnerEvent.EntitySpawnerEvent4.ToString();
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent5:
        return SpawnerEvent.EntitySpawnerEvent5.ToString();
      case EntitySubTriggerEventType.OnSpawnerUniversalEvent6:
        return SpawnerEvent.EntitySpawnerEvent6.ToString();
      case EntitySubTriggerEventType.EventTrriger_EnemyArchwingComplete:
        return "EventTrriger_EnemyArchwingComplete";
      case EntitySubTriggerEventType.EventTrriger_PlayerArchwingComplete:
        return "EventTrriger_PlayerArchwingComplete";
      case EntitySubTriggerEventType.EventTrriger_PlayerTryArchwing:
        return "EventTrriger_PlayerTryArchwing";
      default:
        return string.Empty;
    }
  }

  public static bool IsNoArgsEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnCatchUpWithUnit || eventType == EntitySubTriggerEventType.OnEntityMoveEnd || eventType == EntitySubTriggerEventType.OnRunePuzzleReset || eventType == EntitySubTriggerEventType.OnRunePuzzleSolved || eventType == EntitySubTriggerEventType.ElevatorAtStart || eventType == EntitySubTriggerEventType.ElevatorAtEnd || eventType == EntitySubTriggerEventType.OnCaptureComplete || eventType == EntitySubTriggerEventType.OnDiggingPause || eventType == EntitySubTriggerEventType.OnDiggingResume || eventType == EntitySubTriggerEventType.OnDiggingComplete || eventType == EntitySubTriggerEventType.OnCharaExitBattle || eventType == EntitySubTriggerEventType.ServerDrivenAnyCharEnter || eventType == EntitySubTriggerEventType.EventTrriger_EnemyArchwingComplete || eventType == EntitySubTriggerEventType.EventTrriger_PlayerArchwingComplete || eventType == EntitySubTriggerEventType.EventTrriger_PlayerTryArchwing;
  }

  public static bool IsUniversalEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnEntityUniversalEvent1 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent2 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent3 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent4 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent5 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent6 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent7 || eventType == EntitySubTriggerEventType.OnEntityUniversalEvent8;
  }

  public static bool IsEvaluatedEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnEntityEvaluatedEvent1 || eventType == EntitySubTriggerEventType.OnEntityEvaluatedEvent2 || eventType == EntitySubTriggerEventType.OnEntityEvaluatedEvent3 || eventType == EntitySubTriggerEventType.OnEntityEvaluatedEvent4 || eventType == EntitySubTriggerEventType.OnEntityEvaluatedEvent5;
  }

  public static bool IsSpawnerEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent1 || eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent2 || eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent3 || eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent4 || eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent5 || eventType == EntitySubTriggerEventType.OnSpawnerUniversalEvent6;
  }

  public static bool IsRoomEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnRoomEnemyClear || eventType == EntitySubTriggerEventType.OnRoomEmyWaveChange || eventType == EntitySubTriggerEventType.OnRoomStateChange || eventType == EntitySubTriggerEventType.OnRoomEventEnd;
  }

  public static bool IsRuneEventType(EntitySubTriggerEventType eventType)
  {
    return eventType == EntitySubTriggerEventType.OnRuneActivate || eventType == EntitySubTriggerEventType.OnRuneActivateSuccess || eventType == EntitySubTriggerEventType.OnRuneActivateFail;
  }
}
