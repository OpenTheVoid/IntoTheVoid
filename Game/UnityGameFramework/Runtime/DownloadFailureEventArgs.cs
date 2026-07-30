// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DownloadFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (DownloadFailureEventArgs).GetHashCode();

  public DownloadFailureEventArgs()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => DownloadFailureEventArgs.EventId;

  public int SerialId { get; private set; }

  public string DownloadPath { get; private set; }

  public string DownloadUri { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static DownloadFailureEventArgs Create(GameFramework.Download.DownloadFailureEventArgs e)
  {
    DownloadFailureEventArgs failureEventArgs = ReferencePool.Acquire<DownloadFailureEventArgs>();
    failureEventArgs.SerialId = e.SerialId;
    failureEventArgs.DownloadPath = e.DownloadPath;
    failureEventArgs.DownloadUri = e.DownloadUri;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = e.UserData;
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.DownloadPath = (string) null;
    this.DownloadUri = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
