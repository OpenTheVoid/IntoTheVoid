// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEventHandlerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityEventHandlerBase : IEntityEventHandler, IReference
{
  protected EntityUnit m_Entity;
  protected EntitySubTriggerEventType m_EventType;

  public virtual void Setup(EntityUnit entity, EntitySubTriggerEventType eventType)
  {
    this.m_Entity = entity;
    this.m_EventType = eventType;
  }

  public virtual void Clear()
  {
    this.m_Entity = (EntityUnit) null;
    this.m_EventType = EntitySubTriggerEventType.None;
  }

  public abstract void Register();

  public abstract void Unregister();

  public virtual void Recycle()
  {
    EntityEventManager.Instance.ReleaseHandler((IEntityEventHandler) this);
  }
}
