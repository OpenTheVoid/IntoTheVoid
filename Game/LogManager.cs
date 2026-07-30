// Decompiled with JetBrains decompiler
// Type: LogManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPS.Spawner;
using UnityEngine;

#nullable disable
public class LogManager : Singleton<LogManager>
{
  private static readonly Dictionary<LOGTYPE, string> colorSetting = new Dictionary<LOGTYPE, string>()
  {
    {
      LOGTYPE.Null,
      ColorTool.green
    },
    {
      LOGTYPE.Entity,
      ColorTool.green
    },
    {
      LOGTYPE.Spawner,
      ColorTool.palevioletred
    },
    {
      LOGTYPE.Buff,
      ColorTool.trquoise
    },
    {
      LOGTYPE.Skill,
      ColorTool.purple
    },
    {
      LOGTYPE.Debug,
      ColorTool.teal
    },
    {
      LOGTYPE.Net,
      ColorTool.darksalmon
    },
    {
      LOGTYPE.Lua,
      ColorTool.darkorange
    },
    {
      LOGTYPE.Map,
      ColorTool.yellow
    },
    {
      LOGTYPE.Formula,
      ColorTool.bisque
    },
    {
      LOGTYPE.Animator,
      ColorTool.red
    },
    {
      LOGTYPE.LevelDrop,
      ColorTool.yellow
    }
  };

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void LogError(string message)
  {
    UnityGameFramework.Runtime.Log.Error(message);
    BuglyAgent.PrintLog(LogSeverity.LogError, "{0}", new object[1]
    {
      (object) message
    });
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void SpawnerLogError(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Spawner))
      return;
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<string, string>("ERROR --> Check <color={0}>[Spawner]</color> {1}", ColorTool.red, log));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void SpawnerLogError(SpawnerBase spawner, string log)
  {
    UnityGameFramework.Runtime.Log.Error(string.Format($"ERROR --> [Spawner] ID: {spawner.m_spawnerData.spawnerSht.ID}, <color={ColorTool.red}>[Spawner]</color> {log}"));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void DropLogError(string log)
  {
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<string, string>("ERROR --> Check <color={0}>[LevelDrop]</color> {1}", ColorTool.red, log));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void BCLogError(BuffComponentBase com, string log)
  {
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<int, System.Type, string>("ERROR --> Check [Buff] @ID:[{0}]  @Component:[{1}]: {2}", com.m_Buff.ExcelID, com.GetType(), log));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void BCLogError(string log)
  {
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<string, string>("ERROR --> Check <color={0}>[Buff]</color> {1}", ColorTool.trquoise, log));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void ECLogError(EntityComponentBase com, string log)
  {
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<int, System.Type, string>("ERROR --> [Entity] @ID:[{0}] @Component:{1}: {2}", com.m_Entity.ExcelID, com.GetType(), log));
  }

  public static void EditorLogError(string log)
  {
    UnityEngine.Debug.LogError((object) ("编辑器保存报错 " + log.ToString()));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void UnitLogWarning(BaseUnit baseUnit, string log)
  {
    switch (baseUnit)
    {
      case null:
        break;
      case EntityUnit _:
        break;
      case SkillUnitBase _:
        break;
      case BuffUnit _:
        break;
      case CharacterUnit _:
        break;
      case EnemyUnit _:
        break;
      default:
        AlliedUnit alliedUnit = baseUnit as AlliedUnit;
        break;
    }
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void UnitLogError(BaseUnit baseUnit, string log)
  {
    if (baseUnit == null)
      return;
    UnityGameFramework.Runtime.Log.Error (GameFramework.Utility.Text.Format<string, int, int, string>("ERROR --> Check [{0}] ID:[{1}] UID:[{2}]: {3}", baseUnit is EntityUnit ? "Entity" : (baseUnit is SkillUnitBase ? "Skill" : (baseUnit is BuffUnit ? "Buff" : (baseUnit is CharacterUnit ? "Character" : (baseUnit is EnemyUnit ? "Enemy" : (baseUnit is AlliedUnit ? "Drone" : "BaseUnit"))))), baseUnit.ExcelID, baseUnit.UID, log));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void SkillLogError(SkillComponentBase com, string log)
  {
    BuglyAgent.PrintLog(LogSeverity.LogError, "{0}", new object[1]
    {
      (object) log
    });
    UnityGameFramework.Runtime.Log.Error(string.Format($"ERROR --> Check [Skill] ID:[{com.m_SkillUnit.ExcelID}] UID:[{com.m_SkillUnit.UID}]: {log}"));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void NetLogError(string log)
  {
    BuglyAgent.PrintLog(LogSeverity.LogError, "{0}", new object[1]
    {
      (object) log
    });
    UnityGameFramework.Runtime.Log.Error(string.Format($"ERROR --> Check <color={ColorTool.red}>[Net]</color> {log}"));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void LuaLogError(string log)
  {
    BuglyAgent.PrintLog(LogSeverity.LogError, "{0}", new object[1]
    {
      (object) log
    });
    UnityGameFramework.Runtime.Log.Error(string.Format($"ERROR --> Check <color={ColorTool.red}>[Lua]</color> {log}"));
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void AILogError(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.AI))
      return;
    log = $"<color={ColorTool.red}>[AI]</color> {log}";
    UnityGameFramework.Runtime.Log.Error(log);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LevelLogError(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Level))
      return;
    log = $"<color={ColorTool.purple}>[Level]</color> {log}";
    UnityGameFramework.Runtime.Log.Error(log);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LevelLogWarning(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Level))
      return;
    log = $"<color={ColorTool.yellow}>[Level]</color> {log}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LevelLog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Level))
      return;
    log = $"<color={ColorTool.yellow}>[Level]</color> {log}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal(string message)
  {
    BuglyAgent.PrintLog(LogSeverity.LogError, "{0}", new object[1]
    {
      (object) message
    });
    UnityGameFramework.Runtime.Log.Fatal(message);
  }

  private static LOGTYPE showLogtype => LogConfig.instance._logtype;

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Log(string message, LOGTYPE logtype = LOGTYPE.Debug)
  {
    if (LogManager.BlockLog(logtype))
      return;
    message = $"<color={LogManager.colorSetting[logtype]}> [{logtype.ToString()}] </color> {message}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void SpawnerLog(string log)
  {
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void DropLog(string log)
  {
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void BCLog(string log) => LogManager.BlockLog(LOGTYPE.Buff);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void BCLog(BuffComponentBase com, string log) => LogManager.BlockLog(LOGTYPE.Buff);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void ECLog(EntityComponentBase com, string log)
  {
    LogManager.BlockLog(LOGTYPE.Entity);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void NetLog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Net))
      return;
    log = $"<color={ColorTool.yellow}>[Net]</color> {log}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LuaLog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Lua))
      return;
    log = $"<color={ColorTool.yellow}>[Lua]</color> {log}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void AILog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.AI))
      return;
    log = $"<color={ColorTool.trquoise}>[AI]</color> {log}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void MoveLog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Move))
      return;
    log = $"<color={ColorTool.palevioletred}>[Move]</color> {log}";
  }

  private static string GetTimeStamp() => DateTime.Now.ToString("HH:mm:ss");

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LaserLog(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Debug))
      return;
    log = $"<color={ColorTool.palevioletred}>[Laser]</color> {log}";
  }

  public static void FungusLog(string log)
  {
  }

  public static bool BlockLog(LOGTYPE logtype)
  {
    return LogManager.showLogtype == LOGTYPE.Null || (LogManager.showLogtype & logtype) == LOGTYPE.Null;
  }

  [Conditional("ENABLE_LOG")]
  public static void DrawLine(Vector3 startPos, Vector3 endPos, Color rayColor)
  {
    UnityEngine.Debug.DrawLine(startPos, endPos, rayColor);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void ECLogWarning(EntityComponentBase com, string log)
  {
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void LogWarning(string message)
  {
    if (LogManager.BlockLog(LOGTYPE.Debug))
      return;
    message = $"<color={ColorTool.red}> [警告] </color> {message}";
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void SpawnerLogWarning(string log) => LogManager.BlockLog(LOGTYPE.Spawner);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void DropLogWarning(string log) => LogManager.BlockLog(LOGTYPE.LevelDrop);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void NetLogWarning(string log)
  {
    if (LogManager.BlockLog(LOGTYPE.Net))
      return;
    log = $"<color={ColorTool.yellow}>[Net]</color> {log}";
  }
}
