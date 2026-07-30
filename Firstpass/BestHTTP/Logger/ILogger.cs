// Decompiled with JetBrains decompiler
// Type: BestHTTP.Logger.ILogger
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.Logger;

public interface ILogger
{
  Loglevels Level { get; set; }

  string FormatVerbose { get; set; }

  string FormatInfo { get; set; }

  string FormatWarn { get; set; }

  string FormatErr { get; set; }

  string FormatEx { get; set; }

  void Verbose(string division, string verb);

  void Information(string division, string info);

  void Warning(string division, string warn);

  void Error(string division, string err);

  void Exception(string division, string msg, System.Exception ex);
}
