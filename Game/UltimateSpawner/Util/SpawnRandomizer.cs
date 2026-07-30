// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Util.SpawnRandomizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Spawner;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Util;

public class SpawnRandomizer
{
  public static Vector3 GetRandomPosition(Bounds randomBounds)
  {
    return new Vector3(Random.Range(randomBounds.min.x, randomBounds.max.x), Random.Range(randomBounds.min.y, randomBounds.max.y), Random.Range(randomBounds.min.z, randomBounds.max.z));
  }

  public static Vector3 GetRandomPosWithoutIgnoreBounds(
    SpawnIgnoreBounds spawnerBounds,
    IgnoreBounds igBounds)
  {
    if ((Object) spawnerBounds == (Object) null || (Object) igBounds == (Object) null)
      return Vector3.zero;
    Vector3 zero = Vector3.zero;
    for (int index = 0; index < 10; ++index)
    {
      Vector3 randomPosition = SpawnRandomizer.GetRandomPosition(spawnerBounds.spawnBounds);
      float num1 = spawnerBounds.transform.localPosition.x + randomPosition.x;
      float num2 = spawnerBounds.transform.localPosition.z + randomPosition.z;
      float num3 = igBounds.transform.localPosition.x + igBounds.ignoreBounds.min.x;
      float num4 = igBounds.transform.localPosition.x + igBounds.ignoreBounds.max.x;
      float num5 = igBounds.transform.localPosition.z + igBounds.ignoreBounds.min.z;
      float num6 = igBounds.transform.localPosition.z + igBounds.ignoreBounds.max.z;
      if ((((double) num1 <= (double) num3 ? 0 : ((double) num1 < (double) num4 ? 1 : 0)) & ((double) num2 <= (double) num5 ? (false ? 1 : 0) : ((double) num2 < (double) num6 ? 1 : 0))) == 0)
        return randomPosition;
    }
    Debug.LogWarning((object) "dont find spawner pos");
    return SpawnRandomizer.GetRandomPosition(spawnerBounds.spawnBounds);
  }

  public static Vector3 GetRandomPosWithoutIgnoreBounds(Bounds randomBounds, List<Bounds> bounds)
  {
    Vector3 endVec = Vector3.zero;
    for (int index = 0; index < 10; ++index)
    {
      SpawnRandomizer.GetIgnorePosition(bounds, randomBounds, out endVec);
      if (endVec != Vector3.zero)
        break;
    }
    if (endVec == Vector3.zero)
    {
      Debug.LogError((object) "dont found bounds pos");
      endVec = SpawnRandomizer.GetRandomPosition(randomBounds);
    }
    return endVec;
  }

  private static void GetIgnorePosition(
    List<Bounds> bounds,
    Bounds randomBounds,
    out Vector3 endVec)
  {
    endVec = SpawnRandomizer.GetRandomPosition(randomBounds);
    if (bounds == null || bounds.Count <= 0)
      return;
    foreach (Bounds bound in bounds)
    {
      if (bound.Contains(endVec))
      {
        endVec = Vector3.zero;
        break;
      }
    }
  }

  public static float GetRandomRotationAxis() => Random.Range(0.0f, 360f);

  public static Quaternion GetRandomRotation() => Random.rotation;

  public static Quaternion GetRandomRotation(SpawnRotationApplyMode applyRotation)
  {
    switch (applyRotation)
    {
      case SpawnRotationApplyMode.FullRotation:
        return SpawnRandomizer.GetRandomRotation();
      case SpawnRotationApplyMode.YRotation:
        return Quaternion.Euler(0.0f, SpawnRandomizer.GetRandomRotationAxis(), 0.0f);
      case SpawnRotationApplyMode.ZRotation:
        return Quaternion.Euler(0.0f, 0.0f, SpawnRandomizer.GetRandomRotationAxis());
      default:
        return Quaternion.identity;
    }
  }
}
