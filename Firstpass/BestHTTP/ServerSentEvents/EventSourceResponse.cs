// Decompiled with JetBrains decompiler
// Type: BestHTTP.ServerSentEvents.EventSourceResponse
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

#nullable disable
namespace BestHTTP.ServerSentEvents;

public sealed class EventSourceResponse : HTTPResponse, IProtocol
{
  public Action<EventSourceResponse, BestHTTP.ServerSentEvents.Message> OnMessage;
  public Action<EventSourceResponse> OnClosed;
  private object FrameLock = new object();
  private byte[] LineBuffer = new byte[1024 /*0x0400*/];
  private int LineBufferPos;
  private BestHTTP.ServerSentEvents.Message CurrentMessage;
  private List<BestHTTP.ServerSentEvents.Message> CompletedMessages = new List<BestHTTP.ServerSentEvents.Message>();

  public bool IsClosed { get; private set; }

  public EventSourceResponse(
    HTTPRequest request,
    Stream stream,
    bool isStreamed,
    bool isFromCache)
    : base(request, stream, isStreamed, isFromCache)
  {
    this.IsClosedManually = true;
  }

  internal override bool Receive(int forceReadRawContentLength = -1, bool readPayloadData = true)
  {
    bool flag = base.Receive(forceReadRawContentLength, false);
    string firstHeaderValue = this.GetFirstHeaderValue("content-type");
    this.IsUpgraded = flag && this.StatusCode == 200 && !string.IsNullOrEmpty(firstHeaderValue) && firstHeaderValue.ToLower().StartsWith("text/event-stream");
    if (!this.IsUpgraded)
      this.ReadPayload(forceReadRawContentLength);
    return flag;
  }

  internal void StartReceive()
  {
    if (!this.IsUpgraded)
      return;
    ThreadPool.QueueUserWorkItem(new WaitCallback(this.ReceiveThreadFunc));
  }

  private void ReceiveThreadFunc(object param)
  {
    try
    {
      if (this.HasHeaderWithValue("transfer-encoding", "chunked"))
        this.ReadChunked(this.Stream);
      else
        this.ReadRaw(this.Stream, -1);
    }
    catch (ThreadAbortException ex)
    {
      this.baseRequest.State = HTTPRequestStates.Aborted;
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
    }
    finally
    {
      this.IsClosed = true;
    }
  }

  private new void ReadChunked(Stream stream)
  {
    int newSize = this.ReadChunkLength(stream);
    byte[] array = new byte[newSize];
    for (; newSize != 0; newSize = this.ReadChunkLength(stream))
    {
      if (array.Length < newSize)
        Array.Resize<byte>(ref array, newSize);
      int num1 = 0;
      do
      {
        int num2 = stream.Read(array, num1, newSize - num1);
        if (num2 == 0)
          throw new Exception("The remote server closed the connection unexpectedly!");
        num1 += num2;
      }
      while (num1 < newSize);
      this.FeedData(array, num1);
      HTTPResponse.ReadTo(stream, (byte) 10);
    }
    this.ReadHeaders(stream);
  }

  private new void ReadRaw(Stream stream, int contentLength)
  {
    byte[] buffer = new byte[1024 /*0x0400*/];
    int count;
    do
    {
      count = stream.Read(buffer, 0, buffer.Length);
      this.FeedData(buffer, count);
    }
    while (count > 0);
  }

  public void FeedData(byte[] buffer, int count)
  {
    if (count == -1)
      count = buffer.Length;
    if (count == 0)
      return;
    int sourceIndex = 0;
    int num1;
    do
    {
      num1 = -1;
      int num2 = 1;
      for (int index = sourceIndex; index < count && num1 == -1; ++index)
      {
        if (buffer[index] == (byte) 13)
        {
          if (index + 1 < count && buffer[index + 1] == (byte) 10)
            num2 = 2;
          num1 = index;
        }
        else if (buffer[index] == (byte) 10)
          num1 = index;
      }
      int num3 = num1 == -1 ? count : num1;
      if (this.LineBuffer.Length < this.LineBufferPos + (num3 - sourceIndex))
        Array.Resize<byte>(ref this.LineBuffer, this.LineBufferPos + (num3 - sourceIndex));
      Array.Copy((Array) buffer, sourceIndex, (Array) this.LineBuffer, this.LineBufferPos, num3 - sourceIndex);
      this.LineBufferPos += num3 - sourceIndex;
      if (num1 == -1)
        break;
      this.ParseLine(this.LineBuffer, this.LineBufferPos);
      this.LineBufferPos = 0;
      sourceIndex = num1 + num2;
    }
    while (num1 != -1 && sourceIndex < count);
  }

  private void ParseLine(byte[] buffer, int count)
  {
    if (count == 0)
    {
      if (this.CurrentMessage == null)
        return;
      lock (this.FrameLock)
        this.CompletedMessages.Add(this.CurrentMessage);
      this.CurrentMessage = (BestHTTP.ServerSentEvents.Message) null;
    }
    else
    {
      if (buffer[0] == (byte) 58)
        return;
      int count1 = -1;
      for (int index = 0; index < count && count1 == -1; ++index)
      {
        if (buffer[index] == (byte) 58)
          count1 = index;
      }
      string str;
      string empty;
      if (count1 != -1)
      {
        str = Encoding.UTF8.GetString(buffer, 0, count1);
        if (count1 + 1 < count && buffer[count1 + 1] == (byte) 32 /*0x20*/)
          ++count1;
        int index = count1 + 1;
        if (index >= count)
          return;
        empty = Encoding.UTF8.GetString(buffer, index, count - index);
      }
      else
      {
        str = Encoding.UTF8.GetString(buffer, 0, count);
        empty = string.Empty;
      }
      if (this.CurrentMessage == null)
        this.CurrentMessage = new BestHTTP.ServerSentEvents.Message();
      switch (str)
      {
        case "id":
          this.CurrentMessage.Id = empty;
          break;
        case "event":
          this.CurrentMessage.Event = empty;
          break;
        case "data":
          if (this.CurrentMessage.Data != null)
            this.CurrentMessage.Data += Environment.NewLine;
          this.CurrentMessage.Data += empty;
          break;
        case "retry":
          int result;
          if (!int.TryParse(empty, out result))
            break;
          this.CurrentMessage.Retry = TimeSpan.FromMilliseconds((double) result);
          break;
      }
    }
  }

  void IProtocol.HandleEvents()
  {
    lock (this.FrameLock)
    {
      if (this.CompletedMessages.Count > 0)
      {
        if (this.OnMessage != null)
        {
          for (int index = 0; index < this.CompletedMessages.Count; ++index)
          {
            try
            {
              this.OnMessage(this, this.CompletedMessages[index]);
            }
            catch (Exception ex)
            {
              HTTPManager.Logger.Exception("EventSourceMessage", "HandleEvents - OnMessage", ex);
            }
          }
        }
        this.CompletedMessages.Clear();
      }
    }
    if (!this.IsClosed)
      return;
    this.CompletedMessages.Clear();
    if (this.OnClosed == null)
      return;
    try
    {
      this.OnClosed(this);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("EventSourceMessage", "HandleEvents - OnClosed", ex);
    }
    finally
    {
      this.OnClosed = (Action<EventSourceResponse>) null;
    }
  }
}
