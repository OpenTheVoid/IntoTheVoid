// Decompiled with JetBrains decompiler
// Type: BestHTTP.FileConnection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace BestHTTP;

internal sealed class FileConnection(string serverAddress) : ConnectionBase(serverAddress)
{
  internal override void Abort(HTTPConnectionStates newState)
  {
    this.State = newState;
    if (this.State == HTTPConnectionStates.TimedOut)
      this.TimedOutStart = DateTime.UtcNow;
    throw new NotImplementedException();
  }

  protected override void ThreadFunc(object param)
  {
    try
    {
      using (FileStream fileStream = new FileStream(this.CurrentRequest.CurrentUri.LocalPath, FileMode.Open, FileAccess.Read))
      {
        using (StreamList streamList = new StreamList(new Stream[2]
        {
          (Stream) new MemoryStream(),
          (Stream) fileStream
        }))
        {
          streamList.Write("HTTP/1.1 200 Ok\r\n");
          streamList.Write("Content-Type: application/octet-stream\r\n");
          streamList.Write($"Content-Length: {fileStream.Length.ToString()}\r\n");
          streamList.Write("\r\n");
          streamList.Seek(0L, SeekOrigin.Begin);
          this.CurrentRequest.Response = new HTTPResponse(this.CurrentRequest, (Stream) streamList, this.CurrentRequest.UseStreaming, false);
          if (this.CurrentRequest.Response.Receive())
            return;
          this.CurrentRequest.Response = (HTTPResponse) null;
        }
      }
    }
    catch (Exception ex)
    {
      if (this.CurrentRequest == null)
        return;
      this.CurrentRequest.Response = (HTTPResponse) null;
      switch (this.State)
      {
        case HTTPConnectionStates.AbortRequested:
          this.CurrentRequest.State = HTTPRequestStates.Aborted;
          break;
        case HTTPConnectionStates.TimedOut:
          this.CurrentRequest.State = HTTPRequestStates.TimedOut;
          break;
        default:
          this.CurrentRequest.Exception = ex;
          this.CurrentRequest.State = HTTPRequestStates.Error;
          break;
      }
    }
    finally
    {
      this.State = HTTPConnectionStates.Closed;
      if (this.CurrentRequest.State == HTTPRequestStates.Processing)
      {
        if (this.CurrentRequest.Response != null)
          this.CurrentRequest.State = HTTPRequestStates.Finished;
        else
          this.CurrentRequest.State = HTTPRequestStates.Error;
      }
    }
  }
}
