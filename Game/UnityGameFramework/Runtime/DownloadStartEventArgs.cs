// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadStartEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DownloadStartEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (DownloadStartEventArgs).GetHashCode();

  public DownloadStartEventArgs()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0L;
    this.UserData = (object) null;
  }

  public override int Id => DownloadStartEventArgs.EventId;

  public int SerialId { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public long CurrentLength { get; private set; }

  public object UserData { get; private set; }

  public static DownloadStartEventArgs Create(GameFramework.Download.DownloadStartEventArgs e)
  {
    DownloadStartEventArgs downloadStartEventArgs = ReferencePool.Acquire<DownloadStartEventArgs>();
    downloadStartEventArgs.SerialId = e.SerialId;
    downloadStartEventArgs.DownloadPath = e.DownloadPath;
    downloadStartEventArgs.DownloadUri = e.DownloadUri;
    downloadStartEventArgs.CurrentLength = e.CurrentLength;
    downloadStartEventArgs.UserData = e.UserData;
    return downloadStartEventArgs;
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
