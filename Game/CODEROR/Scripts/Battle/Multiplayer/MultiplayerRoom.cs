// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.MultiplayerRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public abstract class MultiplayerRoom
{
  private Dictionary<Type, Action<object>> _messageHandlers = new Dictionary<Type, Action<object>>();

  public NetworkedUnitManager networkedUnitManager
  {
    get => Singleton<RoomManagerDemo>.instance._networkedUnitManager;
  }

  protected void RegisterMessageHandler<T>(Action<T> handler) where T : class
  {
    this._messageHandlers[typeof (T)] = (Action<object>) (msg => handler(msg as T));
  }

  public void ReceiveMessage<T>(T msg) where T : class
  {
    Action<object> action;
    if (!this._messageHandlers.TryGetValue(typeof (T), out action))
      return;
    action((object) msg);
  }

  public abstract void FixedUpdate();
}
