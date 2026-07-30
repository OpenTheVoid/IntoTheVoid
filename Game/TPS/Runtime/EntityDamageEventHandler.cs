// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityDamageEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityDamageEventHandler : EntityEventHandlerBase
{
  public void OnKillOtherEvent(DamageProcessInfo damageInfo)
  {
    this.m_Entity.m_SubTriggerEventArgs.Add(21, (IEventTriggerCache) new EventParams.DamageInfoCache(damageInfo));
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnKillOther);
    this.m_Entity.m_SubTriggerEventArgs.Remove(21);
  }

  public void OnAfterEntityReflectDamage()
  {
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnAfterEntityReflectDamage);
  }

  public override void Register()
  {
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.OnKillOther:
        Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this.m_Entity, "OnKillOther", new Action<DamageProcessInfo>(this.OnKillOtherEvent));
        break;
      case EntitySubTriggerEventType.OnAfterEntityReflectDamage:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "OnAfterEntityReflectDamage", new Action(this.OnAfterEntityReflectDamage));
        break;
    }
  }

  public override void Unregister()
  {
    switch (this.m_EventType)
    {
      case EntitySubTriggerEventType.OnKillOther:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this.m_Entity, "OnKillOther", new Action<DamageProcessInfo>(this.OnKillOtherEvent));
        break;
      case EntitySubTriggerEventType.OnAfterEntityReflectDamage:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "OnAfterEntityReflectDamage", new Action(this.OnAfterEntityReflectDamage));
        break;
    }
  }
}
