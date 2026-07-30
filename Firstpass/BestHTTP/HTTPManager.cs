// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Caching;
using BestHTTP.Cookies;
using BestHTTP.Extensions;
using BestHTTP.Logger;
using BestHTTP.Statistics;
using Org.BouncyCastle.Crypto.Tls;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
namespace BestHTTP;

public static class HTTPManager
{
  private static byte maxConnectionPerServer;
  private static HeartbeatManager heartbeats;
  private static BestHTTP.Logger.ILogger logger;
  private static Dictionary<string, List<ConnectionBase>> Connections = new Dictionary<string, List<ConnectionBase>>();
  private static List<ConnectionBase> ActiveConnections = new List<ConnectionBase>();
  private static List<ConnectionBase> FreeConnections = new List<ConnectionBase>();
  private static List<ConnectionBase> RecycledConnections = new List<ConnectionBase>();
  private static List<HTTPRequest> RequestQueue = new List<HTTPRequest>();
  private static bool IsCallingCallbacks;
  internal static object Locker = new object();

  static HTTPManager()
  {
    HTTPManager.MaxConnectionPerServer = (byte) 4;
    HTTPManager.KeepAliveDefaultValue = true;
    HTTPManager.MaxPathLength = (int) byte.MaxValue;
    HTTPManager.MaxConnectionIdleTime = TimeSpan.FromSeconds(20.0);
    HTTPManager.IsCookiesEnabled = true;
    HTTPManager.CookieJarSize = 10485760U /*0xA00000*/;
    HTTPManager.EnablePrivateBrowsing = false;
    HTTPManager.ConnectTimeout = TimeSpan.FromSeconds(20.0);
    HTTPManager.RequestTimeout = TimeSpan.FromSeconds(60.0);
    HTTPManager.logger = (BestHTTP.Logger.ILogger) new DefaultLogger();
    HTTPManager.DefaultCertificateVerifyer = (ICertificateVerifyer) null;
    HTTPManager.UseAlternateSSLDefaultValue = true;
  }

  public static byte MaxConnectionPerServer
  {
    get => HTTPManager.maxConnectionPerServer;
    set
    {
      HTTPManager.maxConnectionPerServer = value > (byte) 0 ? value : throw new ArgumentOutOfRangeException("MaxConnectionPerServer must be greater than 0!");
    }
  }

  public static bool KeepAliveDefaultValue { get; set; }

  public static bool IsCachingDisabled { get; set; }

  public static TimeSpan MaxConnectionIdleTime { get; set; }

  public static bool IsCookiesEnabled { get; set; }

  public static uint CookieJarSize { get; set; }

  public static bool EnablePrivateBrowsing { get; set; }

  public static TimeSpan ConnectTimeout { get; set; }

  public static TimeSpan RequestTimeout { get; set; }

  public static Func<string> RootCacheFolderProvider { get; set; }

  public static HTTPProxy Proxy { get; set; }

  public static HeartbeatManager Heartbeats
  {
    get
    {
      if (HTTPManager.heartbeats == null)
        HTTPManager.heartbeats = new HeartbeatManager();
      return HTTPManager.heartbeats;
    }
  }

  public static BestHTTP.Logger.ILogger Logger
  {
    get
    {
      if (HTTPManager.logger == null)
      {
        HTTPManager.logger = (BestHTTP.Logger.ILogger) new DefaultLogger();
        HTTPManager.logger.Level = Loglevels.None;
      }
      return HTTPManager.logger;
    }
    set => HTTPManager.logger = value;
  }

  public static ICertificateVerifyer DefaultCertificateVerifyer { get; set; }

  public static IClientCredentialsProvider DefaultClientCredentialsProvider { get; set; }

  public static bool UseAlternateSSLDefaultValue { get; set; }

  internal static int MaxPathLength { get; set; }

  public static void Setup()
  {
    HTTPUpdateDelegator.CheckInstance();
    HTTPCacheService.CheckSetup();
    CookieJar.SetupFolder();
  }

  public static HTTPRequest SendRequest(string url, OnRequestFinishedDelegate callback)
  {
    return HTTPManager.SendRequest(new HTTPRequest(new Uri(url), HTTPMethods.Get, callback));
  }

  public static HTTPRequest SendRequest(
    string url,
    HTTPMethods methodType,
    OnRequestFinishedDelegate callback)
  {
    return HTTPManager.SendRequest(new HTTPRequest(new Uri(url), methodType, callback));
  }

  public static HTTPRequest SendRequest(
    string url,
    HTTPMethods methodType,
    bool isKeepAlive,
    OnRequestFinishedDelegate callback)
  {
    return HTTPManager.SendRequest(new HTTPRequest(new Uri(url), methodType, isKeepAlive, callback));
  }

