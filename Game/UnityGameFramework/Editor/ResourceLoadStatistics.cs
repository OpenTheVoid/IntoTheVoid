// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Editor.ResourceLoadStatistics
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityGameFramework.Editor;

[Serializable]
public class ResourceLoadStatistics
{
  public int TotalCount;
  public int SuccessCount;
  public int FailedCount;
  public int LoadingCount;
  public int AsyncCount;
  public int SyncCount;
  public int LoadCount;
  public int InstantiateCount;
  public int BundleCount;
  public float TotalDuration;
  public float AverageDuration;
  public float MaxDuration;
  public string SlowestAsset;
}
