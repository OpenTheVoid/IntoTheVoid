// Decompiled with JetBrains decompiler
// Type: PlayerSpawnProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "PlayerProvider", menuName = "HuanMu/RORSpawnProviders/PlayerProvider")]
public class PlayerSpawnProvider : SpawnableItemProvider
{
  public GameObject spawnablePrefab;

  public override bool IsAssigned => (Object) this.spawnablePrefab != (Object) null;

  public override string ItemName => this.spawnablePrefab.name;

  public override Object CreateSpawnableInstance(
    SpawnLocation spawnLocation,
    SpawnRotationApplyMode applyRotation)
  {
    GameObject spawnableInstance = Object.Instantiate<GameObject>(this.spawnablePrefab, spawnLocation.SpawnPosition, spawnLocation.SpawnRotation);
    Singleton<CameraManager>.instance.CameraController.Character = spawnableInstance;
    return (Object) spawnableInstance;
  }

  public override void DestroySpawnableInstance(Object spawnableInstance)
  {
    Object.Destroy(spawnableInstance);
  }
}
