// Decompiled with JetBrains decompiler
// Type: EntityDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class EntityDamageComponent : InteractionComponentBase
{
  [SerializeField]
  private EntityDamageComponent.EntityDamageData data;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.data.triggerPath))
    {
      LogManager.LogError("@策划 EntityDamageComponent：triggerPath为空");
    }
    else
    {
      GameEventManager.AddGameEvent<GameEventDamage>((BaseUnit) beUnit);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityDamageComponent.EntityDamageData>((object) beUnit, "GameEventDamage", this.data);
    }
  }

  public override void UnInit(BeUnit beUnit)
  {
    GameEventManager.RemoveGameEvent<GameEventDamage>((BaseUnit) beUnit);
  }

  [Serializable]
  public struct EntityDamageData
  {
    public List<string> triggerPath;
    public float damage;
    public bool teleport;
  }
}
