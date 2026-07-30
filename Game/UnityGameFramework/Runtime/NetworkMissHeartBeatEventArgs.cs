// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkMissHeartBeatEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class NetworkMissHeartBeatEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (NetworkMissHeartBeatEventArgs).GetHashCode();

  public NetworkMissHeartBeatEventArgs()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.MissCount = 0;
  }

  public override int Id => NetworkMissHeartBeatEventArgs.EventId;

  public INetworkChannel NetworkChannel { get; private set; }

  public int MissCount { get; private set; }

  public static NetworkMissHeartBeatEventArgs Create(GameFramework.Network.NetworkMissHeartBeatEventArgs e)
  {
    NetworkMissHeartBeatEventArgs heartBeatEventArgs = ReferencePool.Acquire<NetworkMissHeartBeatEventArgs>();
    heartBeatEventArgs.NetworkChannel = e.NetworkChannel;
    heartBeatEventArgs.MissCount = e.MissCount;
    return heartBeatEventArgs;
  }

  public override void Clear()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.MissCount = 0;
  }
}
