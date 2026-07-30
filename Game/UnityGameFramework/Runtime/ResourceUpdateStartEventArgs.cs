// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceUpdateStartEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceUpdateStartEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceUpdateStartEventArgs).GetHashCode();

  public ResourceUpdateStartEventArgs()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0;
    this.CompressedLength = 0;
    this.RetryCount = 0;
  }

  public override int Id => ResourceUpdateStartEventArgs.EventId;

  public string Name { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public int CurrentLength { get; private set; }

  public int CompressedLength { get; private set; }

  public int RetryCount { get; private set; }

  public static ResourceUpdateStartEventArgs Create(GameFramework.Resource.ResourceUpdateStartEventArgs e)
  {
    ResourceUpdateStartEventArgs updateStartEventArgs = ReferencePool.Acquire<ResourceUpdateStartEventArgs>();
    updateStartEventArgs.Name = e.Name;
    updateStartEventArgs.DownloadPath = e.DownloadPath;
    updateStartEventArgs.DownloadUri = e.DownloadUri;
    updateStartEventArgs.CurrentLength = e.CurrentLength;
    updateStartEventArgs.CompressedLength = e.CompressedLength;
    updateStartEventArgs.RetryCount = e.RetryCount;
    return updateStartEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0;
    this.CompressedLength = 0;
    this.RetryCount = 0;
  }
}
