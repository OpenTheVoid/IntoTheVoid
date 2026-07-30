// Decompiled with JetBrains decompiler
// Type: CommonEntityCountLimit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class CommonEntityCountLimit : CommonComponentBase
{
  public SharedPInt entityID;
  public SharedPInt maxCount;
  private int _entityID;
  private int _maxCount;
  private GameEventCreateEntityLimit gameEvent;
  private BeUnit _owner;

  public override void OnAwake(int uid)
  {
    this.entityID?.SafeSetReferenceID(uid);
    this.maxCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonEntityCountLimit entityCountLimit = ReferencePool.Acquire<CommonEntityCountLimit>();
    entityCountLimit.entityID = this.entityID?.Copy();
    entityCountLimit.maxCount = this.maxCount?.Copy();
    return (IComponent) entityCountLimit;
  }

  public override void Clear()
  {
    SharedPInt entityId = this.entityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    SharedPInt maxCount = this.maxCount;
    if (maxCount == null)
      return;
    ((IReference) maxCount).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt entityId = this.entityID;
    this._entityID = entityId != null ? entityId.Value : 0;
    SharedPInt maxCount = this.maxCount;
    this._maxCount = maxCount != null ? maxCount.Value : 0;
    this._owner = this.Caster;
    switch (this.Type)
    {
      case ComponentType.Entity:
        this._owner = this.Caster;
        break;
      case ComponentType.SKill:
        this._owner = this.Caster;
        break;
      case ComponentType.Buff:
        this._owner = this.Target;
        break;
    }
    HashSet<IGameEvent> orAddGameEvents = Singleton<GameEventManager>.GetInstance().GetOrAddGameEvents((BaseUnit) this._owner);
    if (orAddGameEvents == null)
      return false;
    bool flag = false;
    foreach (IGameEvent igameEvent in orAddGameEvents.Where<IGameEvent>((Func<IGameEvent, bool>) (eEvent => eEvent.GameEventTag == "GameEventCreateEntityLimit")).Where<IGameEvent>((Func<IGameEvent, bool>) (eEvent => ((GameEventCreateEntityLimit) eEvent).GetEntityID() == this._entityID)))
      flag = true;
    if (!flag)
    {
      this.gameEvent = new GameEventCreateEntityLimit(this._entityID, this._maxCount);
      GameEventManager.AddGameEvent((BaseUnit) this._owner, (IGameEvent) this.gameEvent);
    }
    return true;
  }

  public override bool OnExit()
  {
    GameEventManager.RemoveGameEvent((BaseUnit) this._owner, (IGameEvent) this.gameEvent);
    return true;
  }
}
