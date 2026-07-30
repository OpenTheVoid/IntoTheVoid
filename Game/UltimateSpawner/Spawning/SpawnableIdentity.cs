// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableIdentity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnableIdentity : MonoBehaviour, ISpawnEventReceiver
{
  private SpawnableItems spawnPool;
  private SpawnableItem spawnMaster;
  private bool destroyFlag;

  public SpawnableItems SpawnPool => this.spawnPool;

  public SpawnableItem SpawnMaster => this.spawnMaster;

  public SpawnableItemProvider SpawnProvider => this.spawnMaster.provider;

  public int SpawnItemID => this.spawnMaster.SpawnableID;

  public bool IsDestroyed => this.destroyFlag;

  public void OnSpawned(SpawnLocation location)
  {
    NavMeshAgent component = this.GetComponent<NavMeshAgent>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.Warp(location.SpawnPosition);
  }

  public void OnDestroy()
  {
    this.spawnMaster.SpawnedItemPool.RemoveSpawnedItem(this);
    SpawnableItems.InformSpawnableDestroyed(this.transform);
    this.destroyFlag = true;
  }

  public static SpawnableIdentity AddObjectIdentity(
    GameObject go,
    SpawnableItems owner,
    SpawnableItem item)
  {
    SpawnableIdentity spawnableIdentity1 = !((UnityEngine.Object) go == (UnityEngine.Object) null) ? go.GetComponent<SpawnableIdentity>() : throw new ArgumentNullException(nameof (go));
    if ((UnityEngine.Object) spawnableIdentity1 != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) spawnableIdentity1.spawnPool == (UnityEngine.Object) null)
        spawnableIdentity1.spawnPool = owner;
      return spawnableIdentity1;
    }
    SpawnableIdentity spawnableIdentity2 = go.AddComponent<SpawnableIdentity>();
    spawnableIdentity2.spawnPool = owner;
    spawnableIdentity2.spawnMaster = item;
    return spawnableIdentity2;
  }
}
