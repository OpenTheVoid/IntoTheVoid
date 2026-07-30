// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public class SpawnableItem
{
  private SpawnedPool spawnedPool;
  [HideInInspector]
  [SerializeField]
  private int spawnableID = -1;
  public SpawnableItemProvider provider;
  [Tooltip("How likley the item is to spawn (Higher values are more likley)")]
  public float spawnChance = 0.5f;
  public int spawnWeight = 1;

  public int SpawnableID => this.spawnableID;

  public bool IsSpawnable(int totalPoints)
  {
    return !((UnityEngine.Object) this.provider == (UnityEngine.Object) null) && this.provider.IsAssigned && (double) this.spawnChance != 0.0 && this.provider._points <= totalPoints;
  }

  public SpawnedPool SpawnedItemPool
  {
    get
    {
      if (this.spawnedPool == null)
        this.spawnedPool = new SpawnedPool(this);
      return this.spawnedPool;
    }
  }

  public SpawnableItem(int id) => this.spawnableID = id;

  public bool HasID(int id) => this.spawnableID == id;

  public bool HasName(string name)
  {
    return !((UnityEngine.Object) this.provider == (UnityEngine.Object) null) && this.provider.IsAssigned && string.Compare(this.provider.ItemName, name) == 0;
  }

  public bool HasTag(string tag)
  {
    return !((UnityEngine.Object) this.provider == (UnityEngine.Object) null) && this.provider.IsAssigned && string.Compare(this.provider.ItemTag, tag) == 0;
  }

  public override string ToString()
  {
    return $"SpawnableItem({((UnityEngine.Object) this.provider == (UnityEngine.Object) null || !this.provider.IsAssigned ? (object) "null" : (object) this.provider.ItemName)}, {this.spawnChance}%)";
  }
}
