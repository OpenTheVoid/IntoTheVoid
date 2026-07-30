// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.WebSocket
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Decompression.Zlib;
using BestHTTP.WebSocket.Extensions;
using BestHTTP.WebSocket.Frames;
using System;
using System.IO;
using System.Text;

using BestHTTP.Extensions;

#nullable disable
namespace BestHTTP.WebSocket;

public sealed class WebSocket
{
  public OnWebSocketOpenDelegate OnOpen;
  public OnWebSocketMessageDelegate OnMessage;
  public OnWebSocketBinaryDelegate OnBinary;
  public OnWebSocketClosedDelegate OnClosed;
  public OnWebSocketErrorDelegate OnError;
  public OnWebSocketErrorDescriptionDelegate OnErrorDesc;
  public OnWebSocketIncompleteFrameDelegate OnIncompleteFrame;
  private bool requestSent;
  private WebSocketResponse webSocket;

  public bool IsOpen => this.webSocket != null && !this.webSocket.IsClosed;

  public bool StartPingThread { get; set; }

  public int PingFrequency { get; set; }

  public HTTPRequest InternalRequest { get; private set; }

  public IExtension[] Extensions { get; private set; }

  public WebSocket(Uri uri)
    : this(uri, string.Empty, string.Empty)
  {
    this.Extensions = new IExtension[1]
    {
      (IExtension) new PerMessageCompression(CompressionLevel.Default, false, false, 15, 15, 5)
    };
  }

  public WebSocket(Uri uri, string origin, string protocol, params IExtension[] extensions)
  {
    this.PingFrequency = 1000;
    if (uri.Port == -1)
      uri = new Uri($"{uri.Scheme}://{uri.Host}:{(uri.Scheme.Equals("wss", StringComparison.OrdinalIgnoreCase) ? "443" : "80")}{uri.GetRequestPathAndQueryURL()}");
    this.InternalRequest = new HTTPRequest(uri, new OnRequestFinishedDelegate(this.OnInternalRequestCallback));
    this.InternalRequest.OnUpgraded = new OnRequestFinishedDelegate(this.OnInternalRequestUpgraded);
    this.InternalRequest.SetHeader("Host", $"{uri.Host}:{uri.Port.ToString()}");
    this.InternalRequest.SetHeader("Upgrade", "websocket");
    this.InternalRequest.SetHeader("Connection", "keep-alive, Upgrade");
    this.InternalRequest.SetHeader("Sec-WebSocket-Key", this.GetSecKey(new object[4]
    {
      (object) this,
      (object) this.InternalRequest,
      (object) uri,
      new object()
    }));
    if (!string.IsNullOrEmpty(origin))
      this.InternalRequest.SetHeader("Origin", origin);
    this.InternalRequest.SetHeader("Sec-WebSocket-Version", "13");
    if (!string.IsNullOrEmpty(protocol))
      this.InternalRequest.SetHeader("Sec-WebSocket-Protocol", protocol);
    this.InternalRequest.SetHeader("Cache-Control", "no-cache");
    this.InternalRequest.SetHeader("Pragma", "no-cache");
    this.Extensions = extensions;
    this.InternalRequest.DisableCache = true;
    if (HTTPManager.Proxy == null)
      return;
    this.InternalRequest.Proxy = new HTTPProxy(HTTPManager.Proxy.Address, HTTPManager.Proxy.Credentials, false, false, HTTPManager.Proxy.NonTransparentForHTTPS);
  }

