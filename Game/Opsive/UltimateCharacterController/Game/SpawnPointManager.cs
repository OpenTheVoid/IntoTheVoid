// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Game.SpawnPointManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.Game;

public class SpawnPointManager : MonoBehaviour
{
  private static SpawnPointManager s_Instance;
  private static bool s_Initialized;
  [Tooltip("Checks the first spawn point before checking the other spawn points.")]
  [SerializeField]
  protected bool m_FirstSpawnPreferred;
  private Dictionary<int, List<SpawnPoint>> m_SpawnPointGroupings = new Dictionary<int, List<SpawnPoint>>();
  private Dictionary<int, SpawnPoint> m_FirstSpawnPoint = new Dictionary<int, SpawnPoint>();

  private static SpawnPointManager Instance
  {
    get
    {
      if (!SpawnPointManager.s_Initialized)
      {
        SpawnPointManager.s_Instance = new GameObject("Spawn Point Manager").AddComponent<SpawnPointManager>();
        SpawnPointManager.s_Initialized = true;
      }
      return SpawnPointManager.s_Instance;
    }
  }

  private void OnEnable()
  {
    if (!((Object) SpawnPointManager.s_Instance == (Object) null))
      return;
    SpawnPointManager.s_Instance = this;
    SpawnPointManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  public static void AddSpawnPoint(SpawnPoint spawnPoint)
  {
    SpawnPointManager.Instance.AddSpawnPointInternal(spawnPoint);
  }

  private void AddSpawnPointInternal(SpawnPoint spawnPoint)
  {
    this.AddSpawnPointGrouping(spawnPoint, spawnPoint.Grouping);
  }

  private void AddSpawnPointGrouping(SpawnPoint spawnPoint, int groupingIndex)
  {
    List<SpawnPoint> spawnPointList;
    if (!this.m_SpawnPointGroupings.TryGetValue(groupingIndex, out spawnPointList))
    {
      spawnPointList = new List<SpawnPoint>();
      this.m_SpawnPointGroupings.Add(groupingIndex, spawnPointList);
    }
    spawnPointList.Add(spawnPoint);
    if (this.m_FirstSpawnPoint.ContainsKey(groupingIndex))
      return;
    this.m_FirstSpawnPoint.Add(groupingIndex, spawnPoint);
  }

  public static void UpdateSpawnPointGrouping(SpawnPoint spawnPoint, int newGroupingIndex)
  {
    if (!SpawnPointManager.s_Initialized)
      return;
    SpawnPointManager.Instance.UpdateSpawnPointGroupingInternal(spawnPoint, newGroupingIndex);
  }

  private void UpdateSpawnPointGroupingInternal(SpawnPoint spawnPoint, int newGroupingIndex)
  {
    SpawnPointManager.RemoveSpawnPoint(spawnPoint);
    this.AddSpawnPointGrouping(spawnPoint, newGroupingIndex);
  }

  public static bool GetPlacement(
    GameObject spawningObject,
    int grouping,
    ref Vector3 position,
    ref Quaternion rotation)
  {
    return SpawnPointManager.Instance.GetPlacementInternal(spawningObject, grouping, ref position, ref rotation);
  }

  protected virtual bool GetPlacementInternal(
    GameObject spawningObject,
    int grouping,
    ref Vector3 position,
    ref Quaternion rotation)
  {
    List<SpawnPoint> spawnPoints;
    if (!this.m_SpawnPointGroupings.TryGetValue(grouping, out spawnPoints))
    {
      Debug.LogError((object) ("Error: Unable to find a spawn point with the grouping index " + grouping.ToString()));
      return false;
    }
    SpawnPoint spawnPoint;
    if (this.m_FirstSpawnPreferred && this.m_FirstSpawnPoint.TryGetValue(grouping, out spawnPoint) && spawnPoint.GetPlacement(spawningObject, ref position, ref rotation))
      return true;
    this.ShuffleSpawnPoints(spawnPoints);
    for (int index = 0; index < spawnPoints.Count; ++index)
    {
      if (spawnPoints[index].GetPlacement(spawningObject, ref position, ref rotation))
        return true;
    }
    return false;
  }

  private void ShuffleSpawnPoints(List<SpawnPoint> spawnPoints)
  {
    for (int index1 = spawnPoints.Count - 1; index1 > 1; --index1)
    {
      int index2 = Random.Range(0, index1);
      SpawnPoint spawnPoint = spawnPoints[index1];
      spawnPoints[index1] = spawnPoints[index2];
      spawnPoints[index2] = spawnPoint;
    }
  }

  public static List<SpawnPoint> GetSpawnPoints(int grouping)
  {
    return SpawnPointManager.Instance.GetSpawnPointsInternal(grouping);
  }

  private List<SpawnPoint> GetSpawnPointsInternal(int grouping)
  {
    List<SpawnPoint> spawnPointsInternal;
    if (!this.m_SpawnPointGroupings.TryGetValue(grouping, out spawnPointsInternal))
      Debug.LogError((object) ("Error: Unable to find a spawn point with the grouping index " + grouping.ToString()));
    return spawnPointsInternal;
  }

  public static void RemoveSpawnPoint(SpawnPoint spawnPoint)
  {
    SpawnPointManager.Instance.RemoveSpawnPointInternal(spawnPoint);
  }

  private void RemoveSpawnPointInternal(SpawnPoint spawnPoint)
  {
    List<SpawnPoint> spawnPointList;
    if (!this.m_SpawnPointGroupings.TryGetValue(spawnPoint.Grouping, out spawnPointList))
      return;
    spawnPointList.Remove(spawnPoint);
    if (!this.m_FirstSpawnPoint.TryGetValue(spawnPoint.Grouping, out SpawnPoint _))
      return;
    if (spawnPointList.Count > 0)
      this.m_FirstSpawnPoint[spawnPoint.Grouping] = spawnPointList[0];
    else
      this.m_FirstSpawnPoint.Remove(spawnPoint.Grouping);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void SceneUnloaded(Scene scene)
  {
    SpawnPointManager.s_Initialized = false;
    SpawnPointManager.s_Instance = (SpawnPointManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    SpawnPointManager.s_Initialized = false;
    SpawnPointManager.s_Instance = (SpawnPointManager) null;
  }
}
