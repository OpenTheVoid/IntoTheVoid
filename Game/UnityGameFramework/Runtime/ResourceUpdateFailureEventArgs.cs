// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceUpdateFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceUpdateFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceUpdateFailureEventArgs).GetHashCode();

  public ResourceUpdateFailureEventArgs()
  {
    this.Name = (string) null;
    this.DownloadUri = (string) null;
    this.RetryCount = 0;
    this.TotalRetryCount = 0;
    this.ErrorMessage = (string) null;
  }

  public override int Id => ResourceUpdateFailureEventArgs.EventId;

  public string Name { get; private set; }

  public string DownloadUri { get; private set; }

  public int RetryCount { get; private set; }

  public int TotalRetryCount { get; private set; }

  public string ErrorMessage { get; private set; }

  public static ResourceUpdateFailureEventArgs Create(GameFramework.Resource.ResourceUpdateFailureEventArgs e)
  {
    ResourceUpdateFailureEventArgs failureEventArgs = ReferencePool.Acquire<ResourceUpdateFailureEventArgs>();
    failureEventArgs.Name = e.Name;
    failureEventArgs.DownloadUri = e.DownloadUri;
    failureEventArgs.RetryCount = e.RetryCount;
    failureEventArgs.TotalRetryCount = e.TotalRetryCount;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.DownloadUri = (string) null;
    this.RetryCount = 0;
    this.TotalRetryCount = 0;
    this.ErrorMessage = (string) null;
  }
}
