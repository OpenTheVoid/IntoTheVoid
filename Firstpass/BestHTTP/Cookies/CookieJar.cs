// Decompiled with JetBrains decompiler
// Type: BestHTTP.Cookies.CookieJar
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace BestHTTP.Cookies;

public static class CookieJar
{
  private const int Version = 1;
  private static List<Cookie> Cookies = new List<Cookie>();
  private static object Locker = new object();
  private static bool _isSavingSupported;
  private static bool IsSupportCheckDone;
  private static bool Loaded;

  public static bool IsSavingSupported
  {
    get
    {
      if (CookieJar.IsSupportCheckDone)
        return CookieJar._isSavingSupported;
      try
      {
        File.Exists(HTTPManager.GetRootCacheFolder());
        CookieJar._isSavingSupported = true;
      }
      catch
      {
        CookieJar._isSavingSupported = false;
        HTTPManager.Logger.Warning(nameof (CookieJar), "Cookie saving and loading disabled!");
      }
      finally
      {
        CookieJar.IsSupportCheckDone = true;
      }
      return CookieJar._isSavingSupported;
    }
  }

  private static string CookieFolder { get; set; }

  private static string LibraryPath { get; set; }

  internal static void SetupFolder()
  {
    if (!CookieJar.IsSavingSupported)
      return;
    try
    {
      if (!string.IsNullOrEmpty(CookieJar.CookieFolder) && !string.IsNullOrEmpty(CookieJar.LibraryPath))
        return;
      CookieJar.CookieFolder = Path.Combine(HTTPManager.GetRootCacheFolder(), "Cookies");
      CookieJar.LibraryPath = Path.Combine(CookieJar.CookieFolder, "Library");
    }
    catch
    {
    }
  }

  internal static void Set(HTTPResponse response)
  {
    if (response == null)
      return;
    lock (CookieJar.Locker)
    {
      try
      {
        CookieJar.Maintain();
        List<Cookie> cookieList = new List<Cookie>();
        List<string> headerValues = response.GetHeaderValues("set-cookie");
        if (headerValues == null)
          return;
        foreach (string header in headerValues)
        {
          try
          {
            Cookie cookie1 = Cookie.Parse(header, response.baseRequest.CurrentUri);
            if (cookie1 != null)
            {
              int idx;
              Cookie cookie2 = CookieJar.Find(cookie1, out idx);
              if ((string.IsNullOrEmpty(cookie1.Value) ? 1 : (!cookie1.WillExpireInTheFuture() ? 1 : 0)) == 0)
              {
                if (cookie2 == null)
                {
                  CookieJar.Cookies.Add(cookie1);
                  cookieList.Add(cookie1);
                }
                else
                {
                  cookie1.Date = cookie2.Date;
                  CookieJar.Cookies[idx] = cookie1;
                  cookieList.Add(cookie1);
                }
              }
              else if (idx != -1)
                CookieJar.Cookies.RemoveAt(idx);
            }
          }
          catch
          {
          }
        }
        response.Cookies = cookieList;
      }
      catch
      {
      }
    }
  }

  internal static void Maintain()
  {
    lock (CookieJar.Locker)
    {
      try
      {
        uint num = 0;
        TimeSpan timeSpan = TimeSpan.FromDays(7.0);
        int index = 0;
        while (index < CookieJar.Cookies.Count)
        {
          Cookie cookie = CookieJar.Cookies[index];
          if (!cookie.WillExpireInTheFuture() || cookie.LastAccess + timeSpan < DateTime.UtcNow)
          {
            CookieJar.Cookies.RemoveAt(index);
          }
          else
          {
            if (!cookie.IsSession)
              num += cookie.GuessSize();
            ++index;
          }
        }
        if (num <= HTTPManager.CookieJarSize)
          return;
        CookieJar.Cookies.Sort();
        Cookie cookie1;
        for (; num > HTTPManager.CookieJarSize && CookieJar.Cookies.Count > 0; num -= cookie1.GuessSize())
        {
          cookie1 = CookieJar.Cookies[0];
          CookieJar.Cookies.RemoveAt(0);
        }
      }
      catch
      {
      }
    }
  }

