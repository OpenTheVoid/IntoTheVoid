// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.EventSpawnController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UltimateSpawner;

[Serializable]
public class EventSpawnController : SpawnController
{
  private int spawnRequests;
  public EventSpawnController.SpawnEvent spawnEvent = EventSpawnController.SpawnEvent.Start;
  public int spawnAmount = 1;
  public float spawnDelay;
  [HideInInspector]
  [Tooltip("Called when the controller has been triggered to spawn a new item")]
  public UnityEvent OnSpawnerTrigger;

  public override void Awake()
  {
    base.Awake();
    if (this.spawnEvent != EventSpawnController.SpawnEvent.Awake)
      return;
    this.TriggerItemSpawn();
  }

  public override void Start()
  {
    base.Start();
    if (this.spawnEvent != EventSpawnController.SpawnEvent.Start)
      return;
    this.TriggerItemSpawn();
  }

  public virtual void OnEnable()
  {
    if (this.spawnEvent != EventSpawnController.SpawnEvent.OnEnable)
      return;
    this.TriggerItemSpawn();
  }

  public virtual void OnDisable()
  {
    if (this.spawnEvent != EventSpawnController.SpawnEvent.OnDisable)
      return;
    this.TriggerItemSpawn();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this.spawnEvent != EventSpawnController.SpawnEvent.OnDestroy)
      return;
    this.TriggerItemSpawn();
  }

  public void TriggerItemSpawn()
  {
    if (this.spawnAmount <= 0)
      return;
    this.spawnRequests += this.spawnAmount;
    this.OnSpawnerTrigger.Invoke();
  }

  public override IEnumerator SpawnRoutine()
  {
    EventSpawnController eventSpawnController = this;
    while (eventSpawnController.IsSpawning)
    {
      if (eventSpawnController.spawnRequests > 0)
      {
        if ((double) eventSpawnController.spawnDelay > 0.0)
          yield return (object) WaitForSecondsNonAlloc.WaitFor(eventSpawnController.spawnDelay);
        for (int i = 0; i < eventSpawnController.spawnRequests; ++i)
          yield return (object) eventSpawnController.StartCoroutine(eventSpawnController.ItemSpawnRoutine());
        eventSpawnController.spawnRequests = 0;
      }
      else if (eventSpawnController.TotalSpawnedItemCount > 0)
        eventSpawnController.StopSpawning();
      yield return (object) null;
    }
  }

  public enum SpawnEvent
  {
    Awake,
    Start,
    OnEnable,
    OnDisable,
    OnDestroy,
  }
}
