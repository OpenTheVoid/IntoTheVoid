// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.UltimateSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UltimateSpawner.Despawning;
using UltimateSpawner.Spawning;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UltimateSpawner;

public class UltimateSpawner
{
  public static Func<UnityEngine.Object, Vector3, Quaternion, UnityEngine.Object> OnUltimateSpawnerInstantiate;
  public static Action<UnityEngine.Object> OnUltimateSpawnerDestroy;
  public const bool in2DModeDefault = false;

  public static UnityEngine.Object UltimateSpawnerInstantiate(
    UnityEngine.Object prefab,
    Vector3 pos,
    Quaternion rot)
  {
    if (UltimateSpawner.OnUltimateSpawnerInstantiate != null)
    {
      try
      {
        UnityEngine.Object @object = UltimateSpawner.OnUltimateSpawnerInstantiate(prefab, pos, rot);
        if (@object != (UnityEngine.Object) null)
          return @object;
        Debug.LogWarning((object) "User callback 'OnUltimateSpawnerInstantiate': returned an invalid value (null). Falling back to default instantiate method to avoid error");
      }
      catch (Exception ex)
      {
        Debug.LogWarningFormat("Exception thrown by user callback 'OnUltimateSpawnerInstantiate': {0}. Falling back to defualt instantiate method to avoid error", new object[1]
        {
          (object) ex
        });
      }
    }
    return UnityEngine.Object.Instantiate(prefab, pos, rot);
  }

  public static void UltimateSpawnerDestroy(UnityEngine.Object target)
  {
    if (UltimateSpawner.OnUltimateSpawnerDestroy != null)
    {
      try
      {
        UltimateSpawner.OnUltimateSpawnerDestroy(target);
        return;
      }
      catch (Exception ex)
      {
        Debug.LogWarningFormat("Exception thrown by user callback 'OnUltimateSpawnerDestroy': {0}. Falling back to defualt destroy method to avoid error", new object[1]
        {
          (object) ex
        });
      }
    }
    UnityEngine.Object.Destroy(target);
  }

  public static Transform Spawn(
    SpawnableItems spawnableItemsPool,
    int totalPoints,
    SpawnableItemRef spawnableItemRef = null,
    SpawnableMask spawnItemMask = null,
    SpawnLocation spawnLocation = default (SpawnLocation),
    SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation)
  {
    Transform spawnableItem = spawnableItemsPool.CreateSpawnableItem(totalPoints, spawnableItemRef, spawnItemMask, spawnLocation, applyRotation);
    if ((UnityEngine.Object) spawnableItem != (UnityEngine.Object) null)
    {
      spawnLocation.Owner.ApplyDespawners(spawnableItem);
      foreach (ISpawnEventReceiver componentsInChild in spawnableItem.GetComponentsInChildren<ISpawnEventReceiver>())
      {
        try
        {
          componentsInChild.OnSpawned(spawnLocation);
        }
        catch (Exception ex)
        {
          Debug.LogException(ex);
        }
      }
    }
    return spawnableItem;
  }

  public static void Despawn(UnityEngine.Object spawnableItem)
  {
    switch (spawnableItem)
    {
      case GameObject _:
        SpawnableIdentity component = (spawnableItem as GameObject).GetComponent<SpawnableIdentity>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        {
          UltimateSpawner.Despawn(component);
          break;
        }
        UltimateSpawner.UltimateSpawnerDestroy(spawnableItem);
        break;
      case Component _:
        if (spawnableItem is SpawnableIdentity)
        {
          UltimateSpawner.Despawn(spawnableItem as SpawnableIdentity);
          break;
        }
        UltimateSpawner.Despawn((UnityEngine.Object) (spawnableItem as Component).gameObject);
        break;
    }
  }

