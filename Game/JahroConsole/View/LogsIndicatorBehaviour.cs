// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.LogsIndicatorBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class LogsIndicatorBehaviour : MonoBehaviour
{
  [SerializeField]
  private BlinkIndicator debugIndicator;
  [SerializeField]
  private BlinkIndicator warningIndicator;
  [SerializeField]
  private BlinkIndicator errorsIndicator;
  [SerializeField]
  private BlinkIndicator commandsIndicator;

  public JahroCommandsDataSourceCounter DataSourceCounter { get; set; }

  private void Awake()
  {
  }

  private void OnEnable()
  {
    JahroConsole.Core.NotificationService.NotificationService.Instance.OnLogAdded += new Action<JahroLogGroup.EJahroLogGroup>(this.OnLogAdded);
    JahroConsole.Core.NotificationService.NotificationService.Instance.OnLogsClear += new Action(this.OnLogsClear);
  }

  private void OnDisable()
  {
    JahroConsole.Core.NotificationService.NotificationService.Instance.OnLogAdded -= new Action<JahroLogGroup.EJahroLogGroup>(this.OnLogAdded);
    JahroConsole.Core.NotificationService.NotificationService.Instance.OnLogsClear -= new Action(this.OnLogsClear);
  }

  private void OnLogAdded(JahroLogGroup.EJahroLogGroup group)
  {
    switch (group)
    {
      case JahroLogGroup.EJahroLogGroup.Debug:
        this.debugIndicator.Blink(this.DataSourceCounter.Debug);
        break;
      case JahroLogGroup.EJahroLogGroup.Warning:
        this.warningIndicator.Blink(this.DataSourceCounter.Warning);
        break;
      case JahroLogGroup.EJahroLogGroup.Error:
        this.errorsIndicator.Blink(this.DataSourceCounter.Error);
        break;
      case JahroLogGroup.EJahroLogGroup.Command:
        this.commandsIndicator.Blink(this.DataSourceCounter.Commands);
        break;
    }
  }

  private void OnLogsClear()
  {
    this.debugIndicator.Clear();
    this.warningIndicator.Clear();
    this.errorsIndicator.Clear();
    this.commandsIndicator.Clear();
  }
}
