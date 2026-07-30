// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkCustomErrorEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class NetworkCustomErrorEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (NetworkCustomErrorEventArgs).GetHashCode();

  public NetworkCustomErrorEventArgs()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.CustomErrorData = (object) null;
  }

  public override int Id => NetworkCustomErrorEventArgs.EventId;

  public INetworkChannel NetworkChannel { get; private set; }

  public object CustomErrorData { get; private set; }

  public static NetworkCustomErrorEventArgs Create(GameFramework.Network.NetworkCustomErrorEventArgs e)
  {
    NetworkCustomErrorEventArgs customErrorEventArgs = ReferencePool.Acquire<NetworkCustomErrorEventArgs>();
    customErrorEventArgs.NetworkChannel = e.NetworkChannel;
    customErrorEventArgs.CustomErrorData = e.CustomErrorData;
    return customErrorEventArgs;
  }

  public override void Clear()
  {
    this.NetworkChannel = (INetworkChannel) null;
    this.CustomErrorData = (object) null;
  }
}
