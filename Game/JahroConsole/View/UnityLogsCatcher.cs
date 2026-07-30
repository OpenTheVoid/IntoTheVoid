// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.UnityLogsCatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class UnityLogsCatcher : MonoBehaviour
{
  private void Awake()
  {
    Application.logMessageReceived += new Application.LogCallback(this.ApplicationOnlogMessageReceived);
  }

  private void ApplicationOnlogMessageReceived(string condition, string stacktrace, LogType type)
  {
    EJahroLogType logType = (EJahroLogType) type;
    JahroLogger.Log(condition, stacktrace, logType);
  }

  private void OnDestroy()
  {
    Application.logMessageReceived -= new Application.LogCallback(this.ApplicationOnlogMessageReceived);
  }
}
