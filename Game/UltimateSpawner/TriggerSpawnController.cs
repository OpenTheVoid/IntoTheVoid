// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.TriggerSpawnController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UltimateSpawner;

[Serializable]
public class TriggerSpawnController : SpawnController
{
  private HashSet<Collider> colliding3D = new HashSet<Collider>();
  private HashSet<Collider2D> colliding2D = new HashSet<Collider2D>();
  private int spawnRequests;
  private int spawnCount;
  [Tooltip("Is the controller limited to triggering one spawn request or more")]
  public bool triggerOnce;
  [Tooltip("Determines when the item spawn request is triggered")]
  public TriggerSpawnController.TriggerSpawnMode triggerMode;
  [TagCollection]
  public string[] triggerTags = new string[1]{ "Player" };
  [HideInInspector]
  [Tooltip("Called when the controller has been triggered to spawn a new item")]
  public UnityEvent OnSpawnerTrigger;

  public override IEnumerator SpawnRoutine()
  {
    TriggerSpawnController triggerSpawnController = this;
    while (triggerSpawnController.IsSpawning)
    {
      if (triggerSpawnController.spawnRequests > 0)
      {
        yield return (object) triggerSpawnController.StartCoroutine(triggerSpawnController.ItemSpawnRoutine());
        --triggerSpawnController.spawnRequests;
      }
      yield return (object) null;
    }
  }

  public void TriggerSpawn()
  {
    if (this.triggerOnce && this.spawnCount > 0)
      return;
    ++this.spawnRequests;
    ++this.spawnCount;
    this.OnSpawnerTrigger.Invoke();
  }

  public void OnTriggerEnter(Collider other)
  {
    if (other.isTrigger || !UltimateSpawner.IsTagged(other.gameObject, this.triggerTags) || this.colliding3D.Contains(other))
      return;
    this.colliding3D.Add(other);
    if (this.triggerMode != TriggerSpawnController.TriggerSpawnMode.OnEnter)
      return;
    this.TriggerSpawn();
  }

  public void OnTriggerExit(Collider other)
  {
    if (other.isTrigger || !this.colliding3D.Contains(other))
      return;
    this.colliding3D.Remove(other);
    if (this.triggerMode != TriggerSpawnController.TriggerSpawnMode.OnExit)
      return;
    this.TriggerSpawn();
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (other.isTrigger || !UltimateSpawner.IsTagged(other.gameObject, this.triggerTags) || this.colliding2D.Contains(other))
      return;
    this.colliding2D.Add(other);
    if (this.triggerMode != TriggerSpawnController.TriggerSpawnMode.OnEnter)
      return;
    this.TriggerSpawn();
  }

  public void OnTriggerExit2D(Collider2D other)
  {
    if (other.isTrigger || !this.colliding2D.Contains(other))
      return;
    this.colliding2D.Remove(other);
    if (this.triggerMode != TriggerSpawnController.TriggerSpawnMode.OnExit)
      return;
    this.TriggerSpawn();
  }

  public enum TriggerSpawnMode
  {
    OnEnter,
    OnExit,
  }
}