  public static HTTPRequest SendRequest(
    string url,
    HTTPMethods methodType,
    bool isKeepAlive,
    bool disableCache,
    OnRequestFinishedDelegate callback)
  {
    return HTTPManager.SendRequest(new HTTPRequest(new Uri(url), methodType, isKeepAlive, disableCache, callback));
  }

  public static HTTPRequest SendRequest(HTTPRequest request)
  {
    lock (HTTPManager.Locker)
    {
      HTTPManager.Setup();
      if (HTTPManager.IsCallingCallbacks)
      {
        request.State = HTTPRequestStates.Queued;
        HTTPManager.RequestQueue.Add(request);
      }
      else
        HTTPManager.SendRequestImpl(request);
      return request;
    }
  }

  public static GeneralStatistics GetGeneralStatistics(StatisticsQueryFlags queryFlags)
  {
    GeneralStatistics generalStatistics = new GeneralStatistics();
    generalStatistics.QueryFlags = queryFlags;
    if ((queryFlags & StatisticsQueryFlags.Connections) != ~StatisticsQueryFlags.All)
    {
      int num = 0;
      foreach (KeyValuePair<string, List<ConnectionBase>> connection in HTTPManager.Connections)
      {
        if (connection.Value != null)
          num += connection.Value.Count;
      }
      generalStatistics.Connections = num;
      generalStatistics.ActiveConnections = HTTPManager.ActiveConnections.Count;
      generalStatistics.FreeConnections = HTTPManager.FreeConnections.Count;
      generalStatistics.RecycledConnections = HTTPManager.RecycledConnections.Count;
      generalStatistics.RequestsInQueue = HTTPManager.RequestQueue.Count;
    }
    if ((queryFlags & StatisticsQueryFlags.Cache) != ~StatisticsQueryFlags.All)
    {
      generalStatistics.CacheEntityCount = HTTPCacheService.GetCacheEntityCount();
      generalStatistics.CacheSize = HTTPCacheService.GetCacheSize();
    }
    if ((queryFlags & StatisticsQueryFlags.Cookies) != ~StatisticsQueryFlags.All)
    {
      List<Cookie> all = CookieJar.GetAll();
      generalStatistics.CookieCount = all.Count;
      uint num = 0;
      for (int index = 0; index < all.Count; ++index)
        num += all[index].GuessSize();
      generalStatistics.CookieJarSize = num;
    }
    return generalStatistics;
  }

  private static void SendRequestImpl(HTTPRequest request)
  {
    ConnectionBase conn = HTTPManager.FindOrCreateFreeConnection(request);
    if (conn != null)
    {
      if (HTTPManager.ActiveConnections.Find((Predicate<ConnectionBase>) (c => c == conn)) == null)
        HTTPManager.ActiveConnections.Add(conn);
      HTTPManager.FreeConnections.Remove(conn);
      request.State = HTTPRequestStates.Processing;
      request.Prepare();
      conn.Process(request);
    }
    else
    {
      request.State = HTTPRequestStates.Queued;
      HTTPManager.RequestQueue.Add(request);
    }
  }

  private static string GetKeyForRequest(HTTPRequest request)
  {
    return request.CurrentUri.IsFile ? request.CurrentUri.ToString() : (request.Proxy != null ? new UriBuilder(request.Proxy.Address.Scheme, request.Proxy.Address.Host, request.Proxy.Address.Port).Uri.ToString() : string.Empty) + new UriBuilder(request.CurrentUri.Scheme, request.CurrentUri.Host, request.CurrentUri.Port).Uri.ToString();
  }

  private static ConnectionBase CreateConnection(HTTPRequest request, string serverUrl)
  {
    return request.CurrentUri.IsFile ? (ConnectionBase) new FileConnection(serverUrl) : (ConnectionBase) new HTTPConnection(serverUrl);
  }

  private static ConnectionBase FindOrCreateFreeConnection(HTTPRequest request)
  {
    ConnectionBase createFreeConnection = (ConnectionBase) null;
    string keyForRequest = HTTPManager.GetKeyForRequest(request);
    List<ConnectionBase> connectionBaseList;
    if (HTTPManager.Connections.TryGetValue(keyForRequest, out connectionBaseList))
    {
      int num = 0;
      for (int index = 0; index < connectionBaseList.Count; ++index)
      {
        if (connectionBaseList[index].IsActive)
          ++num;
      }
      if (num <= (int) HTTPManager.MaxConnectionPerServer)
      {
        for (int index = 0; index < connectionBaseList.Count && createFreeConnection == null; ++index)
        {
          ConnectionBase connectionBase = connectionBaseList[index];
          if (connectionBase != null && connectionBase.IsFree && (!connectionBase.HasProxy || connectionBase.LastProcessedUri == (Uri) null || connectionBase.LastProcessedUri.Host.Equals(request.CurrentUri.Host, StringComparison.OrdinalIgnoreCase)))
            createFreeConnection = connectionBase;
        }
      }
    }
    else
      HTTPManager.Connections.Add(keyForRequest, connectionBaseList = new List<ConnectionBase>((int) HTTPManager.MaxConnectionPerServer));
    if (createFreeConnection == null)
    {
      if (connectionBaseList.Count >= (int) HTTPManager.MaxConnectionPerServer)
        return (ConnectionBase) null;
      connectionBaseList.Add(createFreeConnection = HTTPManager.CreateConnection(request, keyForRequest));
    }
    return createFreeConnection;
  }

