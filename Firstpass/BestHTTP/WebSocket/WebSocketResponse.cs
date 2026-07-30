// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.WebSocketResponse
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using BestHTTP.WebSocket.Frames;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

#nullable disable
namespace BestHTTP.WebSocket;

public sealed class WebSocketResponse : HTTPResponse, IHeartbeat, IProtocol
{
  public Action<WebSocketResponse, string> OnText;
  public Action<WebSocketResponse, byte[]> OnBinary;
  public Action<WebSocketResponse, WebSocketFrameReader> OnIncompleteFrame;
  public Action<WebSocketResponse, ushort, string> OnClosed;
  private List<WebSocketFrameReader> IncompleteFrames = new List<WebSocketFrameReader>();
  private List<WebSocketFrameReader> CompletedFrames = new List<WebSocketFrameReader>();
  private WebSocketFrameReader CloseFrame;
  private object FrameLock = new object();
  private object SendLock = new object();
  private bool closeSent;
  private bool closed;
  private DateTime lastPing = DateTime.MinValue;

  public BestHTTP.WebSocket.WebSocket WebSocket { get; internal set; }

  public bool IsClosed => this.closed;

  public TimeSpan PingFrequnecy { get; private set; }

  public ushort MaxFragmentSize { get; private set; }

  internal WebSocketResponse(
    HTTPRequest request,
    Stream stream,
    bool isStreamed,
    bool isFromCache)
    : base(request, stream, isStreamed, isFromCache)
  {
    this.IsClosedManually = true;
    this.closed = false;
    this.MaxFragmentSize = (ushort) short.MaxValue;
  }

  internal void StartReceive()
  {
    if (!this.IsUpgraded)
      return;
    ThreadPool.QueueUserWorkItem(new WaitCallback(this.ReceiveThreadFunc));
  }

