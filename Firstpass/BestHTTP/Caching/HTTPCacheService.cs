// Decompiled with JetBrains decompiler
// Type: BestHTTP.Caching.HTTPCacheService
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Logger;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

#nullable disable
namespace BestHTTP.Caching;

public static class HTTPCacheService
{
  private const int LibraryVersion = 2;
  private static bool isSupported;
  private static bool IsSupportCheckDone;
  private static Dictionary<Uri, HTTPCacheFileInfo> library;
  private static Dictionary<ulong, HTTPCacheFileInfo> UsedIndexes = new Dictionary<ulong, HTTPCacheFileInfo>();
  private static bool InClearThread;
  private static bool InMaintainenceThread;
  private static ulong NextNameIDX = 1;

  public static bool IsSupported
  {
    get
    {
      if (HTTPCacheService.IsSupportCheckDone)
        return HTTPCacheService.isSupported;
      try
      {
        File.Exists(HTTPManager.GetRootCacheFolder());
        HTTPCacheService.isSupported = true;
      }
      catch
      {
        HTTPCacheService.isSupported = false;
        HTTPManager.Logger.Warning(nameof (HTTPCacheService), "Cache Service Disabled!");
      }
      finally
      {
        HTTPCacheService.IsSupportCheckDone = true;
      }
      return HTTPCacheService.isSupported;
    }
  }

  private static Dictionary<Uri, HTTPCacheFileInfo> Library
  {
    get
    {
      HTTPCacheService.LoadLibrary();
      return HTTPCacheService.library;
    }
  }

  internal static string CacheFolder { get; private set; }

  private static string LibraryPath { get; set; }

  internal static void CheckSetup()
  {
    if (!HTTPCacheService.IsSupported)
      return;
    try
    {
      HTTPCacheService.SetupCacheFolder();
      HTTPCacheService.LoadLibrary();
    }
    catch
    {
    }
  }

  internal static void SetupCacheFolder()
  {
    if (!HTTPCacheService.IsSupported)
      return;
    try
    {
      if (!string.IsNullOrEmpty(HTTPCacheService.CacheFolder) && !string.IsNullOrEmpty(HTTPCacheService.LibraryPath))
        return;
      HTTPCacheService.CacheFolder = Path.Combine(HTTPManager.GetRootCacheFolder(), "HTTPCache");
      if (!Directory.Exists(HTTPCacheService.CacheFolder))
        Directory.CreateDirectory(HTTPCacheService.CacheFolder);
      HTTPCacheService.LibraryPath = Path.Combine(HTTPManager.GetRootCacheFolder(), "Library");
    }
    catch
    {
      HTTPCacheService.isSupported = false;
      HTTPManager.Logger.Warning(nameof (HTTPCacheService), "Cache Service Disabled!");
    }
  }

  internal static ulong GetNameIdx()
  {
    lock (HTTPCacheService.Library)
    {
      ulong nextNameIdx = HTTPCacheService.NextNameIDX;
      do
      {
        HTTPCacheService.NextNameIDX = ++HTTPCacheService.NextNameIDX % ulong.MaxValue;
      }
      while (HTTPCacheService.UsedIndexes.ContainsKey(HTTPCacheService.NextNameIDX));
      return nextNameIdx;
    }
  }

  internal static bool HasEntity(Uri uri)
  {
    if (!HTTPCacheService.IsSupported)
      return false;
    lock (HTTPCacheService.Library)
      return HTTPCacheService.Library.ContainsKey(uri);
  }

  internal static bool DeleteEntity(Uri uri, bool removeFromLibrary = true)
  {
    if (!HTTPCacheService.IsSupported)
      return false;
    lock (HTTPCacheFileLock.Acquire(uri))
    {
      lock (HTTPCacheService.Library)
      {
        HTTPCacheFileInfo httpCacheFileInfo;
        int num = HTTPCacheService.Library.TryGetValue(uri, out httpCacheFileInfo) ? 1 : 0;
        if (num != 0)
          httpCacheFileInfo.Delete();
        if ((num & (removeFromLibrary ? 1 : 0)) != 0)
        {
          HTTPCacheService.Library.Remove(uri);
          HTTPCacheService.UsedIndexes.Remove(httpCacheFileInfo.MappedNameIDX);
        }
        return true;
      }
    }
  }

