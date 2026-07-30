// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.JahroCommandEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;

#nullable disable
namespace JahroConsole.Core.Data;

internal class JahroCommandEntity
{
  private string message;
  private string stackTrace;
  private EJahroLogType logType;

  public string Message => this.message;

  public string StackTrace => this.stackTrace;

  public EJahroLogType LogType => this.logType;

  public bool Expanded { get; set; }

  public bool Selected { get; set; }

  public bool HasDetails => !string.IsNullOrEmpty(this.stackTrace);

  public bool Selectable => this.logType != EJahroLogType.JahroInfo;

  public JahroCommandEntity(string message, string stackTrace, EJahroLogType logType)
  {
    this.message = message;
    this.stackTrace = stackTrace;
    this.logType = logType;
  }
}
