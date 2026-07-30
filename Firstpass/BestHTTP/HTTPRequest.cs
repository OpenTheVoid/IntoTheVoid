// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPRequest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Authentication;
using BestHTTP.Cookies;
using BestHTTP.Forms;
using BestHTTP.Logger;
using Org.BouncyCastle.Crypto.Tls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

using BestHTTP.Extensions;

using UnityEngine;

#nullable disable
namespace BestHTTP;

public sealed class HTTPRequest : IEnumerator, IEnumerator<HTTPRequest>, IDisposable
{
  public static readonly byte[] EOL = new byte[2]
  {
    (byte) 13,
    (byte) 10
  };
  public static readonly string[] MethodNames = new string[6]
  {
    HTTPMethods.Get.ToString().ToUpper(),
    HTTPMethods.Head.ToString().ToUpper(),
    HTTPMethods.Post.ToString().ToUpper(),
    HTTPMethods.Put.ToString().ToUpper(),
    HTTPMethods.Delete.ToString().ToUpper(),
    HTTPMethods.Patch.ToString().ToUpper()
  };
  public static int UploadChunkSize = 2048 /*0x0800*/;
  public OnUploadProgressDelegate OnUploadProgress;
  public OnDownloadProgressDelegate OnProgress;
  public OnRequestFinishedDelegate OnUpgraded;
  private List<Cookie> customCookies;
  private OnBeforeRedirectionDelegate onBeforeRedirection;
  private OnBeforeHeaderSendDelegate _onBeforeHeaderSend;
  private bool isKeepAlive;
  private bool disableCache;
  private int streamFragmentSize;
  private bool useStreaming;
  private HTTPFormBase FieldCollector;
  private HTTPFormBase FormImpl;

  public Uri Uri { get; private set; }

  public HTTPMethods MethodType { get; set; }

  public byte[] RawData { get; set; }

  public Stream UploadStream { get; set; }

  public bool DisposeUploadStream { get; set; }

  public bool UseUploadStreamLength { get; set; }

  public bool IsKeepAlive
  {
    get => this.isKeepAlive;
    set
    {
      if (this.State == HTTPRequestStates.Processing)
        throw new NotSupportedException("Changing the IsKeepAlive property while processing the request is not supported.");
      this.isKeepAlive = value;
    }
  }

  public bool DisableCache
  {
    get => this.disableCache;
    set
    {
      if (this.State == HTTPRequestStates.Processing)
        throw new NotSupportedException("Changing the DisableCache property while processing the request is not supported.");
      this.disableCache = value;
    }
  }

  public bool UseStreaming
  {
    get => this.useStreaming;
    set
    {
      if (this.State == HTTPRequestStates.Processing)
        throw new NotSupportedException("Changing the UseStreaming property while processing the request is not supported.");
      this.useStreaming = value;
    }
  }

  public int StreamFragmentSize
  {
    get => this.streamFragmentSize;
    set
    {
      if (this.State == HTTPRequestStates.Processing)
        throw new NotSupportedException("Changing the StreamFragmentSize property while processing the request is not supported.");
      this.streamFragmentSize = value >= 1 ? value : throw new ArgumentException("StreamFragmentSize must be at least 1.");
    }
  }

  public OnRequestFinishedDelegate Callback { get; set; }

  public bool DisableRetry { get; set; }

  public bool IsRedirected { get; internal set; }

  public Uri RedirectUri { get; internal set; }

  public Uri CurrentUri => !this.IsRedirected ? this.Uri : this.RedirectUri;

  public HTTPResponse Response { get; internal set; }

  public HTTPResponse ProxyResponse { get; internal set; }

  public Exception Exception { get; internal set; }

  public object Tag { get; set; }

  public Credentials Credentials { get; set; }

  public bool HasProxy => this.Proxy != null;

  public HTTPProxy Proxy { get; set; }

  public int MaxRedirects { get; set; }

  public bool UseAlternateSSL { get; set; }

  public bool IsCookiesEnabled { get; set; }

  public List<Cookie> Cookies
  {
    get
    {
      if (this.customCookies == null)
        this.customCookies = new List<Cookie>();
      return this.customCookies;
    }
    set => this.customCookies = value;
  }

  public HTTPFormUsage FormUsage { get; set; }

