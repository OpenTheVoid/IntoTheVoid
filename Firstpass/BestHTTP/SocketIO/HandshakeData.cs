// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.HandshakeData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class HandshakeData
{
  public string Sid { get; private set; }

  public List<string> Upgrades { get; private set; }

  public TimeSpan PingInterval { get; private set; }

  public TimeSpan PingTimeout { get; private set; }

  public bool Parse(string str)
  {
    bool success = false;
    Dictionary<string, object> from = Json.Decode(str, ref success) as Dictionary<string, object>;
    if (!success)
      return false;
    try
    {
      this.Sid = HandshakeData.GetString(from, "sid");
      this.Upgrades = HandshakeData.GetStringList(from, "upgrades");
      this.PingInterval = TimeSpan.FromMilliseconds((double) HandshakeData.GetInt(from, "pingInterval"));
      this.PingTimeout = TimeSpan.FromMilliseconds((double) HandshakeData.GetInt(from, "pingTimeout"));
    }
    catch
    {
      return false;
    }
    return true;
  }

  private static object Get(Dictionary<string, object> from, string key)
  {
    object obj;
    if (!from.TryGetValue(key, out obj))
      throw new Exception($"Can't get {key} from Handshake data!");
    return obj;
  }

  private static string GetString(Dictionary<string, object> from, string key)
  {
    return HandshakeData.Get(from, key) as string;
  }

  private static List<string> GetStringList(Dictionary<string, object> from, string key)
  {
    List<object> objectList = HandshakeData.Get(from, key) as List<object>;
    List<string> stringList = new List<string>(objectList.Count);
    for (int index = 0; index < objectList.Count; ++index)
    {
      if (objectList[index] is string str)
        stringList.Add(str);
    }
    return stringList;
  }

  private static int GetInt(Dictionary<string, object> from, string key)
  {
    return (int) (double) HandshakeData.Get(from, key);
  }
}