  private void OnInternalRequestCallback(HTTPRequest req, HTTPResponse resp)
  {
    string empty = string.Empty;
    string str;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (resp.IsSuccess || resp.StatusCode == 101)
        {
          HTTPManager.Logger.Information(nameof (WebSocket), $"Request finished. Status Code: {resp.StatusCode.ToString()} Message: {resp.Message}");
          return;
        }
        str = $"Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
        break;
      case HTTPRequestStates.Error:
        str = "Request Finished with Error! " + (req.Exception != null ? $"Exception: {req.Exception.Message}{req.Exception.StackTrace}" : string.Empty);
        break;
      case HTTPRequestStates.Aborted:
        str = "Request Aborted!";
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        str = "Connection Timed Out!";
        break;
      case HTTPRequestStates.TimedOut:
        str = "Processing the request Timed Out!";
        break;
      default:
        return;
    }
    if (this.OnError != null)
      this.OnError(this, req.Exception);
    if (this.OnErrorDesc != null)
      this.OnErrorDesc(this, str);
    if (this.OnError != null || this.OnErrorDesc != null)
      return;
    HTTPManager.Logger.Error(nameof (WebSocket), str);
  }

  private void OnInternalRequestUpgraded(HTTPRequest req, HTTPResponse resp)
  {
    this.webSocket = resp as WebSocketResponse;
    if (this.webSocket == null)
    {
      if (this.OnError != null)
        this.OnError(this, req.Exception);
      if (this.OnErrorDesc == null)
        return;
      string reason = string.Empty;
      if (req.Exception != null)
        reason = $"{req.Exception.Message} {req.Exception.StackTrace}";
      this.OnErrorDesc(this, reason);
    }
    else
    {
      this.webSocket.WebSocket = this;
      if (this.Extensions != null)
      {
        for (int index = 0; index < this.Extensions.Length; ++index)
        {
          IExtension @extension = this.Extensions[index];
          try
          {
            if (@extension != null)
            {
              if (!@extension.ParseNegotiation(this.webSocket))
                this.Extensions[index] = (IExtension) null;
            }
          }
          catch (Exception ex)
          {
            HTTPManager.Logger.Exception(nameof (WebSocket), "ParseNegotiation", ex);
            this.Extensions[index] = (IExtension) null;
          }
        }
      }
      if (this.OnOpen != null)
      {
        try
        {
          this.OnOpen(this);
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (WebSocket), "OnOpen", ex);
        }
      }
      this.webSocket.OnText = (Action<WebSocketResponse, string>) ((ws, msg) =>
      {
        if (this.OnMessage == null)
          return;
        this.OnMessage(this, msg);
      });
      this.webSocket.OnBinary = (Action<WebSocketResponse, byte[]>) ((ws, bin) =>
      {
        if (this.OnBinary == null)
          return;
        this.OnBinary(this, bin);
      });
      this.webSocket.OnClosed = (Action<WebSocketResponse, ushort, string>) ((ws, code, msg) =>
      {
        if (this.OnClosed == null)
          return;
        this.OnClosed(this, code, msg);
      });
      if (this.OnIncompleteFrame != null)
        this.webSocket.OnIncompleteFrame = (Action<WebSocketResponse, WebSocketFrameReader>) ((ws, frame) =>
        {
          if (this.OnIncompleteFrame == null)
            return;
          this.OnIncompleteFrame(this, frame);
        });
      if (this.StartPingThread)
        this.webSocket.StartPinging(Math.Max(this.PingFrequency, 100));
      this.webSocket.StartReceive();
    }
  }

  public void Open()
  {
    if (this.requestSent)
      throw new InvalidOperationException("Open already called! You can't reuse this WebSocket instance!");
    if (this.Extensions != null)
    {
      try
      {
        for (int index = 0; index < this.Extensions.Length; ++index)
          this.Extensions[index]?.AddNegotiation(this.InternalRequest);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (WebSocket), nameof (Open), ex);
      }
    }
    this.InternalRequest.Send();
    this.requestSent = true;
  }

  public void Send(string message)
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Send(message);
  }

  public void Send(byte[] buffer)
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Send(buffer);
  }

  public void Send(byte[] buffer, ulong offset, ulong count)
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Send(buffer, offset, count);
  }

  public void Send(WebSocketFrame frame)
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Send(frame);
  }

  public void Close()
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Close();
  }

  public void Close(ushort code, string message)
  {
    if (!this.IsOpen)
      return;
    this.webSocket.Close(code, message);
  }

  public static byte[] EncodeCloseData(ushort code, string message)
  {
    using (MemoryStream memoryStream = new MemoryStream(2 + Encoding.UTF8.GetByteCount(message)))
    {
      byte[] bytes1 = BitConverter.GetBytes(code);
      if (BitConverter.IsLittleEndian)
        Array.Reverse<byte>(bytes1, 0, bytes1.Length);
      memoryStream.Write(bytes1, 0, bytes1.Length);
      byte[] bytes2 = Encoding.UTF8.GetBytes(message);
      memoryStream.Write(bytes2, 0, bytes2.Length);
      return memoryStream.ToArray();
    }
  }

  private string GetSecKey(object[] from)
  {
    byte[] inArray = new byte[16 /*0x10*/];
    int num = 0;
    for (int index1 = 0; index1 < from.Length; ++index1)
    {
      byte[] bytes = BitConverter.GetBytes(from[index1].GetHashCode());
      for (int index2 = 0; index2 < bytes.Length && num < inArray.Length; ++index2)
        inArray[num++] = bytes[index2];
    }
    return Convert.ToBase64String(inArray);
  }
}
