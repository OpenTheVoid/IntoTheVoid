// Decompiled with JetBrains decompiler
// Type: ModifyEntityValByEntityFlagComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;

#nullable disable
public class ModifyEntityValByEntityFlagComponent : BuffComponentBase
{
  public SharedPFloat operationNum;
  public SharedPInt valIndex;
  public Operation operatein = Operation.Add;
  public EntityFlag entityFlag;
  private bool isEnter;
  private int uid;

  public override void OnAwake(int uid)
  {
    this.operationNum?.SafeSetReferenceID(uid);
    this.valIndex?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyEntityValByEntityFlagComponent entityFlagComponent = ReferencePool.Acquire<ModifyEntityValByEntityFlagComponent>();
    entityFlagComponent.operationNum = this.operationNum?.Copy();
    entityFlagComponent.valIndex = this.valIndex?.Copy();
    entityFlagComponent.operatein = this.operatein;
    entityFlagComponent.entityFlag = this.entityFlag;
    return (IComponent) entityFlagComponent;
  }

  public override void Clear()
  {
    SharedPFloat operationNum = this.operationNum;
    if (operationNum != null)
      ((IReference) operationNum).Release();
    SharedPInt valIndex = this.valIndex;
    if (valIndex == null)
      return;
    ((IReference) valIndex).Release();
  }

  public override bool OnEnter()
  {
    if (this.valIndex == null || this.operationNum == null)
      return false;
    bool isEnter = this.isEnter;
    if (!isEnter)
    {
      this.isEnter = true;
      this.uid = EntityExtension.GenerateSerialId();
      Opsive.Shared.Events.EventHandler.RegisterEvent<EntityObject>("OnEntityShow", new Action<EntityObject>(this.CreateNewEntityEvent));
    }
    foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) Singleton<EntityManager>.GetInstance().GetAllUnit())
    {
      if (entityUnit?.EntitySht != null && (entityUnit.isDestroyed || entityUnit.IsDead ? 1 : (!(bool) (UnityEngine.Object) entityUnit.beObject ? 1 : 0)) == 0 && ((IEnumerable<EntityFlag>) entityUnit.EntitySht.EntityFlag).Contains<EntityFlag>(this.entityFlag))
      {
        if (!GameEventManager.HasGameEvents((BaseUnit) entityUnit, "GameEventAddModifyEntityVal"))
          GameEventManager.AddGameEvent((BaseUnit) entityUnit, (IGameEvent) new GameEventModifyEntityVal());
        else if (isEnter)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, SharedPInt>((object) entityUnit, "GameEventRmvModifyEntityVal", this.uid, this.valIndex);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Operation, int, int, float>((object) entityUnit, "GameEventAddModifyEntityVal", this.operatein, this.uid, this.valIndex.Value, this.operationNum.Value);
      }
    }
    return true;
  }

  private void CreateNewEntityEvent(EntityObject entityObject)
  {
    if ((UnityEngine.Object) entityObject == (UnityEngine.Object) null)
      return;
    EntityUnit beUnit = entityObject.beUnit;
    if (beUnit.isDestroyed || beUnit.IsDead || !((IEnumerable<EntityFlag>) beUnit.EntitySht.EntityFlag).Contains<EntityFlag>(this.entityFlag))
      return;
    if (!GameEventManager.HasGameEvents((BaseUnit) beUnit, "GameEventAddModifyEntityVal"))
      GameEventManager.AddGameEvent((BaseUnit) beUnit, (IGameEvent) new GameEventModifyEntityVal());
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Operation, int, int, float>((object) beUnit, "GameEventAddModifyEntityVal", this.operatein, this.uid, this.valIndex.Value, this.operationNum.Value);
  }

  public override bool OnExit()
  {
    if (this.isEnter)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityObject>("OnEntityShow", new Action<EntityObject>(this.CreateNewEntityEvent));
      foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) Singleton<EntityManager>.GetInstance().GetAllUnit())
      {
        if (entityUnit?.EntitySht != null && (entityUnit.isDestroyed || entityUnit.IsDead ? 1 : (!(bool) (UnityEngine.Object) entityUnit.beObject ? 1 : 0)) == 0 && ((IEnumerable<EntityFlag>) entityUnit.EntitySht.EntityFlag).Contains<EntityFlag>(this.entityFlag))
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) entityUnit, "GameEventRmvModifyEntityVal", this.uid, this.valIndex.Value);
      }
    }
    this.isEnter = false;
    this.uid = 0;
    return true;
  }
}