  internal static void Persist()
  {
    if (!CookieJar.IsSavingSupported)
      return;
    lock (CookieJar.Locker)
    {
      try
      {
        CookieJar.Maintain();
        if (!Directory.Exists(CookieJar.CookieFolder))
          Directory.CreateDirectory(CookieJar.CookieFolder);
        using (FileStream output = new FileStream(CookieJar.LibraryPath, FileMode.Create))
        {
          using (BinaryWriter stream = new BinaryWriter((Stream) output))
          {
            stream.Write(1);
            int num = 0;
            foreach (Cookie cookie in CookieJar.Cookies)
            {
              if (!cookie.IsSession)
                ++num;
            }
            stream.Write(num);
            foreach (Cookie cookie in CookieJar.Cookies)
            {
              if (!cookie.IsSession)
                cookie.SaveTo(stream);
            }
          }
        }
      }
      catch
      {
      }
    }
  }

  internal static void Load()
  {
    if (!CookieJar.IsSavingSupported)
      return;
    lock (CookieJar.Locker)
    {
      if (CookieJar.Loaded)
        return;
      CookieJar.SetupFolder();
      try
      {
        CookieJar.Cookies.Clear();
        if (!Directory.Exists(CookieJar.CookieFolder))
          Directory.CreateDirectory(CookieJar.CookieFolder);
        if (!File.Exists(CookieJar.LibraryPath))
          return;
        using (FileStream input = new FileStream(CookieJar.LibraryPath, FileMode.Open))
        {
          using (BinaryReader stream = new BinaryReader((Stream) input))
          {
            stream.ReadInt32();
            int num = stream.ReadInt32();
            for (int index = 0; index < num; ++index)
            {
              Cookie cookie = new Cookie();
              cookie.LoadFrom(stream);
              if (cookie.WillExpireInTheFuture())
                CookieJar.Cookies.Add(cookie);
            }
          }
        }
      }
      catch
      {
        CookieJar.Cookies.Clear();
      }
      finally
      {
        CookieJar.Loaded = true;
      }
    }
  }

  public static List<Cookie> Get(Uri uri)
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      List<Cookie> cookieList = (List<Cookie>) null;
      for (int index = 0; index < CookieJar.Cookies.Count; ++index)
      {
        Cookie cookie = CookieJar.Cookies[index];
        if (cookie.WillExpireInTheFuture() && uri.Host.IndexOf(cookie.Domain) != -1 && uri.AbsolutePath.StartsWith(cookie.Path))
        {
          if (cookieList == null)
            cookieList = new List<Cookie>();
          cookieList.Add(cookie);
        }
      }
      return cookieList;
    }
  }

  public static void Set(Uri uri, Cookie cookie) => CookieJar.Set(cookie);

  public static void Set(Cookie cookie)
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      int idx;
      CookieJar.Find(cookie, out idx);
      if (idx >= 0)
        CookieJar.Cookies[idx] = cookie;
      else
        CookieJar.Cookies.Add(cookie);
    }
  }

  public static List<Cookie> GetAll()
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      return CookieJar.Cookies;
    }
  }

  public static void Clear()
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      CookieJar.Cookies.Clear();
    }
  }

  public static void Clear(TimeSpan olderThan)
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      int index = 0;
      while (index < CookieJar.Cookies.Count)
      {
        Cookie cookie = CookieJar.Cookies[index];
        if (!cookie.WillExpireInTheFuture() || cookie.Date + olderThan < DateTime.UtcNow)
          CookieJar.Cookies.RemoveAt(index);
        else
          ++index;
      }
    }
  }

  public static void Clear(string domain)
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      int index = 0;
      while (index < CookieJar.Cookies.Count)
      {
        Cookie cookie = CookieJar.Cookies[index];
        if (!cookie.WillExpireInTheFuture() || cookie.Domain.IndexOf(domain) != -1)
          CookieJar.Cookies.RemoveAt(index);
        else
          ++index;
      }
    }
  }

  public static void Remove(Uri uri, string name)
  {
    lock (CookieJar.Locker)
    {
      CookieJar.Load();
      int index = 0;
      while (index < CookieJar.Cookies.Count)
      {
        Cookie cookie = CookieJar.Cookies[index];
        if (cookie.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && uri.Host.IndexOf(cookie.Domain) != -1)
          CookieJar.Cookies.RemoveAt(index);
        else
          ++index;
      }
    }
  }

  private static Cookie Find(Cookie cookie, out int idx)
  {
    for (int index = 0; index < CookieJar.Cookies.Count; ++index)
    {
      Cookie cookie1 = CookieJar.Cookies[index];
      if (cookie1.Equals(cookie))
      {
        idx = index;
        return cookie1;
      }
    }
    idx = -1;
    return (Cookie) null;
  }
}
