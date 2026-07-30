// Decompiled with JetBrains decompiler
// Type: TPSFramework.VersionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPSFramework;

public class VersionInfo
{
  public bool ForceUpdateGame { get; set; }

  public string LatestGameVersion { get; set; }

  public int InternalGameVersion { get; set; }

  public int InternalResourceVersion { get; set; }

  public string UpdatePrefixUri { get; set; }

  public string UpdateYooAssetPrefixUri { get; set; }

  public int VersionListLength { get; set; }

  public int VersionListHashCode { get; set; }

  public int VersionListCompressedLength { get; set; }

  public int VersionListCompressedHashCode { get; set; }
}
