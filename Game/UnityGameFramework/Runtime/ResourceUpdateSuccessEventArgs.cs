// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceUpdateSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class ResourceUpdateSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (ResourceUpdateSuccessEventArgs).GetHashCode();

  public ResourceUpdateSuccessEventArgs()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.Length = 0;
    this.CompressedLength = 0;
  }

  public override int Id => ResourceUpdateSuccessEventArgs.EventId;

  public string Name { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public int Length { get; private set; }

  public int CompressedLength { get; private set; }

  public static ResourceUpdateSuccessEventArgs Create(GameFramework.Resource.ResourceUpdateSuccessEventArgs e)
  {
    ResourceUpdateSuccessEventArgs successEventArgs = ReferencePool.Acquire<ResourceUpdateSuccessEventArgs>();
    successEventArgs.Name = e.Name;
    successEventArgs.DownloadPath = e.DownloadPath;
    successEventArgs.DownloadUri = e.DownloadUri;
    successEventArgs.Length = e.Length;
    successEventArgs.CompressedLength = e.CompressedLength;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.Name = (string) null;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.Length = 0;
    this.CompressedLength = 0;
  }
}
