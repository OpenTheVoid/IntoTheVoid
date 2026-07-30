// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectDamageEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectDamageEventHandler : EntityObjectEventHandlerBase
{
  private void HandleCalculateGiveDamageAfter(DamageProcessInfo damageInfo)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnDamageEvent(EntityTriggerType.CalculateGiveDamageAfter, damageInfo);
  }

  private void HandleOnHitOtherAfter(DamageProcessInfo damageInfo)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnDamageEvent(EntityTriggerType.OnHitOtherAfter, damageInfo);
  }

  public override void Unregister()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnHitOtherAfter:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this.gameObject, eventName, new Action<DamageProcessInfo>(this.HandleOnHitOtherAfter));
        break;
      case EntityTriggerType.CalculateGiveDamageAfter:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this.gameObject, eventName, new Action<DamageProcessInfo>(this.HandleCalculateGiveDamageAfter));
        break;
    }
  }

  public override void Register()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnHitOtherAfter:
        Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this.gameObject, eventName, new Action<DamageProcessInfo>(this.HandleOnHitOtherAfter));
        break;
      case EntityTriggerType.CalculateGiveDamageAfter:
        Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this.gameObject, eventName, new Action<DamageProcessInfo>(this.HandleCalculateGiveDamageAfter));
        break;
    }
  }
}
