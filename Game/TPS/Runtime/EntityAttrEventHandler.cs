// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityAttrEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityAttrEventHandler : EntityEventHandlerBase
{
  public void HandleAttrChange(int attrType, float oldValue, float newValue)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.m_SubTriggerEventArgs.Add(1, (IEventTriggerCache) new EventParams.OnAttrValueChange(attrType, oldValue, newValue));
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnAttrValueChange);
    this.m_Entity.m_SubTriggerEventArgs.Remove(1);
  }

  public override void Unregister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.m_Entity, "OnEntityAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.m_Entity, "OnAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.m_Entity, "OnEntityAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.m_Entity, "OnAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
  }
}
