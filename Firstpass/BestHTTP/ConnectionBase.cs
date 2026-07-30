// Decompiled with JetBrains decompiler
// Type: BestHTTP.ConnectionBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Threading;

#nullable disable
namespace BestHTTP;

internal abstract class ConnectionBase : IDisposable
{
  protected DateTime LastProcessTime;
  protected HTTPConnectionRecycledDelegate OnConnectionRecycled;
  private bool IsThreaded;

  public string ServerAddress { get; protected set; }

  public HTTPConnectionStates State { get; protected set; }

  public bool IsFree
  {
    get => this.State == HTTPConnectionStates.Initial || this.State == HTTPConnectionStates.Free;
  }

  public bool IsActive
  {
    get => this.State > HTTPConnectionStates.Initial && this.State < HTTPConnectionStates.Free;
  }

  public HTTPRequest CurrentRequest { get; protected set; }

  public virtual bool IsRemovable
  {
    get
    {
      return this.IsFree && DateTime.UtcNow - this.LastProcessTime > HTTPManager.MaxConnectionIdleTime;
    }
  }

  public DateTime StartTime { get; protected set; }

  public DateTime TimedOutStart { get; protected set; }

  protected HTTPProxy Proxy { get; set; }

  public bool HasProxy => this.Proxy != null;

  public Uri LastProcessedUri { get; protected set; }

  public ConnectionBase(string serverAddress)
    : this(serverAddress, true)
  {
  }

  public ConnectionBase(string serverAddress, bool threaded)
  {
    this.ServerAddress = serverAddress;
    this.State = HTTPConnectionStates.Initial;
    this.LastProcessTime = DateTime.UtcNow;
    this.IsThreaded = threaded;
  }

  internal abstract void Abort(HTTPConnectionStates hTTPConnectionStates);

  internal void Process(HTTPRequest request)
  {
    if (this.State == HTTPConnectionStates.Processing)
      throw new Exception("Connection already processing a request!");
    this.StartTime = DateTime.MaxValue;
    this.State = HTTPConnectionStates.Processing;
    this.CurrentRequest = request;
    if (this.IsThreaded)
      ThreadPool.QueueUserWorkItem(new WaitCallback(this.ThreadFunc));
    else
      this.ThreadFunc((object) null);
  }

  protected virtual void ThreadFunc(object param)
  {
  }

  internal void HandleProgressCallback()
  {
    if (this.CurrentRequest.OnProgress != null)
    {
      if (this.CurrentRequest.DownloadProgressChanged)
      {
        try
        {
          this.CurrentRequest.OnProgress(this.CurrentRequest, this.CurrentRequest.Downloaded, this.CurrentRequest.DownloadLength);
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (ConnectionBase), "HandleProgressCallback - OnProgress", ex);
        }
        this.CurrentRequest.DownloadProgressChanged = false;
      }
    }
    if (this.CurrentRequest.OnUploadProgress == null)
      return;
    if (!this.CurrentRequest.UploadProgressChanged)
      return;
    try
    {
      this.CurrentRequest.OnUploadProgress(this.CurrentRequest, this.CurrentRequest.Uploaded, this.CurrentRequest.UploadLength);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (ConnectionBase), "HandleProgressCallback - OnUploadProgress", ex);
    }
    this.CurrentRequest.UploadProgressChanged = false;
  }

  internal void HandleCallback()
  {
    try
    {
      this.HandleProgressCallback();
      if (this.State == HTTPConnectionStates.Upgraded)
      {
        if (this.CurrentRequest != null && this.CurrentRequest.Response != null && this.CurrentRequest.Response.IsUpgraded)
          this.CurrentRequest.UpgradeCallback();
        this.State = HTTPConnectionStates.WaitForProtocolShutdown;
      }
      else
        this.CurrentRequest.CallCallback();
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (ConnectionBase), nameof (HandleCallback), ex);
    }
  }

  internal void Recycle(
    HTTPConnectionRecycledDelegate onConnectionRecycled)
  {
    this.OnConnectionRecycled = onConnectionRecycled;
    if (this.State > HTTPConnectionStates.Initial && this.State < HTTPConnectionStates.WaitForProtocolShutdown && this.State != HTTPConnectionStates.Redirected)
      return;
    this.RecycleNow();
  }

  protected void RecycleNow()
  {
    if (this.State == HTTPConnectionStates.TimedOut || this.State == HTTPConnectionStates.Closed)
      this.LastProcessTime = DateTime.MinValue;
    this.State = HTTPConnectionStates.Free;
    this.CurrentRequest = (HTTPRequest) null;
    if (this.OnConnectionRecycled == null)
      return;
    this.OnConnectionRecycled(this);
    this.OnConnectionRecycled = (HTTPConnectionRecycledDelegate) null;
  }

  protected bool IsDisposed { get; private set; }

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing) => this.IsDisposed = true;
}
