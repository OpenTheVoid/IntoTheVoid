// Decompiled with JetBrains decompiler
// Type: AudioDebugLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TPS.RunTime;

#nullable disable
public static class AudioDebugLogger
{
  private static AudioDebugLogger.LogLevel _currentLogLevel = AudioDebugLogger.LogLevel.Info;
  private static bool _enableDetailedLogging = false;
  private static readonly Dictionary<string, int> _eventCallCount = new Dictionary<string, int>();
  private static readonly Dictionary<string, DateTime> _lastLogTime = new Dictionary<string, DateTime>();
  private static readonly object _logLock = new object();

  public static void SetLogLevel(AudioDebugLogger.LogLevel level)
  {
    AudioDebugLogger._currentLogLevel = level;
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Info, nameof (AudioDebugLogger), $"日志级别设置为: {level}");
  }

  public static void EnableDetailedLogging(bool enable)
  {
    AudioDebugLogger._enableDetailedLogging = enable;
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Info, nameof (AudioDebugLogger), "详细日志记录: " + (enable ? "开启" : "关闭"));
  }

  public static void Log(AudioDebugLogger.LogLevel level, string category, string message)
  {
    if (level > AudioDebugLogger._currentLogLevel)
      return;
    string message1 = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}][Audio-{category}] {message}";
    if (level == AudioDebugLogger.LogLevel.Error)
      LogManager.LogError(message1);
  }

  [Conditional("ENABLE_LOG")]
  public static void LogStringReplacement(
    string original,
    string processed,
    AudioContext context,
    string methodName = "")
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Debug)
      return;
    lock (AudioDebugLogger._logLock)
    {
      string contextInfo = AudioDebugLogger.GetContextInfo(context);
      if (original != processed)
      {
        AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Debug, "StringReplace", $"[{methodName}] 字符串替换:\n  原始: '{original}'\n  结果: '{processed}'\n  上下文: {contextInfo}");
      }
      else
      {
        if (!AudioDebugLogger._enableDetailedLogging)
          return;
        AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Verbose, "StringReplace", $"[{methodName}] 无替换: '{original}' (上下文: {contextInfo})");
      }
    }
  }

  [Conditional("ENABLE_LOG")]
  public static void LogEventGeneration(string eventName, AudioContext context, string methodName = "")
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Info)
      return;
    lock (AudioDebugLogger._logLock)
    {
      int num;
      AudioDebugLogger._eventCallCount.TryGetValue(eventName, out num);
      AudioDebugLogger._eventCallCount[eventName] = num + 1;
      string contextInfo = AudioDebugLogger.GetContextInfo(context);
      AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Info, "EventGen", $"{$"[{methodName}] 生成Event: '{eventName}' (第{num + 1}次)\n"}  上下文: {contextInfo}");
    }
  }

  [Conditional("ENABLE_LOG")]
  public static void LogStateGeneration(
    string stateGroup,
    string stateValue,
    AudioContext context,
    string methodName = "")
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Info)
      return;
    string contextInfo = AudioDebugLogger.GetContextInfo(context);
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Info, "StateGen", $"[{methodName}] 生成State:\n  Group: '{stateGroup}'\n  Value: '{stateValue}'\n  上下文: {contextInfo}");
  }

  [Conditional("ENABLE_LOG")]
  public static void LogPlaceholderProcessing(
    string placeholder,
    string replacement,
    AudioContext context)
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Debug)
      return;
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Debug, "Placeholder", $"占位符处理: '{placeholder}' -> '{replacement}'\n{$"  ObjectID: {context.ObjectID}, DynamicsID: {context.DynamicsID}"}");
  }

  [Conditional("ENABLE_LOG")]
  public static void LogCacheHit(string template, bool isHit)
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Verbose)
      return;
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Verbose, "Cache", $"缓存{(isHit ? "命中" : "未命中")}: '{template}'");
  }

  public static void LogError(string operation, string details, Exception ex = null)
  {
    string message = $"音频处理错误 [{operation}]: {details}";
    if (ex != null)
      message = $"{message}\n异常: {ex.Message}\n堆栈: {ex.StackTrace}";
    AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Error, "Error", message);
  }

  [Conditional("ENABLE_LOG")]
  public static void LogPerformance(string operation, long elapsedMs, string details = "")
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Debug)
      return;
    AudioDebugLogger.Log(elapsedMs > 10L ? AudioDebugLogger.LogLevel.Warning : AudioDebugLogger.LogLevel.Debug, "Performance", $"性能统计 [{operation}]: {elapsedMs}ms {details}");
  }

  [Conditional("ENABLE_LOG")]
  public static void LogStatistics()
  {
    if (AudioDebugLogger._currentLogLevel < AudioDebugLogger.LogLevel.Info)
      return;
    lock (AudioDebugLogger._logLock)
    {
      StringBuilder sb = TPS.RunTime.StringBuilderCache.Acquire();
      sb.AppendLine("=== 音频调试统计 ===");
      sb.AppendLine($"Event调用统计 (共{AudioDebugLogger._eventCallCount.Count}个不同Event):");
      foreach (KeyValuePair<string, int> keyValuePair in AudioDebugLogger._eventCallCount.OrderByDescending<KeyValuePair<string, int>, int>((Func<KeyValuePair<string, int>, int>) (x => x.Value)).Take<KeyValuePair<string, int>>(10))
        sb.AppendLine($"  {keyValuePair.Key}: {keyValuePair.Value}次");
      AudioDebugLogger.Log(AudioDebugLogger.LogLevel.Info, "Statistics", TPS.RunTime.StringBuilderCache.GetStringAndRelease(sb));
    }
  }

  private static string GetContextInfo(AudioContext context)
  {
    List<string> values = new List<string>();
    if (context.ObjectID != 0)
      values.Add($"ObjID:{context.ObjectID}");
    if (context.FrameID != 0)
      values.Add($"FrameID:{context.FrameID}");
    if (context.DynamicsID != 0)
      values.Add($"DynID:{context.DynamicsID}");
    if (context.NetworkID != 0)
      values.Add($"NetID:{context.NetworkID}");
    if (context.SkillIndex != 0)
      values.Add($"SkillIdx:{context.SkillIndex}");
    if (context.Index != 0)
      values.Add($"Idx:{context.Index}");
    if (context.MagazineIndex != 0)
      values.Add($"MagIdx:{context.MagazineIndex}");
    if (!string.IsNullOrEmpty(context.CharacterName))
      values.Add("CharName:" + context.CharacterName);
    if (!string.IsNullOrEmpty(context.KnotName))
      values.Add("KnotName:" + context.KnotName);
    if (context.SurfaceType.HasValue)
      values.Add($"Surface:{context.SurfaceType}");
    if (context.MaterialType.HasValue)
      values.Add($"Material:{context.MaterialType}");
    return values.Count <= 0 ? "Empty" : string.Join(", ", (IEnumerable<string>) values);
  }

  private static bool ShouldLog(string key, TimeSpan interval)
  {
    lock (AudioDebugLogger._logLock)
    {
      DateTime dateTime;
      if (AudioDebugLogger._lastLogTime.TryGetValue(key, out dateTime) && DateTime.Now - dateTime < interval)
        return false;
      AudioDebugLogger._lastLogTime[key] = DateTime.Now;
      return true;
    }
  }

  public enum LogLevel
  {
    None,
    Error,
    Warning,
    Info,
    Debug,
    Verbose,
  }
}
