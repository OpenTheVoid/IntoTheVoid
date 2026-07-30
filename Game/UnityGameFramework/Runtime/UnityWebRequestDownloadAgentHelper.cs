// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UnityWebRequestDownloadAgentHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using System;
using UnityEngine.Networking;

#nullable disable
namespace UnityGameFramework.Runtime;

public class UnityWebRequestDownloadAgentHelper : DownloadAgentHelperBase, IDisposable
{
  private const int CachedBytesLength = 4096 /*0x1000*/;
  private readonly byte[] m_CachedBytes = new byte[4096 /*0x1000*/];
  private UnityWebRequest m_UnityWebRequest;
  private bool m_Disposed;
  private EventHandler<DownloadAgentHelperUpdateBytesEventArgs> m_DownloadAgentHelperUpdateBytesEventHandler;
  private EventHandler<DownloadAgentHelperUpdateLengthEventArgs> m_DownloadAgentHelperUpdateLengthEventHandler;
  private EventHandler<DownloadAgentHelperCompleteEventArgs> m_DownloadAgentHelperCompleteEventHandler;
  private EventHandler<DownloadAgentHelperErrorEventArgs> m_DownloadAgentHelperErrorEventHandler;

  public override event EventHandler<DownloadAgentHelperUpdateBytesEventArgs> DownloadAgentHelperUpdateBytes
  {
    add => this.m_DownloadAgentHelperUpdateBytesEventHandler += value;
    remove => this.m_DownloadAgentHelperUpdateBytesEventHandler -= value;
  }

  public override event EventHandler<DownloadAgentHelperUpdateLengthEventArgs> DownloadAgentHelperUpdateLength
  {
    add => this.m_DownloadAgentHelperUpdateLengthEventHandler += value;
    remove => this.m_DownloadAgentHelperUpdateLengthEventHandler -= value;
  }

  public override event EventHandler<DownloadAgentHelperCompleteEventArgs> DownloadAgentHelperComplete
  {
    add => this.m_DownloadAgentHelperCompleteEventHandler += value;
    remove => this.m_DownloadAgentHelperCompleteEventHandler -= value;
  }

  public override event EventHandler<DownloadAgentHelperErrorEventArgs> DownloadAgentHelperError
  {
    add => this.m_DownloadAgentHelperErrorEventHandler += value;
    remove => this.m_DownloadAgentHelperErrorEventHandler -= value;
  }

  public override void Download(string downloadUri, object userData)
  {
    if (this.m_DownloadAgentHelperUpdateBytesEventHandler == null || this.m_DownloadAgentHelperUpdateLengthEventHandler == null || this.m_DownloadAgentHelperCompleteEventHandler == null || this.m_DownloadAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Download agent helper handler is invalid.");
    }
    else
    {
      this.m_UnityWebRequest = new UnityWebRequest(downloadUri);
      this.m_UnityWebRequest.downloadHandler = (UnityEngine.Networking.DownloadHandler) new UnityWebRequestDownloadAgentHelper.DownloadHandler(this);
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void Download(string downloadUri, long fromPosition, object userData)
  {
    if (this.m_DownloadAgentHelperUpdateBytesEventHandler == null || this.m_DownloadAgentHelperUpdateLengthEventHandler == null || this.m_DownloadAgentHelperCompleteEventHandler == null || this.m_DownloadAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Download agent helper handler is invalid.");
    }
    else
    {
      this.m_UnityWebRequest = new UnityWebRequest(downloadUri);
      this.m_UnityWebRequest.SetRequestHeader("Range", GameFramework.Utility.Text.Format<long>("bytes={0}-", fromPosition));
      this.m_UnityWebRequest.downloadHandler = (UnityEngine.Networking.DownloadHandler) new UnityWebRequestDownloadAgentHelper.DownloadHandler(this);
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void Download(
    string downloadUri,
    long fromPosition,
    long toPosition,
    object userData)
  {
    if (this.m_DownloadAgentHelperUpdateBytesEventHandler == null || this.m_DownloadAgentHelperUpdateLengthEventHandler == null || this.m_DownloadAgentHelperCompleteEventHandler == null || this.m_DownloadAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Download agent helper handler is invalid.");
    }
    else
    {
      this.m_UnityWebRequest = new UnityWebRequest(downloadUri);
      this.m_UnityWebRequest.SetRequestHeader("Range", GameFramework.Utility.Text.Format<long, long>("bytes={0}-{1}", fromPosition, toPosition));
      this.m_UnityWebRequest.downloadHandler = (UnityEngine.Networking.DownloadHandler) new UnityWebRequestDownloadAgentHelper.DownloadHandler(this);
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void Reset()
  {
    if (this.m_UnityWebRequest != null)
    {
      this.m_UnityWebRequest.Abort();
      this.m_UnityWebRequest.Dispose();
      this.m_UnityWebRequest = (UnityWebRequest) null;
    }
    Array.Clear((Array) this.m_CachedBytes, 0, 4096 /*0x1000*/);
  }

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (this.m_Disposed)
      return;
    if (disposing && this.m_UnityWebRequest != null)
    {
      this.m_UnityWebRequest.Dispose();
      this.m_UnityWebRequest = (UnityWebRequest) null;
    }
    this.m_Disposed = true;
  }

  private void Update()
  {
    if (this.m_UnityWebRequest == null || !this.m_UnityWebRequest.isDone)
      return;
    if (this.m_UnityWebRequest.result != UnityWebRequest.Result.Success)
    {
      DownloadAgentHelperErrorEventArgs e = DownloadAgentHelperErrorEventArgs.Create(this.m_UnityWebRequest.responseCode == 416L, this.m_UnityWebRequest.error);
      this.m_DownloadAgentHelperErrorEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
    else
    {
      DownloadAgentHelperCompleteEventArgs e = DownloadAgentHelperCompleteEventArgs.Create((long) this.m_UnityWebRequest.downloadedBytes);
      this.m_DownloadAgentHelperCompleteEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private sealed class DownloadHandler : DownloadHandlerScript
  {
    private readonly UnityWebRequestDownloadAgentHelper m_Owner;

    public DownloadHandler(UnityWebRequestDownloadAgentHelper owner)
      : base(owner.m_CachedBytes)
    {
      this.m_Owner = owner;
    }

    protected override bool ReceiveData(byte[] data, int dataLength)
    {
      if ((UnityEngine.Object) this.m_Owner != (UnityEngine.Object) null && this.m_Owner.m_UnityWebRequest != null && dataLength > 0)
      {
        DownloadAgentHelperUpdateBytesEventArgs e1 = DownloadAgentHelperUpdateBytesEventArgs.Create(data, 0, dataLength);
        this.m_Owner.m_DownloadAgentHelperUpdateBytesEventHandler((object) this, e1);
        ReferencePool.Release((IReference) e1);
        DownloadAgentHelperUpdateLengthEventArgs e2 = DownloadAgentHelperUpdateLengthEventArgs.Create(dataLength);
        this.m_Owner.m_DownloadAgentHelperUpdateLengthEventHandler((object) this, e2);
        ReferencePool.Release((IReference) e2);
      }
      return base.ReceiveData(data, dataLength);
    }
  }
}
