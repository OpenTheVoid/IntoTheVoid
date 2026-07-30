// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.Frames.WebSocketFrameReader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using BestHTTP.WebSocket.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace BestHTTP.WebSocket.Frames;

public sealed class WebSocketFrameReader
{
  public byte Header { get; private set; }

  public bool IsFinal { get; private set; }

  public WebSocketFrameTypes Type { get; private set; }

  public bool HasMask { get; private set; }

  public ulong Length { get; private set; }

  public byte[] Mask { get; private set; }

  public byte[] Data { get; private set; }

  public string DataAsText { get; private set; }

  internal void Read(Stream stream)
  {
    this.Header = this.ReadByte(stream);
    this.IsFinal = ((uint) this.Header & 128U /*0x80*/) > 0U;
    this.Type = (WebSocketFrameTypes) ((uint) this.Header & 15U);
    byte num1 = this.ReadByte(stream);
    this.HasMask = ((uint) num1 & 128U /*0x80*/) > 0U;
    this.Length = (ulong) ((int) num1 & (int) sbyte.MaxValue);
    if (this.Length == 126UL)
    {
      byte[] buffer = new byte[2];
      stream.ReadBuffer(buffer);
      if (BitConverter.IsLittleEndian)
        Array.Reverse<byte>(buffer, 0, buffer.Length);
      this.Length = (ulong) BitConverter.ToUInt16(buffer, 0);
    }
    else if (this.Length == (ulong) sbyte.MaxValue)
    {
      byte[] buffer = new byte[8];
      stream.ReadBuffer(buffer);
      if (BitConverter.IsLittleEndian)
        Array.Reverse<byte>(buffer, 0, buffer.Length);
      this.Length = BitConverter.ToUInt64(buffer, 0);
    }
    if (this.HasMask)
    {
      this.Mask = new byte[4];
      if (stream.Read(this.Mask, 0, 4) < this.Mask.Length)
        throw ExceptionHelper.ServerClosedTCPStream();
    }
    this.Data = new byte[this.Length];
    if (this.Length == 0UL)
      return;
    int offset = 0;
    do
    {
      int num2 = stream.Read(this.Data, offset, this.Data.Length - offset);
      if (num2 <= 0)
        throw ExceptionHelper.ServerClosedTCPStream();
      offset += num2;
    }
    while (offset < this.Data.Length);
    if (!this.HasMask)
      return;
    for (int index = 0; index < this.Data.Length; ++index)
      this.Data[index] = (byte) ((uint) this.Data[index] ^ (uint) this.Mask[index % 4]);
  }

  private byte ReadByte(Stream stream)
  {
    int num = stream.ReadByte();
    return num >= 0 ? (byte) num : throw ExceptionHelper.ServerClosedTCPStream();
  }

  public void Assemble(List<WebSocketFrameReader> fragments)
  {
    fragments.Add(this);
    ulong length = 0;
    for (int index = 0; index < fragments.Count; ++index)
      length += fragments[index].Length;
    byte[] destinationArray = new byte[length];
    ulong destinationIndex = 0;
    for (int index = 0; index < fragments.Count; ++index)
    {
      Array.Copy((Array) fragments[index].Data, 0, (Array) destinationArray, (int) destinationIndex, (int) fragments[index].Length);
      destinationIndex += fragments[index].Length;
    }
    this.Type = fragments[0].Type;
    this.Header = fragments[0].Header;
    this.Length = length;
    this.Data = destinationArray;
  }

  public void DecodeWithExtensions(BestHTTP.WebSocket.WebSocket webSocket)
  {
    if (webSocket.Extensions != null)
    {
      for (int index = 0; index < webSocket.Extensions.Length; ++index)
      {
        IExtension @extension = webSocket.Extensions[index];
        if (@extension != null)
          this.Data = @extension.Decode(this.Header, this.Data);
      }
    }
    if (this.Type != WebSocketFrameTypes.Text || this.Data == null)
      return;
    this.DataAsText = Encoding.UTF8.GetString(this.Data, 0, this.Data.Length);
  }
}
