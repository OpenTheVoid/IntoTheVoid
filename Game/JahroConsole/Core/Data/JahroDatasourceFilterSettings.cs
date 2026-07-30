// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.JahroDatasourceFilterSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace JahroConsole.Core.Data;

internal class JahroDatasourceFilterSettings
{
  public bool ShowErrors { get; set; } = true;

  public bool ShowLogs { get; set; } = true;

  public bool ShowWarnings { get; set; } = true;

  public bool ShowJahroLogs { get; set; } = true;

  public string SearchString { get; set; }
}
