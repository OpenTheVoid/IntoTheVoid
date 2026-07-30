// Decompiled with JetBrains decompiler
// Type: BestHTTP.Cookies.Cookie
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace BestHTTP.Cookies;

public sealed class Cookie : IComparable<Cookie>, IEquatable<Cookie>
{
  private const int Version = 1;

  public string Name { get; private set; }

  public string Value { get; private set; }

  public DateTime Date { get; internal set; }

  public DateTime LastAccess { get; set; }

  public DateTime Expires { get; private set; }

  public long MaxAge { get; private set; }

  public bool IsSession { get; private set; }

  public string Domain { get; private set; }

  public string Path { get; private set; }

  public bool IsSecure { get; private set; }

  public bool IsHttpOnly { get; private set; }

  public Cookie(string name, string value)
    : this(name, value, "/", string.Empty)
  {
  }

  public Cookie(string name, string value, string path)
    : this(name, value, path, string.Empty)
  {
  }

  public Cookie(string name, string value, string path, string domain)
    : this()
  {
    this.Name = name;
    this.Value = value;
    this.Path = path;
    this.Domain = domain;
  }

  public Cookie(Uri uri, string name, string value, DateTime expires, bool isSession = true)
    : this(name, value, uri.AbsolutePath, uri.Host)
  {
    this.Expires = expires;
    this.IsSession = isSession;
    this.Date = DateTime.UtcNow;
  }

  public Cookie(Uri uri, string name, string value, long maxAge = -1, bool isSession = true)
    : this(name, value, uri.AbsolutePath, uri.Host)
  {
    this.MaxAge = maxAge;
    this.IsSession = isSession;
    this.Date = DateTime.UtcNow;
  }

  internal Cookie()
  {
    this.IsSession = true;
    this.MaxAge = -1L;
    this.LastAccess = DateTime.UtcNow;
  }

  public bool WillExpireInTheFuture()
  {
    if (this.IsSession)
      return true;
    return this.MaxAge == -1L ? this.Expires > DateTime.UtcNow : Math.Max(0L, (long) (DateTime.UtcNow - this.Date).TotalSeconds) < this.MaxAge;
  }

  public uint GuessSize()
  {
    return (uint) ((this.Name != null ? this.Name.Length * 2 : 0) + (this.Value != null ? this.Value.Length * 2 : 0) + (this.Domain != null ? this.Domain.Length * 2 : 0) + (this.Path != null ? this.Path.Length * 2 : 0) + 32 /*0x20*/ + 3);
  }

  public static Cookie Parse(string header, Uri defaultDomain)
  {
    Cookie cookie = new Cookie();
    try
    {
      foreach (HeaderValue headerValue in Cookie.ParseCookieHeader(header))
      {
        switch (headerValue.Key.ToLowerInvariant())
        {
          case "path":
            cookie.Path = string.IsNullOrEmpty(headerValue.Value) || !headerValue.Value.StartsWith("/") ? "/" : (cookie.Path = headerValue.Value);
            continue;
          case "domain":
            if (string.IsNullOrEmpty(headerValue.Value))
              return (Cookie) null;
            cookie.Domain = headerValue.Value.StartsWith(".") ? headerValue.Value.Substring(1) : headerValue.Value;
            continue;
          case "expires":
            cookie.Expires = headerValue.Value.ToDateTime(DateTime.FromBinary(0L));
            cookie.IsSession = false;
            continue;
          case "max-age":
            cookie.MaxAge = headerValue.Value.ToInt64(-1L);
            cookie.IsSession = false;
            continue;
          case "secure":
            cookie.IsSecure = true;
            continue;
          case "httponly":
            cookie.IsHttpOnly = true;
            continue;
          default:
            cookie.Name = headerValue.Key;
            cookie.Value = headerValue.Value;
            continue;
        }
      }
      if (HTTPManager.EnablePrivateBrowsing)
        cookie.IsSession = true;
      if (string.IsNullOrEmpty(cookie.Domain))
        cookie.Domain = defaultDomain.Host;
      if (string.IsNullOrEmpty(cookie.Path))
        cookie.Path = defaultDomain.AbsolutePath;
      cookie.Date = cookie.LastAccess = DateTime.UtcNow;
    }
    catch
    {
    }
    return cookie;
  }

  internal void SaveTo(BinaryWriter stream)
  {
    stream.Write(1);
    stream.Write(this.Name ?? string.Empty);
    stream.Write(this.Value ?? string.Empty);
    stream.Write(this.Date.ToBinary());
    stream.Write(this.LastAccess.ToBinary());
    stream.Write(this.Expires.ToBinary());
    stream.Write(this.MaxAge);
    stream.Write(this.IsSession);
    stream.Write(this.Domain ?? string.Empty);
    stream.Write(this.Path ?? string.Empty);
    stream.Write(this.IsSecure);
    stream.Write(this.IsHttpOnly);
  }

  internal void LoadFrom(BinaryReader stream)
  {
    stream.ReadInt32();
    this.Name = stream.ReadString();
    this.Value = stream.ReadString();
    this.Date = DateTime.FromBinary(stream.ReadInt64());
    this.LastAccess = DateTime.FromBinary(stream.ReadInt64());
    this.Expires = DateTime.FromBinary(stream.ReadInt64());
    this.MaxAge = stream.ReadInt64();
    this.IsSession = stream.ReadBoolean();
    this.Domain = stream.ReadString();
    this.Path = stream.ReadString();
    this.IsSecure = stream.ReadBoolean();
    this.IsHttpOnly = stream.ReadBoolean();
  }

  public override string ToString() => $"{this.Name}={this.Value}";

  public override bool Equals(object obj) => obj != null && this.Equals(obj as Cookie);

  public bool Equals(Cookie cookie)
  {
    if (cookie == null)
      return false;
    if (this == cookie)
      return true;
    if (!this.Name.Equals(cookie.Name, StringComparison.Ordinal) || (this.Domain != null || cookie.Domain != null) && !this.Domain.Equals(cookie.Domain, StringComparison.Ordinal))
      return false;
    return this.Path == null && cookie.Path == null || this.Path.Equals(cookie.Path, StringComparison.Ordinal);
  }

  public override int GetHashCode() => this.ToString().GetHashCode();

  private static string ReadValue(string str, ref int pos)
  {
    string empty = string.Empty;
    return str == null ? empty : str.Read(ref pos, ';');
  }

  private static List<HeaderValue> ParseCookieHeader(string str)
  {
    List<HeaderValue> cookieHeader = new List<HeaderValue>();
    if (str == null)
      return cookieHeader;
    int pos = 0;
    while (pos < str.Length)
    {
      HeaderValue headerValue = new HeaderValue(str.Read(ref pos, (Func<char, bool>) (ch => ch != '=' && ch != ';')).Trim());
      if (pos < str.Length && str[pos - 1] == '=')
        headerValue.Value = Cookie.ReadValue(str, ref pos);
      cookieHeader.Add(headerValue);
    }
    return cookieHeader;
  }

  public int CompareTo(Cookie other) => this.LastAccess.CompareTo(other.LastAccess);
}
