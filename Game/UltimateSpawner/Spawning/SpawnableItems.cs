// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableItems
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[CreateAssetMenu(fileName = "SpawnableItems", menuName = "Ultimate Spawner/Spawnable Items")]
[Serializable]
public class SpawnableItems : ScriptableObject
{
  private List<SpawnableItem> cachedMaskedItems = new List<SpawnableItem>();
  public SpawnableItem[] items = new SpawnableItem[0];

  public static event Action<Transform> OnSpawnedItemDestroyed;

  public List<SpawnableItem> FindMaskedSpawmableItems(SpawnableMask mask, int points)
  {
    this.cachedMaskedItems.Clear();
    foreach (SpawnableItem spawnableItem in this.items)
    {
      if (mask == null)
      {
        if (spawnableItem.IsSpawnable(points))
          this.cachedMaskedItems.Add(spawnableItem);
      }
      else if (!mask.IsMasked(spawnableItem.SpawnableID) && spawnableItem.IsSpawnable(points))
        this.cachedMaskedItems.Add(spawnableItem);
    }
    return this.cachedMaskedItems;
  }

  public SpawnableItem FindSpawnableItem(SpawnableItemRef itemRef, SpawnableMask mask = null, int points = 99999)
  {
    if (itemRef == null)
      throw new ArgumentNullException(nameof (itemRef));
    List<SpawnableItem> maskedSpawmableItems = this.FindMaskedSpawmableItems(mask, points);
    if (maskedSpawmableItems.Count == 0)
      return (SpawnableItem) null;
    foreach (SpawnableItem spawnableItem in maskedSpawmableItems)
    {
      if (!((UnityEngine.Object) spawnableItem.provider == (UnityEngine.Object) null) && spawnableItem.provider.IsAssigned && (itemRef.IsNamed && spawnableItem.provider.ItemName == itemRef.Name || itemRef.IsTagged && string.Compare(spawnableItem.provider.ItemTag, itemRef.Tag) == 0 || itemRef.IsID && spawnableItem.SpawnableID == itemRef.ID))
        return spawnableItem;
    }
    return (SpawnableItem) null;
  }

  public SpawnableItem SelectSpawnableItem(int points, SpawnableMask mask = null)
  {
    List<SpawnableItem> maskedSpawmableItems = this.FindMaskedSpawmableItems(mask, points);
    if (maskedSpawmableItems.Count == 0)
      return (SpawnableItem) null;
    float maxInclusive = 0.0f;
    foreach (SpawnableItem spawnableItem in maskedSpawmableItems)
      maxInclusive += spawnableItem.spawnChance;
    float num1 = UnityEngine.Random.Range(0.0f, maxInclusive);
    float num2 = 0.0f;
    foreach (SpawnableItem spawnableItem in maskedSpawmableItems)
    {
      num2 += spawnableItem.spawnChance;
      if ((double) num1 < (double) num2)
        return spawnableItem;
    }
    return maskedSpawmableItems[0];
  }

  public Transform CreateSpawnableItem(
    int totalPoints,
    SpawnableItemRef itemRef = null,
    SpawnableMask mask = null,
    SpawnLocation spawnLocation = default (SpawnLocation),
    SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation)
  {
    SpawnableItem spawnableItem = (SpawnableItem) null;
    if (itemRef != null)
    {
      spawnableItem = this.FindSpawnableItem(itemRef, mask, totalPoints);
      if (spawnableItem == null)
        Debug.LogWarning((object) "Failed to spawn target spawnable - falling back to random spawning");
    }
    if (spawnableItem == null)
      spawnableItem = this.SelectSpawnableItem(totalPoints, mask);
    this.TryExecuteSpawnedEvents(spawnableItem);
    return this.CreateSpawnableInstance(spawnableItem, spawnLocation, applyRotation);
  }

  private void TryExecuteSpawnedEvents(SpawnableItem item)
  {
    if (item == null || (UnityEngine.Object) item.provider == (UnityEngine.Object) null)
      return;
    if (item.provider is EnemySpawnProvider)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("EnemySpawn", item.provider._points);
    }
    else
    {
      if (!(item.provider is ItemSpawnProvider))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ItemSpawn", item.provider._points);
    }
  }

  public static void InformSpawnableDestroyed(Transform destroyedTransform)
  {
    if (SpawnableItems.OnSpawnedItemDestroyed == null)
      return;
    SpawnableItems.OnSpawnedItemDestroyed(destroyedTransform);
  }

  private Transform CreateSpawnableInstance(
    SpawnableItem item,
    SpawnLocation spawnLocation = default (SpawnLocation),
    SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation)
  {
    if (item == null || (UnityEngine.Object) item.provider == (UnityEngine.Object) null)
      return (Transform) null;
    GameObject spawnableInstance = item.provider.CreateSpawnableInstance(spawnLocation, applyRotation) as GameObject;
    SpawnableIdentity identity = SpawnableIdentity.AddObjectIdentity(spawnableInstance, this, item);
    item.SpawnedItemPool.AddSpawnedItem(identity);
    return spawnableInstance.transform;
  }
}
