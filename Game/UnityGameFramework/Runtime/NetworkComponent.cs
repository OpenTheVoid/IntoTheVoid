// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.NetworkComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Network;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Network")]
public sealed class NetworkComponent : GameFrameworkComponent
{
  private INetworkManager m_NetworkManager;
  private EventComponent m_EventComponent;

  public int NetworkChannelCount => this.m_NetworkManager.NetworkChannelCount;

  protected override void Awake()
  {
    base.Awake();
    this.m_NetworkManager = GameFrameworkEntry.GetModule<INetworkManager>();
    if (this.m_NetworkManager == null)
    {
      Log.Fatal("Network manager is invalid.");
    }
    else
    {
      this.m_NetworkManager.NetworkConnected     += new EventHandler<GameFramework.Network.NetworkConnectedEventArgs>(this.OnNetworkConnected);
      this.m_NetworkManager.NetworkClosed        += new EventHandler<GameFramework.Network.NetworkClosedEventArgs>(this.OnNetworkClosed);
      this.m_NetworkManager.NetworkMissHeartBeat += new EventHandler<GameFramework.Network.NetworkMissHeartBeatEventArgs>(this.OnNetworkMissHeartBeat);
      this.m_NetworkManager.NetworkError         += new EventHandler<GameFramework.Network.NetworkErrorEventArgs>(this.OnNetworkError);
      this.m_NetworkManager.NetworkCustomError   += new EventHandler<GameFramework.Network.NetworkCustomErrorEventArgs>(this.OnNetworkCustomError);
    }
  }

  private void Start()
  {
    this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
    if (!((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null))
      return;
    Log.Fatal("Event component is invalid.");
  }

  public bool HasNetworkChannel(string name) => this.m_NetworkManager.HasNetworkChannel(name);

  public INetworkChannel GetNetworkChannel(string name)
  {
    return this.m_NetworkManager.GetNetworkChannel(name);
  }

  public INetworkChannel[] GetAllNetworkChannels() => this.m_NetworkManager.GetAllNetworkChannels();

  public void GetAllNetworkChannels(List<INetworkChannel> results)
  {
    this.m_NetworkManager.GetAllNetworkChannels(results);
  }

  public INetworkChannel CreateNetworkChannel(
    string name,
    ServiceType serviceType,
    INetworkChannelHelper networkChannelHelper)
  {
    return this.m_NetworkManager.CreateNetworkChannel(name, serviceType, networkChannelHelper);
  }

  public bool DestroyNetworkChannel(string name)
  {
    return this.m_NetworkManager.DestroyNetworkChannel(name);
  }

  private void OnNetworkConnected(object sender, GameFramework.Network.NetworkConnectedEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) NetworkConnectedEventArgs.Create(e));
  }

  private void OnNetworkClosed(object sender, GameFramework.Network.NetworkClosedEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) NetworkClosedEventArgs.Create(e));
  }

  private void OnNetworkMissHeartBeat(object sender, GameFramework.Network.NetworkMissHeartBeatEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) NetworkMissHeartBeatEventArgs.Create(e));
  }

  private void OnNetworkError(object sender, GameFramework.Network.NetworkErrorEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) NetworkErrorEventArgs.Create(e));
  }

  private void OnNetworkCustomError(object sender, GameFramework.Network.NetworkCustomErrorEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) NetworkCustomErrorEventArgs.Create(e));
  }
}
