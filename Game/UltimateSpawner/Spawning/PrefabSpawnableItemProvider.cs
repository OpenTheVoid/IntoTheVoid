// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.PrefabSpawnableItemProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public class PrefabSpawnableItemProvider : SpawnableItemProvider
{
  [SerializeField]
  public GameObject prefab;

  public override bool IsAssigned => (UnityEngine.Object) this.prefab != (UnityEngine.Object) null;

  public override string ItemName
  {
    get => (UnityEngine.Object) this.prefab == (UnityEngine.Object) null ? "None" : this.prefab.name;
  }

  public override string ItemTag
  {
    get => (UnityEngine.Object) this.prefab == (UnityEngine.Object) null ? base.ItemTag : this.prefab.tag;
  }

  public override UnityEngine.Object CreateSpawnableInstance(
    SpawnLocation spawnLocation,
    SpawnRotationApplyMode applyRotation)
  {
    return (UnityEngine.Object) this.prefab == (UnityEngine.Object) null ? (UnityEngine.Object) null : UltimateSpawner.UltimateSpawnerInstantiate((UnityEngine.Object) this.prefab, spawnLocation.SpawnPosition, spawnLocation.GetSpawnRotation(applyRotation));
  }

  public override void DestroySpawnableInstance(UnityEngine.Object spawnableInstance)
  {
    UltimateSpawner.UltimateSpawnerDestroy(spawnableInstance);
  }
}
