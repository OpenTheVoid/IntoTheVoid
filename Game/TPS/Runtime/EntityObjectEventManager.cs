// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class EntityObjectEventManager
{
  private static EntityObjectEventManager s_Instance;
  private readonly ReferencePool<EntityObjectNoArgsEventHandler> m_NoArgsHandlerPool = new ReferencePool<EntityObjectNoArgsEventHandler>();
  private readonly ReferencePool<EntityObjectColliderEventHandler> m_ColliderHandlerPool = new ReferencePool<EntityObjectColliderEventHandler>();
  private readonly ReferencePool<EntityObjectCharacterEventHandler> m_CharacterHandlerPool = new ReferencePool<EntityObjectCharacterEventHandler>();
  private readonly ReferencePool<EntityObjectInteractEventHandler> m_InteractHandlerPool = new ReferencePool<EntityObjectInteractEventHandler>();
  private readonly ReferencePool<EntityObjectDropEventHandler> m_DropHandlerPool = new ReferencePool<EntityObjectDropEventHandler>();
  private readonly ReferencePool<EntityObjectDamageEventHandler> m_DamageHandlerPool = new ReferencePool<EntityObjectDamageEventHandler>();

  public static EntityObjectEventManager Instance
  {
    get
    {
      return EntityObjectEventManager.s_Instance ?? (EntityObjectEventManager.s_Instance = new EntityObjectEventManager());
    }
  }

  public EntityObjectNoArgsEventHandler AcquireNoArgsHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectNoArgsEventHandler argsEventHandler = this.m_NoArgsHandlerPool.Acquire();
    argsEventHandler.Setup(entity, eventType);
    return argsEventHandler;
  }

  public EntityObjectColliderEventHandler AcquireColliderHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectColliderEventHandler colliderEventHandler = this.m_ColliderHandlerPool.Acquire();
    colliderEventHandler.Setup(entity, eventType);
    return colliderEventHandler;
  }

  public EntityObjectCharacterEventHandler AcquireCharacterHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectCharacterEventHandler characterEventHandler = this.m_CharacterHandlerPool.Acquire();
    characterEventHandler.Setup(entity, eventType);
    return characterEventHandler;
  }

  public EntityObjectInteractEventHandler AcquireInteractHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectInteractEventHandler interactEventHandler = this.m_InteractHandlerPool.Acquire();
    interactEventHandler.Setup(entity, eventType);
    return interactEventHandler;
  }

  public EntityObjectDropEventHandler AcquireDropHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectDropEventHandler dropEventHandler = this.m_DropHandlerPool.Acquire();
    dropEventHandler.Setup(entity, eventType);
    return dropEventHandler;
  }

  public EntityObjectDamageEventHandler AcquireDamageHandler(
    EntityObject entity,
    EntityTriggerType eventType)
  {
    EntityObjectDamageEventHandler damageEventHandler = this.m_DamageHandlerPool.Acquire();
    damageEventHandler.Setup(entity, eventType);
    return damageEventHandler;
  }

  public void ReleaseNoArgsHandler(EntityObjectNoArgsEventHandler handler)
  {
    this.m_NoArgsHandlerPool.Release(handler);
  }

  public void ReleaseColliderHandler(EntityObjectColliderEventHandler handler)
  {
    this.m_ColliderHandlerPool.Release(handler);
  }

  public void ReleaseCharacterHandler(EntityObjectCharacterEventHandler handler)
  {
    this.m_CharacterHandlerPool.Release(handler);
  }

  public void ReleaseInteractHandler(EntityObjectInteractEventHandler handler)
  {
    this.m_InteractHandlerPool.Release(handler);
  }

  public void ReleaseDropHandler(EntityObjectDropEventHandler handler)
  {
    this.m_DropHandlerPool.Release(handler);
  }

  public void ReleaseDamageHandler(EntityObjectDamageEventHandler handler)
  {
    this.m_DamageHandlerPool.Release(handler);
  }

  public void ReleaseHandler(IEntityObjectEventHandler handler)
  {
    switch (handler)
    {
      case EntityObjectNoArgsEventHandler handler1:
        this.ReleaseNoArgsHandler(handler1);
        break;
      case EntityObjectColliderEventHandler handler2:
        this.ReleaseColliderHandler(handler2);
        break;
      case EntityObjectCharacterEventHandler handler3:
        this.ReleaseCharacterHandler(handler3);
        break;
      case EntityObjectInteractEventHandler handler4:
        this.ReleaseInteractHandler(handler4);
        break;
      case EntityObjectDropEventHandler handler5:
        this.ReleaseDropHandler(handler5);
        break;
      case EntityObjectDamageEventHandler handler6:
        this.ReleaseDamageHandler(handler6);
        break;
      default:
        LogManager.LogError("Trying to release an unknown type of EntityObjectEventHandler: " + handler.GetType().Name);
        break;
    }
  }
}
