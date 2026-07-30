// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectEventHandlerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityObjectEventHandlerBase : IEntityObjectEventHandler, IReference
{
  protected EntityObject Entity;
  protected GameObject gameObject;
  protected EntityTriggerType EventType;

  public virtual void Setup(EntityObject entity, EntityTriggerType eventType)
  {
    this.Entity = entity;
    this.gameObject = entity.gameObject;
    this.EventType = eventType;
  }

  public abstract void Register();

  public abstract void Unregister();

  public virtual void Clear()
  {
    this.Entity = (EntityObject) null;
    this.EventType = EntityTriggerType.OnCreate;
  }

  public void Recycle()
  {
    EntityObjectEventManager.Instance.ReleaseHandler((IEntityObjectEventHandler) this);
  }
}
