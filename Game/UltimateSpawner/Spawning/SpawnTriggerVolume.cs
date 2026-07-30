// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnTriggerVolume
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnTriggerVolume : SpawnerGroup
{
  private HashSet<Collider> colliding3D = new HashSet<Collider>();
  private HashSet<Collider2D> colliding2D = new HashSet<Collider2D>();
  [TagCollection]
  public string[] triggerTags = new string[1]{ "Player" };

  public override bool IsAvailable
  {
    get
    {
      bool isAvailable = base.IsAvailable;
      if (isAvailable && this.colliding3D.Count == 0 && this.colliding2D.Count == 0)
        isAvailable = false;
      return isAvailable;
    }
  }

  public override int AvailableSpawnableItemCapacity
  {
    get
    {
      int spawnableItemCapacity = base.AvailableSpawnableItemCapacity;
      if (spawnableItemCapacity > 0 && this.colliding3D.Count == 0 && this.colliding2D.Count == 0)
        spawnableItemCapacity = 0;
      return spawnableItemCapacity;
    }
  }

  public void OnTriggerEnter(Collider other)
  {
    if (other.isTrigger || !UltimateSpawner.IsTagged(other.gameObject, this.triggerTags) || this.colliding3D.Contains(other))
      return;
    this.colliding3D.Add(other);
  }

  public void OnTriggerExit(Collider other)
  {
    if (other.isTrigger || !this.colliding3D.Contains(other))
      return;
    this.colliding3D.Remove(other);
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (other.isTrigger || !UltimateSpawner.IsTagged(other.gameObject, this.triggerTags) || this.colliding2D.Contains(other))
      return;
    this.colliding2D.Add(other);
  }

  public void OnTriggerExit2D(Collider2D other)
  {
    if (other.isTrigger || !this.colliding2D.Contains(other))
      return;
    this.colliding2D.Remove(other);
  }
}