  public static void Despawn(SpawnableIdentity spawnItemIdentity)
  {
    if ((UnityEngine.Object) spawnItemIdentity == (UnityEngine.Object) null)
      throw new ArgumentNullException(nameof (spawnItemIdentity));
    foreach (IDespawnEventReceiver componentsInChild in spawnItemIdentity.GetComponentsInChildren<IDespawnEventReceiver>())
    {
      try
      {
        componentsInChild.OnDespawned();
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
    spawnItemIdentity.SpawnProvider.DestroySpawnableInstance((UnityEngine.Object) spawnItemIdentity.gameObject);
  }

  public static Despawning.DespawnAfterTime DespawnAfterTime(
    GameObject despawnObject,
    float timeInSeconds)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null)
      return (Despawning.DespawnAfterTime) null;
    Despawning.DespawnAfterTime despawnAfterTime = despawnObject.AddComponent<Despawning.DespawnAfterTime>();
    despawnAfterTime.despawnAfterTime = timeInSeconds;
    return despawnAfterTime;
  }

  public static Despawning.DespawnAfterAmount DespawnAfterAmount(
    GameObject despawnObject,
    int maxAliveCount)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null)
      return (Despawning.DespawnAfterAmount) null;
    Despawning.DespawnAfterAmount despawnAfterAmount = despawnObject.AddComponent<Despawning.DespawnAfterAmount>();
    despawnAfterAmount.maxAllowedCount = maxAliveCount;
    return despawnAfterAmount;
  }

  public static Despawning.DespawnOnCollision DespawnOnCollision(
    GameObject despawnObject,
    DespawnTarget despawnTarget = DespawnTarget.ThisObject,
    bool is2DDespawner = false,
    LayerMask collisionLayer = default (LayerMask),
    params string[] collisionTags)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null)
      return (Despawning.DespawnOnCollision) null;
    Despawning.DespawnOnCollision despawnOnCollision = despawnObject.AddComponent<Despawning.DespawnOnCollision>();
    despawnOnCollision.despawnTarget = despawnTarget;
    despawnOnCollision.is2DDespawner = is2DDespawner;
    despawnOnCollision.collisionLayer = collisionLayer;
    despawnOnCollision.collisionTags = collisionTags;
    return despawnOnCollision;
  }

  public static Despawning.DespawnOnTrigger DespawnOnTrigger(
    GameObject despawnObject,
    DespawnTarget despawnTarget = DespawnTarget.ThisObject,
    bool is2DDespawner = false,
    LayerMask triggerLayer = default (LayerMask),
    params string[] triggerTags)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null)
      return (Despawning.DespawnOnTrigger) null;
    Despawning.DespawnOnTrigger despawnOnTrigger = despawnObject.AddComponent<Despawning.DespawnOnTrigger>();
    despawnOnTrigger.despawnTarget = despawnTarget;
    despawnOnTrigger.is2DSpawner = is2DDespawner;
    despawnOnTrigger.triggerLayer = triggerLayer;
    despawnOnTrigger.triggerTags = triggerTags;
    return despawnOnTrigger;
  }

  public static Despawning.DespawnOnEvent DespawnOnEvent(
    GameObject despawnObject,
    UnityEvent despawnEvent)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null || despawnEvent == null)
      return (Despawning.DespawnOnEvent) null;
    Despawning.DespawnOnEvent despawnOnEvent = despawnObject.AddComponent<Despawning.DespawnOnEvent>();
    despawnEvent.AddListener(new UnityAction(despawnOnEvent.DespawnItem));
    return despawnOnEvent;
  }

  public static Despawning.DespawnDistance DespawnDistance(
    GameObject despawnObject,
    DespawnDistanceMode distanceMode,
    float distance,
    string despawnerTargetTag = null)
  {
    if ((UnityEngine.Object) despawnObject == (UnityEngine.Object) null)
      return (Despawning.DespawnDistance) null;
    Despawning.DespawnDistance despawnDistance = despawnObject.AddComponent<Despawning.DespawnDistance>();
    despawnDistance.despawnMode = distanceMode;
    despawnDistance.distance = distance;
    despawnDistance.despawnTargetTag = despawnerTargetTag;
    return despawnDistance;
  }

  public static void Log(string format, params object[] args)
  {
  }

  public static bool IsEditorIn2DMode() => false;

  public static bool IsTagged(GameObject go, params string[] tags)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null)
      throw new ArgumentNullException(nameof (go));
    if ((tags == null || tags.Length == 0) && go.CompareTag("Untagged"))
      return true;
    foreach (string tag in tags)
    {
      if (go.CompareTag(tag))
        return true;
    }
    return false;
  }
}
