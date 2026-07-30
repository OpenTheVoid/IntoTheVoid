// Decompiled with JetBrains decompiler
// Type: CreateSlotMachineRewardEntityComponen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class CreateSlotMachineRewardEntityComponen : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<CreateSlotMachineRewardEntityComponen>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.m_Entity?.OriginalCreator ?? (BeUnit) this.m_Entity;
    if (beUnit == null)
      return false;
    List<(int, int)> machineSlotDropItems = Singleton<ItemDropManager>.instance.GetMachineSlotDropItems(beUnit.UID);
    if (machineSlotDropItems == null || machineSlotDropItems.Count <= 0)
      return false;
    Vector3 position = beUnit.beObject.transform.position;
    Vector3 pos = position.WithY(position.y + 1f);
    foreach ((int, int) tuple in machineSlotDropItems)
      Singleton<EntityManager>.GetInstance().CreateEntityAsync(GameEventInteractionDropAward.CityDropEntityID, pos, Quaternion.identity, beUnit.beObject, (object) new Tuple<int, int>(tuple.Item1, tuple.Item2));
    GlobalEvent.DispatchEvent("SlotMachineEntityDrop");
    return true;
  }

  public override bool OnExit() => true;
}
