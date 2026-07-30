// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityCreatorEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class EntityCreatorEventHandler : EntityEventHandlerBase
{
  private BeUnit m_Creator;

  public override void Setup(EntityUnit entity, EntitySubTriggerEventType eventType)
  {
    base.Setup(entity, eventType);
    this.m_Creator = entity.OriginalCreator;
  }

  public override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Creator, "OnDeath", new Action(this.HandleCreatorDead));
  }

  public void HandleCreatorDead()
  {
    if (this.m_Entity == null)
      return;
    this.m_Entity.SubTriggerEvent(EntitySubTriggerEventType.OnCreatorDead);
  }

  public override void Unregister()
  {
    if (this.m_Creator == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Creator, "OnDeath", new Action(this.HandleCreatorDead));
  }

  public override void Clear()
  {
    base.Clear();
    this.m_Creator = (BeUnit) null;
  }
}
