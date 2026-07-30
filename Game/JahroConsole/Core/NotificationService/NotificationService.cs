// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.NotificationService.NotificationService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;
using System;

#nullable disable
namespace JahroConsole.Core.NotificationService;

internal sealed class NotificationService
{
  private static JahroConsole.Core.NotificationService.NotificationService _instance;

  public static JahroConsole.Core.NotificationService.NotificationService Instance
  {
    get
    {
      if (JahroConsole.Core.NotificationService.NotificationService._instance == null)
        JahroConsole.Core.NotificationService.NotificationService._instance = new JahroConsole.Core.NotificationService.NotificationService();
      return JahroConsole.Core.NotificationService.NotificationService._instance;
    }
  }

  public event Action<JahroLogGroup.EJahroLogGroup> OnLogAdded;

  public event Action OnLogsClear;

  private NotificationService()
  {
  }

  public void InvokeLogAdded(JahroLogGroup.EJahroLogGroup logGroup)
  {
    Action<JahroLogGroup.EJahroLogGroup> onLogAdded = this.OnLogAdded;
    if (onLogAdded == null)
      return;
    onLogAdded(logGroup);
  }

  public void InvokeLogsClear()
  {
    Action onLogsClear = this.OnLogsClear;
    if (onLogsClear == null)
      return;
    onLogsClear();
  }
}
