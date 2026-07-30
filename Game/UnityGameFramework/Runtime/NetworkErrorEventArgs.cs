// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkErrorEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;
using System.Net.Sockets;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class NetworkErrorEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (NetworkErrorEventArgs).GetHashCode();

  public NetworkErrorEventArgs()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.ErrorCode = (NetworkErrorCode) 0;
    this.ErrorMessage = (string) null;
  }

  public override int Id => NetworkErrorEventArgs.EventId;

  public INetworkChannel NetworkChannel { get; private set; }

  public NetworkErrorCode ErrorCode { get; private set; }

  public SocketError SocketErrorCode { get; private set; }

  public string ErrorMessage { get; private set; }

  public static NetworkErrorEventArgs Create(GameFramework.Network.NetworkErrorEventArgs e)
  {
    NetworkErrorEventArgs networkErrorEventArgs = ReferencePool.Acquire<NetworkErrorEventArgs>();
    networkErrorEventArgs.NetworkChannel = e.NetworkChannel;
    networkErrorEventArgs.ErrorCode = e.ErrorCode;
    networkErrorEventArgs.SocketErrorCode = e.SocketErrorCode;
    networkErrorEventArgs.ErrorMessage = e.ErrorMessage;
    return networkErrorEventArgs;
  }

  public override void Clear()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.ErrorCode = (NetworkErrorCode) 0;
    this.ErrorMessage = (string) null;
  }
}
