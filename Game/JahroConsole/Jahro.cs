// Decompiled with JetBrains decompiler
// Type: JahroConsole.Jahro
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Core.Registry;
using JahroConsole.Logging;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace JahroConsole;

public static class Jahro
{
  public static UnityAction OnConsoleShow;
  public static UnityAction OnConsoleHide;
  private static JahroViewManager _viewManager;

  public static bool IsOpen => Jahro._viewManager.IsWindowOpen();

  public static bool Enabled { get; private set; }

  public static void OnRuntimeMethodLoad()
  {
    ProjectSettings projectSettings = ConsoleStorageController.ReadOrCreateProjectSettings();
    Jahro.Enabled = projectSettings.JahroEnabled;
    if (!Jahro.Enabled)
    {
      Debug.Log((object) "Jahro Console: Disabled");
    }
    else
    {
      if (!ConsoleCommandsRegistry.Initialized)
        ConsoleCommandsRegistry.Initialize(projectSettings);
      Jahro.InitView();
    }
  }

  public static void InitView()
  {
    if (!Jahro.Enabled)
    {
      Debug.LogWarning((object) "Jahro Console disabled. Can't init view");
    }
    else
    {
      if (!JahroViewManager.IsViewInstantiated())
        Jahro._viewManager = JahroViewManager.InstantiateView();
      Jahro._viewManager = JahroViewManager.GetInstance();
      Jahro._viewManager.OnStateChanged += (UnityAction<JahroViewManager.ConsoleViewStates>) (state =>
      {
        switch (state)
        {
          case JahroViewManager.ConsoleViewStates.MainWindowShow:
            if (Jahro.OnConsoleShow == null)
              break;
            Jahro.OnConsoleShow();
            break;
          case JahroViewManager.ConsoleViewStates.MainWindowHide:
            if (Jahro.OnConsoleHide == null)
              break;
            Jahro.OnConsoleHide();
            break;
        }
      });
    }
  }

  public static void ShowConsoleView()
  {
    if (!Jahro.Enabled)
      Debug.LogWarning((object) "Jahro Console disabled. Can't show console view");
    else
      Jahro._viewManager.ShowWindow();
  }

  public static void CloseConsoleView()
  {
    if (!Jahro.Enabled)
      Debug.LogWarning((object) "Jahro Console disabled. Can't hide view");
    else
      Jahro._viewManager.HideWindow();
  }

  public static void ShowLaunchButton()
  {
    if (!Jahro.Enabled)
      Debug.LogWarning((object) "Jahro Console disabled. Can't show Status Button");
    else
      Jahro._viewManager.ShowLaunchButton();
  }

  public static void HideLaunchButton()
  {
    if (!Jahro.Enabled)
      Debug.LogWarning((object) "Jahro Console disabled. Can't hide Status Button");
    else
      Jahro._viewManager.HideLaunchButton();
  }

  public static bool IsStatusButtonEnabled()
  {
    if (Jahro.Enabled)
      return Jahro._viewManager.IsOpenButtonVisible();
    Debug.LogWarning((object) "Jahro Console disabled. Status button disabled");
    return false;
  }

  public static void Release()
  {
    JahroViewManager.DestroyInstance();
    ConsoleStorageController.Release();
  }

  private static void OnAssemblyReload()
  {
  }

  public static void Log(string message) => Jahro.Log(message, string.Empty);

  public static void Log(string message, string details) => Jahro.LogDebug(message, details);

  public static void LogDebug(string message) => Jahro.LogDebug(message, string.Empty);

  public static void LogDebug(string message, string details)
  {
    JahroLogger.Log(message, details, EJahroLogType.JahroDebug);
  }

  public static void LogWarning(string message) => Jahro.LogWarning(message, string.Empty);

  public static void LogWarning(string message, string details)
  {
    JahroLogger.Log(message, details, EJahroLogType.JahroWarning);
  }

  public static void LogException(Exception exception)
  {
    JahroLogger.Log(exception.Message, exception.StackTrace, EJahroLogType.JahroException);
  }

  public static void LogException(string message, Exception exception)
  {
    JahroLogger.Log(message, exception.StackTrace, EJahroLogType.JahroException);
  }

  public static void LogError(string message) => Jahro.LogError(message, string.Empty);

  public static void LogError(string message, string details)
  {
    JahroLogger.Log(message, details, EJahroLogType.JahroError);
  }

  public static void ClearAllLogs() => JahroLogger.ClearAllLogs();
}
