// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Transports.PollingTransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Logger;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.SocketIO.Transports;

internal sealed class PollingTransport : ITransport
{
  private HTTPRequest LastRequest;
  private HTTPRequest PollRequest;
  private Packet PacketWithAttachment;
  private List<Packet> lonelyPacketList = new List<Packet>(1);

  public TransportTypes Type => TransportTypes.Polling;

  public TransportStates State { get; private set; }

  public SocketManager Manager { get; private set; }

  public bool IsRequestInProgress => this.LastRequest != null;

  public bool IsPollingInProgress => this.PollRequest != null;

  public PollingTransport(SocketManager manager) => this.Manager = manager;

  public void Open()
  {
    string format = "{0}?EIO={1}&transport=polling&t={2}-{3}{5}";
    if (this.Manager.Handshake != null)
      format += "&sid={4}";
    bool flag = !this.Manager.Options.QueryParamsOnlyForHandshake || this.Manager.Options.QueryParamsOnlyForHandshake && this.Manager.Handshake == null;
    new HTTPRequest(new Uri(string.Format(format, (object) this.Manager.Uri.ToString(), (object) 4, (object) this.Manager.Timestamp.ToString(), (object) this.Manager.RequestCounter++.ToString(), this.Manager.Handshake != null ? (object) this.Manager.Handshake.Sid : (object) string.Empty, flag ? (object) this.Manager.Options.BuildQueryParams() : (object) string.Empty)), new OnRequestFinishedDelegate(this.OnRequestFinished))
    {
      DisableCache = true,
      DisableRetry = true
    }.Send();
    this.State = TransportStates.Opening;
  }

  public void Close()
  {
    if (this.State == TransportStates.Closed)
      return;
    this.State = TransportStates.Closed;
  }

  public void Send(Packet packet)
  {
    try
    {
      this.lonelyPacketList.Add(packet);
      this.Send(this.lonelyPacketList);
    }
    finally
    {
      this.lonelyPacketList.Clear();
    }
  }

  public void Send(List<Packet> packets)
  {
    if (this.State != TransportStates.Open)
      throw new Exception("Transport is not in Open state!");
    if (this.IsRequestInProgress)
      throw new Exception("Sending packets are still in progress!");
    byte[] array;
    try
    {
      array = packets[0].EncodeBinary();
      for (int index = 1; index < packets.Count; ++index)
      {
        byte[] sourceArray = packets[index].EncodeBinary();
        Array.Resize<byte>(ref array, array.Length + sourceArray.Length);
        Array.Copy((Array) sourceArray, 0, (Array) array, array.Length - sourceArray.Length, sourceArray.Length);
      }
      packets.Clear();
    }
    catch (Exception ex)
    {
      ((IManager) this.Manager).EmitError(SocketIOErrors.Internal, $"{ex.Message} {ex.StackTrace}");
      return;
    }
    this.LastRequest = new HTTPRequest(new Uri($"{this.Manager.Uri.ToString()}?EIO={4}&transport=polling&t={this.Manager.Timestamp.ToString()}-{this.Manager.RequestCounter++.ToString()}&sid={this.Manager.Handshake.Sid}{(!this.Manager.Options.QueryParamsOnlyForHandshake ? (object) this.Manager.Options.BuildQueryParams() : (object) string.Empty)}"), HTTPMethods.Post, new OnRequestFinishedDelegate(this.OnRequestFinished));
    this.LastRequest.DisableCache = true;
    this.LastRequest.SetHeader("Content-Type", "application/octet-stream");
    this.LastRequest.RawData = array;
    this.LastRequest.Send();
  }

