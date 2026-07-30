// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Events.EventNames
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace BestHTTP.SocketIO.Events;

public static class EventNames
{
  public const string Connect = "connect";
  public const string Disconnect = "disconnect";
  public const string Event = "event";
  public const string Ack = "ack";
  public const string Error = "error";
  public const string BinaryEvent = "binaryevent";
  public const string BinaryAck = "binaryack";
  private static string[] SocketIONames = new string[8]
  {
    "unknown",
    "connect",
    "disconnect",
    "event",
    "ack",
    "error",
    "binaryevent",
    "binaryack"
  };
  private static string[] TransportNames = new string[8]
  {
    "unknown",
    "open",
    "close",
    "ping",
    "pong",
    "message",
    "upgrade",
    "noop"
  };
  private static string[] BlacklistedEvents = new string[10]
  {
    "connect",
    "connect_error",
    "connect_timeout",
    "disconnect",
    "error",
    "reconnect",
    "reconnect_attempt",
    "reconnect_failed",
    "reconnect_error",
    "reconnecting"
  };

  public static string GetNameFor(SocketIOEventTypes type)
  {
    return EventNames.SocketIONames[(int) (type + 1)];
  }

  public static string GetNameFor(TransportEventTypes transEvent)
  {
    return EventNames.TransportNames[(int) (transEvent + 1)];
  }

  public static bool IsBlacklisted(string eventName)
  {
    for (int index = 0; index < EventNames.BlacklistedEvents.Length; ++index)
    {
      if (string.Compare(EventNames.BlacklistedEvents[index], eventName, StringComparison.OrdinalIgnoreCase) == 0)
        return true;
    }
    return false;
  }
}
