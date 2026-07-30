// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.ConsoleCommandsRegistry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace JahroConsole.Core.Registry;

internal static class ConsoleCommandsRegistry
{
  private static ConsoleCommandHolder _holder = new ConsoleCommandHolder();

  internal static ConsoleCommandHolder Holder => ConsoleCommandsRegistry._holder;

  internal static bool Initialized { get; private set; }

  internal static void Initialize(ProjectSettings projectSettings)
  {
    ConsoleCommandsRegistry.InitializeConsoleCommands(ConsoleCommandsRegistry.RetrieveMethods(projectSettings));
    Jahro.LogDebug("Jahro Console: Initialized");
  }

  private static List<MethodInfo> RetrieveMethods(ProjectSettings projectSettings)
  {
    return new List<MethodInfo>();
  }

  private static void InitializeConsoleCommands(List<MethodInfo> methods)
  {
    foreach (MethodInfo method in methods)
      ConsoleCommandsRegistry.Holder.AddCommandMethod(ConsoleCommandsRegistry.GetAttribute(method), method);
    ConsoleStorageController.LoadState();
    ConsoleCommandsRegistry.Holder.Initialize(ConsoleStorageController.Instance.ConsoleStorage);
    ConsoleCommandsRegistry.Initialized = true;
  }

  internal static void InvokeCommand(ConsoleCommandEntry targetEntry, object[] entryParams)
  {
    if (targetEntry.MethodInfo.IsStatic)
      ConsoleCommandsRegistry.InvokeCommandForStaticObject(targetEntry, entryParams);
    else
      ConsoleCommandsRegistry.InvokeCommandForMultipleObjects(targetEntry, entryParams);
  }

  internal static void InvokeCommand(string name, string[] args)
  {
    List<ConsoleCommandEntry> commandEntries = ConsoleCommandsRegistry.Holder.GetCommandEntries(name, args);
    if (commandEntries.Count > 0)
    {
      ConsoleCommandEntry targetEntry = (ConsoleCommandEntry) null;
      object[] entryParams = ConsoleCommandsParamsMapper.MapParams(commandEntries, args, out targetEntry);
      if (targetEntry == null)
        Jahro.LogError(string.Format(MessagesResource.LogCommandCastError, (object) name));
      else if (targetEntry.MethodInfo.IsStatic)
        ConsoleCommandsRegistry.InvokeCommand(targetEntry, entryParams);
      else
        ConsoleCommandsRegistry.InvokeCommandForMultipleObjects(targetEntry, entryParams);
    }
    else
      Jahro.LogError(string.Format(MessagesResource.LogCommandNotDefined, (object) name));
  }

  internal static void InvokeCommandForStaticObject(
    ConsoleCommandEntry targetEntry,
    object[] entryParams)
  {
    object obj = (object) null;
    try
    {
      obj = targetEntry.MethodInfo.Invoke((object) typeof (ConsoleCommandsRegistry), entryParams);
    }
    catch (Exception ex)
    {
      Jahro.LogException($"{ex.Message}\n{ex.InnerException.StackTrace}", ex);
    }
    finally
    {
      if (obj != null)
        JahroLogger.LogCommand(targetEntry.Name, entryParams, obj.ToString());
      targetEntry.Executed(entryParams);
    }
  }

  internal static void InvokeCommandForMultipleObjects(
    ConsoleCommandEntry targetEntry,
    object[] entryParams)
  {
    List<object> results = new List<object>();
    UnityEngine.Object[] objectsOfType = UnityEngine.Object.FindObjectsOfType(targetEntry.MethodInfo.DeclaringType);
    if (objectsOfType.Length == 0)
    {
      Jahro.LogError(string.Format(MessagesResource.LogCommandMonoObjectsNotFound, (object) targetEntry.Name));
    }
    else
    {
      try
      {
        if (objectsOfType == null)
          return;
        foreach (UnityEngine.Object @object in objectsOfType)
        {
          object obj = targetEntry.MethodInfo.Invoke((object) @object, entryParams);
          results.Add(obj);
        }
      }
      catch (Exception ex)
      {
        Jahro.LogException(ex.Message, ex);
      }
      finally
      {
        JahroLogger.LogCommand(targetEntry.Name, entryParams, results);
        targetEntry.Executed(entryParams);
      }
    }
  }

  private static JahroCommandAttribute GetAttribute(MethodInfo info)
  {
    return info.GetCustomAttributes(typeof (JahroCommandAttribute), false)[0] as JahroCommandAttribute;
  }
}
