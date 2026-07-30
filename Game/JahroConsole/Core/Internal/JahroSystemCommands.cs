// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Internal.JahroSystemCommands
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using JahroConsole.Logging;

#nullable disable
namespace JahroConsole.Core.Internal;

public static class JahroSystemCommands
{
  private const string _groupName = "Help";

  [JahroCommand("清空日志", "Clean console view", "Help")]
  public static void Clrscr() => JahroLogger.ClearAllLogs();

  [JahroCommand("显示Groups", "Show all groups", "Help")]
  public static string ShowGroups()
  {
    string str = "";
    foreach (SimpleGroup group in ConsoleCommandsRegistry.Holder.Groups)
    {
      str += group.Name;
      str += "\n";
      foreach (string commandsName in group.GetCommandsNames())
        str = $"{str}{commandsName}; ";
      str += "\n";
    }
    return str;
  }

  [JahroCommand("help", "Bring me some help", "Help")]
  private static string HelpMain()
  {
    return "Help is on the way bro:\nCreate a public static or private static method anywhere in your project.\nPut an attribute for this method - [JahroCommand(\"command name\", \"description\", \"group name\")]\nUse string returning value to output some info or just use to void return.\n\nWhat parameters can you use to those methods?\nSupported parameters are:\n- int\n- float\n- bool\n- double\n- string\n- Vector2\n- Vector3\n- array of types described above\n- Enums\nUse as many parameters as you can deal with!\nHow to enter value for command parameter? Just type them with spaces. Example: command value1 value2\nDon't forget to check Tools -> Jahro Console section to get more control over the console.\n";
  }
}
