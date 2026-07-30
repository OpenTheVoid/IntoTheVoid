// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.Frames.WebSocketFrame
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.WebSocket.Extensions;
using System;
using System.IO;

#nullable disable
namespace BestHTTP.WebSocket.Frames;

public sealed class WebSocketFrame
{
  public static readonly byte[] NoData = new byte[0];

  public WebSocketFrameTypes Type { get; private set; }

  public bool IsFinal { get; private set; }

  public byte Header { get; private set; }

  public byte[] Data { get; private set; }

  public bool UseExtensions { get; private set; }

  public WebSocketFrame(BestHTTP.WebSocket.WebSocket webSocket, WebSocketFrameTypes type, byte[] data)
    : this(webSocket, type, data, true)
  {
  }

  public WebSocketFrame(
    BestHTTP.WebSocket.WebSocket webSocket,
    WebSocketFrameTypes type,
    byte[] data,
    bool useExtensions)
    : this(webSocket, type, data, 0UL, data != null ? (ulong) data.Length : 0UL, true, useExtensions)
  {
  }

  public WebSocketFrame(
    BestHTTP.WebSocket.WebSocket webSocket,
    WebSocketFrameTypes type,
    byte[] data,
    bool isFinal,
    bool useExtensions)
    : this(webSocket, type, data, 0UL, data != null ? (ulong) data.Length : 0UL, isFinal, useExtensions)
  {
  }

  public WebSocketFrame(
    BestHTTP.WebSocket.WebSocket webSocket,
    WebSocketFrameTypes type,
    byte[] data,
    ulong pos,
    ulong length,
    bool isFinal,
    bool useExtensions)
  {
    this.Type = type;
    this.IsFinal = isFinal;
    this.UseExtensions = useExtensions;
    if (data != null)
    {
      this.Data = new byte[length];
      Array.Copy((Array) data, (int) pos, (Array) this.Data, 0, (int) length);
    }
    else
      data = WebSocketFrame.NoData;
    this.Header = (byte) ((this.IsFinal ? (WebSocketFrameTypes) 128 /*0x80*/ : WebSocketFrameTypes.Continuation) | this.Type);
    if (!this.UseExtensions || webSocket == null || webSocket.Extensions == null)
      return;
    for (int index = 0; index < webSocket.Extensions.Length; ++index)
    {
      IExtension @extension = webSocket.Extensions[index];
      if (@extension != null)
      {
        this.Header |= @extension.GetFrameHeader(this, this.Header);
        this.Data = @extension.Encode(this);
      }
    }
  }

  public byte[] Get()
  {
    if (this.Data == null)
      this.Data = WebSocketFrame.NoData;
    using (MemoryStream memoryStream = new MemoryStream(this.Data.Length + 9))
    {
      memoryStream.WriteByte(this.Header);
      if (this.Data.Length < 126)
        memoryStream.WriteByte((byte) (128U /*0x80*/ | (uint) (byte) this.Data.Length));
      else if (this.Data.Length < (int) ushort.MaxValue)
      {
        memoryStream.WriteByte((byte) 254);
        byte[] bytes = BitConverter.GetBytes((ushort) this.Data.Length);
        if (BitConverter.IsLittleEndian)
          Array.Reverse<byte>(bytes, 0, bytes.Length);
        memoryStream.Write(bytes, 0, bytes.Length);
      }
      else
      {
        memoryStream.WriteByte(byte.MaxValue);
        byte[] bytes = BitConverter.GetBytes((ulong) this.Data.Length);
        if (BitConverter.IsLittleEndian)
          Array.Reverse<byte>(bytes, 0, bytes.Length);
        memoryStream.Write(bytes, 0, bytes.Length);
      }
      byte[] bytes1 = BitConverter.GetBytes(this.GetHashCode());
      memoryStream.Write(bytes1, 0, bytes1.Length);
      for (int index = 0; index < this.Data.Length; ++index)
        memoryStream.WriteByte((byte) ((uint) this.Data[index] ^ (uint) bytes1[index % 4]));
      return memoryStream.ToArray();
    }
  }

  public WebSocketFrame[] Fragment(ushort maxFragmentSize)
  {
    if (this.Data == null)
      return (WebSocketFrame[]) null;
    if (this.Type != WebSocketFrameTypes.Binary && this.Type != WebSocketFrameTypes.Text)
      return (WebSocketFrame[]) null;
    if (this.Data.Length <= (int) maxFragmentSize)
      return (WebSocketFrame[]) null;
    this.IsFinal = false;
    this.Header &= (byte) 127 /*0x7F*/;
    int length1 = this.Data.Length / (int) maxFragmentSize + this.Data.Length % (int) maxFragmentSize - 1;
    WebSocketFrame[] webSocketFrameArray = new WebSocketFrame[length1];
    ulong length2;
    for (ulong pos = (ulong) maxFragmentSize; pos < (ulong) this.Data.Length; pos += length2)
    {
      length2 = Math.Min((ulong) maxFragmentSize, (ulong) this.Data.Length - pos);
      webSocketFrameArray[webSocketFrameArray.Length - length1--] = new WebSocketFrame((BestHTTP.WebSocket.WebSocket) null, WebSocketFrameTypes.Continuation, this.Data, pos, length2, pos + length2 >= (ulong) this.Data.Length, false);
    }
    byte[] destinationArray = new byte[(int) maxFragmentSize];
    Array.Copy((Array) this.Data, 0, (Array) destinationArray, 0, (int) maxFragmentSize);
    this.Data = destinationArray;
    return webSocketFrameArray;
  }
}
