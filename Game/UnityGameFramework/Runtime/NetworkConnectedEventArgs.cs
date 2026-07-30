// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkConnectedEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class NetworkConnectedEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (NetworkConnectedEventArgs).GetHashCode();

  public NetworkConnectedEventArgs()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.UserData = (object) null;
  }

  public override int Id => NetworkConnectedEventArgs.EventId;

  public INetworkChannel NetworkChannel { get; private set; }

  public object UserData { get; private set; }

  public static NetworkConnectedEventArgs Create(GameFramework.Network.NetworkConnectedEventArgs e)
  {
    NetworkConnectedEventArgs connectedEventArgs = ReferencePool.Acquire<NetworkConnectedEventArgs>();
    connectedEventArgs.NetworkChannel = e.NetworkChannel;
    connectedEventArgs.UserData = e.UserData;
    return connectedEventArgs;
  }

  public override void Clear()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.UserData = (object) null;
  }
}