  public HTTPRequestStates State { get; internal set; }

  public int RedirectCount { get; internal set; }

  public event Func<HTTPRequest, X509Certificate, X509Chain, bool> CustomCertificationValidator;

  public TimeSpan ConnectTimeout { get; set; }

  public TimeSpan Timeout { get; set; }

  public bool EnableTimoutForStreaming { get; set; }

  public bool EnableSafeReadOnUnknownContentLength { get; set; }

  public int Priority { get; set; }

  public ICertificateVerifyer CustomCertificateVerifyer { get; set; }

  public IClientCredentialsProvider CustomClientCredentialsProvider { get; set; }

  public SupportedProtocols ProtocolHandler { get; set; }

  public event OnBeforeRedirectionDelegate OnBeforeRedirection
  {
    add => this.onBeforeRedirection += value;
    remove => this.onBeforeRedirection -= value;
  }

  public event OnBeforeHeaderSendDelegate OnBeforeHeaderSend
  {
    add => this._onBeforeHeaderSend += value;
    remove => this._onBeforeHeaderSend -= value;
  }

  internal int Downloaded { get; set; }

  internal int DownloadLength { get; set; }

  internal bool DownloadProgressChanged { get; set; }

  internal long UploadStreamLength
  {
    get
    {
      if (this.UploadStream != null)
      {
        if (this.UseUploadStreamLength)
        {
          try
          {
            return this.UploadStream.Length;
          }
          catch
          {
            return -1;
          }
        }
      }
      return -1;
    }
  }

  internal long Uploaded { get; set; }

  internal long UploadLength { get; set; }

  internal bool UploadProgressChanged { get; set; }

  private Dictionary<string, List<string>> Headers { get; set; }

  public HTTPRequest(Uri uri)
    : this(uri, HTTPMethods.Get, HTTPManager.KeepAliveDefaultValue, HTTPManager.IsCachingDisabled, (OnRequestFinishedDelegate) null)
  {
  }

  public HTTPRequest(Uri uri, OnRequestFinishedDelegate callback)
    : this(uri, HTTPMethods.Get, HTTPManager.KeepAliveDefaultValue, HTTPManager.IsCachingDisabled, callback)
  {
  }

  public HTTPRequest(Uri uri, bool isKeepAlive, OnRequestFinishedDelegate callback)
    : this(uri, HTTPMethods.Get, isKeepAlive, HTTPManager.IsCachingDisabled, callback)
  {
  }

  public HTTPRequest(
    Uri uri,
    bool isKeepAlive,
    bool disableCache,
    OnRequestFinishedDelegate callback)
    : this(uri, HTTPMethods.Get, isKeepAlive, disableCache, callback)
  {
  }

  public HTTPRequest(Uri uri, HTTPMethods methodType)
    : this(uri, methodType, HTTPManager.KeepAliveDefaultValue, HTTPManager.IsCachingDisabled || methodType != 0, (OnRequestFinishedDelegate) null)
  {
  }

  public HTTPRequest(Uri uri, HTTPMethods methodType, OnRequestFinishedDelegate callback)
    : this(uri, methodType, HTTPManager.KeepAliveDefaultValue, HTTPManager.IsCachingDisabled || methodType != 0, callback)
  {
  }

  public HTTPRequest(
    Uri uri,
    HTTPMethods methodType,
    bool isKeepAlive,
    OnRequestFinishedDelegate callback)
    : this(uri, methodType, isKeepAlive, HTTPManager.IsCachingDisabled || methodType != 0, callback)
  {
  }

