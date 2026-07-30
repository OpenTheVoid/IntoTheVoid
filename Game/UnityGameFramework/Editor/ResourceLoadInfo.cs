// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Editor.ResourceLoadInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityGameFramework.Editor;

[Serializable]
public class ResourceLoadInfo
{
  public string AssetName { get; set; }

  public string AssetType { get; set; }

  public LoadType LoadType { get; set; }

  public LoadMode LoadMode { get; set; }

  public DateTime StartTime { get; set; }

  public DateTime? EndTime { get; set; }

  public float Duration
  {
    get
    {
      return !this.EndTime.HasValue ? (float) (DateTime.Now - this.StartTime).TotalMilliseconds : (float) (this.EndTime.Value - this.StartTime).TotalMilliseconds;
    }
  }

  public LoadStatus Status { get; set; }

  public string ErrorMessage { get; set; }

  public string BundleName { get; set; }

  public int BundleRefCount { get; set; }

  public string StackTrace { get; set; }

  public int CycleId { get; set; }

  public ResourceLoadInfo(
    string assetName,
    string assetType,
    LoadType loadType,
    LoadMode loadMode)
  {
    this.AssetName = assetName;
    this.AssetType = assetType;
    this.LoadType = loadType;
    this.LoadMode = loadMode;
    this.StartTime = DateTime.Now;
    this.Status = LoadStatus.Loading;
    this.StackTrace = Environment.StackTrace;
  }
}