  private static bool CanProcessFromQueue()
  {
    for (int index = 0; index < HTTPManager.RequestQueue.Count; ++index)
    {
      if (HTTPManager.FindOrCreateFreeConnection(HTTPManager.RequestQueue[index]) != null)
        return true;
    }
    return false;
  }

  private static void RecycleConnection(ConnectionBase conn)
  {
    conn.Recycle(new HTTPConnectionRecycledDelegate(HTTPManager.OnConnectionRecylced));
  }

  private static void OnConnectionRecylced(ConnectionBase conn)
  {
    lock (HTTPManager.RecycledConnections)
      HTTPManager.RecycledConnections.Add(conn);
  }

  internal static ConnectionBase GetConnectionWith(HTTPRequest request)
  {
    lock (HTTPManager.Locker)
    {
      for (int index = 0; index < HTTPManager.ActiveConnections.Count; ++index)
      {
        ConnectionBase activeConnection = HTTPManager.ActiveConnections[index];
        if (activeConnection.CurrentRequest == request)
          return activeConnection;
      }
      return (ConnectionBase) null;
    }
  }

  internal static bool RemoveFromQueue(HTTPRequest request)
  {
    return HTTPManager.RequestQueue.Remove(request);
  }

  internal static string GetRootCacheFolder()
  {
    try
    {
      if (HTTPManager.RootCacheFolderProvider != null)
        return HTTPManager.RootCacheFolderProvider();
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (HTTPManager), nameof (GetRootCacheFolder), ex);
    }
    return Application.persistentDataPath;
  }

  public static void OnUpdate()
  {
    if (Monitor.TryEnter(HTTPManager.Locker))
    {
      try
      {
        HTTPManager.IsCallingCallbacks = true;
        try
        {
          for (int index = 0; index < HTTPManager.ActiveConnections.Count; ++index)
          {
            ConnectionBase activeConnection = HTTPManager.ActiveConnections[index];
            switch (activeConnection.State)
            {
              case HTTPConnectionStates.Processing:
                activeConnection.HandleProgressCallback();
                if (activeConnection.CurrentRequest.UseStreaming && activeConnection.CurrentRequest.Response != null && activeConnection.CurrentRequest.Response.HasStreamedFragments())
                  activeConnection.HandleCallback();
                try
                {
                  if (activeConnection.CurrentRequest.UseStreaming || activeConnection.CurrentRequest.UploadStream != null)
                  {
                    if (!activeConnection.CurrentRequest.EnableTimoutForStreaming)
                      break;
                  }
                  if (DateTime.UtcNow - activeConnection.StartTime > activeConnection.CurrentRequest.Timeout)
                  {
                    activeConnection.Abort(HTTPConnectionStates.TimedOut);
                    break;
                  }
                  break;
                }
                catch (OverflowException ex)
                {
                  HTTPManager.Logger.Warning(nameof (HTTPManager), "TimeSpan overflow");
                  break;
                }
              case HTTPConnectionStates.Redirected:
                HTTPManager.SendRequest(activeConnection.CurrentRequest);
                HTTPManager.RecycleConnection(activeConnection);
                break;
              case HTTPConnectionStates.Upgraded:
                activeConnection.HandleCallback();
                break;
              case HTTPConnectionStates.WaitForProtocolShutdown:
                if (activeConnection.CurrentRequest.Response is IProtocol response1)
                  response1.HandleEvents();
                else response1 = null;
                if (response1 == null || response1.IsClosed)
                {
                  activeConnection.HandleCallback();
                  activeConnection.Dispose();
                  HTTPManager.RecycleConnection(activeConnection);
                  break;
                }
                break;
              case HTTPConnectionStates.WaitForRecycle:
                activeConnection.CurrentRequest.FinishStreaming();
                activeConnection.HandleCallback();
                HTTPManager.RecycleConnection(activeConnection);
                break;
              case HTTPConnectionStates.Free:
                HTTPManager.RecycleConnection(activeConnection);
                break;
              case HTTPConnectionStates.AbortRequested:
                if (activeConnection.CurrentRequest.Response is IProtocol response2)
                {
                  response2.HandleEvents();
                  if (response2.IsClosed)
                  {
                    activeConnection.HandleCallback();
                    activeConnection.Dispose();
                    HTTPManager.RecycleConnection(activeConnection);
                    break;
                  }
                  break;
                }
                break;
              case HTTPConnectionStates.TimedOut:
                try
                {
                  if (DateTime.UtcNow - activeConnection.TimedOutStart > TimeSpan.FromMilliseconds(500.0))
                  {
                    HTTPManager.Logger.Information(nameof (HTTPManager), "Hard aborting connection because of a long waiting TimedOut state");
                    activeConnection.CurrentRequest.Response = (HTTPResponse) null;
                    activeConnection.CurrentRequest.State = HTTPRequestStates.TimedOut;
                    activeConnection.HandleCallback();
                    HTTPManager.RecycleConnection(activeConnection);
                    break;
                  }
                  break;
                }
                catch (OverflowException ex)
                {
                  HTTPManager.Logger.Warning(nameof (HTTPManager), "TimeSpan overflow");
                  break;
                }
              case HTTPConnectionStates.Closed:
                activeConnection.CurrentRequest.FinishStreaming();
                activeConnection.HandleCallback();
                HTTPManager.RecycleConnection(activeConnection);
                break;
            }
          }
        }
        finally
        {
          HTTPManager.IsCallingCallbacks = false;
        }
        if (Monitor.TryEnter((object) HTTPManager.RecycledConnections))
        {
          try
          {
            if (HTTPManager.RecycledConnections.Count > 0)
            {
              for (int index = 0; index < HTTPManager.RecycledConnections.Count; ++index)
              {
                ConnectionBase recycledConnection = HTTPManager.RecycledConnections[index];
                if (recycledConnection.IsFree)
                {
                  HTTPManager.ActiveConnections.Remove(recycledConnection);
                  HTTPManager.FreeConnections.Add(recycledConnection);
                }
              }
              HTTPManager.RecycledConnections.Clear();
            }
          }
          finally
          {
            Monitor.Exit((object) HTTPManager.RecycledConnections);
          }
        }
        if (HTTPManager.FreeConnections.Count > 0)
        {
          for (int index = 0; index < HTTPManager.FreeConnections.Count; ++index)
          {
            ConnectionBase freeConnection = HTTPManager.FreeConnections[index];
            if (freeConnection.IsRemovable)
            {
              List<ConnectionBase> connectionBaseList = (List<ConnectionBase>) null;
              if (HTTPManager.Connections.TryGetValue(freeConnection.ServerAddress, out connectionBaseList))
                connectionBaseList.Remove(freeConnection);
              freeConnection.Dispose();
              HTTPManager.FreeConnections.RemoveAt(index);
              --index;
            }
          }
        }
        if (HTTPManager.CanProcessFromQueue())
        {
          if (HTTPManager.RequestQueue.Find((Predicate<HTTPRequest>) (req => req.Priority != 0)) != null)
            HTTPManager.RequestQueue.Sort((Comparison<HTTPRequest>) ((req1, req2) => req1.Priority - req2.Priority));
          HTTPRequest[] array = HTTPManager.RequestQueue.ToArray();
          HTTPManager.RequestQueue.Clear();
          for (int index = 0; index < array.Length; ++index)
            HTTPManager.SendRequest(array[index]);
        }
      }
      finally
      {
        Monitor.Exit(HTTPManager.Locker);
      }
    }
    if (HTTPManager.heartbeats == null)
      return;
    HTTPManager.heartbeats.Update();
  }

  public static void OnQuit()
  {
    lock (HTTPManager.Locker)
    {
      HTTPCacheService.SaveLibrary();
      HTTPRequest[] array = HTTPManager.RequestQueue.ToArray();
      HTTPManager.RequestQueue.Clear();
      foreach (HTTPRequest httpRequest in array)
      {
        try
        {
          httpRequest.Abort();
        }
        catch
        {
        }
      }
      foreach (KeyValuePair<string, List<ConnectionBase>> connection in HTTPManager.Connections)
      {
        foreach (ConnectionBase connectionBase in connection.Value)
        {
          try
          {
            if (connectionBase.CurrentRequest != null)
              connectionBase.CurrentRequest.State = HTTPRequestStates.Aborted;
            connectionBase.Abort(HTTPConnectionStates.Closed);
            connectionBase.Dispose();
          }
          catch
          {
          }
        }
        connection.Value.Clear();
      }
      HTTPManager.Connections.Clear();
      HTTPManager.OnUpdate();
    }
  }
}
