// Decompiled with JetBrains decompiler
// Type: RoomEntityShowHideComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class RoomEntityShowHideComponent : EntityComponentBase
{
  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<RoomEntityShowHideComponent>();
  }

  public override bool OnEnter()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(this.EnterRoom));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("ExitRoom", new Action<int>(this.ExitRoom));
    return base.OnEnter();
  }

  private void EnterRoom(int uid)
  {
    if (0 != uid)
      return;
    this.m_Entity.ActivitySelf();
  }

  private void ExitRoom(int lastRoomID)
  {
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(this.EnterRoom));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("ExitRoom", new Action<int>(this.ExitRoom));
    return base.OnExit();
  }
}
