// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityRuneEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class EntityRuneEventHandler : EntityEventHandlerBase
{
  public void Handle(RuneType runeType)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.m_SubTriggerEventArgs.Add((int) this.m_EventType, (IEventTriggerCache) new EventParams.RuneTypeCacheData(runeType));
    this.m_Entity.SubTriggerEvent(this.m_EventType);
    this.m_Entity.m_SubTriggerEventArgs?.Remove((int) this.m_EventType);
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<RuneType>((object) this.m_Entity, EntityTools.GetSubEventName(this.m_EventType), new Action<RuneType>(this.Handle));
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RuneType>((object) this.m_Entity, EntityTools.GetSubEventName(this.m_EventType), new Action<RuneType>(this.Handle));
  }
}
