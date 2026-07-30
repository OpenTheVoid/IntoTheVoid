// Decompiled with JetBrains decompiler
// Type: TPSFramework.BuildInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPSFramework;

public class BuildInfo
{
  public string GameVersion { get; set; }

  public int InternalGameVersion { get; set; }

  public string CheckVersionUrl { get; set; }

  public string NewCheckVersionUrl { get; set; }

  public string WindowsAppUrl { get; set; }

  public string MacOSAppUrl { get; set; }

  public string IOSAppUrl { get; set; }

  public string AndroidAppUrl { get; set; }
}
