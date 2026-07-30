// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkClosedEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class NetworkClosedEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (NetworkClosedEventArgs).GetHashCode();

  public NetworkClosedEventArgs() => this.NetworkChannel = (INetworkChannel) null;

  public override int Id => NetworkClosedEventArgs.EventId;

  public INetworkChannel NetworkChannel { get; private set; }

  public static NetworkClosedEventArgs Create(GameFramework.Network.NetworkClosedEventArgs e)
  {
    NetworkClosedEventArgs networkClosedEventArgs = ReferencePool.Acquire<NetworkClosedEventArgs>();
    networkClosedEventArgs.NetworkChannel = e.NetworkChannel;
    return networkClosedEventArgs;
  }

  public override void Clear() => this.NetworkChannel = (INetworkChannel) null;
}
