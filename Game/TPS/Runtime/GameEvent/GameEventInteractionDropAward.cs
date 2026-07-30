// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractionDropAward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Collections;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractionDropAward : IGameEvent
{
  private InteractiveUnit _interactionUnit;
  public static readonly int CityDropEntityID = 22231170;
  private Dictionary<int, int> dropDict;
  private Dictionary<int, int> netDropDict;

  public override string GameEventTag => nameof (GameEventInteractionDropAward);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactionUnit = baseUnit as InteractiveUnit;
    if (this._interactionUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<InteractionDropType, bool, bool>((object) this._interactionUnit, "ShowInteractionDropEntity", new Action<InteractionDropType, bool, bool>(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._interactionUnit, "OnDeath", new Action(this.InteractionDeadEvent));
  }

  public override void UnInit()
  {
    this.dropDict?.Clear();
    this.netDropDict?.Clear();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractionDropType, bool, bool>((object) this._interactionUnit, "ShowInteractionDropEntity", new Action<InteractionDropType, bool, bool>(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._interactionUnit, "OnDeath", new Action(this.InteractionDeadEvent));
  }

  private void InteractionDeadEvent()
  {
    if (this._interactionUnit.InteractionSht.InteractorType != InteractorType.Chestling)
      return;
    ++FightDataManager.hadKillChestlingNum;
  }

  private void EventListenImplement(
    InteractionDropType dropType,
    bool showEntity,
    bool getFromLevelDrop)
  {
    if (dropType == InteractionDropType.Drop2)
      this.CreateEntityDrop();
    else
      this.CreateDrop(showEntity, getFromLevelDrop);
  }

  private void CreateDrop(bool showEntity, bool getFromLevelDrop)
  {
    if (Singleton<LevelManager>.instance.IsMemoryEnter() || this._interactionUnit == null)
      return;
    if (this._interactionUnit.InteractionSht == null)
      LogManager.LogError($"InteractionSht == null id = {this._interactionUnit.UID}");
    else if (this._interactionUnit.InteractionLevelSht == null)
    {
      LogManager.LogError($"InteractionLevelSht == null id = {this._interactionUnit.UID}");
    }
    else
    {
      if (this.netDropDict == null)
        this.netDropDict = new Dictionary<int, int>();
      this.netDropDict.Clear();
      SingleEnemyDrop singleEnemyDrop = getFromLevelDrop ? Singleton<LevelManager>.instance.GetBossDropItem() : Singleton<LevelManager>.instance.GetInteractionDropItem(this._interactionUnit?.InteractionLevelSht?.ID ?? default);
      if (singleEnemyDrop == null)
        return;
      RepeatedField<Protos.ItemInfo> drops = singleEnemyDrop.Drops;
      if (!LinqExtensions.IsNullOrEmpty<Protos.ItemInfo>((IList<Protos.ItemInfo>) drops))
      {
        for (int index = 0; index < drops.Count; ++index)
        {
          int itemId = drops[index].ItemID;
          int num1 = 0;
          this.netDropDict.TryGetValue(itemId, out num1);
          int num2 = num1 + drops[index].ItemCount;
          this.netDropDict[itemId] = num2;
        }
      }
      if (this.netDropDict.Count <= 0)
        return;
      if (!showEntity)
      {
        for (int index = 0; index < drops.Count; ++index)
        {
          int itemId = drops[index].ItemID;
          if (this.GetItemSht(itemId) != null)
          {
            FightDataManager.AddDropAwardItems(itemId, drops[index].ItemCount);
            QuestEvent.OnPickupDrop(itemId);
          }
        }
        GameEntry.Lua.ShowAwardItemTipsByDict(this.netDropDict);
      }
      else
      {
        foreach (Protos.ItemInfo itemInfo in drops)
        {
          int itemId = itemInfo.ItemID;
          int itemCount = itemInfo.ItemCount;
          if (itemId > 0 && itemCount > 0)
          {
            ItemSht itemSht = this.GetItemSht(itemId);
            if (itemSht != null)
            {
              InteractiveObject beObject = this._interactionUnit.beObject;
              Vector3 position = beObject.transform.position;
              Vector3 pos = position.WithY(position.y + 1f);
              itemSht.IsDropEntity();
              Singleton<EntityManager>.GetInstance().CreateEntityAsync(GameEventEnemyDropAward.DropEntityID, pos, Quaternion.identity, (BeObject) beObject, (object) new Tuple<int, int>(itemSht.ID, itemCount));
            }
          }
        }
      }
    }
  }

  private void CreateEntityDrop()
  {
    if (Singleton<LevelManager>.instance.IsMemoryEnter() || this._interactionUnit == null)
      return;
    if (this._interactionUnit.InteractionSht == null)
      LogManager.LogError($"InteractionSht == null id = {this._interactionUnit.UID}");
    else if (this._interactionUnit.InteractionLevelSht == null)
    {
      LogManager.LogError($"InteractionLevelSht == null id = {this._interactionUnit.UID}");
    }
    else
    {
      if (this.dropDict == null)
        this.dropDict = new Dictionary<int, int>();
      this.dropDict.Clear();
      if (!this._interactionUnit.InteractionLevelSht.GetInteractiveDropEntityItems(ref this.dropDict))
        return;
      foreach (KeyValuePair<int, int> keyValuePair in this.dropDict)
      {
        if (keyValuePair.Key > 0 && keyValuePair.Value > 0)
        {
          for (int index = 0; index < keyValuePair.Value; ++index)
          {
            InteractiveObject beObject = this._interactionUnit.beObject;
            Vector3 position = beObject.transform.position;
            Vector3 pos = position.WithY(position.y + 1f);
            Singleton<EntityManager>.GetInstance().CreateEntityAsync(keyValuePair.Key, pos, Quaternion.identity, (BeObject) beObject);
          }
        }
      }
    }
  }

  private ItemSht GetItemSht(int itemID)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID);
    if (itemSht != null)
      return itemSht;
    LogManager.LogError($"@策划 Dont Find ItemSht ID={itemID}");
    return (ItemSht) null;
  }
}
