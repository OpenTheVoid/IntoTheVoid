// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class EntityEventManager
{
  private static EntityEventManager s_Instance;
  private readonly ReferencePool<EntityNoArgsHandler> m_NoArgsHandlerPool = new ReferencePool<EntityNoArgsHandler>();
  private readonly ReferencePool<EntityUniversalEventHandler> m_UniversalEventHandlerPool = new ReferencePool<EntityUniversalEventHandler>();
  private readonly ReferencePool<EntityEvaluatedEventHandler> m_EvaluatedEventHandlerPool = new ReferencePool<EntityEvaluatedEventHandler>();
  private readonly ReferencePool<EntityRoomEventHandler> m_RoomEventHandlerPool = new ReferencePool<EntityRoomEventHandler>();
  private readonly ReferencePool<EntityRuneEventHandler> m_RuneEventHandlerPool = new ReferencePool<EntityRuneEventHandler>();
  private readonly ReferencePool<EntityDamageEventHandler> m_DamageHandlerPool = new ReferencePool<EntityDamageEventHandler>();
  private readonly ReferencePool<EntityAttrEventHandler> m_AttrHandlerPool = new ReferencePool<EntityAttrEventHandler>();
  private readonly ReferencePool<EntityInteractionEventHandler> m_InteractionHandlerPool = new ReferencePool<EntityInteractionEventHandler>();
  private readonly ReferencePool<EntityCreatorEventHandler> m_CreatorHandlerPool = new ReferencePool<EntityCreatorEventHandler>();
  private readonly ReferencePool<EntityUIEventHandler> m_UIHandlerPool = new ReferencePool<EntityUIEventHandler>();
  private readonly ReferencePool<EntityMoveEventHandler> m_MoveHandlerPool = new ReferencePool<EntityMoveEventHandler>();
  private readonly ReferencePool<EntityCreatorAttrEventHandler> m_CreatorAttrHandlerPool = new ReferencePool<EntityCreatorAttrEventHandler>();

  public static EntityEventManager Instance
  {
    get
    {
      return EntityEventManager.s_Instance ?? (EntityEventManager.s_Instance = new EntityEventManager());
    }
  }

  public EntityNoArgsHandler AcquireNoArgsHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityNoArgsHandler entityNoArgsHandler = this.m_NoArgsHandlerPool.Acquire();
    entityNoArgsHandler.Setup(entity, eventType);
    return entityNoArgsHandler;
  }

  public EntityUniversalEventHandler AcquireUniversalEventHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityUniversalEventHandler universalEventHandler = this.m_UniversalEventHandlerPool.Acquire();
    universalEventHandler.Setup(entity, eventType);
    return universalEventHandler;
  }

  public EntityEvaluatedEventHandler AcquireEvaluatedEventHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityEvaluatedEventHandler evaluatedEventHandler = this.m_EvaluatedEventHandlerPool.Acquire();
    evaluatedEventHandler.Setup(entity, eventType);
    return evaluatedEventHandler;
  }

  public EntityRoomEventHandler AcquireRoomEventHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityRoomEventHandler roomEventHandler = this.m_RoomEventHandlerPool.Acquire();
    roomEventHandler.Setup(entity, eventType);
    return roomEventHandler;
  }

  public EntityRuneEventHandler AcquireRuneEventHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityRuneEventHandler runeEventHandler = this.m_RuneEventHandlerPool.Acquire();
    runeEventHandler.Setup(entity, eventType);
    return runeEventHandler;
  }

  public EntityDamageEventHandler AcquireDamageHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityDamageEventHandler damageEventHandler = this.m_DamageHandlerPool.Acquire();
    damageEventHandler.Setup(entity, eventType);
    return damageEventHandler;
  }

  public EntityAttrEventHandler AcquireAttrHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityAttrEventHandler attrEventHandler = this.m_AttrHandlerPool.Acquire();
    attrEventHandler.Setup(entity, eventType);
    return attrEventHandler;
  }

  public EntityCreatorAttrEventHandler AcquireCreatorAttrHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityCreatorAttrEventHandler attrEventHandler = this.m_CreatorAttrHandlerPool.Acquire();
    attrEventHandler.Setup(entity, eventType);
    return attrEventHandler;
  }

  public EntityInteractionEventHandler AcquireInteractionHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityInteractionEventHandler interactionEventHandler = this.m_InteractionHandlerPool.Acquire();
    interactionEventHandler.Setup(entity, eventType);
    return interactionEventHandler;
  }

  public EntityCreatorEventHandler AcquireCreatorHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityCreatorEventHandler creatorEventHandler = this.m_CreatorHandlerPool.Acquire();
    creatorEventHandler.Setup(entity, eventType);
    return creatorEventHandler;
  }

  public EntityUIEventHandler AcquireUIHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityUIEventHandler entityUiEventHandler = this.m_UIHandlerPool.Acquire();
    entityUiEventHandler.Setup(entity, eventType);
    return entityUiEventHandler;
  }

  public EntityMoveEventHandler AcquireMoveHandler(
    EntityUnit entity,
    EntitySubTriggerEventType eventType)
  {
    EntityMoveEventHandler moveEventHandler = this.m_MoveHandlerPool.Acquire();
    moveEventHandler.Setup(entity, eventType);
    return moveEventHandler;
  }

  public void ReleaseNoArgsHandler(EntityNoArgsHandler handler)
  {
    this.m_NoArgsHandlerPool.Release(handler);
  }

  public void ReleaseUniversalEventHandler(EntityUniversalEventHandler handler)
  {
    this.m_UniversalEventHandlerPool.Release(handler);
  }

  public void ReleaseEvaluatedEventHandler(EntityEvaluatedEventHandler handler)
  {
    this.m_EvaluatedEventHandlerPool.Release(handler);
  }

  public void ReleaseRoomEventHandler(EntityRoomEventHandler handler)
  {
    this.m_RoomEventHandlerPool.Release(handler);
  }

  public void ReleaseRuneEventHandler(EntityRuneEventHandler handler)
  {
    this.m_RuneEventHandlerPool.Release(handler);
  }

  public void ReleaseDamageHandler(EntityDamageEventHandler handler)
  {
    this.m_DamageHandlerPool.Release(handler);
  }

  public void ReleaseAttrHandler(EntityAttrEventHandler handler)
  {
    this.m_AttrHandlerPool.Release(handler);
  }

  public void ReleaseInteractionHandler(EntityInteractionEventHandler handler)
  {
    this.m_InteractionHandlerPool.Release(handler);
  }

  public void ReleaseCreatorHandler(EntityCreatorEventHandler handler)
  {
    this.m_CreatorHandlerPool.Release(handler);
  }

  public void ReleaseUIHandler(EntityUIEventHandler handler)
  {
    this.m_UIHandlerPool.Release(handler);
  }

  public void ReleaseMoveHandler(EntityMoveEventHandler handler)
  {
    this.m_MoveHandlerPool.Release(handler);
  }

  public void ReleaseCreatorAttrHandler(EntityCreatorAttrEventHandler handler)
  {
    this.m_CreatorAttrHandlerPool.Release(handler);
  }

  public void ReleaseHandler(IEntityEventHandler handler)
  {
    switch (handler)
    {
      case EntityNoArgsHandler handler1:
        this.ReleaseNoArgsHandler(handler1);
        break;
      case EntityUniversalEventHandler handler2:
        this.ReleaseUniversalEventHandler(handler2);
        break;
      case EntityEvaluatedEventHandler handler3:
        this.ReleaseEvaluatedEventHandler(handler3);
        break;
      case EntityRoomEventHandler handler4:
        this.ReleaseRoomEventHandler(handler4);
        break;
      case EntityRuneEventHandler handler5:
        this.ReleaseRuneEventHandler(handler5);
        break;
      case EntityDamageEventHandler handler6:
        this.ReleaseDamageHandler(handler6);
        break;
      case EntityAttrEventHandler handler7:
        this.ReleaseAttrHandler(handler7);
        break;
      case EntityInteractionEventHandler handler8:
        this.ReleaseInteractionHandler(handler8);
        break;
      case EntityCreatorEventHandler handler9:
        this.ReleaseCreatorHandler(handler9);
        break;
      case EntityUIEventHandler handler10:
        this.ReleaseUIHandler(handler10);
        break;
      case EntityMoveEventHandler handler11:
        this.ReleaseMoveHandler(handler11);
        break;
      case EntityCreatorAttrEventHandler handler12:
        this.ReleaseCreatorAttrHandler(handler12);
        break;
      default:
        LogManager.LogError($"----> 缺少类型[{handler.GetType()}]释放,需要手动添加");
        break;
    }
  }

  public void Shutdown()
  {
    this.m_NoArgsHandlerPool.Clear();
    EntityEventManager.s_Instance = (EntityEventManager) null;
  }
}
