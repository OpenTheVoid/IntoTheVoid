// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityCreatorAttrEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityCreatorAttrEventHandler : EntityEventHandlerBase
{
  public void HandleAttrChange(int attrType, float oldValue, float newValue)
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.m_SubTriggerEventArgs.Add(58, (IEventTriggerCache) new EventParams.OnAttrValueChange(attrType, oldValue, newValue));
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnCreatorAttrValueChange);
    this.m_Entity.m_SubTriggerEventArgs.Remove(58);
  }

  public override void Unregister()
  {
    if (this.m_Entity.OriginalCreator == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.m_Entity.OriginalCreator, "OnAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
  }

  public override void Register()
  {
    if (this.m_Entity.OriginalCreator == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.m_Entity.OriginalCreator, "OnAttrValueChange", new Action<int, float, float>(this.HandleAttrChange));
  }
}
