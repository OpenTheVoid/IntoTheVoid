// Decompiled with JetBrains decompiler
// Type: JahroConsole.Logging.JahroLogsFormatter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace JahroConsole.Logging;

internal static class JahroLogsFormatter
{
  private const string ERROR = "<color=#FA002D>ERROR</color>:";
  private const string ASSERT = "<color=#FA002D>ASSERT</color>:";
  private const string EXCEPTION = "<color=#FA002D><b>EXCEPTION</b></color>:";
  private const string LOG = "<color=#D6D7DF>LOG</color>:";
  private const string WARNING = "<color=#FF5C01>WARNING</color>:";
  private const string JAHRO_COMMAND = "<color=#17E96B>{0}</color>";
  private const string JAHRO_COMMAND_OBJ_COUNT = "<color=#FF5C01>[objects:{0}]</color>";
  private const string TEXT_COLOR_WITH_FILTER = "#6A6A6A";
  private const string TEXT_COLOR_WITHOUT_FILTER = "#D6D7DF";

  internal static string FormatToConsoleMessage(JahroCommandEntity entity, string filter)
  {
    string prefix = JahroLogsFormatter.GetPrefix(entity);
    string filteredString = JahroLogsFormatter.GetFilteredString(entity.Message, filter);
    string str = string.IsNullOrEmpty(filter) ? "#D6D7DF" : "#6A6A6A";
    return $"{prefix} <color={str}>{filteredString}</color>";
  }

  internal static string FormatToConsoleDetails(JahroCommandEntity entity, string filter)
  {
    return JahroLogsFormatter.GetFilteredString(entity.StackTrace, filter);
  }

  internal static string FormatCommand(
    string command,
    object[] parameters,
    string result,
    int objectCount)
  {
    string str1 = $"<color=#17E96B>{"> " + command}</color>";
    string str2 = "";
    string str3 = str1;
    if (objectCount > 1)
      str3 += $"<color=#FF5C01>[objects:{objectCount}]</color>";
    if (parameters != null)
    {
      foreach (object parameter in parameters)
        str2 += parameter.ToString();
      str3 = $"{str3} {str2}";
    }
    if (!string.IsNullOrEmpty(result))
      str3 = $"{str3}\n{result}";
    return str3;
  }

  private static string GetPrefix(JahroCommandEntity entity)
  {
    string prefix = "";
    switch (entity.LogType)
    {
      case EJahroLogType.Error:
      case EJahroLogType.JahroError:
        prefix = "<color=#FA002D>ERROR</color>:";
        break;
      case EJahroLogType.Assert:
        prefix = "<color=#FA002D>ASSERT</color>:";
        break;
      case EJahroLogType.Warning:
      case EJahroLogType.JahroWarning:
        prefix = "<color=#FF5C01>WARNING</color>:";
        break;
      case EJahroLogType.Log:
        prefix = "<color=#D6D7DF>LOG</color>:";
        break;
      case EJahroLogType.Exception:
      case EJahroLogType.JahroException:
        prefix = "<color=#FA002D><b>EXCEPTION</b></color>:";
        break;
    }
    return prefix;
  }

  private static string GetFilteredString(string message, string filter)
  {
    if (!string.IsNullOrEmpty(filter) && message.Contains(filter))
      message = message.Replace(filter, $"<color=#D6D7DF><b>{filter}</b></color>");
    return message;
  }

  internal static string EntriesToReadableFormat(List<JahroCommandEntity> entries)
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (JahroCommandEntity entry in entries)
    {
      stringBuilder.Append(entry.Message);
      stringBuilder.AppendLine();
      stringBuilder.Append(entry.StackTrace);
      stringBuilder.AppendLine();
    }
    return stringBuilder.ToString();
  }

  internal static string EntryToReadableFormat(JahroCommandEntity entry)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(entry.Message);
    stringBuilder.AppendLine();
    stringBuilder.Append(entry.StackTrace);
    return stringBuilder.ToString();
  }
}
