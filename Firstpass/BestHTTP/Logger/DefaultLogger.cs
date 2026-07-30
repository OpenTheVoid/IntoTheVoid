// Decompiled with JetBrains decompiler
// Type: BestHTTP.Logger.DefaultLogger
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Text;
using UnityEngine;

#nullable disable
namespace BestHTTP.Logger;

public class DefaultLogger : ILogger
{
  public Loglevels Level { get; set; }

  public string FormatVerbose { get; set; }

  public string FormatInfo { get; set; }

  public string FormatWarn { get; set; }

  public string FormatErr { get; set; }

  public string FormatEx { get; set; }

  public DefaultLogger()
  {
    this.FormatVerbose = "D [{0}]: {1}";
    this.FormatInfo = "I [{0}]: {1}";
    this.FormatWarn = "W [{0}]: {1}";
    this.FormatErr = "Err [{0}]: {1}";
    this.FormatEx = "Ex [{0}]: {1} - Message: {2}  StackTrace: {3}";
    this.Level = Debug.isDebugBuild ? Loglevels.Warning : Loglevels.Error;
  }

  public void Verbose(string division, string verb)
  {
    if (this.Level > Loglevels.All)
      return;
    try
    {
      Debug.Log((object) string.Format(this.FormatVerbose, (object) division, (object) verb));
    }
    catch
    {
    }
  }

  public void Information(string division, string info)
  {
    if (this.Level > Loglevels.Information)
      return;
    try
    {
      Debug.Log((object) string.Format(this.FormatInfo, (object) division, (object) info));
    }
    catch
    {
    }
  }

  public void Warning(string division, string warn)
  {
    if (this.Level > Loglevels.Warning)
      return;
    try
    {
      Debug.LogWarning((object) string.Format(this.FormatWarn, (object) division, (object) warn));
    }
    catch
    {
    }
  }

  public void Error(string division, string err)
  {
    if (this.Level > Loglevels.Error)
      return;
    try
    {
      Debug.LogError((object) string.Format(this.FormatErr, (object) division, (object) err));
    }
    catch
    {
    }
  }

  public void Exception(string division, string msg, System.Exception ex)
  {
    if (this.Level > Loglevels.Exception)
      return;
    try
    {
      string empty = string.Empty;
      string str;
      if (ex == null)
      {
        str = "null";
      }
      else
      {
        StringBuilder stringBuilder = new StringBuilder();
        System.Exception exception = ex;
        int num = 1;
        while (exception != null)
        {
          stringBuilder.AppendFormat("{0}: {1} {2}", (object) num++.ToString(), (object) ex.Message, (object) ex.StackTrace);
          exception = exception.InnerException;
          if (exception != null)
            stringBuilder.AppendLine();
        }
        str = stringBuilder.ToString();
      }
      Debug.LogError((object) string.Format(this.FormatEx, (object) division, (object) msg, (object) str, ex != null ? (object) ex.StackTrace : (object) "null"));
    }
    catch
    {
    }
  }
}
