// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnLocation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public struct SpawnLocation
{
  [SerializeField]
  [HideInInspector]
  private bool isValid;
  [SerializeField]
  [HideInInspector]
  private Spawner owner;
  [SerializeField]
  [HideInInspector]
  private Vector3 spawnPosition;
  [SerializeField]
  [HideInInspector]
  private Quaternion spawnRotation;
  public static readonly SpawnLocation invalid;

  public bool IsValid => this.isValid;

  public Spawner Owner => this.owner;

  public Vector3 SpawnPosition
  {
    get => this.spawnPosition;
    internal set => this.spawnPosition = value;
  }

  public Quaternion SpawnRotation
  {
    get => this.spawnRotation;
    internal set => this.spawnRotation = value;
  }

  internal SpawnLocation(Spawner owner, Vector3 position, Quaternion rotation)
  {
    this.isValid = true;
    this.owner = owner;
    this.spawnPosition = position;
    this.spawnRotation = rotation;
  }

  public bool Spawn(Transform toSpawn, SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation)
  {
    if (!this.isValid && Application.isPlaying)
      return false;
    toSpawn.position = this.spawnPosition;
    switch (applyRotation)
    {
      case SpawnRotationApplyMode.FullRotation:
        toSpawn.rotation = this.spawnRotation;
        break;
      case SpawnRotationApplyMode.YRotation:
        toSpawn.rotation *= Quaternion.AngleAxis(this.spawnRotation.eulerAngles.y, Vector3.up);
        break;
      case SpawnRotationApplyMode.ZRotation:
        toSpawn.rotation *= Quaternion.AngleAxis(this.spawnRotation.eulerAngles.z, Vector3.forward);
        break;
      case SpawnRotationApplyMode.FaceToCharacter:
        SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
        if (!(bool) (UnityEngine.Object) characterObj)
          return true;
        Vector3 position = toSpawn.transform.position;
        Quaternion quaternion = Quaternion.LookRotation(characterObj.CachedTransform.position.WithY(position.y) - position);
        toSpawn.rotation = quaternion;
        break;
    }
    return true;
  }

  public void Update(Vector3 targetPosition, Quaternion targetRotation)
  {
    this.spawnPosition = targetPosition;
    this.spawnRotation = targetRotation;
  }

  public Quaternion GetSpawnRotation(SpawnRotationApplyMode applyMode)
  {
    switch (applyMode)
    {
      case SpawnRotationApplyMode.FullRotation:
        return this.spawnRotation;
      case SpawnRotationApplyMode.YRotation:
        return Quaternion.AngleAxis(this.spawnRotation.eulerAngles.y, Vector3.up);
      case SpawnRotationApplyMode.ZRotation:
        return Quaternion.AngleAxis(this.spawnRotation.eulerAngles.z, Vector3.forward);
      default:
        return Quaternion.identity;
    }
  }
}
