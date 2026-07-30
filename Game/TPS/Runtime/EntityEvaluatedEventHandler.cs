// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEvaluatedEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityEvaluatedEventHandler : EntityEventHandlerBase
{
  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, EntityTools.GetSubEventName(this.m_EventType), new Action(this.Handle));
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, EntityTools.GetSubEventName(this.m_EventType), new Action(this.Handle));
  }

  public void Handle()
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.SubTriggerEvent(this.m_EventType);
  }
}