  public HTTPRequest(
    Uri uri,
    HTTPMethods methodType,
    bool isKeepAlive,
    bool disableCache,
    OnRequestFinishedDelegate callback)
  {
    this.Uri = uri;
    this.MethodType = methodType;
    this.IsKeepAlive = isKeepAlive;
    this.DisableCache = disableCache;
    this.Callback = callback;
    this.StreamFragmentSize = 4096 /*0x1000*/;
    this.DisableRetry = methodType != 0;
    this.MaxRedirects = int.MaxValue;
    this.RedirectCount = 0;
    this.IsCookiesEnabled = HTTPManager.IsCookiesEnabled;
    this.Downloaded = this.DownloadLength = 0;
    this.DownloadProgressChanged = false;
    this.State = HTTPRequestStates.Initial;
    this.ConnectTimeout = HTTPManager.ConnectTimeout;
    this.Timeout = HTTPManager.RequestTimeout;
    this.EnableTimoutForStreaming = false;
    this.EnableSafeReadOnUnknownContentLength = true;
    this.Proxy = HTTPManager.Proxy;
    this.UseUploadStreamLength = true;
    this.DisposeUploadStream = true;
    this.CustomCertificateVerifyer = HTTPManager.DefaultCertificateVerifyer;
    this.CustomClientCredentialsProvider = HTTPManager.DefaultClientCredentialsProvider;
    this.UseAlternateSSL = HTTPManager.UseAlternateSSLDefaultValue;
  }

  public void AddField(string fieldName, string value)
  {
    this.AddField(fieldName, value, Encoding.UTF8);
  }

  public void AddField(string fieldName, string value, Encoding e)
  {
    if (this.FieldCollector == null)
      this.FieldCollector = new HTTPFormBase();
    this.FieldCollector.AddField(fieldName, value, e);
  }

  public void AddBinaryData(string fieldName, byte[] content)
  {
    this.AddBinaryData(fieldName, content, (string) null, (string) null);
  }

  public void AddBinaryData(string fieldName, byte[] content, string fileName)
  {
    this.AddBinaryData(fieldName, content, fileName, (string) null);
  }

  public void AddBinaryData(string fieldName, byte[] content, string fileName, string mimeType)
  {
    if (this.FieldCollector == null)
      this.FieldCollector = new HTTPFormBase();
    this.FieldCollector.AddBinaryData(fieldName, content, fileName, mimeType);
  }

  public void SetFields(WWWForm wwwForm)
  {
    this.FormUsage = HTTPFormUsage.Unity;
    this.FormImpl = (HTTPFormBase) new UnityForm(wwwForm);
  }

  public void SetForm(HTTPFormBase form) => this.FormImpl = form;

  public void ClearForm()
  {
    this.FormImpl = (HTTPFormBase) null;
    this.FieldCollector = (HTTPFormBase) null;
  }

  private HTTPFormBase SelectFormImplementation()
  {
    if (this.FormImpl != null)
      return this.FormImpl;
    if (this.FieldCollector == null)
      return (HTTPFormBase) null;
    switch (this.FormUsage)
    {
      case HTTPFormUsage.Automatic:
        if (this.FieldCollector.HasBinary || this.FieldCollector.HasLongValue)
          goto case HTTPFormUsage.Multipart;
        goto case HTTPFormUsage.UrlEncoded;
      case HTTPFormUsage.UrlEncoded:
        this.FormImpl = (HTTPFormBase) new HTTPUrlEncodedForm();
        break;
      case HTTPFormUsage.Multipart:
        this.FormImpl = (HTTPFormBase) new HTTPMultiPartForm();
        break;
      case HTTPFormUsage.Unity:
        this.FormImpl = (HTTPFormBase) new UnityForm();
        break;
    }
    this.FormImpl.CopyFrom(this.FieldCollector);
    return this.FormImpl;
  }

  public void AddHeader(string name, string value)
  {
    if (this.Headers == null)
      this.Headers = new Dictionary<string, List<string>>();
    List<string> stringList;
    if (!this.Headers.TryGetValue(name, out stringList))
      this.Headers.Add(name, stringList = new List<string>(1));
    stringList.Add(value);
  }

  public void SetHeader(string name, string value)
  {
    if (this.Headers == null)
      this.Headers = new Dictionary<string, List<string>>();
    List<string> stringList;
    if (!this.Headers.TryGetValue(name, out stringList))
      this.Headers.Add(name, stringList = new List<string>(1));
    stringList.Clear();
    stringList.Add(value);
  }

  public bool RemoveHeader(string name) => this.Headers != null && this.Headers.Remove(name);

  public bool HasHeader(string name) => this.Headers != null && this.Headers.ContainsKey(name);

  public string GetFirstHeaderValue(string name)
  {
    if (this.Headers == null)
      return (string) null;
    List<string> stringList = (List<string>) null;
    return this.Headers.TryGetValue(name, out stringList) && stringList.Count > 0 ? stringList[0] : (string) null;
  }

