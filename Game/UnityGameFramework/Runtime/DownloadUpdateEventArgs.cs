// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DownloadUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (DownloadUpdateEventArgs).GetHashCode();

  public DownloadUpdateEventArgs()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0L;
    this.UserData = (object) null;
  }

  public override int Id => DownloadUpdateEventArgs.EventId;

  public int SerialId { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public long CurrentLength { get; private set; }

  public object UserData { get; private set; }

  public static DownloadUpdateEventArgs Create(GameFramework.Download.DownloadUpdateEventArgs e)
  {
    DownloadUpdateEventArgs downloadUpdateEventArgs = ReferencePool.Acquire<DownloadUpdateEventArgs>();
    downloadUpdateEventArgs.SerialId = e.SerialId;
    downloadUpdateEventArgs.DownloadPath = e.DownloadPath;
    downloadUpdateEventArgs.DownloadUri = e.DownloadUri;
    downloadUpdateEventArgs.CurrentLength = e.CurrentLength;
    downloadUpdateEventArgs.UserData = e.UserData;
    return downloadUpdateEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0L;
    this.UserData = (object) null;
  }
}
