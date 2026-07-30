// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.Extensions.PerMessageCompression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Decompression.Zlib;
using BestHTTP.Extensions;
using BestHTTP.WebSocket.Frames;
using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace BestHTTP.WebSocket.Extensions;

public sealed class PerMessageCompression : IExtension
{
  private static readonly byte[] Trailer = new byte[4]
  {
    (byte) 0,
    (byte) 0,
    byte.MaxValue,
    byte.MaxValue
  };
  private MemoryStream compressorOutputStream;
  private DeflateStream compressorDeflateStream;
  private MemoryStream decompressorInputStream;
  private MemoryStream decompressorOutputStream;
  private DeflateStream decompressorDeflateStream;
  private byte[] copyBuffer = new byte[1024 /*0x0400*/];

  public bool ClientNoContextTakeover { get; private set; }

  public bool ServerNoContextTakeover { get; private set; }

  public int ClientMaxWindowBits { get; private set; }

  public int ServerMaxWindowBits { get; private set; }

  public CompressionLevel Level { get; private set; }

  public int MinimumDataLegthToCompress { get; set; }

  public PerMessageCompression()
    : this(CompressionLevel.Default, false, false, 15, 15, 10)
  {
  }

  public PerMessageCompression(
    CompressionLevel level,
    bool clientNoContextTakeover,
    bool serverNoContextTakeover,
    int desiredClientMaxWindowBits,
    int desiredServerMaxWindowBits,
    int minDatalengthToCompress)
  {
    this.Level = level;
    this.ClientNoContextTakeover = clientNoContextTakeover;
    this.ServerNoContextTakeover = this.ServerNoContextTakeover;
    this.ClientMaxWindowBits = desiredClientMaxWindowBits;
    this.ServerMaxWindowBits = desiredServerMaxWindowBits;
    this.MinimumDataLegthToCompress = minDatalengthToCompress;
  }

  public void AddNegotiation(HTTPRequest request)
  {
    string str1 = "permessage-deflate";
    if (this.ServerNoContextTakeover)
      str1 += "; server_no_context_takeover";
    if (this.ClientNoContextTakeover)
      str1 += "; client_no_context_takeover";
    if (this.ServerMaxWindowBits != 15)
      str1 = $"{str1}; server_max_window_bits={this.ServerMaxWindowBits.ToString()}";
    else
      this.ServerMaxWindowBits = 15;
    string str2;
    if (this.ClientMaxWindowBits != 15)
    {
      str2 = $"{str1}; client_max_window_bits={this.ClientMaxWindowBits.ToString()}";
    }
    else
    {
      str2 = str1 + "; client_max_window_bits";
      this.ClientMaxWindowBits = 15;
    }
    request.AddHeader("Sec-WebSocket-Extensions", str2);
  }

  public bool ParseNegotiation(WebSocketResponse resp)
  {
    List<string> headerValues = resp.GetHeaderValues("Sec-WebSocket-Extensions");
    if (headerValues == null)
      return false;
    for (int index1 = 0; index1 < headerValues.Count; ++index1)
    {
      HeaderParser headerParser = new HeaderParser(headerValues[index1]);
      for (int index2 = 0; index2 < headerParser.Values.Count; ++index2)
      {
        HeaderValue headerValue = headerParser.Values[index1];
        if (!string.IsNullOrEmpty(headerValue.Key) && headerValue.Key.StartsWith("permessage-deflate", StringComparison.OrdinalIgnoreCase))
        {
          HTTPManager.Logger.Information(nameof (PerMessageCompression), "Enabled with header: " + headerValues[index1]);
          HeaderValue option;
          if (headerValue.TryGetOption("client_no_context_takeover", out option))
            this.ClientNoContextTakeover = true;
          if (headerValue.TryGetOption("server_no_context_takeover", out option))
            this.ServerNoContextTakeover = true;
          int result1;
          if (headerValue.TryGetOption("client_max_window_bits", out option) && option.HasValue && int.TryParse(option.Value, out result1))
            this.ClientMaxWindowBits = result1;
          int result2;
          if (headerValue.TryGetOption("server_max_window_bits", out option) && option.HasValue && int.TryParse(option.Value, out result2))
            this.ServerMaxWindowBits = result2;
          return true;
        }
      }
    }
    return false;
  }

  public byte GetFrameHeader(WebSocketFrame writer, byte inFlag)
  {
    return (writer.Type == WebSocketFrameTypes.Binary || writer.Type == WebSocketFrameTypes.Text) && writer.Data != null && writer.Data.Length >= this.MinimumDataLegthToCompress ? (byte) ((uint) inFlag | 64U /*0x40*/) : inFlag;
  }

  public byte[] Encode(WebSocketFrame writer)
  {
    if (writer.Data == null)
      return WebSocketFrame.NoData;
    return ((int) writer.Header & 64 /*0x40*/) != 0 ? this.Compress(writer.Data) : writer.Data;
  }

  public byte[] Decode(byte header, byte[] data)
  {
    return ((int) header & 64 /*0x40*/) != 0 ? this.Decompress(data) : data;
  }

  private byte[] Compress(byte[] data)
  {
    if (this.compressorOutputStream == null)
      this.compressorOutputStream = new MemoryStream();
    this.compressorOutputStream.SetLength(0L);
    if (this.compressorDeflateStream == null)
    {
      this.compressorDeflateStream = new DeflateStream((Stream) this.compressorOutputStream, CompressionMode.Compress, this.Level, true, this.ClientMaxWindowBits);
      this.compressorDeflateStream.FlushMode = FlushType.Sync;
    }
    try
    {
      this.compressorDeflateStream.Write(data, 0, data.Length);
      this.compressorDeflateStream.Flush();
      this.compressorOutputStream.Position = 0L;
      this.compressorOutputStream.SetLength(this.compressorOutputStream.Length - 4L);
      return this.compressorOutputStream.ToArray();
    }
    finally
    {
      if (this.ClientNoContextTakeover)
      {
        this.compressorDeflateStream.Dispose();
        this.compressorDeflateStream = (DeflateStream) null;
      }
    }
  }

  private byte[] Decompress(byte[] data)
  {
    if (this.decompressorInputStream == null)
      this.decompressorInputStream = new MemoryStream(data.Length + 4);
    this.decompressorInputStream.Write(data, 0, data.Length);
    this.decompressorInputStream.Write(PerMessageCompression.Trailer, 0, PerMessageCompression.Trailer.Length);
    this.decompressorInputStream.Position = 0L;
    if (this.decompressorDeflateStream == null)
    {
      this.decompressorDeflateStream = new DeflateStream((Stream) this.decompressorInputStream, CompressionMode.Decompress, CompressionLevel.Default, true, this.ServerMaxWindowBits);
      this.decompressorDeflateStream.FlushMode = FlushType.Sync;
    }
    if (this.decompressorOutputStream == null)
      this.decompressorOutputStream = new MemoryStream();
    this.decompressorOutputStream.SetLength(0L);
    int count;
    while ((count = this.decompressorDeflateStream.Read(this.copyBuffer, 0, this.copyBuffer.Length)) != 0)
      this.decompressorOutputStream.Write(this.copyBuffer, 0, count);
    this.decompressorDeflateStream.SetLength(0L);
    byte[] array = this.decompressorOutputStream.ToArray();
    if (!this.ServerNoContextTakeover)
      return array;
    this.decompressorDeflateStream.Dispose();
    this.decompressorDeflateStream = (DeflateStream) null;
    return array;
  }
}
