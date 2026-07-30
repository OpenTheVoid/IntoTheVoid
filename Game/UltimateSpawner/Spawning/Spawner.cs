// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.Spawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UltimateSpawner.Despawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[DisallowMultipleComponent]
public abstract class Spawner : MonoBehaviour, IEnumerable<Spawner>, IEnumerable
{
  public Color CubeColor = new Color(0.0f, 1f, 0.0f, 1f);
  internal const string errorNoItems = "Spawner ({0}): Failed to create spawnable item - No items assigned";
  internal const string errorNoItemsDefined = "Spawner ({0}): Failed to created spawnable item - No spawnabled items defined. Are all items masked?";
  private Spawner parent;
  private List<Despawner> despawners = new List<Despawner>();
  [HideInInspector]
  [Tooltip("A spawnable items asset which contains all spawnables that could be spawned by this spawner")]
  public SpawnableItems spawnItems;
  [HideInInspector]
  [Tooltip("A spawnable mask is used to specify which items in the spawn items can be spawned at this spawner. Using this mask it is possible to create spawners that only spawn a single item even if there are multiple items in the collection")]
  public SpawnableMask spawnMask;

  public virtual Spawner Parent
  {
    get
    {
      if (!Application.isPlaying)
        this.UpdateParent();
      return this.parent;
    }
  }

  public virtual SpawnableItems SpawnableItems
  {
    get => (UnityEngine.Object) this.Parent != (UnityEngine.Object) null ? this.Parent.SpawnableItems : this.spawnItems;
  }

  public virtual SpawnableMask SpawnableMask
  {
    get
    {
      SpawnableMask spawnableMask = this.spawnMask ?? new SpawnableMask();
      if ((UnityEngine.Object) this.Parent != (UnityEngine.Object) null)
        spawnableMask = spawnableMask.Combine(this.Parent.SpawnableMask);
      return spawnableMask;
    }
  }

  public IList<Despawner> Despawners
  {
    get
    {
      this.despawners.Clear();
      this.GetComponents<Despawner>(this.despawners);
      return (IList<Despawner>) this.despawners;
    }
  }

  [Spawner.SpawnerInfo("Available")]
  public abstract bool IsAvailable { get; }

  [Spawner.SpawnerInfo("Max Capacity")]
  public abstract int SpawnableItemCapacity { get; }

  public abstract int AvailableSpawnableItemCapacity { get; }

  public virtual void Awake() => this.UpdateParent();

  public Transform CreateSpawnableItem(
    int toalPointsLeft,
    SpawnableItemRef itemRef = null,
    SpawnLocation spawnLocation = default (SpawnLocation),
    SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation)
  {
    SpawnableItems spawnableItems = this.SpawnableItems;
    if ((UnityEngine.Object) spawnableItems == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) $"Spawner ({this.name}): Failed to create spawnable item - No items assigned");
      return (Transform) null;
    }
    Transform spawnableItem = UltimateSpawner.Spawn(spawnableItems, toalPointsLeft, itemRef, this.SpawnableMask, spawnLocation, applyRotation);
    if (!((UnityEngine.Object) spawnableItem == (UnityEngine.Object) null))
      return spawnableItem;
    Debug.LogWarning((object) $"Spawner ({this.name}): Failed to created spawnable item - No spawnabled items defined. Are all items masked?");
    return (Transform) null;
  }

  public void ApplyDespawners(Transform applyTo)
  {
    foreach (Despawner despawner in (IEnumerable<Despawner>) this.Despawners)
    {
      if (despawner.ApplyDespawnerToSpawnedItems)
        (applyTo.gameObject.AddComponent(despawner.GetType()) as Despawner).CloneFrom(despawner);
    }
  }

  public abstract Transform Spawn(int totalPoints, SpawnableItemRef itemRef = null);

  public abstract bool Spawn(Transform toSpawn, ref Vector3 vec);

  public virtual bool SpawnBySpawner(Transform toSpawn, Spawner spawner) => true;

  public abstract SpawnLocation GetLocation();

  public abstract IEnumerator<Spawner> GetEnumerator();

  public void UpdateParent()
  {
    if ((UnityEngine.Object) this.transform.parent != (UnityEngine.Object) null)
      this.parent = this.transform.parent.GetComponent<Spawner>();
    else
      this.parent = (Spawner) null;
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public Spawner FindSpawnerWithName(string name)
  {
    if (this.name == name)
      return this;
    Stack<Spawner> spawnerStack = new Stack<Spawner>();
    spawnerStack.Push(this);
    while (spawnerStack.Count > 0)
    {
      Spawner spawnerWithName = spawnerStack.Pop();
      if (spawnerWithName.name == name)
        return spawnerWithName;
      foreach (Spawner spawner in spawnerWithName)
        spawnerStack.Push(spawner);
    }
    return (Spawner) null;
  }

  public Spawner FindSpawnerWithTag(string tag)
  {
    if (this.CompareTag(tag))
      return this;
    Stack<Spawner> spawnerStack = new Stack<Spawner>();
    spawnerStack.Push(this);
    while (spawnerStack.Count > 0)
    {
      Spawner spawnerWithTag = spawnerStack.Pop();
      if (spawnerWithTag.CompareTag(tag))
        return spawnerWithTag;
      foreach (Spawner spawner in spawnerWithTag)
        spawnerStack.Push(spawner);
    }
    return (Spawner) null;
  }

  public Spawner FindSpawnerWithID(int id)
  {
    if (id == 0)
      return this;
    Stack<Spawner> spawnerStack = new Stack<Spawner>();
    spawnerStack.Push(this);
    int num = 0;
    while (spawnerStack.Count > 0)
    {
      Spawner spawnerWithId = spawnerStack.Pop();
      if (num == id)
        return spawnerWithId;
      foreach (Spawner spawner in spawnerWithId)
        spawnerStack.Push(spawner);
      ++num;
    }
    return (Spawner) null;
  }

  [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
  public sealed class SpawnerInfoAttribute : Attribute
  {
    public string displayName;

    public SpawnerInfoAttribute(string displayName = null) => this.displayName = displayName;
  }
}
