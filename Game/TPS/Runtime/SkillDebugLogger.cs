// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillDebugLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class SkillDebugLogger
{
  public static bool Enabled = false;
  private static readonly List<SkillDebugLogger.Entry> _recent = new List<SkillDebugLogger.Entry>(256 /*0x0100*/);
  private const int MaxEntries = 2048 /*0x0800*/;
  private static readonly Dictionary<string, SkillDebugLogger.Stats> _stats = new Dictionary<string, SkillDebugLogger.Stats>(64 /*0x40*/);

  private static string Key(int unitId, int excelId, SkillIndex index)
  {
    return $"{unitId.ToString()}:{excelId.ToString()}:{((int) index).ToString()}";
  }

  private static void Add(
    SkillDebugLogger.EventType type,
    int actorUnitId,
    int actorExcelId,
    SkillIndex actorIndex,
    int targetUnitId,
    int targetExcelId,
    SkillIndex targetIndex,
    string reason,
    string source)
  {
    if (!SkillDebugLogger.Enabled)
      return;
    SkillDebugLogger.Entry entry = new SkillDebugLogger.Entry()
    {
      Time = Time.time,
      Type = type,
      ActorUnitId = actorUnitId,
      ActorExcelId = actorExcelId,
      ActorIndex = actorIndex,
      TargetUnitId = targetUnitId,
      TargetExcelId = targetExcelId,
      TargetIndex = targetIndex,
      Reason = reason,
      Source = source
    };
    SkillDebugLogger._recent.Add(entry);
    if (SkillDebugLogger._recent.Count > 2048 /*0x0800*/)
      SkillDebugLogger._recent.RemoveAt(0);
    string key = SkillDebugLogger.Key(targetUnitId, targetExcelId, targetIndex);
    SkillDebugLogger.Stats stats;
    if (!SkillDebugLogger._stats.TryGetValue(key, out stats))
    {
      stats = new SkillDebugLogger.Stats();
      SkillDebugLogger._stats[key] = stats;
    }
    switch (type)
    {
      case SkillDebugLogger.EventType.StartPrevented:
        ++stats.StartPrevented;
        break;
      case SkillDebugLogger.EventType.StartBlockedByOther:
        ++stats.StartBlockedByOther;
        break;
      case SkillDebugLogger.EventType.InterruptedByOther:
        ++stats.InterruptedByOther;
        break;
      case SkillDebugLogger.EventType.InterruptedRuntime:
        ++stats.InterruptedRuntime;
        break;
    }
    Debug.Log((object) $"[SkillDebug] {type} Actor({actorUnitId}:{actorExcelId}:{actorIndex}) -> Target({targetUnitId}:{targetExcelId}:{targetIndex}) Reason={reason} Source={source}");
  }

  public static void LogStartPrevented(SkillAbility ability, string reason)
  {
    int valueOrDefault = ability?.CharacterUnit?.ExcelID ?? default;
    SkillDebugLogger.Add(SkillDebugLogger.EventType.StartPrevented, valueOrDefault, ability.m_SkillId, ability.m_SkillIndex, valueOrDefault, ability.m_SkillId, ability.m_SkillIndex, reason, "SkillAbility");
  }

  public static void LogBlocked(SkillAbility blocker, SkillAbility blocked, string reason)
  {
    int? excelId = blocker?.CharacterUnit?.ExcelID;
    int valueOrDefault = excelId ?? default;
    excelId = blocked?.CharacterUnit?.ExcelID;
    int targetUnitId = excelId ?? valueOrDefault;
    SkillDebugLogger.Add(SkillDebugLogger.EventType.StartBlockedByOther, valueOrDefault, blocker.m_SkillId, blocker.m_SkillIndex, targetUnitId, blocked.m_SkillId, blocked.m_SkillIndex, reason, "SkillAbility");
  }

  public static void LogInterrupted(
    SkillAbility interrupter,
    SkillUnitBase targetUnit,
    string reason)
  {
    int? excelId = interrupter?.CharacterUnit?.ExcelID;
    int valueOrDefault = excelId ?? default;
    excelId = targetUnit?.OriginalCreator?.ExcelID;
    int targetUnitId = excelId ?? valueOrDefault;
    SkillDebugLogger.Add(SkillDebugLogger.EventType.InterruptedByOther, valueOrDefault, interrupter.m_SkillId, interrupter.m_SkillIndex, targetUnitId, targetUnit.ExcelID, targetUnit.RuntimeType, reason, "SkillInterrupted");
  }

  public static void LogRuntimeInterrupt(SkillUnitBase targetUnit, string reason)
  {
    int valueOrDefault = targetUnit?.OriginalCreator?.ExcelID ?? default;
    SkillDebugLogger.Add(SkillDebugLogger.EventType.InterruptedRuntime, valueOrDefault, targetUnit.ExcelID, targetUnit.RuntimeType, valueOrDefault, targetUnit.ExcelID, targetUnit.RuntimeType, reason, "SkillUnitBase");
  }

  public static IReadOnlyList<SkillDebugLogger.Entry> GetRecentEntries()
  {
    return (IReadOnlyList<SkillDebugLogger.Entry>) SkillDebugLogger._recent;
  }

  public static SkillDebugLogger.Stats GetStats(int unitId, int excelId, SkillIndex index)
  {
    SkillDebugLogger.Stats stats;
    SkillDebugLogger._stats.TryGetValue(SkillDebugLogger.Key(unitId, excelId, index), out stats);
    return stats;
  }

  public static void Clear()
  {
    SkillDebugLogger._recent.Clear();
    SkillDebugLogger._stats.Clear();
  }

  public enum EventType
  {
    StartAttempt,
    StartPrevented,
    StartBlockedByOther,
    InterruptedByOther,
    InterruptedRuntime,
    Stopped,
  }

  public class Entry
  {
    public float Time;
    public SkillDebugLogger.EventType Type;
    public int ActorExcelId;
    public SkillIndex ActorIndex;
    public int ActorUnitId;
    public int TargetExcelId;
    public SkillIndex TargetIndex;
    public int TargetUnitId;
    public string Reason;
    public string Source;
  }

  public class Stats
  {
    public int StartPrevented;
    public int StartBlockedByOther;
    public int InterruptedByOther;
    public int InterruptedRuntime;
  }
}
