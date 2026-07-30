// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPResponse
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Caching;
using BestHTTP.Cookies;
using BestHTTP.Decompression.Zlib;
using BestHTTP.Extensions;
using BestHTTP.Logger;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

#nullable disable
namespace BestHTTP;

public class HTTPResponse : IDisposable
{
  internal const byte CR = 13;
  internal const byte LF = 10;
  public const int MinBufferSize = 4096 /*0x1000*/;
  protected string dataAsText;
  protected Texture2D texture;
  internal HTTPRequest baseRequest;
  protected Stream Stream;
  protected List<byte[]> streamedFragments;
  protected object SyncRoot = new object();
  protected byte[] fragmentBuffer;
  protected int fragmentBufferDataLength;
  protected Stream cacheStream;
  protected int allFragmentSize;

  public int VersionMajor { get; protected set; }

  public int VersionMinor { get; protected set; }

  public int StatusCode { get; protected set; }

  public bool IsSuccess
  {
    get => this.StatusCode >= 200 && this.StatusCode < 300 || this.StatusCode == 304;
  }

  public string Message { get; protected set; }

  public bool IsStreamed { get; protected set; }

  public bool IsStreamingFinished { get; internal set; }

  public bool IsFromCache { get; internal set; }

  public Dictionary<string, List<string>> Headers { get; protected set; }

  public byte[] Data { get; internal set; }

  public bool IsUpgraded { get; protected set; }

  public List<Cookie> Cookies { get; internal set; }

  public string DataAsText
  {
    get
    {
      if (this.Data == null)
        return string.Empty;
      return !string.IsNullOrEmpty(this.dataAsText) ? this.dataAsText : (this.dataAsText = Encoding.UTF8.GetString(this.Data, 0, this.Data.Length));
    }
  }

  public Texture2D DataAsTexture2D
  {
    get
    {
      if (this.Data == null)
        return (Texture2D) null;
      if ((UnityEngine.Object) this.texture != (UnityEngine.Object) null)
        return this.texture;
      this.texture = new Texture2D(0, 0, TextureFormat.ARGB32, false);
      ImageConversion.LoadImage(this.texture, this.Data);
      return this.texture;
    }
  }

  public bool IsClosedManually { get; protected set; }

  internal HTTPResponse(HTTPRequest request, Stream stream, bool isStreamed, bool isFromCache)
  {
    this.baseRequest = request;
    this.Stream = stream;
    this.IsStreamed = isStreamed;
    this.IsFromCache = isFromCache;
    this.IsClosedManually = false;
  }

  internal virtual bool Receive(int forceReadRawContentLength = -1, bool readPayloadData = true)
  {
    string empty = string.Empty;
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging($"Receive. forceReadRawContentLength: '{forceReadRawContentLength:N0}', readPayloadData: '{readPayloadData:N0}'");
    string str1;
    try
    {
      str1 = HTTPResponse.ReadTo(this.Stream, (byte) 32 /*0x20*/);
    }
    catch
    {
      if (!this.baseRequest.DisableRetry)
      {
        HTTPManager.Logger.Warning(nameof (HTTPResponse), $"{this.baseRequest.CurrentUri.ToString()} - Failed to read Status Line! Retry is enabled, returning with false.");
        return false;
      }
      HTTPManager.Logger.Warning(nameof (HTTPResponse), $"{this.baseRequest.CurrentUri.ToString()} - Failed to read Status Line! Retry is disabled, re-throwing exception.");
      throw;
    }
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging($"Status Line: '{str1}'");
    if (string.IsNullOrEmpty(str1))
    {
      if (!this.baseRequest.DisableRetry)
        return false;
      throw new Exception("Remote server closed the connection before sending response header!");
    }
    string[] strArray = str1.Split('/', '.');
    this.VersionMajor = int.Parse(strArray[1]);
    this.VersionMinor = int.Parse(strArray[2]);
    if (HTTPManager.Logger.Level == Loglevels.All)
    {
      int num = this.VersionMajor;
      string str2 = num.ToString();
      num = this.VersionMinor;
      string str3 = num.ToString();
      this.VerboseLogging($"HTTP Version: '{str2}.{str3}'");
    }
    string s = HTTPResponse.NoTrimReadTo(this.Stream, (byte) 32 /*0x20*/, (byte) 10);
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging($"Status Code: '{s}'");
    int result;
    if (this.baseRequest.DisableRetry)
      result = int.Parse(s);
    else if (!int.TryParse(s, out result))
      return false;
    this.StatusCode = result;
    if (s.Length > 0 && (byte) s[s.Length - 1] != (byte) 10 && (byte) s[s.Length - 1] != (byte) 13)
    {
      this.Message = HTTPResponse.ReadTo(this.Stream, (byte) 10);
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"Status Message: '{this.Message}'");
    }
    else
    {
      HTTPManager.Logger.Warning(nameof (HTTPResponse), $"{this.baseRequest.CurrentUri.ToString()} - Skipping Status Message reading!");
      this.Message = string.Empty;
    }
    this.ReadHeaders(this.Stream);
    this.IsUpgraded = this.StatusCode == 101 && (this.HasHeaderWithValue("connection", "upgrade") || this.HasHeader("upgrade"));
    if (this.IsUpgraded && HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging("Request Upgraded!");
    return !readPayloadData || this.ReadPayload(forceReadRawContentLength);
  }

