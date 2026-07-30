// Decompiled with JetBrains decompiler
// Type: JahroConsole.Logging.JahroLogGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace JahroConsole.Logging;

internal class JahroLogGroup
{
  public static JahroLogGroup.EJahroLogGroup MatchGroup(EJahroLogType logType)
  {
    JahroLogGroup.EJahroLogGroup ejahroLogGroup = JahroLogGroup.EJahroLogGroup.Internal;
    switch (logType)
    {
      case EJahroLogType.Error:
      case EJahroLogType.Exception:
      case EJahroLogType.JahroException:
      case EJahroLogType.JahroError:
        ejahroLogGroup = JahroLogGroup.EJahroLogGroup.Error;
        break;
      case EJahroLogType.Assert:
      case EJahroLogType.Log:
      case EJahroLogType.JahroDebug:
        ejahroLogGroup = JahroLogGroup.EJahroLogGroup.Debug;
        break;
      case EJahroLogType.Warning:
      case EJahroLogType.JahroWarning:
        ejahroLogGroup = JahroLogGroup.EJahroLogGroup.Warning;
        break;
      case EJahroLogType.JahroCommand:
        ejahroLogGroup = JahroLogGroup.EJahroLogGroup.Command;
        break;
    }
    return ejahroLogGroup;
  }

  public enum EJahroLogGroup
  {
    Internal,
    Debug,
    Warning,
    Error,
    Command,
  }
}
