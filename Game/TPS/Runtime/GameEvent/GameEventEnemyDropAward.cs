// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyDropAward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Google.Protobuf.Collections;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.Spawner;
using TPSData;
using UniRx.Async;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyDropAward : IGameEvent
{
  private EnemyUnit _enemyUnit;
  public static readonly int DropEntityID = 22230057;
  private Dictionary<int, int> dropDict;

  public override string GameEventTag => nameof (GameEventEnemyDropAward);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._enemyUnit = baseUnit as EnemyUnit;
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
  }

  private void EventListenImplement()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || this._enemyUnit == null)
      return;
    if (this._enemyUnit.EnemySht == null)
      LogManager.LogError($"EmySht ==null id={this._enemyUnit.UID}");
    else if (this._enemyUnit.EnemyLevelSht == null)
      LogManager.LogError($"enemyLevelSht ==null id={this._enemyUnit.UID}");
    else
      this.DropAsync();
  }

  private async void DropAsync()
  {
    EnemyObject beObject = this._enemyUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      beObject = (EnemyObject) null;
    else if ((UnityEngine.Object) beObject.gameObject == (UnityEngine.Object) null)
    {
      beObject = (EnemyObject) null;
    }
    else
    {
      Vector3 pos = beObject.GetPointPos(TPSData.PointType.chest);
      pos = pos.AstarPosFixed(this._enemyUnit.HasFlag(AIFlag.CanFly));
      int num1 = this.CommonDrop(this._enemyUnit.EnemyLevelID, pos) ? 1 : 0;
      DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
      int num2 = this.DropConsumable(this._enemyUnit.EnemyLevelID, lastDamageInfo != null && lastDamageInfo.HasFlag(DamageFlag.Seckill), pos) ? 1 : 0;
      if ((num1 | num2) != 0)
      {
        int num3 = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
      }
      this.DropSpecialItem(beObject, pos);
      beObject = (EnemyObject) null;
    }
  }

  private void DropSpecialItem(EnemyObject enemyObject, Vector3 pos)
  {
    if ((UnityEngine.Object) enemyObject == (UnityEngine.Object) null || (UnityEngine.Object) enemyObject.gameObject == (UnityEngine.Object) null)
      return;
    if (enemyObject.beUnit.GetComp<StalkerComp>(out StalkerComp _))
    {
      this.DropStalkerItem(pos);
    }
    else
    {
      this.DropItemsByNet(pos);
      this.DropLevelFixedItems(this._enemyUnit.EnemyLevelID, pos);
    }
  }

  private bool DropConsumable(int levelID, bool isSecKill, Vector3 pos)
  {
    EnemyLevelSht emySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(levelID);
    if (this.dropDict == null)
      this.dropDict = new Dictionary<int, int>();
    this.dropDict?.Clear();
    int num = isSecKill ? 1 : 0;
    ref Dictionary<int, int> local = ref this.dropDict;
    if (!emySht.GetEmyDropConsumables(num != 0, ref local))
      return false;
    foreach (KeyValuePair<int, int> keyValuePair in this.dropDict)
    {
      if (keyValuePair.Key > 0 && keyValuePair.Value > 0)
      {
        for (int index = 0; index < keyValuePair.Value; ++index)
          Singleton<EntityManager>.GetInstance().CreateEntityAsync(keyValuePair.Key, pos, Quaternion.identity, (BeObject) this._enemyUnit.beObject);
      }
    }
    return this.dropDict.Count > 0;
  }

  private bool CommonDrop(int levelID, Vector3 pos)
  {
    int emyCommonDrop = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(levelID).GetEmyCommonDrop();
    bool flag = false;
    for (int index = 0; index < emyCommonDrop; ++index)
    {
      Singleton<EntityManager>.GetInstance().CreateEntityAsync(22230206, pos, Quaternion.identity, (BeObject) this._enemyUnit.beObject);
      flag = true;
    }
    return flag;
  }

  private void DropItems(int enemyLevelID, Vector3 pos)
  {
    if (Singleton<LevelManager>.instance.IsMemoryEnter())
      return;
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(enemyLevelID);
    int addCount = 0;
    float x = Mathf.Clamp(this._enemyUnit.GetAttrValue(AttributeType.BonusRate, AttributeStateType.Final, false), 0.0f, 10f);
    if ((double) x > 0.0)
    {
      int num1 = (int) math.trunc(x);
      double num2 = (double) x - (double) num1;
      addCount += num1;
      double randomDouble = GameFramework.Utility.Random.GetRandomDouble();
      if (num2 > randomDouble)
        ++addCount;
    }
    if (this.dropDict == null)
      this.dropDict = new Dictionary<int, int>();
    this.dropDict.Clear();
    enemyLevelSht.GetEmyDropItems(ref this.dropDict, addCount);
    if (this.dropDict.Count > 0)
    {
      foreach (KeyValuePair<int, int> keyValuePair in this.dropDict)
      {
        if (keyValuePair.Key > 0 && keyValuePair.Value > 0)
        {
          ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(keyValuePair.Key);
          if (itemSht == null)
            LogManager.LogError($"@策划 Dont Find ItemSht ID={keyValuePair.Key}");
          else if (itemSht.IsDropEntity())
            Singleton<EntityManager>.GetInstance().CreateEntityAsync(GameEventEnemyDropAward.DropEntityID, pos, Quaternion.identity, userdata: (object) new Tuple<int, int>(itemSht.ID, keyValuePair.Value));
        }
      }
    }
    this.dropDict.Clear();
    enemyLevelSht.GetEmyLevelDropItems(ref this.dropDict);
    if (this.dropDict.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.dropDict)
    {
      if (keyValuePair.Key > 0 && keyValuePair.Value > 0)
      {
        if (Singleton<ExcelDataLoader>.instance.Get<EntitySht>(keyValuePair.Key) == null)
          LogManager.LogError($"@策划 Dont Find EntitySht ID={keyValuePair.Key}");
        else
          Singleton<EntityManager>.GetInstance().CreateEntityAsync(keyValuePair.Key, pos, Quaternion.identity, (BeObject) this._enemyUnit.beObject);
      }
    }
  }

  private void DropLevelFixedItems(int enemyLevelID, Vector3 pos)
  {
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(enemyLevelID);
    if (this.dropDict == null)
      this.dropDict = new Dictionary<int, int>();
    this.dropDict.Clear();
    ref Dictionary<int, int> local = ref this.dropDict;
    enemyLevelSht.GetEmyLevelDropItems(ref local);
    if (this.dropDict.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in this.dropDict)
    {
      if (keyValuePair.Key > 0 && keyValuePair.Value > 0)
      {
        for (int index = 0; index < keyValuePair.Value; ++index)
        {
          if (Singleton<ExcelDataLoader>.instance.Get<EntitySht>(keyValuePair.Key) == null)
          {
            LogManager.LogError($"@策划 Dont Find EntitySht ID={keyValuePair.Key}");
            break;
          }
          Singleton<EntityManager>.GetInstance().CreateEntityAsync(keyValuePair.Key, pos, Quaternion.identity, (BeObject) this._enemyUnit.beObject);
        }
      }
    }
  }

  private void DropItemsByNet(Vector3 pos)
  {
    if (Singleton<LevelManager>.instance.IsMemoryEnter() || this._enemyUnit?.EnemyLevelSht == null || this._enemyUnit.SpawnerObjCounter == null)
      return;
    SingleEnemyDrop emyDropItem = Singleton<LevelManager>.instance.GetEmyDropItem(this._enemyUnit.SpawnerObjCounter as SpawnerBase, (int) this._enemyUnit.EnemyLevelSht.EnmType);
    if (emyDropItem == null)
      return;
    RepeatedField<Protos.ItemInfo> drops = emyDropItem.Drops;
    if (LinqExtensions.IsNullOrEmpty<Protos.ItemInfo>((IList<Protos.ItemInfo>) drops))
      return;
    for (int index = 0; index < drops.Count; ++index)
    {
      int itemId = drops[index].ItemID;
      int itemCount = drops[index].ItemCount;
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemId);
      if (itemSht == null)
        LogManager.LogError($"@策划 Dont Find ItemSht ID={itemId}");
      else if (itemSht.IsDropEntity())
        Singleton<EntityManager>.GetInstance().CreateEntityAsync(GameEventEnemyDropAward.DropEntityID, pos, Quaternion.identity, userdata: (object) new Tuple<int, int>(itemSht.ID, itemCount));
    }
  }

  private void DropStalkerItem(Vector3 pos)
  {
    StalkerComp result;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !this._enemyUnit.GetComp<StalkerComp>(out result) || result == null)
      return;
    SingleEnemyDrop drop = result.drop;
    if (drop == null)
    {
      LogManager.LogError($" Dont Find StalkerDrop ID={this._enemyUnit.EnemyLevelID}");
    }
    else
    {
      RepeatedField<Protos.ItemInfo> drops = drop.Drops;
      if (LinqExtensions.IsNullOrEmpty<Protos.ItemInfo>((IList<Protos.ItemInfo>) drops))
        return;
      for (int index = 0; index < drops.Count; ++index)
      {
        int itemId = drops[index].ItemID;
        int itemCount = drops[index].ItemCount;
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemId);
        if (itemSht == null)
          LogManager.LogError($"@策划 Dont Find ItemSht ID={itemId}");
        else if (itemSht.IsDropEntity())
          Singleton<EntityManager>.GetInstance().CreateEntityAsync(GameEventEnemyDropAward.DropEntityID, pos, Quaternion.identity, userdata: (object) new Tuple<int, int>(itemSht.ID, itemCount));
      }
    }
  }
}
