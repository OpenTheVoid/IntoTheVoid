// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DownloadSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (DownloadSuccessEventArgs).GetHashCode();

  public DownloadSuccessEventArgs()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.CurrentLength = 0L;
    this.UserData = (object) null;
  }

  public override int Id => DownloadSuccessEventArgs.EventId;

  public int SerialId { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public long CurrentLength { get; private set; }

  public object UserData { get; private set; }

  public static DownloadSuccessEventArgs Create(GameFramework.Download.DownloadSuccessEventArgs e)
  {
    DownloadSuccessEventArgs successEventArgs = ReferencePool.Acquire<DownloadSuccessEventArgs>();
    successEventArgs.SerialId = e.SerialId;
    successEventArgs.DownloadPath = e.DownloadPath;
    successEventArgs.DownloadUri = e.DownloadUri;
    successEventArgs.CurrentLength = e.CurrentLength;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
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
