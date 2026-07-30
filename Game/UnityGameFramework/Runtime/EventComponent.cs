// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.EventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Event")]
public sealed class EventComponent : GameFrameworkComponent
{
  private IEventManager m_EventManager;

  public int EventHandlerCount => this.m_EventManager.EventHandlerCount;

  public int EventCount => this.m_EventManager.EventCount;

  protected override void Awake()
  {
    base.Awake();
    this.m_EventManager = GameFrameworkEntry.GetModule<IEventManager>();
    if (this.m_EventManager != null)
      return;
    Log.Fatal("Event manager is invalid.");
  }

  private void Start()
  {
  }

  public int Count(int id) => this.m_EventManager.Count(id);

  public bool Check(int id, EventHandler<GameEventArgs> handler)
  {
    return this.m_EventManager.Check(id, handler);
  }

  public void Subscribe(int id, EventHandler<GameEventArgs> handler)
  {
    this.m_EventManager.Subscribe(id, handler);
  }

  public void Unsubscribe(int id, EventHandler<GameEventArgs> handler)
  {
    this.m_EventManager.Unsubscribe(id, handler);
  }

  public void SetDefaultHandler(EventHandler<GameEventArgs> handler)
  {
    this.m_EventManager.SetDefaultHandler(handler);
  }

  public void Fire(object sender, GameEventArgs e) => this.m_EventManager.Fire(sender, e);

  public void FireNow(object sender, GameEventArgs e) => this.m_EventManager.FireNow(sender, e);
}
