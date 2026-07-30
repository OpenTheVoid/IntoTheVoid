// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Util.SpawnerUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Util;

public static class SpawnerUtility
{
  public static Quaternion GetRotationFromTransform(
    Transform transform,
    SpawnRotationApplyMode applyRotation)
  {
    switch (applyRotation)
    {
      case SpawnRotationApplyMode.FullRotation:
        return transform.rotation;
      case SpawnRotationApplyMode.YRotation:
        return Quaternion.Euler(0.0f, transform.eulerAngles.y, 0.0f);
      case SpawnRotationApplyMode.ZRotation:
        return Quaternion.Euler(0.0f, 0.0f, transform.eulerAngles.z);
      default:
        return Quaternion.identity;
    }
  }

  public static Quaternion GetRotationForSpawnable(
    Transform spawnerTransform,
    SpawnRotationApplyMode spawnerRotation,
    SpawnRotationApplyMode randomRotation)
  {
    if (spawnerRotation == SpawnRotationApplyMode.NoRotation && randomRotation == SpawnRotationApplyMode.NoRotation)
      return Quaternion.identity;
    if (spawnerRotation == SpawnRotationApplyMode.FullRotation)
      return spawnerTransform.rotation;
    if (randomRotation == SpawnRotationApplyMode.FullRotation)
      return SpawnRandomizer.GetRandomRotation();
    Quaternion identity = Quaternion.identity;
    if (spawnerRotation == SpawnRotationApplyMode.YRotation)
      identity *= Quaternion.Euler(0.0f, spawnerTransform.eulerAngles.y, 0.0f);
    if (spawnerRotation == SpawnRotationApplyMode.ZRotation)
      identity *= Quaternion.Euler(0.0f, 0.0f, spawnerTransform.eulerAngles.z);
    if (spawnerRotation == SpawnRotationApplyMode.FaceToCharacter)
      return SpawnerUtility.GetRotWithCharacter(spawnerTransform.transform.position);
    if (randomRotation == SpawnRotationApplyMode.YRotation)
      identity *= Quaternion.Euler(0.0f, SpawnRandomizer.GetRandomRotationAxis(), 0.0f);
    if (randomRotation == SpawnRotationApplyMode.ZRotation)
      identity *= Quaternion.Euler(0.0f, 0.0f, SpawnRandomizer.GetRandomRotationAxis());
    return identity;
  }

  public static Quaternion GetRotWithCharacter(Vector3 oriPos)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return !(bool) (Object) characterObj ? Quaternion.identity : Quaternion.LookRotation(characterObj.CachedTransform.position.WithY(oriPos.y) - oriPos);
  }
}
