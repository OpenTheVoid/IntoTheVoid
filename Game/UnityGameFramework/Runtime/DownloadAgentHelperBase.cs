// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadAgentHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Download;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class DownloadAgentHelperBase : MonoBehaviour, IDownloadAgentHelper
{
  protected const int RangeNotSatisfiableErrorCode = 416;

  public abstract event EventHandler<DownloadAgentHelperUpdateBytesEventArgs> DownloadAgentHelperUpdateBytes;

  public abstract event EventHandler<DownloadAgentHelperUpdateLengthEventArgs> DownloadAgentHelperUpdateLength;

  public abstract event EventHandler<DownloadAgentHelperCompleteEventArgs> DownloadAgentHelperComplete;

  public abstract event EventHandler<DownloadAgentHelperErrorEventArgs> DownloadAgentHelperError;

  public abstract void Download(string downloadUri, object userData);

  public abstract void Download(string downloadUri, long fromPosition, object userData);

  public abstract void Download(
    string downloadUri,
    long fromPosition,
    long toPosition,
    object userData);

  public abstract void Reset();
}
