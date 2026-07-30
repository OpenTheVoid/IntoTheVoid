// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPConnection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Authentication;
using BestHTTP.Caching;
using BestHTTP.Cookies;
using BestHTTP.Logger;
using Org.BouncyCastle.Crypto.Tls;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Security;
using System.Text;
using System.Threading;

using BestHTTP.Extensions;

#nullable disable
namespace BestHTTP;

internal sealed class HTTPConnection : ConnectionBase
{
  private BestHTTP.PlatformSupport.TcpClient.General.TcpClient Client;
  private Stream Stream;
  private KeepAliveHeader KeepAlive;

  public override bool IsRemovable
  {
    get
    {
      return base.IsRemovable || this.IsFree && this.KeepAlive != null && DateTime.UtcNow - this.LastProcessTime >= this.KeepAlive.TimeOut;
    }
  }

  internal HTTPConnection(string serverAddress)
    : base(serverAddress)
  {
  }

  protected override void ThreadFunc(object param)
  {
    bool flag1 = false;
    bool flag2 = false;
    RetryCauses retryCauses = RetryCauses.None;
    try
    {
      if (!this.HasProxy && this.CurrentRequest.HasProxy)
        this.Proxy = this.CurrentRequest.Proxy;
      if (this.TryLoadAllFromCache())
        return;
      if (this.Client != null && !this.Client.IsConnected())
        this.Close();
      do
      {
        if (retryCauses == RetryCauses.Reconnect)
        {
          this.Close();
          Thread.Sleep(100);
        }
        this.LastProcessedUri = this.CurrentRequest.CurrentUri;
        retryCauses = RetryCauses.None;
        this.Connect();
        if (this.State == HTTPConnectionStates.AbortRequested)
          throw new Exception("AbortRequested");
        if (!this.CurrentRequest.DisableCache)
          HTTPCacheService.SetHeaders(this.CurrentRequest);
        bool flag3 = false;
        try
        {
          this.CurrentRequest.SendOutTo(this.Stream);
          flag3 = true;
        }
        catch (Exception ex)
        {
          this.Close();
          if (this.State == HTTPConnectionStates.TimedOut || this.State == HTTPConnectionStates.AbortRequested)
            throw new Exception("AbortRequested");
          if (flag1 || this.CurrentRequest.DisableRetry)
            throw ex;
          flag1 = true;
          retryCauses = RetryCauses.Reconnect;
        }
        if (flag3)
        {
          int num = this.Receive() ? 1 : 0;
          if (this.State == HTTPConnectionStates.TimedOut || this.State == HTTPConnectionStates.AbortRequested)
            throw new Exception("AbortRequested");
          if (num == 0 && !flag1 && !this.CurrentRequest.DisableRetry)
          {
            flag1 = true;
            retryCauses = RetryCauses.Reconnect;
          }
          if (this.CurrentRequest.Response != null)
          {
            if (this.CurrentRequest.IsCookiesEnabled)
              CookieJar.Set(this.CurrentRequest.Response);
            switch (this.CurrentRequest.Response.StatusCode)
            {
              case 301:
              case 302:
              case 307:
              case 308:
                if (this.CurrentRequest.RedirectCount < this.CurrentRequest.MaxRedirects)
                {
                  ++this.CurrentRequest.RedirectCount;
                  string firstHeaderValue = this.CurrentRequest.Response.GetFirstHeaderValue("location");
                  if (string.IsNullOrEmpty(firstHeaderValue))
                    throw new MissingFieldException($"Got redirect status({this.CurrentRequest.Response.StatusCode.ToString()}) without 'location' header!");
                  if (HTTPManager.Logger.Level == Loglevels.All)
                    HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - Redirected to {firstHeaderValue}");
                  Uri redirectUri = this.GetRedirectUri(firstHeaderValue);
                  if (!this.CurrentRequest.CallOnBeforeRedirection(redirectUri))
                  {
                    HTTPManager.Logger.Information(nameof (HTTPConnection), "OnBeforeRedirection returned False");
                    break;
                  }
                  this.CurrentRequest.RemoveHeader("Host");
                  this.CurrentRequest.SetHeader("Referer", this.CurrentRequest.CurrentUri.ToString());
                  this.CurrentRequest.RedirectUri = redirectUri;
                  this.CurrentRequest.Response = (HTTPResponse) null;
                  flag2 = this.CurrentRequest.IsRedirected = true;
                  break;
                }
                break;
              case 401:
                string best1 = DigestStore.FindBest(this.CurrentRequest.Response.GetHeaderValues("www-authenticate"));
                if (!string.IsNullOrEmpty(best1))
                {
                  Digest digest = DigestStore.GetOrCreate(this.CurrentRequest.CurrentUri);
                  digest.ParseChallange(best1);
                  if (this.CurrentRequest.Credentials != null && digest.IsUriProtected(this.CurrentRequest.CurrentUri) && (!this.CurrentRequest.HasHeader("Authorization") || digest.Stale))
                  {
                    retryCauses = RetryCauses.Authenticate;
                    break;
                  }
                  break;
                }
                break;
              case 407:
                if (this.CurrentRequest.HasProxy)
                {
                  string best2 = DigestStore.FindBest(this.CurrentRequest.Response.GetHeaderValues("proxy-authenticate"));
                  if (!string.IsNullOrEmpty(best2))
                  {
                    Digest digest = DigestStore.GetOrCreate(this.CurrentRequest.Proxy.Address);
                    digest.ParseChallange(best2);
                    if (this.CurrentRequest.Proxy.Credentials != null && digest.IsUriProtected(this.CurrentRequest.Proxy.Address) && (!this.CurrentRequest.HasHeader("Proxy-Authorization") || digest.Stale))
                    {
                      retryCauses = RetryCauses.ProxyAuthenticate;
                      break;
                    }
                    break;
                  }
                  break;
                }
                break;
            }
            this.TryStoreInCache();
            if (!this.CurrentRequest.IsKeepAlive || this.CurrentRequest.Response == null || !this.CurrentRequest.Response.IsClosedManually && this.CurrentRequest.Response.HasHeaderWithValue("connection", "close"))
              this.Close();
            else if (this.CurrentRequest.Response != null)
            {
              List<string> headerValues = this.CurrentRequest.Response.GetHeaderValues("keep-alive");
              if (headerValues != null && headerValues.Count > 0)
              {
                if (this.KeepAlive == null)
                  this.KeepAlive = new KeepAliveHeader();
                this.KeepAlive.Parse(headerValues);
              }
            }
          }
        }
      }
      while (retryCauses != RetryCauses.None);
    }
    catch (TimeoutException ex)
    {
      this.CurrentRequest.Response = (HTTPResponse) null;
      this.CurrentRequest.Exception = (Exception) ex;
      this.CurrentRequest.State = HTTPRequestStates.ConnectionTimedOut;
      this.Close();
    }
    catch (Exception ex)
    {
      if (this.CurrentRequest != null)
      {
        if (this.CurrentRequest.UseStreaming)
          HTTPCacheService.DeleteEntity(this.CurrentRequest.CurrentUri);
        this.CurrentRequest.Response = (HTTPResponse) null;
        switch (this.State)
        {
          case HTTPConnectionStates.AbortRequested:
          case HTTPConnectionStates.Closed:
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
      this.Close();
    }
    finally
    {
      if (this.CurrentRequest != null)
      {
        lock (HTTPManager.Locker)
        {
          if (this.CurrentRequest != null && this.CurrentRequest.Response != null && this.CurrentRequest.Response.IsUpgraded)
            this.State = HTTPConnectionStates.Upgraded;
          else
            this.State = flag2 ? HTTPConnectionStates.Redirected : (this.Client == null ? HTTPConnectionStates.Closed : HTTPConnectionStates.WaitForRecycle);
          if (this.CurrentRequest.State == HTTPRequestStates.Processing && (this.State == HTTPConnectionStates.Closed || this.State == HTTPConnectionStates.WaitForRecycle))
          {
            if (this.CurrentRequest.Response != null)
            {
              this.CurrentRequest.State = HTTPRequestStates.Finished;
            }
            else
            {
              this.CurrentRequest.Exception = new Exception($"Remote server closed the connection before sending response header! Previous request state: {this.CurrentRequest.State.ToString()}. Connection state: {this.State.ToString()}");
              this.CurrentRequest.State = HTTPRequestStates.Error;
            }
          }
          if (this.CurrentRequest.State == HTTPRequestStates.ConnectionTimedOut)
            this.State = HTTPConnectionStates.Closed;
          this.LastProcessTime = DateTime.UtcNow;
          if (this.OnConnectionRecycled != null)
            this.RecycleNow();
        }
        HTTPCacheService.SaveLibrary();
        CookieJar.Persist();
      }
    }
  }

  private void Connect()
  {
    Uri uri = this.CurrentRequest.HasProxy ? this.CurrentRequest.Proxy.Address : this.CurrentRequest.CurrentUri;
    if (this.Client == null)
      this.Client = new BestHTTP.PlatformSupport.TcpClient.General.TcpClient();
    int num;
    if (!this.Client.Connected)
    {
      this.Client.ConnectTimeout = this.CurrentRequest.ConnectTimeout;
      if (HTTPManager.Logger.Level == Loglevels.All)
      {
        ILogger logger = HTTPManager.Logger;
        string str1 = this.CurrentRequest.CurrentUri.ToString();
        string host = uri.Host;
        num = uri.Port;
        string str2 = num.ToString();
        string verb = $"'{str1}' - Connecting to {host}:{str2}";
        logger.Verbose(nameof (HTTPConnection), verb);
      }
      this.Client.Connect(uri.Host, uri.Port);
      if (HTTPManager.Logger.Level <= Loglevels.Information)
      {
        ILogger logger = HTTPManager.Logger;
        string host = uri.Host;
        num = uri.Port;
        string str = num.ToString();
        string info = $"Connected to {host}:{str}";
        logger.Information(nameof (HTTPConnection), info);
      }
    }
    else if (HTTPManager.Logger.Level <= Loglevels.Information)
      HTTPManager.Logger.Information(nameof (HTTPConnection), $"Already connected to {uri.Host}:{uri.Port.ToString()}");
    this.StartTime = DateTime.UtcNow;
    if (this.Stream != null)
      return;
    bool flag1 = HTTPProtocolFactory.IsSecureProtocol(this.CurrentRequest.CurrentUri);
    this.Stream = this.Client.GetStream();
    if (this.HasProxy && (!this.Proxy.IsTransparent || flag1 && this.Proxy.NonTransparentForHTTPS))
    {
      BinaryWriter stream = new BinaryWriter(this.Stream);
      bool flag2;
      do
      {
        flag2 = false;
        string str = $"CONNECT {this.CurrentRequest.CurrentUri.Host}:{this.CurrentRequest.CurrentUri.Port} HTTP/1.1";
        HTTPManager.Logger.Information(nameof (HTTPConnection), "Sending " + str);
        stream.SendAsASCII(str);
        stream.Write(HTTPRequest.EOL);
        stream.SendAsASCII("Proxy-Connection: Keep-Alive");
        stream.Write(HTTPRequest.EOL);
        stream.SendAsASCII("Connection: Keep-Alive");
        stream.Write(HTTPRequest.EOL);
        stream.SendAsASCII($"Host: {this.CurrentRequest.CurrentUri.Host}:{this.CurrentRequest.CurrentUri.Port}");
        stream.Write(HTTPRequest.EOL);
        if (this.HasProxy && this.Proxy.Credentials != null)
        {
          switch (this.Proxy.Credentials.Type)
          {
            case AuthenticationTypes.Unknown:
            case AuthenticationTypes.Digest:
              Digest digest1 = DigestStore.Get(this.Proxy.Address);
              if (digest1 != null)
              {
                string responseHeader = digest1.GenerateResponseHeader(this.CurrentRequest, this.Proxy.Credentials);
                if (!string.IsNullOrEmpty(responseHeader))
                {
                  stream.Write($"Proxy-Authorization: {responseHeader}".GetASCIIBytes());
                  stream.Write(HTTPRequest.EOL);
                  break;
                }
                break;
              }
              break;
            case AuthenticationTypes.Basic:
              stream.Write($"Proxy-Authorization: {"Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{this.Proxy.Credentials.UserName}:{this.Proxy.Credentials.Password}"))}".GetASCIIBytes());
              stream.Write(HTTPRequest.EOL);
              break;
          }
        }
        stream.Write(HTTPRequest.EOL);
        stream.Flush();
        this.CurrentRequest.ProxyResponse = new HTTPResponse(this.CurrentRequest, this.Stream, false, false);
        if (!this.CurrentRequest.ProxyResponse.Receive())
          throw new Exception("Connection to the Proxy Server failed!");
        if (HTTPManager.Logger.Level <= Loglevels.Information)
        {
          ILogger logger = HTTPManager.Logger;
          num = this.CurrentRequest.ProxyResponse.StatusCode;
          string info = $"Proxy returned - status code: {num.ToString()} message: {this.CurrentRequest.ProxyResponse.Message}";
          logger.Information(nameof (HTTPConnection), info);
        }
        if (this.CurrentRequest.ProxyResponse.StatusCode == 407)
        {
          string best = DigestStore.FindBest(this.CurrentRequest.ProxyResponse.GetHeaderValues("proxy-authenticate"));
          if (!string.IsNullOrEmpty(best))
          {
            Digest digest2 = DigestStore.GetOrCreate(this.Proxy.Address);
            digest2.ParseChallange(best);
            if (this.Proxy.Credentials != null && digest2.IsUriProtected(this.Proxy.Address) && (!this.CurrentRequest.HasHeader("Proxy-Authorization") || digest2.Stale))
              flag2 = true;
          }
        }
        else if (!this.CurrentRequest.ProxyResponse.IsSuccess)
          throw new Exception($"Proxy returned Status Code: \"{this.CurrentRequest.ProxyResponse.StatusCode}\", Message: \"{this.CurrentRequest.ProxyResponse.Message}\" and Response: {this.CurrentRequest.ProxyResponse.DataAsText}");
      }
      while (flag2);
    }
    if (!flag1)
      return;
    if (this.CurrentRequest.UseAlternateSSL)
    {
      TlsClientProtocol tlsClientProtocol = new TlsClientProtocol(this.Client.GetStream(), new SecureRandom());
      tlsClientProtocol.Connect((TlsClient) new LegacyTlsClient(this.CurrentRequest.CurrentUri, this.CurrentRequest.CustomCertificateVerifyer == null ? (ICertificateVerifyer) new AlwaysValidVerifyer() : this.CurrentRequest.CustomCertificateVerifyer, this.CurrentRequest.CustomClientCredentialsProvider, new List<string>(1)
      {
        this.CurrentRequest.CurrentUri.Host
      }));
      this.Stream = tlsClientProtocol.Stream;
    }
    else
    {
      SslStream sslStream = new SslStream(this.Client.GetStream(), false, (RemoteCertificateValidationCallback) ((sender, cert, chain, errors) => this.CurrentRequest.CallCustomCertificationValidator(cert, chain)));
      if (!sslStream.IsAuthenticated)
        sslStream.AuthenticateAsClient(this.CurrentRequest.CurrentUri.Host);
      this.Stream = (Stream) sslStream;
    }
  }

  private bool Receive()
  {
    SupportedProtocols protocol = this.CurrentRequest.ProtocolHandler == SupportedProtocols.Unknown ? HTTPProtocolFactory.GetProtocolFromUri(this.CurrentRequest.CurrentUri) : this.CurrentRequest.ProtocolHandler;
    if (HTTPManager.Logger.Level == Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - Receive - protocol: {protocol.ToString()}");
    this.CurrentRequest.Response = HTTPProtocolFactory.Get(protocol, this.CurrentRequest, this.Stream, this.CurrentRequest.UseStreaming, false);
    if (!this.CurrentRequest.Response.Receive())
    {
      if (HTTPManager.Logger.Level == Loglevels.All)
        HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - Receive - Failed! Response will be null, returning with false.");
      this.CurrentRequest.Response = (HTTPResponse) null;
      return false;
    }
    if (this.CurrentRequest.Response.StatusCode == 304)
    {
      if (this.CurrentRequest.IsRedirected)
      {
        if (!this.LoadFromCache(this.CurrentRequest.RedirectUri))
          this.LoadFromCache(this.CurrentRequest.Uri);
      }
      else
        this.LoadFromCache(this.CurrentRequest.Uri);
    }
    if (HTTPManager.Logger.Level == Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - Receive - Finished Successfully!");
    return true;
  }

  private bool LoadFromCache(Uri uri)
  {
    if (HTTPManager.Logger.Level == Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - LoadFromCache for Uri: {uri.ToString()}");
    int length;
    using (Stream body = HTTPCacheService.GetBody(uri, out length))
    {
      if (body == null)
        return false;
      if (!this.CurrentRequest.Response.HasHeader("content-length"))
        this.CurrentRequest.Response.Headers.Add("content-length", new List<string>(1)
        {
          length.ToString()
        });
      this.CurrentRequest.Response.IsFromCache = true;
      this.CurrentRequest.Response.ReadRaw(body, length);
    }
    return true;
  }

  private bool TryLoadAllFromCache()
  {
    if (!this.CurrentRequest.DisableCache)
    {
      if (HTTPCacheService.IsSupported)
      {
        try
        {
          if (HTTPCacheService.IsCachedEntityExpiresInTheFuture(this.CurrentRequest))
          {
            if (HTTPManager.Logger.Level == Loglevels.All)
              HTTPManager.Logger.Verbose(nameof (HTTPConnection), $"{this.CurrentRequest.CurrentUri.ToString()} - TryLoadAllFromCache - whole response loading from cache");
            this.CurrentRequest.Response = HTTPCacheService.GetFullResponse(this.CurrentRequest);
            if (this.CurrentRequest.Response != null)
              return true;
          }
        }
        catch
        {
          HTTPCacheService.DeleteEntity(this.CurrentRequest.CurrentUri);
        }
        return false;
      }
    }
    return false;
  }

  private void TryStoreInCache()
  {
    if (this.CurrentRequest.UseStreaming || this.CurrentRequest.DisableCache || this.CurrentRequest.Response == null || !HTTPCacheService.IsSupported || !HTTPCacheService.IsCacheble(this.CurrentRequest.CurrentUri, this.CurrentRequest.MethodType, this.CurrentRequest.Response))
      return;
    if (this.CurrentRequest.IsRedirected)
      HTTPCacheService.Store(this.CurrentRequest.Uri, this.CurrentRequest.MethodType, this.CurrentRequest.Response);
    else
      HTTPCacheService.Store(this.CurrentRequest.CurrentUri, this.CurrentRequest.MethodType, this.CurrentRequest.Response);
  }

  private Uri GetRedirectUri(string location)
  {
    try
    {
      return new Uri(location);
    }
    catch (UriFormatException ex)
    {
      Uri uri = this.CurrentRequest.Uri;
      return new UriBuilder(uri.Scheme, uri.Host, uri.Port, location).Uri;
    }
  }

  internal override void Abort(HTTPConnectionStates newState)
  {
    this.State = newState;
    if (this.State == HTTPConnectionStates.TimedOut)
      this.TimedOutStart = DateTime.UtcNow;
    if (this.Stream == null)
      return;
    this.Stream.Dispose();
  }

  private void Close()
  {
    this.KeepAlive = (KeepAliveHeader) null;
    this.LastProcessedUri = (Uri) null;
    if (this.Client == null)
      return;
    try
    {
      this.Client.Close();
    }
    catch
    {
    }
    finally
    {
      this.Stream = (Stream) null;
      this.Client = (BestHTTP.PlatformSupport.TcpClient.General.TcpClient) null;
    }
  }

  protected override void Dispose(bool disposing)
  {
    this.Close();
    base.Dispose(disposing);
  }
}