  private void OnRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    this.LastRequest = (HTTPRequest) null;
    if (this.State == TransportStates.Closed)
      return;
    string err = (string) null;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (HTTPManager.Logger.Level <= Loglevels.All)
          HTTPManager.Logger.Verbose(nameof (PollingTransport), "OnRequestFinished: " + resp.DataAsText);
        if (resp.IsSuccess)
        {
          if (req.MethodType != HTTPMethods.Post)
          {
            this.ParseResponse(resp);
            break;
          }
          break;
        }
        err = $"Polling - Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText} Uri: {req.CurrentUri}";
        break;
      case HTTPRequestStates.Error:
        err = req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception";
        break;
      case HTTPRequestStates.Aborted:
        err = $"Polling - Request({req.CurrentUri}) Aborted!";
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        err = $"Polling - Connection Timed Out! Uri: {req.CurrentUri}";
        break;
      case HTTPRequestStates.TimedOut:
        err = $"Polling - Processing the request({req.CurrentUri}) Timed Out!";
        break;
    }
    if (string.IsNullOrEmpty(err))
      return;
    ((IManager) this.Manager).OnTransportError((ITransport) this, err);
  }

  public void Poll()
  {
    if (this.PollRequest != null || this.State == TransportStates.Paused)
      return;
    this.PollRequest = new HTTPRequest(new Uri($"{this.Manager.Uri.ToString()}?EIO={4}&transport=polling&t={this.Manager.Timestamp.ToString()}-{this.Manager.RequestCounter++.ToString()}&sid={this.Manager.Handshake.Sid}{(!this.Manager.Options.QueryParamsOnlyForHandshake ? (object) this.Manager.Options.BuildQueryParams() : (object) string.Empty)}"), HTTPMethods.Get, new OnRequestFinishedDelegate(this.OnPollRequestFinished));
    this.PollRequest.DisableCache = true;
    this.PollRequest.DisableRetry = true;
    this.PollRequest.Send();
  }

  private void OnPollRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    this.PollRequest = (HTTPRequest) null;
    if (this.State == TransportStates.Closed)
      return;
    string err = (string) null;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (HTTPManager.Logger.Level <= Loglevels.All)
          HTTPManager.Logger.Verbose(nameof (PollingTransport), "OnPollRequestFinished: " + resp.DataAsText);
        if (resp.IsSuccess)
        {
          this.ParseResponse(resp);
          break;
        }
        err = $"Polling - Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText} Uri: {req.CurrentUri}";
        break;
      case HTTPRequestStates.Error:
        err = req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception";
        break;
      case HTTPRequestStates.Aborted:
        err = $"Polling - Request({req.CurrentUri}) Aborted!";
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        err = $"Polling - Connection Timed Out! Uri: {req.CurrentUri}";
        break;
      case HTTPRequestStates.TimedOut:
        err = $"Polling - Processing the request({req.CurrentUri}) Timed Out!";
        break;
    }
    if (string.IsNullOrEmpty(err))
      return;
    ((IManager) this.Manager).OnTransportError((ITransport) this, err);
  }

  private void OnPacket(Packet packet)
  {
    if (packet.AttachmentCount != 0 && !packet.HasAllAttachment)
    {
      this.PacketWithAttachment = packet;
    }
    else
    {
      if (packet.TransportEvent == TransportEventTypes.Open)
      {
        if (this.State != TransportStates.Opening)
          HTTPManager.Logger.Warning(nameof (PollingTransport), $"Received 'Open' packet while state is '{this.State.ToString()}'");
        else
          this.State = TransportStates.Open;
      }
      ((IManager) this.Manager).OnPacket(packet);
    }
  }

  private void ParseResponse(HTTPResponse resp)
  {
    try
    {
      if (resp == null || resp.Data == null || resp.Data.Length < 1)
        return;
      int length;
      int num1;
      for (int index1 = 0; index1 < resp.Data.Length; index1 = num1 + length)
      {
        byte[] data1 = resp.Data;
        int index2 = index1;
        int num2 = index2 + 1;
        PollingTransport.PayloadTypes payloadTypes = (PollingTransport.PayloadTypes) data1[index2];
        length = 0;
        byte[] data2 = resp.Data;
        int index3 = num2;
        num1 = index3 + 1;
        for (byte index4 = data2[index3]; index4 != byte.MaxValue; index4 = resp.Data[num1++])
          length = length * 10 + (int) index4;
        Packet packet = (Packet) null;
        switch (payloadTypes)
        {
          case PollingTransport.PayloadTypes.Text:
            packet = new Packet(Encoding.UTF8.GetString(resp.Data, num1, length));
            break;
          case PollingTransport.PayloadTypes.Binary:
            if (this.PacketWithAttachment != null)
            {
              ++num1;
              --length;
              byte[] numArray = new byte[length];
              Array.Copy((Array) resp.Data, num1, (Array) numArray, 0, length);
              this.PacketWithAttachment.AddAttachmentFromServer(numArray, true);
              if (this.PacketWithAttachment.HasAllAttachment)
              {
                packet = this.PacketWithAttachment;
                this.PacketWithAttachment = (Packet) null;
                break;
              }
              break;
            }
            break;
        }
        if (packet != null)
        {
          try
          {
            this.OnPacket(packet);
          }
          catch (Exception ex)
          {
            HTTPManager.Logger.Exception(nameof (PollingTransport), "ParseResponse - OnPacket", ex);
            ((IManager) this.Manager).EmitError(SocketIOErrors.Internal, $"{ex.Message} {ex.StackTrace}");
          }
        }
      }
    }
    catch (Exception ex)
    {
      ((IManager) this.Manager).EmitError(SocketIOErrors.Internal, $"{ex.Message} {ex.StackTrace}");
      HTTPManager.Logger.Exception(nameof (PollingTransport), nameof (ParseResponse), ex);
    }
  }

  private enum PayloadTypes : byte
  {
    Text,
    Binary,
  }
}
