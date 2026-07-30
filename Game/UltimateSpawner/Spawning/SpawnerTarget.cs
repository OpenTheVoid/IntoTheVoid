// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnerTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnerTarget : MonoBehaviour
{
  private static HashSet<SpawnerTarget> allTargets = new HashSet<SpawnerTarget>();

  public void Awake() => SpawnerTarget.allTargets.Add(this);

  public void OnDestroy() => SpawnerTarget.allTargets.Remove(this);

  public static SpawnerTarget FindRandomSpawnerTarget(string tag = null)
  {
    int count = SpawnerTarget.allTargets.Count;
    if (count == 0)
      return (SpawnerTarget) null;
    int num1 = Random.Range(0, count);
    int num2 = 0;
    foreach (SpawnerTarget allTarget in SpawnerTarget.allTargets)
    {
      if (num2 == num1 && (tag == null || allTarget.CompareTag(tag)))
        return allTarget;
      ++num2;
    }
    return (SpawnerTarget) null;
  }

  public static SpawnerTarget FindNearestSpawnerTarget(Vector3 position, string tag = null)
  {
    float num = float.MaxValue;
    SpawnerTarget nearestSpawnerTarget = (SpawnerTarget) null;
    foreach (SpawnerTarget allTarget in SpawnerTarget.allTargets)
    {
      float sqrMagnitude = (allTarget.transform.position - position).sqrMagnitude;
      if ((double) sqrMagnitude < (double) num && (tag == null || allTarget.CompareTag(tag)))
      {
        num = sqrMagnitude;
        nearestSpawnerTarget = allTarget;
      }
    }
    return nearestSpawnerTarget;
  }

  public static SpawnerTarget FindFarthestSpawnerTarget(Vector3 position, string tag = null)
  {
    float num = float.MinValue;
    SpawnerTarget farthestSpawnerTarget = (SpawnerTarget) null;
    foreach (SpawnerTarget allTarget in SpawnerTarget.allTargets)
    {
      float sqrMagnitude = (allTarget.transform.position - position).sqrMagnitude;
      if ((double) sqrMagnitude > (double) num && (tag == null || allTarget.CompareTag(tag)))
      {
        num = sqrMagnitude;
        farthestSpawnerTarget = allTarget;
      }
    }
    return farthestSpawnerTarget;
  }

  private static void GetEditorSpawnerTargets()
  {
    if (Application.isPlaying)
      return;
    SpawnerTarget.allTargets.Clear();
    foreach (SpawnerTarget spawnerTarget in Object.FindObjectsOfType<SpawnerTarget>())
      SpawnerTarget.allTargets.Add(spawnerTarget);
  }
}