  public List<string> GetHeaderValues(string name)
  {
    if (this.Headers == null)
      return (List<string>) null;
    List<string> stringList = (List<string>) null;
    return this.Headers.TryGetValue(name, out stringList) && stringList.Count > 0 ? stringList : (List<string>) null;
  }

  public void RemoveHeaders()
  {
    if (this.Headers == null)
      return;
    this.Headers.Clear();
  }

  public void SetRangeHeader(int firstBytePos) => this.SetHeader("Range", $"bytes={firstBytePos}-");

  public void SetRangeHeader(int firstBytePos, int lastBytePos)
  {
    this.SetHeader("Range", $"bytes={firstBytePos}-{lastBytePos}");
  }

  public void EnumerateHeaders(OnHeaderEnumerationDelegate callback)
  {
    this.EnumerateHeaders(callback, false);
  }

  public void EnumerateHeaders(OnHeaderEnumerationDelegate callback, bool callBeforeSendCallback)
  {
    if (!this.HasHeader("Host"))
      this.SetHeader("Host", this.CurrentUri.Authority);
    if (this.IsRedirected && !this.HasHeader("Referer"))
      this.AddHeader("Referer", this.Uri.ToString());
    if (!this.HasHeader("Accept-Encoding"))
      this.AddHeader("Accept-Encoding", "gzip, identity");
    if (this.HasProxy && !this.HasHeader("Proxy-Connection"))
      this.AddHeader("Proxy-Connection", this.IsKeepAlive ? "Keep-Alive" : "Close");
    if (!this.HasHeader("Connection"))
      this.AddHeader("Connection", this.IsKeepAlive ? "Keep-Alive, TE" : "Close, TE");
    if (!this.HasHeader("TE"))
      this.AddHeader("TE", "identity");
    if (!this.HasHeader("User-Agent"))
      this.AddHeader("User-Agent", "BestHTTP");
    long num;
    if (this.UploadStream == null)
    {
      byte[] entityBody = this.GetEntityBody();
      num = entityBody != null ? (long) entityBody.Length : 0L;
      if (this.RawData == null && (this.FormImpl != null || this.FieldCollector != null && !this.FieldCollector.IsEmpty))
      {
        this.SelectFormImplementation();
        if (this.FormImpl != null)
          this.FormImpl.PrepareRequest(this);
      }
    }
    else
    {
      num = this.UploadStreamLength;
      if (num == -1L)
        this.SetHeader("Transfer-Encoding", "Chunked");
      if (!this.HasHeader("Content-Type"))
        this.SetHeader("Content-Type", "application/octet-stream");
    }
    if (num != -1L && !this.HasHeader("Content-Length"))
      this.SetHeader("Content-Length", num.ToString());
    if (this.HasProxy && this.Proxy.Credentials != null)
    {
      switch (this.Proxy.Credentials.Type)
      {
        case AuthenticationTypes.Unknown:
        case AuthenticationTypes.Digest:
          Digest digest1 = DigestStore.Get(this.Proxy.Address);
          if (digest1 != null)
          {
            string responseHeader = digest1.GenerateResponseHeader(this, this.Proxy.Credentials);
            if (!string.IsNullOrEmpty(responseHeader))
            {
              this.SetHeader("Proxy-Authorization", responseHeader);
              break;
            }
            break;
          }
          break;
        case AuthenticationTypes.Basic:
          this.SetHeader("Proxy-Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{this.Proxy.Credentials.UserName}:{this.Proxy.Credentials.Password}")));
          break;
      }
    }
    if (this.Credentials != null)
    {
      switch (this.Credentials.Type)
      {
        case AuthenticationTypes.Unknown:
        case AuthenticationTypes.Digest:
          Digest digest2 = DigestStore.Get(this.CurrentUri);
          if (digest2 != null)
          {
            string responseHeader = digest2.GenerateResponseHeader(this, this.Credentials);
            if (!string.IsNullOrEmpty(responseHeader))
            {
              this.SetHeader("Authorization", responseHeader);
              break;
            }
            break;
          }
          break;
        case AuthenticationTypes.Basic:
          this.SetHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{this.Credentials.UserName}:{this.Credentials.Password}")));
          break;
      }
    }
    List<Cookie> customCookies = this.IsCookiesEnabled ? CookieJar.Get(this.CurrentUri) : (List<Cookie>) null;
    if (customCookies == null || customCookies.Count == 0)
      customCookies = this.customCookies;
    else if (this.customCookies != null)
    {
      for (int index1 = 0; index1 < this.customCookies.Count; ++index1)
      {
        Cookie customCookie = this.customCookies[index1];
        int index2 = customCookies.FindIndex((Predicate<Cookie>) (c => c.Name.Equals(customCookie.Name)));
        if (index2 >= 0)
          customCookies[index2] = customCookie;
        else
          customCookies.Add(customCookie);
      }
    }
    if (customCookies != null && customCookies.Count > 0)
    {
      bool flag1 = true;
      string empty = string.Empty;
      bool flag2 = HTTPProtocolFactory.IsSecureProtocol(this.CurrentUri);
      foreach (Cookie cookie in customCookies)
      {
        if (!cookie.IsSecure || cookie.IsSecure & flag2)
        {
          if (!flag1)
            empty += "; ";
          else
            flag1 = false;
          empty += cookie.ToString();
          cookie.LastAccess = DateTime.UtcNow;
        }
      }
      if (!string.IsNullOrEmpty(empty))
        this.SetHeader("Cookie", empty);
    }
    if (callBeforeSendCallback)
    {
      if (this._onBeforeHeaderSend != null)
      {
        try
        {
          this._onBeforeHeaderSend(this);
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (HTTPRequest), "OnBeforeHeaderSend", ex);
        }
      }
    }
    if (callback == null)
      return;
    foreach (KeyValuePair<string, List<string>> header in this.Headers)
      callback(header.Key, header.Value);
  }

  private void SendHeaders(Stream stream)
  {
    this.EnumerateHeaders((OnHeaderEnumerationDelegate) ((header, values) =>
    {
      if (string.IsNullOrEmpty(header) || values == null)
        return;
      byte[] asciiBytes = (header + ": ").GetASCIIBytes();
      for (int index = 0; index < values.Count; ++index)
      {
        if (string.IsNullOrEmpty(values[index]))
        {
          HTTPManager.Logger.Warning(nameof (HTTPRequest), $"Null/empty value for header: {header}");
        }
        else
        {
          stream.WriteArray(asciiBytes);
          stream.WriteArray(values[index].GetASCIIBytes());
          stream.WriteArray(HTTPRequest.EOL);
        }
      }
    }), true);
  }

  public string DumpHeaders()
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      this.SendHeaders((Stream) memoryStream);
      return memoryStream.ToArray().AsciiToString();
    }
  }

  internal byte[] GetEntityBody()
  {
    if (this.RawData != null)
      return this.RawData;
    if (this.FormImpl != null || this.FieldCollector != null && !this.FieldCollector.IsEmpty)
    {
      this.SelectFormImplementation();
      if (this.FormImpl != null)
        return this.FormImpl.GetData();
    }
    return (byte[]) null;
  }

  internal void SendOutTo(Stream stream)
  {
    try
    {
      string str1 = !this.HasProxy || !this.Proxy.SendWholeUri ? this.CurrentUri.GetRequestPathAndQueryURL() : this.CurrentUri.OriginalString;
      string str2 = $"{HTTPRequest.MethodNames[(int) this.MethodType]} {str1} HTTP/1.1";
      if (HTTPManager.Logger.Level <= Loglevels.Information)
        HTTPManager.Logger.Information(nameof (HTTPRequest), $"Sending request: '{str2}'");
      stream.WriteArray(str2.GetASCIIBytes());
      stream.WriteArray(HTTPRequest.EOL);
      this.SendHeaders(stream);
      stream.WriteArray(HTTPRequest.EOL);
      if (this.UploadStream != null)
        stream.Flush();
      byte[] buffer1 = this.RawData;
      if (buffer1 == null && this.FormImpl != null)
        buffer1 = this.FormImpl.GetData();
      if (buffer1 != null || this.UploadStream != null)
      {
        Stream stream1 = this.UploadStream;
        if (stream1 == null)
        {
          stream1 = (Stream) new MemoryStream(buffer1, 0, buffer1.Length);
          this.UploadLength = (long) buffer1.Length;
        }
        else
          this.UploadLength = this.UseUploadStreamLength ? this.UploadStreamLength : -1L;
        this.Uploaded = 0L;
        byte[] buffer2 = new byte[HTTPRequest.UploadChunkSize];
        int count;
        while ((count = stream1.Read(buffer2, 0, buffer2.Length)) > 0)
        {
          if (!this.UseUploadStreamLength)
          {
            stream.WriteArray(count.ToString("X").GetASCIIBytes());
            stream.WriteArray(HTTPRequest.EOL);
          }
          stream.Write(buffer2, 0, count);
          if (!this.UseUploadStreamLength)
            stream.WriteArray(HTTPRequest.EOL);
          stream.Flush();
          this.Uploaded += (long) count;
          this.UploadProgressChanged = true;
        }
        if (!this.UseUploadStreamLength)
        {
          stream.WriteArray("0".GetASCIIBytes());
          stream.WriteArray(HTTPRequest.EOL);
          stream.WriteArray(HTTPRequest.EOL);
        }
        stream.Flush();
        if (this.UploadStream == null && stream1 != null)
          stream1.Dispose();
      }
      else
        stream.Flush();
      HTTPManager.Logger.Information(nameof (HTTPRequest), $"'{str2}' sent out");
    }
    finally
    {
      if (this.UploadStream != null && this.DisposeUploadStream)
        this.UploadStream.Dispose();
    }
  }

  internal void UpgradeCallback()
  {
    if (this.Response == null)
      return;
    if (!this.Response.IsUpgraded)
      return;
    try
    {
      if (this.OnUpgraded == null)
        return;
      this.OnUpgraded(this, this.Response);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (HTTPRequest), nameof (UpgradeCallback), ex);
    }
  }

  internal void CallCallback()
  {
    try
    {
      if (this.Callback == null)
        return;
      this.Callback(this, this.Response);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (HTTPRequest), nameof (CallCallback), ex);
    }
  }

  internal bool CallOnBeforeRedirection(Uri redirectUri)
  {
    return this.onBeforeRedirection == null || this.onBeforeRedirection(this, this.Response, redirectUri);
  }

  internal void FinishStreaming()
  {
    if (this.Response == null || !this.UseStreaming)
      return;
    this.Response.FinishStreaming();
  }

  internal void Prepare()
  {
    if (this.FormUsage != HTTPFormUsage.Unity)
      return;
    this.SelectFormImplementation();
  }

  internal bool CallCustomCertificationValidator(X509Certificate cert, X509Chain chain)
  {
    return this.CustomCertificationValidator == null || this.CustomCertificationValidator(this, cert, chain);
  }

  public HTTPRequest Send() => HTTPManager.SendRequest(this);

  public void Abort()
  {
    if (!Monitor.TryEnter(HTTPManager.Locker, TimeSpan.FromMilliseconds(100.0)))
      throw new Exception("Wasn't able to acquire a thread lock. Abort failed!");
    try
    {
      if (this.State >= HTTPRequestStates.Finished)
      {
        HTTPManager.Logger.Warning(nameof (HTTPRequest), $"Abort - Already in a state({this.State.ToString()}) where no Abort required!");
      }
      else
      {
        ConnectionBase connectionWith = HTTPManager.GetConnectionWith(this);
        if (connectionWith == null)
        {
          if (!HTTPManager.RemoveFromQueue(this))
            HTTPManager.Logger.Warning(nameof (HTTPRequest), "Abort - No active connection found with this request! (The request may already finished?)");
          this.State = HTTPRequestStates.Aborted;
          this.CallCallback();
        }
        else
        {
          if (this.Response != null && this.Response.IsStreamed)
            this.Response.Dispose();
          connectionWith.Abort(HTTPConnectionStates.AbortRequested);
        }
      }
    }
    finally
    {
      Monitor.Exit(HTTPManager.Locker);
    }
  }

  public void Clear()
  {
    this.ClearForm();
    this.RemoveHeaders();
  }

  public object Current => (object) null;

  public bool MoveNext() => this.State < HTTPRequestStates.Finished;

  public void Reset() => throw new NotImplementedException();

  HTTPRequest IEnumerator<HTTPRequest>.Current => this;

  public void Dispose()
  {
  }
}
