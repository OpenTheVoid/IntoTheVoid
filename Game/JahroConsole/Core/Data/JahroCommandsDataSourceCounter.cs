// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.JahroCommandsDataSourceCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;

#nullable disable
namespace JahroConsole.Core.Data;

internal class JahroCommandsDataSourceCounter
{
  public int Debug { get; private set; }

  public int Warning { get; private set; }

  public int Error { get; private set; }

  public int Commands { get; private set; }

  public void AppendLog(EJahroLogType logType)
  {
    switch (JahroLogGroup.MatchGroup(logType))
    {
      case JahroLogGroup.EJahroLogGroup.Debug:
        ++this.Debug;
        break;
      case JahroLogGroup.EJahroLogGroup.Warning:
        ++this.Warning;
        break;
      case JahroLogGroup.EJahroLogGroup.Error:
        ++this.Error;
        break;
      case JahroLogGroup.EJahroLogGroup.Command:
        ++this.Commands;
        break;
    }
  }

  public void Clear()
  {
    this.Debug = 0;
    this.Warning = 0;
    this.Error = 0;
    this.Commands = 0;
  }
}
