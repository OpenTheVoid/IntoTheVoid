// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventCreateEntityLimit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventCreateEntityLimit : IGameEvent
{
  private int _entityID;
  private int _entityMaxCount;
  private List<EntityUnit> _entityList;

  public override string GameEventTag => nameof (GameEventCreateEntityLimit);

  public GameEventCreateEntityLimit(int entityID, int entityMaxCount)
  {
    this._entityID = entityID;
    this._entityMaxCount = entityMaxCount;
    this._entityList = new List<EntityUnit>();
  }

  public int GetEntityID() => this._entityID;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    base.Init(baseUnit);
    this.CheckCurrentEntity();
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this.target, "OnEntityCreate", new Action<EntityUnit>(this.OnEntityCreate));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) this.target, "OnEntityDestroy", new Action<EntityUnit>(this.OnEntityDestroy));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) this.target, "OnEntityCreate", new Action<EntityUnit>(this.OnEntityCreate));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) this.target, "OnEntityDestroy", new Action<EntityUnit>(this.OnEntityDestroy));
  }

  private void CheckCurrentEntity()
  {
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    List<EntityUnit> entityUnitList = new List<EntityUnit>();
    foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) allUnit)
    {
      if (entityUnit.ExcelID == this._entityID && !entityUnit.Invalid())
        entityUnitList.Add(entityUnit);
    }
    if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) entityUnitList))
      return;
    for (int index = 1; index <= entityUnitList.Count; ++index)
    {
      if (index <= this._entityMaxCount)
        this._entityList.Add(entityUnitList[index - 1]);
      else
        entityUnitList[index - 1].SetDestroyed();
    }
  }

  private void OnEntityCreate(EntityUnit entityUnit)
  {
    if (this._entityID != entityUnit.ExcelID || this._entityMaxCount == 0)
      return;
    List<EntityUnit> all = this._entityList.FindAll((Predicate<EntityUnit>) (x => !x.Invalid() && !x.needDestroy));
    if (all.Count >= this._entityMaxCount && all.Count > 0)
      all[0].SetDestroyed();
    this._entityList.Add(entityUnit);
  }

  private void OnEntityDestroy(EntityUnit entityUnit)
  {
    if (this._entityID != entityUnit.ExcelID)
      return;
    this._entityList.Remove(entityUnit);
  }
}
