// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceUpdateChangedEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceUpdateChangedEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceUpdateChangedEventArgs).GetHashCode();

  public ResourceUpdateChangedEventArgs()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0;
    this.CompressedLength = 0;
  }

  public override int Id => ResourceUpdateChangedEventArgs.EventId;

  public string Name { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public int CurrentLength { get; private set; }

  public int CompressedLength { get; private set; }

  public static ResourceUpdateChangedEventArgs Create(GameFramework.Resource.ResourceUpdateChangedEventArgs e)
  {
    ResourceUpdateChangedEventArgs changedEventArgs = ReferencePool.Acquire<ResourceUpdateChangedEventArgs>();
    changedEventArgs.Name = e.Name;
    changedEventArgs.DownloadPath = e.DownloadPath;
    changedEventArgs.DownloadUri = e.DownloadUri;
    changedEventArgs.CurrentLength = e.CurrentLength;
    changedEventArgs.CompressedLength = e.CompressedLength;
    return changedEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0;
    this.CompressedLength = 0;
  }
}