  protected bool ReadPayload(int forceReadRawContentLength)
  {
    if (forceReadRawContentLength != -1)
    {
      this.IsFromCache = true;
      this.ReadRaw(this.Stream, forceReadRawContentLength);
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging("ReadPayload Finished!");
      return true;
    }
    if (this.StatusCode >= 100 && this.StatusCode < 200 || this.StatusCode == 204 || this.StatusCode == 304 || this.baseRequest.MethodType == HTTPMethods.Head)
      return true;
    if (this.HasHeaderWithValue("transfer-encoding", "chunked"))
    {
      this.ReadChunked(this.Stream);
    }
    else
    {
      List<string> headerValues1 = this.GetHeaderValues("content-length");
      List<string> headerValues2 = this.GetHeaderValues("content-range");
      if (headerValues1 != null && headerValues2 == null)
        this.ReadRaw(this.Stream, int.Parse(headerValues1[0]));
      else if (headerValues2 != null)
      {
        if (headerValues1 != null)
        {
          this.ReadRaw(this.Stream, int.Parse(headerValues1[0]));
        }
        else
        {
          HTTPRange range = this.GetRange();
          this.ReadRaw(this.Stream, range.LastBytePos - range.FirstBytePos + 1);
        }
      }
      else
        this.ReadUnknownSize(this.Stream);
    }
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging("ReadPayload Finished!");
    return true;
  }

