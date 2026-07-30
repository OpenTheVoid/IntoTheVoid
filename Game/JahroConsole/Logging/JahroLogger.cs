// Decompiled with JetBrains decompiler
// Type: JahroConsole.Logging.JahroLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace JahroConsole.Logging;

public class JahroLogger
{
  internal static event JahroCommandInputHandler OnLogEvent = (_param1, _param2, _param3) => { };

  internal static event Action OnClearAllLogs = () => { };

  internal static void Log(string message, string details, EJahroLogType logType)
  {
    JahroLogger.OnLogEvent(message, details, logType);
    JahroConsole.Core.NotificationService.NotificationService.Instance.InvokeLogAdded(JahroLogGroup.MatchGroup(logType));
  }

  internal static void LogCommand(string command, object[] parameters, string result)
  {
    JahroLogger.Log(JahroLogsFormatter.FormatCommand(command, parameters, result, 1), "", EJahroLogType.JahroCommand);
  }

  internal static void LogCommand(string command, object[] parameters, List<object> results)
  {
    string result1 = "";
    foreach (object result2 in results)
    {
      if (result2 != null)
        result1 = $"{result1}\n{result2.ToString()}";
    }
    JahroLogger.Log(JahroLogsFormatter.FormatCommand(command, parameters, result1, results.Count), "", EJahroLogType.JahroCommand);
  }

  internal static void ClearAllLogs()
  {
    JahroLogger.OnClearAllLogs();
    JahroConsole.Core.NotificationService.NotificationService.Instance.InvokeLogsClear();
  }
}