  public void Send(string message)
  {
    if (message == null)
      throw new ArgumentNullException("message must not be null!");
    this.Send(new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.Text, Encoding.UTF8.GetBytes(message)));
  }

  public void Send(byte[] data)
  {
    WebSocketFrame frame = data != null ? new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.Binary, data) : throw new ArgumentNullException("data must not be null!");
    if (frame.Data != null && frame.Data.Length > (int) this.MaxFragmentSize)
    {
      WebSocketFrame[] webSocketFrameArray = frame.Fragment(this.MaxFragmentSize);
      lock (this.SendLock)
      {
        this.Send(frame);
        if (webSocketFrameArray == null)
          return;
        for (int index = 0; index < webSocketFrameArray.Length; ++index)
          this.Send(webSocketFrameArray[index]);
      }
    }
    else
      this.Send(frame);
  }

  public void Send(byte[] data, ulong offset, ulong count)
  {
    if (data == null)
      throw new ArgumentNullException("data must not be null!");
    if (offset + count > (ulong) data.Length)
      throw new ArgumentOutOfRangeException("offset + count >= data.Length");
    WebSocketFrame frame = new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.Binary, data, offset, count, true, true);
    if (frame.Data != null && frame.Data.Length > (int) this.MaxFragmentSize)
    {
      WebSocketFrame[] webSocketFrameArray = frame.Fragment(this.MaxFragmentSize);
      lock (this.SendLock)
      {
        this.Send(frame);
        if (webSocketFrameArray == null)
          return;
        for (int index = 0; index < webSocketFrameArray.Length; ++index)
          this.Send(webSocketFrameArray[index]);
      }
    }
    else
      this.Send(frame);
  }

  public void Send(WebSocketFrame frame)
  {
    if (frame == null)
      throw new ArgumentNullException("frame is null!");
    if (this.closed)
      return;
    byte[] buffer = frame.Get();
    lock (this.SendLock)
    {
      this.Stream.Write(buffer, 0, buffer.Length);
      this.Stream.Flush();
      if (frame.Type != WebSocketFrameTypes.ConnectionClose)
        return;
      this.closeSent = true;
    }
  }

  public void Close() => this.Close((ushort) 1000, "Bye!");

  public void Close(ushort code, string msg)
  {
    if (this.closed)
      return;
    this.Send(new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.ConnectionClose, BestHTTP.WebSocket.WebSocket.EncodeCloseData(code, msg)));
  }

  public void StartPinging(int frequency)
  {
    this.PingFrequnecy = frequency >= 100 ? TimeSpan.FromMilliseconds((double) frequency) : throw new ArgumentException("frequency must be at least 100 millisec!");
    HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
  }

  private void ReceiveThreadFunc(object param)
  {
    try
    {
      while (!this.closed)
      {
        try
        {
          WebSocketFrameReader socketFrameReader = new WebSocketFrameReader();
          socketFrameReader.Read(this.Stream);
          if (socketFrameReader.HasMask)
            this.Close((ushort) 1002, "Protocol Error: masked frame received from server!");
          else if (!socketFrameReader.IsFinal)
          {
            if (this.OnIncompleteFrame == null)
            {
              this.IncompleteFrames.Add(socketFrameReader);
            }
            else
            {
              lock (this.FrameLock)
                this.CompletedFrames.Add(socketFrameReader);
            }
          }
          else
          {
            WebSocketFrameTypes type = socketFrameReader.Type;
            if ((uint) type <= 2U)
            {
              if (type != WebSocketFrameTypes.Continuation)
              {
                if ((uint) (type - (byte) 1) > 1U)
                  continue;
              }
              else if (this.OnIncompleteFrame == null)
              {
                socketFrameReader.Assemble(this.IncompleteFrames);
                this.IncompleteFrames.Clear();
              }
              else
              {
                lock (this.FrameLock)
                {
                  this.CompletedFrames.Add(socketFrameReader);
                  continue;
                }
              }
              socketFrameReader.DecodeWithExtensions(this.WebSocket);
              lock (this.FrameLock)
                this.CompletedFrames.Add(socketFrameReader);
            }
            else if (type != WebSocketFrameTypes.ConnectionClose)
            {
              if (type == WebSocketFrameTypes.Ping)
              {
                if (!this.closeSent)
                {
                  if (!this.closed)
                    this.Send(new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.Pong, socketFrameReader.Data));
                }
              }
            }
            else
            {
              this.CloseFrame = socketFrameReader;
              if (!this.closeSent)
                this.Send(new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.ConnectionClose, (byte[]) null));
              this.closed = this.closeSent;
            }
          }
        }
        catch (ThreadAbortException ex)
        {
          this.IncompleteFrames.Clear();
          this.baseRequest.State = HTTPRequestStates.Aborted;
          this.closed = true;
        }
        catch (Exception ex)
        {
          if (HTTPUpdateDelegator.IsCreated)
          {
            this.baseRequest.Exception = ex;
            this.baseRequest.State = HTTPRequestStates.Error;
          }
          else
            this.baseRequest.State = HTTPRequestStates.Aborted;
          this.closed = true;
        }
      }
    }
    finally
    {
      HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    }
  }

  void IProtocol.HandleEvents()
  {
    lock (this.FrameLock)
    {
      for (int index = 0; index < this.CompletedFrames.Count; ++index)
      {
        WebSocketFrameReader completedFrame = this.CompletedFrames[index];
        try
        {
          switch (completedFrame.Type)
          {
            case WebSocketFrameTypes.Continuation:
              if (this.OnIncompleteFrame != null)
              {
                this.OnIncompleteFrame(this, completedFrame);
                continue;
              }
              continue;
            case WebSocketFrameTypes.Text:
              if (completedFrame.IsFinal)
              {
                if (this.OnText != null)
                {
                  this.OnText(this, completedFrame.DataAsText);
                  continue;
                }
                continue;
              }
              goto case WebSocketFrameTypes.Continuation;
            case WebSocketFrameTypes.Binary:
              if (completedFrame.IsFinal)
              {
                if (this.OnBinary != null)
                {
                  this.OnBinary(this, completedFrame.Data);
                  continue;
                }
                continue;
              }
              goto case WebSocketFrameTypes.Continuation;
            default:
              continue;
          }
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (WebSocketResponse), "HandleEvents", ex);
        }
      }
      this.CompletedFrames.Clear();
    }
    if (!this.IsClosed || this.OnClosed == null)
      return;
    if (this.baseRequest.State != HTTPRequestStates.Processing)
      return;
    try
    {
      ushort num = 0;
      string empty = string.Empty;
      if (this.CloseFrame != null && this.CloseFrame.Data != null && this.CloseFrame.Data.Length >= 2)
      {
        if (BitConverter.IsLittleEndian)
          Array.Reverse<byte>(this.CloseFrame.Data, 0, 2);
        num = BitConverter.ToUInt16(this.CloseFrame.Data, 0);
        if (this.CloseFrame.Data.Length > 2)
          empty = Encoding.UTF8.GetString(this.CloseFrame.Data, 2, this.CloseFrame.Data.Length - 2);
      }
      this.OnClosed(this, num, empty);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (WebSocketResponse), "HandleEvents - OnClosed", ex);
    }
  }

  void IHeartbeat.OnHeartbeatUpdate(TimeSpan dif)
  {
    if (this.lastPing == DateTime.MinValue)
    {
      this.lastPing = DateTime.UtcNow;
    }
    else
    {
      if (!(DateTime.UtcNow - this.lastPing >= this.PingFrequnecy))
        return;
      try
      {
        this.Send(new WebSocketFrame(this.WebSocket, WebSocketFrameTypes.Ping, Encoding.UTF8.GetBytes(string.Empty)));
      }
      catch
      {
        this.closed = true;
        HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
      }
      this.lastPing = DateTime.UtcNow;
    }
  }
}