  protected void ReadHeaders(Stream stream)
  {
    for (string name = HTTPResponse.ReadTo(stream, (byte) 58, (byte) 10).Trim(); name != string.Empty; name = HTTPResponse.ReadTo(stream, (byte) 58, (byte) 10))
    {
      string str = HTTPResponse.ReadTo(stream, (byte) 10);
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"Header - '{name}': '{str}'");
      this.AddHeader(name, str);
    }
  }

  protected void AddHeader(string name, string value)
  {
    name = name.ToLower();
    if (this.Headers == null)
      this.Headers = new Dictionary<string, List<string>>();
    List<string> stringList;
    if (!this.Headers.TryGetValue(name, out stringList))
      this.Headers.Add(name, stringList = new List<string>(1));
    stringList.Add(value);
  }

  public List<string> GetHeaderValues(string name)
  {
    if (this.Headers == null)
      return (List<string>) null;
    name = name.ToLower();
    List<string> stringList;
    return !this.Headers.TryGetValue(name, out stringList) || stringList.Count == 0 ? (List<string>) null : stringList;
  }

  public string GetFirstHeaderValue(string name)
  {
    if (this.Headers == null)
      return (string) null;
    name = name.ToLower();
    List<string> stringList;
    return !this.Headers.TryGetValue(name, out stringList) || stringList.Count == 0 ? (string) null : stringList[0];
  }

  public bool HasHeaderWithValue(string headerName, string value)
  {
    List<string> headerValues = this.GetHeaderValues(headerName);
    if (headerValues == null)
      return false;
    for (int index = 0; index < headerValues.Count; ++index)
    {
      if (string.Compare(headerValues[index], value, StringComparison.OrdinalIgnoreCase) == 0)
        return true;
    }
    return false;
  }

  public bool HasHeader(string headerName) => this.GetHeaderValues(headerName) != null;

  public HTTPRange GetRange()
  {
    List<string> headerValues = this.GetHeaderValues("content-range");
    if (headerValues == null)
      return (HTTPRange) null;
    string[] strArray = headerValues[0].Split(new char[3]
    {
      ' ',
      '-',
      '/'
    }, StringSplitOptions.RemoveEmptyEntries);
    return strArray[1] == "*" ? new HTTPRange(int.Parse(strArray[2])) : new HTTPRange(int.Parse(strArray[1]), int.Parse(strArray[2]), strArray[3] != "*" ? int.Parse(strArray[3]) : -1);
  }

  public static string ReadTo(Stream stream, byte blocker)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      for (int index = stream.ReadByte(); index != (int) blocker && index != -1; index = stream.ReadByte())
        memoryStream.WriteByte((byte) index);
      return memoryStream.ToArray().AsciiToString().Trim();
    }
  }

  public static string ReadTo(Stream stream, byte blocker1, byte blocker2)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      for (int index = stream.ReadByte(); index != (int) blocker1 && index != (int) blocker2 && index != -1; index = stream.ReadByte())
        memoryStream.WriteByte((byte) index);
      return memoryStream.ToArray().AsciiToString().Trim();
    }
  }

  public static string NoTrimReadTo(Stream stream, byte blocker1, byte blocker2)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      for (int index = stream.ReadByte(); index != (int) blocker1 && index != (int) blocker2 && index != -1; index = stream.ReadByte())
        memoryStream.WriteByte((byte) index);
      return memoryStream.ToArray().AsciiToString();
    }
  }

  protected int ReadChunkLength(Stream stream)
  {
    string s = HTTPResponse.ReadTo(stream, (byte) 10).Split(';', StringSplitOptions.None)[0];
    int result;
    if (int.TryParse(s, NumberStyles.AllowHexSpecifier, (IFormatProvider) null, out result))
      return result;
    throw new Exception($"Can't parse '{s}' as a hex number!");
  }

  protected void ReadChunked(Stream stream)
  {
    this.BeginReceiveStreamFragments();
    string firstHeaderValue = this.GetFirstHeaderValue("Content-Length");
    bool flag = !string.IsNullOrEmpty(firstHeaderValue);
    int result = 0;
    if (flag)
      flag = int.TryParse(firstHeaderValue, out result);
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging($"ReadChunked - hasContentLengthHeader: {flag.ToString()}, contentLengthHeader: {firstHeaderValue} realLength: {result:N0}");
    using (MemoryStream streamToDecode = new MemoryStream())
    {
      int newSize = this.ReadChunkLength(stream);
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"chunkLength: {newSize:N0}");
      byte[] array = new byte[newSize];
      int num1 = 0;
      this.baseRequest.DownloadLength = flag ? result : newSize;
      this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
      while (newSize != 0)
      {
        if (array.Length < newSize)
          Array.Resize<byte>(ref array, newSize);
        int num2 = 0;
        do
        {
          int num3 = stream.Read(array, num2, newSize - num2);
          if (num3 <= 0)
            throw ExceptionHelper.ServerClosedTCPStream();
          num2 += num3;
          this.baseRequest.Downloaded += num3;
          this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
        }
        while (num2 < newSize);
        if (this.baseRequest.UseStreaming)
        {
          this.WaitWhileHasFragments();
          this.FeedStreamFragment(array, 0, num2);
        }
        else
          streamToDecode.Write(array, 0, num2);
        HTTPResponse.ReadTo(stream, (byte) 10);
        num1 += num2;
        newSize = this.ReadChunkLength(stream);
        if (HTTPManager.Logger.Level == Loglevels.All)
          this.VerboseLogging($"chunkLength: {newSize:N0}");
        if (!flag)
          this.baseRequest.DownloadLength += newSize;
        this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
      }
      if (this.baseRequest.UseStreaming)
        this.FlushRemainingFragmentBuffer();
      this.ReadHeaders(stream);
      if (this.baseRequest.UseStreaming)
        return;
      this.Data = this.DecodeStream(streamToDecode);
    }
  }

  internal void ReadRaw(Stream stream, int contentLength)
  {
    this.BeginReceiveStreamFragments();
    this.baseRequest.DownloadLength = contentLength;
    this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging($"ReadRaw - contentLength: {contentLength:N0}");
    using (MemoryStream streamToDecode = new MemoryStream(this.baseRequest.UseStreaming ? 0 : contentLength))
    {
      byte[] buffer = new byte[Math.Max(this.baseRequest.StreamFragmentSize, 4096 /*0x1000*/)];
      while (contentLength > 0)
      {
        int num1 = 0;
        do
        {
          int num2 = stream.Read(buffer, num1, Math.Min(contentLength, buffer.Length - num1));
          if (num2 <= 0)
            throw ExceptionHelper.ServerClosedTCPStream();
          num1 += num2;
          contentLength -= num2;
          this.baseRequest.Downloaded += num2;
          this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
        }
        while (num1 < buffer.Length && contentLength > 0);
        if (this.baseRequest.UseStreaming)
        {
          this.WaitWhileHasFragments();
          this.FeedStreamFragment(buffer, 0, num1);
        }
        else
          streamToDecode.Write(buffer, 0, num1);
      }
      if (this.baseRequest.UseStreaming)
        this.FlushRemainingFragmentBuffer();
      if (this.baseRequest.UseStreaming)
        return;
      this.Data = this.DecodeStream(streamToDecode);
    }
  }

  protected void ReadUnknownSize(Stream stream)
  {
    using (MemoryStream streamToDecode = new MemoryStream())
    {
      byte[] buffer = new byte[Math.Max(this.baseRequest.StreamFragmentSize, 4096 /*0x1000*/)];
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"ReadUnknownSize - buffer size: {buffer.Length:N0}");
      int num1;
      do
      {
        int num2 = 0;
        do
        {
          num1 = 0;
          if (stream is NetworkStream networkStream && this.baseRequest.EnableSafeReadOnUnknownContentLength)
          {
            for (int index = num2; index < buffer.Length && networkStream.DataAvailable; ++index)
            {
              int num3 = stream.ReadByte();
              if (num3 >= 0)
              {
                buffer[index] = (byte) num3;
                ++num1;
              }
              else
                break;
            }
          }
          else
            num1 = stream.Read(buffer, num2, buffer.Length - num2);
          num2 += num1;
          this.baseRequest.Downloaded += num1;
          this.baseRequest.DownloadLength = this.baseRequest.Downloaded;
          this.baseRequest.DownloadProgressChanged = this.IsSuccess || this.IsFromCache;
        }
        while (num2 < buffer.Length && num1 > 0);
        if (this.baseRequest.UseStreaming)
        {
          this.WaitWhileHasFragments();
          this.FeedStreamFragment(buffer, 0, num2);
        }
        else
          streamToDecode.Write(buffer, 0, num2);
      }
      while (num1 > 0);
      if (this.baseRequest.UseStreaming)
        this.FlushRemainingFragmentBuffer();
      if (this.baseRequest.UseStreaming)
        return;
      this.Data = this.DecodeStream(streamToDecode);
    }
  }

  protected byte[] DecodeStream(MemoryStream streamToDecode)
  {
    streamToDecode.Seek(0L, SeekOrigin.Begin);
    List<string> headerValues = this.IsFromCache ? (List<string>) null : this.GetHeaderValues("content-encoding");
    if (headerValues == null)
      return streamToDecode.ToArray();
    Stream stream;
    switch (headerValues[0])
    {
      case "gzip":
        stream = (Stream) new GZipStream((Stream) streamToDecode, CompressionMode.Decompress);
        break;
      case "deflate":
        stream = (Stream) new DeflateStream((Stream) streamToDecode, CompressionMode.Decompress);
        break;
      default:
        return streamToDecode.ToArray();
    }
    using (MemoryStream memoryStream = new MemoryStream((int) streamToDecode.Length))
    {
      byte[] buffer = new byte[1024 /*0x0400*/];
      int count;
      while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
        memoryStream.Write(buffer, 0, count);
      return memoryStream.ToArray();
    }
  }

  protected void BeginReceiveStreamFragments()
  {
    if (!this.baseRequest.DisableCache && this.baseRequest.UseStreaming && !this.IsFromCache && HTTPCacheService.IsCacheble(this.baseRequest.CurrentUri, this.baseRequest.MethodType, this))
      this.cacheStream = HTTPCacheService.PrepareStreamed(this.baseRequest.CurrentUri, this);
    this.allFragmentSize = 0;
  }

  protected void FeedStreamFragment(byte[] buffer, int pos, int length)
  {
    if (this.fragmentBuffer == null)
    {
      this.fragmentBuffer = new byte[this.baseRequest.StreamFragmentSize];
      this.fragmentBufferDataLength = 0;
    }
    if (this.fragmentBufferDataLength + length <= this.baseRequest.StreamFragmentSize)
    {
      Array.Copy((Array) buffer, pos, (Array) this.fragmentBuffer, this.fragmentBufferDataLength, length);
      this.fragmentBufferDataLength += length;
      if (this.fragmentBufferDataLength != this.baseRequest.StreamFragmentSize)
        return;
      this.AddStreamedFragment(this.fragmentBuffer);
      this.fragmentBuffer = (byte[]) null;
      this.fragmentBufferDataLength = 0;
    }
    else
    {
      int length1 = this.baseRequest.StreamFragmentSize - this.fragmentBufferDataLength;
      this.FeedStreamFragment(buffer, pos, length1);
      this.FeedStreamFragment(buffer, pos + length1, length - length1);
    }
  }

  protected void FlushRemainingFragmentBuffer()
  {
    if (this.fragmentBuffer != null)
    {
      Array.Resize<byte>(ref this.fragmentBuffer, this.fragmentBufferDataLength);
      this.AddStreamedFragment(this.fragmentBuffer);
      this.fragmentBuffer = (byte[]) null;
      this.fragmentBufferDataLength = 0;
    }
    if (this.cacheStream == null)
      return;
    this.cacheStream.Dispose();
    this.cacheStream = (Stream) null;
    HTTPCacheService.SetBodyLength(this.baseRequest.CurrentUri, this.allFragmentSize);
  }

  protected void AddStreamedFragment(byte[] buffer)
  {
    lock (this.SyncRoot)
    {
      if (this.streamedFragments == null)
        this.streamedFragments = new List<byte[]>();
      this.streamedFragments.Add(buffer);
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"AddStreamedFragment buffer length: {buffer.Length:N0} streamedFragments: {this.streamedFragments.Count:N0}");
      if (this.cacheStream == null)
        return;
      this.cacheStream.Write(buffer, 0, buffer.Length);
      this.allFragmentSize += buffer.Length;
    }
  }

  protected void WaitWhileHasFragments()
  {
    while (this.baseRequest.UseStreaming && this.HasStreamedFragments())
      Thread.Sleep(16 /*0x10*/);
  }

  public List<byte[]> GetStreamedFragments()
  {
    lock (this.SyncRoot)
    {
      if (this.streamedFragments == null || this.streamedFragments.Count == 0)
      {
        if (HTTPManager.Logger.Level == Loglevels.All)
          this.VerboseLogging("GetStreamedFragments - no fragments, returning with null");
        return (List<byte[]>) null;
      }
      List<byte[]> streamedFragments = new List<byte[]>((IEnumerable<byte[]>) this.streamedFragments);
      this.streamedFragments.Clear();
      if (HTTPManager.Logger.Level == Loglevels.All)
        this.VerboseLogging($"GetStreamedFragments - returning with {streamedFragments.Count.ToString():N0} fragments");
      return streamedFragments;
    }
  }

  internal bool HasStreamedFragments()
  {
    lock (this.SyncRoot)
      return this.streamedFragments != null && this.streamedFragments.Count > 0;
  }

  internal void FinishStreaming()
  {
    if (HTTPManager.Logger.Level == Loglevels.All)
      this.VerboseLogging(nameof (FinishStreaming));
    this.IsStreamingFinished = true;
    this.Dispose();
  }

  private void VerboseLogging(string str)
  {
    HTTPManager.Logger.Verbose(nameof (HTTPResponse), $"'{this.baseRequest.CurrentUri.ToString()}' - {str}");
  }

  public void Dispose()
  {
    if (this.cacheStream == null)
      return;
    this.cacheStream.Dispose();
    this.cacheStream = (Stream) null;
  }
}
