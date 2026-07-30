// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.SpawnController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UltimateSpawner.Spawning;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UltimateSpawner;

public abstract class SpawnController : MonoBehaviour
{
  private SpawnController.SpawnControllerRoutine controllerRoutine;
  private List<SpawnedItem> spawnedItems = new List<SpawnedItem>();
  private IEnumerator active;
  private bool isTryingToSpawn;
  private bool isSpawning;
  private int totalItemsSpawned;
  private int totalItemsDestroyed;
  [Tooltip("The spawner responsible for handling spawn requests")]
  public Spawner spawner;
  [Tooltip("Should the controller automatically begin spawning when the scene is loaded")]
  public bool playOnStart = true;
  [Tooltip("The maximum number of concurrent items that can exist in the scene at any time. [No spawn limit = -1]")]
  public int maximumSpawnCount = 12;
  public int totalPoints;
  [HideInInspector]
  public SpawnController.UnityTransformEvent OnItemSpawned;
  [HideInInspector]
  public SpawnController.UnityTransformEvent OnItemDespawned;
  [HideInInspector]
  public UnityEvent OnStart;
  [HideInInspector]
  public UnityEvent OnPaused;
  [HideInInspector]
  public UnityEvent OnResumed;
  [HideInInspector]
  public UnityEvent OnEnd;

  private SpawnController.SpawnControllerRoutine ControllerRoutine
  {
    get
    {
      if ((UnityEngine.Object) this.controllerRoutine == (UnityEngine.Object) null)
        this.controllerRoutine = this.CreateControllerRoutineObjectIfRequired();
      return this.controllerRoutine;
    }
  }

  public bool IsSpawning => this.isSpawning;

  public bool IsTryingToSpawn => this.isTryingToSpawn;

  public bool IsPaused
  {
    get => this.ControllerRoutine.IsPaused;
    set
    {
      this.ControllerRoutine.IsPaused = value;
      if (value)
        this.OnPaused.Invoke();
      else
        this.OnResumed.Invoke();
    }
  }

  public int SpawnedItemCount => this.spawnedItems.Count;

  public int TotalSpawnedItemCount => this.totalItemsSpawned;

  public int TotalDestroyedItemCount => this.totalItemsDestroyed;

  public abstract IEnumerator SpawnRoutine();

  public IEnumerator ItemSpawnRoutine(
    Spawner targetSpawner = null,
    SpawnableItemRef targetItemRef = null,
    ICollection<SpawnedItem> spawnCollection = null)
  {
    this.isTryingToSpawn = true;
    if ((UnityEngine.Object) targetSpawner == (UnityEngine.Object) null)
      targetSpawner = this.spawner;
    while (this.isSpawning)
    {
      if (this.maximumSpawnCount != -1)
      {
        while (this.spawnedItems.Count >= this.maximumSpawnCount)
          yield return (object) null;
      }
      if (targetSpawner.IsAvailable)
      {
        int num = 0;
        Transform transform = targetSpawner.Spawn(this.totalPoints, targetItemRef);
        this.spawnedItems.Add(new SpawnedItem()
        {
          spawnedTransform = transform,
          spawnedOwner = this.spawner
        });
        spawnCollection?.Add(this.spawnedItems[this.spawnedItems.Count - 1]);
        ++this.totalItemsSpawned;
        this.totalPoints -= num;
        this.OnControllerSpawnedItem(transform);
        this.isTryingToSpawn = false;
        this.OnItemSpawned.Invoke(transform);
        break;
      }
      yield return (object) null;
    }
    this.isTryingToSpawn = false;
  }

  public virtual void ResetState()
  {
    this.totalItemsSpawned = 0;
    this.totalItemsDestroyed = 0;
  }

  public virtual void StartSpawning()
  {
    if (this.isSpawning)
      return;
    this.isSpawning = true;
    this.active = this.SpawnRoutine();
    this.ControllerRoutine.StartCoroutine(this.active);
    this.OnStart.Invoke();
  }

  public virtual void StopSpawning()
  {
    if (!this.isSpawning)
      return;
    if (this.active != null)
      this.ControllerRoutine.StopCoroutine(this.active);
    this.ResetState();
    this.active = (IEnumerator) null;
    this.isSpawning = false;
    this.isTryingToSpawn = false;
    this.OnEnd.Invoke();
  }

  public virtual void Awake()
  {
    if ((UnityEngine.Object) this.spawner == (UnityEngine.Object) null)
    {
      this.enabled = false;
      throw new MissingReferenceException($"Spawn controller '{this.GetType().Name}' requires a 'Spawner' to be assigned");
    }
    SpawnableItems.OnSpawnedItemDestroyed += new Action<Transform>(this.OnSpawnedItemDestroyed);
  }

  public virtual void Start()
  {
    if (!this.playOnStart)
      return;
    this.StartSpawning();
  }

  public virtual void OnDestroy()
  {
    SpawnableItems.OnSpawnedItemDestroyed -= new Action<Transform>(this.OnSpawnedItemDestroyed);
  }

  public bool HasSpawnableItem(SpawnableItemRef itemRef)
  {
    if ((UnityEngine.Object) this.spawner == (UnityEngine.Object) null)
      return false;
    SpawnableItems spawnableItems = this.spawner.SpawnableItems;
    return !((UnityEngine.Object) spawnableItems == (UnityEngine.Object) null) && spawnableItems.FindSpawnableItem(itemRef) != null;
  }

  protected virtual void OnControllerSpawnedItem(Transform item)
  {
  }

  protected virtual void OnControllerDestroyedItem(Transform item)
  {
  }

  private void OnSpawnedItemDestroyed(Transform destroyedItem)
  {
    for (int index = 0; index < this.spawnedItems.Count; ++index)
    {
      if ((UnityEngine.Object) this.spawnedItems[index].spawnedTransform == (UnityEngine.Object) destroyedItem)
      {
        ++this.totalItemsDestroyed;
        this.OnControllerDestroyedItem(destroyedItem);
        this.OnItemDespawned.Invoke(destroyedItem);
        this.spawnedItems.RemoveAt(index);
        break;
      }
    }
  }

  private SpawnController.SpawnControllerRoutine CreateControllerRoutineObjectIfRequired()
  {
    GameObject gameObject = new GameObject("ControllerRoutine");
    gameObject.transform.SetParent(this.transform);
    return gameObject.AddComponent<SpawnController.SpawnControllerRoutine>();
  }

  [Serializable]
  public class UnityTransformEvent : UnityEvent<Transform>
  {
  }

  [Serializable]
  public class SpawnControllerRoutine : MonoBehaviour
  {
    public bool IsPaused
    {
      get => !this.gameObject.activeSelf;
      set => this.gameObject.SetActive(!value);
    }
  }
}