  internal static bool IsCachedEntityExpiresInTheFuture(HTTPRequest request)
  {
    if (!HTTPCacheService.IsSupported)
      return false;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo;
      if (HTTPCacheService.Library.TryGetValue(request.CurrentUri, out httpCacheFileInfo))
        return httpCacheFileInfo.WillExpireInTheFuture();
    }
    return false;
  }

  internal static void SetHeaders(HTTPRequest request)
  {
    if (!HTTPCacheService.IsSupported)
      return;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo;
      if (!HTTPCacheService.Library.TryGetValue(request.CurrentUri, out httpCacheFileInfo))
        return;
      httpCacheFileInfo.SetUpRevalidationHeaders(request);
    }
  }

  internal static Stream GetBody(Uri uri, out int length)
  {
    length = 0;
    if (!HTTPCacheService.IsSupported)
      return (Stream) null;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo;
      if (HTTPCacheService.Library.TryGetValue(uri, out httpCacheFileInfo))
        return httpCacheFileInfo.GetBodyStream(out length);
    }
    return (Stream) null;
  }

  internal static HTTPResponse GetFullResponse(HTTPRequest request)
  {
    if (!HTTPCacheService.IsSupported)
      return (HTTPResponse) null;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo;
      if (HTTPCacheService.Library.TryGetValue(request.CurrentUri, out httpCacheFileInfo))
        return httpCacheFileInfo.ReadResponseTo(request);
    }
    return (HTTPResponse) null;
  }

  internal static bool IsCacheble(Uri uri, HTTPMethods method, HTTPResponse response)
  {
    if (!HTTPCacheService.IsSupported || method != HTTPMethods.Get || response == null || response.StatusCode < 200 || response.StatusCode >= 400)
      return false;
    List<string> headerValues1 = response.GetHeaderValues("cache-control");
    if (headerValues1 != null && headerValues1.Exists((Predicate<string>) (headerValue =>
    {
      string lower = headerValue.ToLower();
      return lower.Contains("no-store") || lower.Contains("no-cache");
    })))
      return false;
    List<string> headerValues2 = response.GetHeaderValues("pragma");
    return (headerValues2 == null || !headerValues2.Exists((Predicate<string>) (headerValue =>
    {
      string lower = headerValue.ToLower();
      return lower.Contains("no-store") || lower.Contains("no-cache");
    }))) && response.GetHeaderValues("content-range") == null;
  }

  internal static HTTPCacheFileInfo Store(Uri uri, HTTPMethods method, HTTPResponse response)
  {
    if (response == null || response.Data == null || response.Data.Length == 0)
      return (HTTPCacheFileInfo) null;
    if (!HTTPCacheService.IsSupported)
      return (HTTPCacheFileInfo) null;
    HTTPCacheFileInfo httpCacheFileInfo = (HTTPCacheFileInfo) null;
    lock (HTTPCacheService.Library)
    {
      if (!HTTPCacheService.Library.TryGetValue(uri, out httpCacheFileInfo))
      {
        HTTPCacheService.Library.Add(uri, httpCacheFileInfo = new HTTPCacheFileInfo(uri));
        HTTPCacheService.UsedIndexes.Add(httpCacheFileInfo.MappedNameIDX, httpCacheFileInfo);
      }
      try
      {
        httpCacheFileInfo.Store(response);
        if (HTTPManager.Logger.Level == Loglevels.All)
          HTTPManager.Logger.Verbose(nameof (HTTPCacheService), $"{uri.ToString()} - Saved to cache");
      }
      catch
      {
        HTTPCacheService.DeleteEntity(uri);
        throw;
      }
    }
    return httpCacheFileInfo;
  }

  internal static Stream PrepareStreamed(Uri uri, HTTPResponse response)
  {
    if (!HTTPCacheService.IsSupported)
      return (Stream) null;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo;
      if (!HTTPCacheService.Library.TryGetValue(uri, out httpCacheFileInfo))
      {
        HTTPCacheService.Library.Add(uri, httpCacheFileInfo = new HTTPCacheFileInfo(uri));
        HTTPCacheService.UsedIndexes.Add(httpCacheFileInfo.MappedNameIDX, httpCacheFileInfo);
      }
      try
      {
        return httpCacheFileInfo.GetSaveStream(response);
      }
      catch
      {
        HTTPCacheService.DeleteEntity(uri);
        throw;
      }
    }
  }

  public static void BeginClear()
  {
    if (!HTTPCacheService.IsSupported || HTTPCacheService.InClearThread)
      return;
    HTTPCacheService.InClearThread = true;
    HTTPCacheService.SetupCacheFolder();
    ThreadPool.QueueUserWorkItem((WaitCallback) (param => HTTPCacheService.ClearImpl(param)));
  }

  private static void ClearImpl(object param)
  {
    if (!HTTPCacheService.IsSupported)
      return;
    try
    {
      foreach (string file in Directory.GetFiles(HTTPCacheService.CacheFolder))
      {
        try
        {
          File.Delete(file);
        }
        catch
        {
        }
      }
    }
    finally
    {
      HTTPCacheService.UsedIndexes.Clear();
      HTTPCacheService.library.Clear();
      HTTPCacheService.NextNameIDX = 1UL;
      HTTPCacheService.SaveLibrary();
      HTTPCacheService.InClearThread = false;
    }
  }

  public static void BeginMaintainence(HTTPCacheMaintananceParams maintananceParam)
  {
    if (maintananceParam == null)
      throw new ArgumentNullException("maintananceParams == null");
    if (!HTTPCacheService.IsSupported || HTTPCacheService.InMaintainenceThread)
      return;
    HTTPCacheService.InMaintainenceThread = true;
    HTTPCacheService.SetupCacheFolder();
    ThreadPool.QueueUserWorkItem((WaitCallback) (param =>
    {
      try
      {
        lock (HTTPCacheService.Library)
        {
          DateTime dateTime = DateTime.UtcNow - maintananceParam.DeleteOlder;
          List<HTTPCacheFileInfo> httpCacheFileInfoList1 = new List<HTTPCacheFileInfo>();
          foreach (KeyValuePair<Uri, HTTPCacheFileInfo> keyValuePair in HTTPCacheService.Library)
          {
            if (keyValuePair.Value.LastAccess < dateTime && HTTPCacheService.DeleteEntity(keyValuePair.Key, false))
              httpCacheFileInfoList1.Add(keyValuePair.Value);
          }
          for (int index = 0; index < httpCacheFileInfoList1.Count; ++index)
          {
            HTTPCacheService.Library.Remove(httpCacheFileInfoList1[index].Uri);
            HTTPCacheService.UsedIndexes.Remove(httpCacheFileInfoList1[index].MappedNameIDX);
          }
          httpCacheFileInfoList1.Clear();
          ulong cacheSize = HTTPCacheService.GetCacheSize();
          if (cacheSize <= maintananceParam.MaxCacheSize)
            return;
          List<HTTPCacheFileInfo> httpCacheFileInfoList2 = new List<HTTPCacheFileInfo>(HTTPCacheService.library.Count);
          foreach (KeyValuePair<Uri, HTTPCacheFileInfo> keyValuePair in HTTPCacheService.library)
            httpCacheFileInfoList2.Add(keyValuePair.Value);
          httpCacheFileInfoList2.Sort();
          int index1 = 0;
          while (cacheSize >= maintananceParam.MaxCacheSize)
          {
            if (index1 >= httpCacheFileInfoList2.Count)
              break;
            try
            {
              HTTPCacheFileInfo httpCacheFileInfo = httpCacheFileInfoList2[index1];
              ulong bodyLength = (ulong) httpCacheFileInfo.BodyLength;
              HTTPCacheService.DeleteEntity(httpCacheFileInfo.Uri);
              cacheSize -= bodyLength;
            }
            catch
            {
            }
            finally
            {
              ++index1;
            }
          }
        }
      }
      finally
      {
        HTTPCacheService.SaveLibrary();
        HTTPCacheService.InMaintainenceThread = false;
      }
    }));
  }

  public static int GetCacheEntityCount()
  {
    if (!HTTPCacheService.IsSupported)
      return 0;
    HTTPCacheService.CheckSetup();
    lock (HTTPCacheService.Library)
      return HTTPCacheService.Library.Count;
  }

  public static ulong GetCacheSize()
  {
    ulong cacheSize = 0;
    if (!HTTPCacheService.IsSupported)
      return cacheSize;
    HTTPCacheService.CheckSetup();
    lock (HTTPCacheService.Library)
    {
      foreach (KeyValuePair<Uri, HTTPCacheFileInfo> keyValuePair in HTTPCacheService.Library)
      {
        if (keyValuePair.Value.BodyLength > 0)
          cacheSize += (ulong) keyValuePair.Value.BodyLength;
      }
    }
    return cacheSize;
  }

  private static void LoadLibrary()
  {
    if (HTTPCacheService.library != null || !HTTPCacheService.IsSupported)
      return;
    HTTPCacheService.library = new Dictionary<Uri, HTTPCacheFileInfo>((IEqualityComparer<Uri>) new UriComparer());
    if (!File.Exists(HTTPCacheService.LibraryPath))
    {
      HTTPCacheService.DeleteUnusedFiles();
    }
    else
    {
      try
      {
        int version;
        lock (HTTPCacheService.library)
        {
          using (FileStream input = new FileStream(HTTPCacheService.LibraryPath, FileMode.Open))
          {
            using (BinaryReader reader = new BinaryReader((Stream) input))
            {
              version = reader.ReadInt32();
              if (version > 1)
                HTTPCacheService.NextNameIDX = reader.ReadUInt64();
              int num = reader.ReadInt32();
              for (int index = 0; index < num; ++index)
              {
                Uri uri = new Uri(reader.ReadString());
                HTTPCacheFileInfo httpCacheFileInfo = new HTTPCacheFileInfo(uri, reader, version);
                if (httpCacheFileInfo.IsExists())
                {
                  HTTPCacheService.library.Add(uri, httpCacheFileInfo);
                  if (version > 1)
                    HTTPCacheService.UsedIndexes.Add(httpCacheFileInfo.MappedNameIDX, httpCacheFileInfo);
                }
              }
            }
          }
        }
        if (version == 1)
          HTTPCacheService.BeginClear();
        else
          HTTPCacheService.DeleteUnusedFiles();
      }
      catch
      {
      }
    }
  }

  internal static void SaveLibrary()
  {
    if (HTTPCacheService.library == null)
      return;
    if (!HTTPCacheService.IsSupported)
      return;
    try
    {
      lock (HTTPCacheService.Library)
      {
        using (FileStream output = new FileStream(HTTPCacheService.LibraryPath, FileMode.Create))
        {
          using (BinaryWriter writer = new BinaryWriter((Stream) output))
          {
            writer.Write(2);
            writer.Write(HTTPCacheService.NextNameIDX);
            writer.Write(HTTPCacheService.Library.Count);
            foreach (KeyValuePair<Uri, HTTPCacheFileInfo> keyValuePair in HTTPCacheService.Library)
            {
              writer.Write(keyValuePair.Key.ToString());
              keyValuePair.Value.SaveTo(writer);
            }
          }
        }
      }
    }
    catch
    {
    }
  }

  internal static void SetBodyLength(Uri uri, int bodyLength)
  {
    if (!HTTPCacheService.IsSupported)
      return;
    lock (HTTPCacheService.Library)
    {
      HTTPCacheFileInfo httpCacheFileInfo1;
      if (HTTPCacheService.Library.TryGetValue(uri, out httpCacheFileInfo1))
      {
        httpCacheFileInfo1.BodyLength = bodyLength;
      }
      else
      {
        HTTPCacheFileInfo httpCacheFileInfo2;
        HTTPCacheService.Library.Add(uri, httpCacheFileInfo2 = new HTTPCacheFileInfo(uri, DateTime.UtcNow, bodyLength));
        HTTPCacheService.UsedIndexes.Add(httpCacheFileInfo2.MappedNameIDX, httpCacheFileInfo2);
      }
    }
  }

  private static void DeleteUnusedFiles()
  {
    if (!HTTPCacheService.IsSupported)
      return;
    HTTPCacheService.CheckSetup();
    string[] files = Directory.GetFiles(HTTPCacheService.CacheFolder);
    for (int index = 0; index < files.Length; ++index)
    {
      try
      {
        string fileName = Path.GetFileName(files[index]);
        ulong key = 0;
        bool flag = false;
        ref ulong local = ref key;
        if (ulong.TryParse(fileName, NumberStyles.AllowHexSpecifier, (IFormatProvider) null, out local))
        {
          lock (HTTPCacheService.Library)
            flag = !HTTPCacheService.UsedIndexes.ContainsKey(key);
        }
        else
          flag = true;
        if (flag)
          File.Delete(files[index]);
      }
      catch
      {
      }
    }
  }
}
