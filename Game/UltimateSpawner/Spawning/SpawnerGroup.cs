// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnerGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.Spawner;
using TPSData;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public class SpawnerGroup : Spawner, FindSpawnerInter
{
  private List<Spawner> cachedAvailableSpawners = new List<Spawning.Spawner>();
  private int currentSpawner;
  protected Spawner[] spawners = new Spawner[0];
  public SpawnMode spawnSelectionMode = SpawnMode.WeightPro;
  public string spawnTargetTag;
  [Tooltip("An optional distance value which will cause spawners within this radius of the spawner target to be excluded from the spawn request")]
  [DisplayConditionMethod("IsSelectionModeNearestBased", DisplayType.Hidden, null)]
  public float targetProximityDeadzone;
  [DisplayCondition("spawnSelectionMode", SpawnMode.AtIndex, ConditionType.Equal, DisplayType.Hidden, null)]
  public int spawnSelectionIndex;

  public Spawner[] Spawners => this.spawners;

  public override bool IsAvailable
  {
    get
    {
      if (!Application.isPlaying)
        this.UpdateSpawners();
      foreach (Spawner spawner in this.spawners)
      {
        if (spawner.IsAvailable)
          return true;
      }
      return false;
    }
  }

  public override int SpawnableItemCapacity
  {
    get
    {
      if (!Application.isPlaying)
        this.UpdateSpawners();
      int spawnableItemCapacity = 0;
      foreach (Spawner spawner in this.spawners)
        spawnableItemCapacity += spawner.SpawnableItemCapacity;
      return spawnableItemCapacity;
    }
  }

  [Spawner.SpawnerInfo("Available Capacity")]
  public override int AvailableSpawnableItemCapacity
  {
    get
    {
      if (!Application.isPlaying)
        this.UpdateSpawners();
      int spawnableItemCapacity = 0;
      foreach (Spawner spawner in this.spawners)
        spawnableItemCapacity += spawner.AvailableSpawnableItemCapacity;
      return spawnableItemCapacity;
    }
  }

  protected IEnumerable<Spawner> EndPointSpawners
  {
    get
    {
      Stack<Spawner> state = new Stack<Spawner>((IEnumerable<Spawner>) this.spawners);
      while (state.Count > 0)
      {
        Spawner spawner = state.Pop();
        if (!(spawner is SpawnerGroup))
          yield return spawner;
        foreach (Spawner spawner1 in spawner)
          state.Push(spawner1);
        spawner = (Spawner) null;
      }
    }
  }

  public override void Awake()
  {
    base.Awake();
    this.UpdateSpawners();
  }

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    if (!this.IsAvailable)
    {
      Debug.LogWarning((object) "Failed to spawn - No available spawn location");
      return (Transform) null;
    }
    Spawner selectiveSpawner = this.FindNextSelectiveSpawner(itemRef);
    if (!((UnityEngine.Object) selectiveSpawner == (UnityEngine.Object) null))
      return selectiveSpawner.Spawn(totalPointsLeft, itemRef);
    Debug.LogWarning((object) "Failed to spawn - No available spawn locaition");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    Spawner selectiveSpawner = this.FindNextSelectiveSpawner((SpawnableItemRef) null);
    if ((UnityEngine.Object) selectiveSpawner == (UnityEngine.Object) null)
      return false;
    if (!((UnityEngine.Object) selectiveSpawner == (UnityEngine.Object) null))
      return selectiveSpawner.Spawn(toSpawn, ref vec);
    Debug.LogWarning((object) "Failed to spawn - No available spawn locaition");
    return false;
  }

  public override bool SpawnBySpawner(Transform toSpawn, Spawner spawner)
  {
    if ((UnityEngine.Object) toSpawn == (UnityEngine.Object) null || (UnityEngine.Object) spawner == (UnityEngine.Object) null)
      return false;
    Vector3 zero = Vector3.zero;
    return spawner.Spawn(toSpawn, ref zero);
  }

  public override SpawnLocation GetLocation()
  {
    Spawner selectiveSpawner = this.FindNextSelectiveSpawner((SpawnableItemRef) null);
    return (UnityEngine.Object) selectiveSpawner == (UnityEngine.Object) null ? SpawnLocation.invalid : selectiveSpawner.GetLocation();
  }

  public override IEnumerator<Spawner> GetEnumerator()
  {
    Spawner[] spawnerArray = this.spawners;
    for (int index = 0; index < spawnerArray.Length; ++index)
      yield return spawnerArray[index];
    spawnerArray = (Spawner[]) null;
  }

  public bool HasValidEndPointSpawner()
  {
    Stack<Spawner> spawnerStack = new Stack<Spawner>();
    spawnerStack.Push((Spawner) this);
    while (spawnerStack.Count > 0)
    {
      Spawner spawner1 = spawnerStack.Pop();
      if (!(spawner1 is SpawnerGroup))
        return true;
      foreach (Spawner spawner2 in spawner1)
        spawnerStack.Push(spawner2);
    }
    return false;
  }

  public Spawner FindNextSelectiveSpawner(SpawnableItemRef itemRef = null)
  {
    List<Spawner> availableSpawners = this.FindAvailableSpawners(itemRef);
    if (availableSpawners.Count == 0)
      return (Spawner) null;
    Spawner selectiveSpawner = (Spawner) null;
    switch (this.spawnSelectionMode)
    {
      case SpawnMode.Random:
        int index1 = UnityEngine.Random.Range(0, availableSpawners.Count);
        selectiveSpawner = availableSpawners[index1];
        break;
      case SpawnMode.WeightPro:
        switch (this)
        {
          case SpawnerRootGroup _:
          case SpawnerRoomGroup _:
            List<SpawnWeightBounds> list1 = this.SelectSpawnBounds();
            List<SpawnWeightBounds> spawnerItems1 = RandomPool.GetSpawnerItems<SpawnWeightBounds>(list1);
            if (spawnerItems1 != null)
            {
              if (spawnerItems1.Count > 0 && (bool) (UnityEngine.Object) spawnerItems1[0].spawner)
                selectiveSpawner = spawnerItems1[0].spawner;
              IPool<SpawnWeightBounds>.Release(spawnerItems1);
            }
            IPool<SpawnWeightBounds>.Release(list1);
            break;
        }
        break;
      case SpawnMode.ReverseSequential:
        if (this.currentSpawner < 0)
          this.currentSpawner = availableSpawners.Count - 1;
        selectiveSpawner = availableSpawners[this.currentSpawner];
        --this.currentSpawner;
        break;
      case SpawnMode.AtIndex:
        int index2 = this.spawnSelectionIndex;
        if (index2 < 0 || index2 >= this.spawners.Length)
        {
          index2 = 0;
          Debug.LogWarningFormat("Failed to select spawner via index on spawn group '{0}'. Falling back to first available spawner", new object[1]
          {
            (object) this
          });
        }
        selectiveSpawner = this.spawners[index2];
        break;
      case SpawnMode.NearestTarget:
      case SpawnMode.NearestTargetWithTag:
        SpawnerTarget randomSpawnerTarget1 = SpawnerTarget.FindRandomSpawnerTarget(this.spawnSelectionMode == SpawnMode.NearestTargetWithTag ? this.spawnTargetTag : (string) null);
        if ((UnityEngine.Object) randomSpawnerTarget1 == (UnityEngine.Object) null)
        {
          Debug.LogWarning((object) "Failed to spawn at nearest target - There are no SpawnerTargets in the scene. Random spawning will be used");
          int index3 = UnityEngine.Random.Range(0, availableSpawners.Count);
          selectiveSpawner = availableSpawners[index3];
          break;
        }
        float num1 = float.MaxValue;
        using (List<Spawner>.Enumerator enumerator = availableSpawners.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            Spawner current = enumerator.Current;
            float num2 = Vector3.Distance(randomSpawnerTarget1.transform.position, current.transform.position);
            if (((double) this.targetProximityDeadzone == 0.0 || (double) num2 >= (double) this.targetProximityDeadzone) && (double) num2 < (double) num1)
            {
              selectiveSpawner = current;
              num1 = num2;
            }
          }
          break;
        }
      case SpawnMode.FarthestTarget:
      case SpawnMode.FarthestTargetWithTag:
        SpawnerTarget randomSpawnerTarget2 = SpawnerTarget.FindRandomSpawnerTarget(this.spawnSelectionMode == SpawnMode.NearestTargetWithTag ? this.spawnTargetTag : (string) null);
        if ((UnityEngine.Object) randomSpawnerTarget2 == (UnityEngine.Object) null)
        {
          Debug.LogWarning((object) "Failed to spawn at farthest target - There are no SpawnerTargets in the scene. Random spawning will be used");
          int index4 = UnityEngine.Random.Range(0, availableSpawners.Count);
          selectiveSpawner = availableSpawners[index4];
          break;
        }
        float num3 = 0.0f;
        using (List<Spawner>.Enumerator enumerator = availableSpawners.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            Spawner current = enumerator.Current;
            float num4 = Vector3.Distance(randomSpawnerTarget2.transform.position, current.transform.position);
            if ((double) num4 > (double) num3)
            {
              selectiveSpawner = current;
              num3 = num4;
            }
          }
          break;
        }
      case SpawnMode.WeightWithCharaDistance:
        List<SpawnWeightBounds> list2 = this.SelectSpawnBoundsWithDis();
        if (list2 == null)
          return (Spawner) null;
        List<SpawnWeightBounds> spawnerItems2 = RandomPool.GetSpawnerItems<SpawnWeightBounds>(list2);
        if (spawnerItems2 != null)
        {
          if (spawnerItems2.Count > 0 && (bool) (UnityEngine.Object) spawnerItems2[0].spawner)
            selectiveSpawner = spawnerItems2[0].spawner;
          IPool<SpawnWeightBounds>.Release(spawnerItems2);
        }
        IPool<SpawnWeightBounds>.Release(list2);
        break;
      case SpawnMode.InverseWeightWithCharaDistance:
        List<SpawnWeightBounds> list3 = this.SelectInverseSpawnBoundsWithDis();
        if (list3 == null)
          return (Spawner) null;
        List<SpawnWeightBounds> spawnerItems3 = RandomPool.GetSpawnerItems<SpawnWeightBounds>(list3);
        if (spawnerItems3 != null)
        {
          if (spawnerItems3.Count > 0 && (bool) (UnityEngine.Object) spawnerItems3[0].spawner)
            selectiveSpawner = spawnerItems3[0].spawner;
          IPool<SpawnWeightBounds>.Release(spawnerItems3);
        }
        IPool<SpawnWeightBounds>.Release(list3);
        break;
      default:
        if (this.currentSpawner >= availableSpawners.Count)
          this.currentSpawner = 0;
        selectiveSpawner = availableSpawners[this.currentSpawner];
        ++this.currentSpawner;
        break;
    }
    return selectiveSpawner;
  }

  private List<SpawnWeightBounds> SelectSpawnBoundsWithDis()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return (List<SpawnWeightBounds>) null;
    List<SpawnWeightBounds> spawnWeightBoundsList = this.SelectSpawnBounds();
    if (LinqExtensions.IsNullOrEmpty<SpawnWeightBounds>((IList<SpawnWeightBounds>) spawnWeightBoundsList))
      return (List<SpawnWeightBounds>) null;
    int[] landRogueSpawnRange = GameConfigUtilities.VastLandRogueSpawnRange;
    if (landRogueSpawnRange.Length >= 3)
    {
      float num1 = Mathf.Pow((float) landRogueSpawnRange[0], 2f);
      int num2 = landRogueSpawnRange[1];
      for (int index = spawnWeightBoundsList.Count - 1; index >= 0; --index)
      {
        SpawnWeightBounds spawnWeightBounds = spawnWeightBoundsList[index];
        spawnWeightBounds.ResetPriority();
        Vector3 position1 = characterObj.transform.position;
        Vector3 position2 = spawnWeightBounds.spawner.transform.position;
        Vector3 vector3 = position2 - position1;
        if ((double) Mathf.Abs(position1.y - position2.y) > (double) num2)
        {
          spawnWeightBoundsList.RemoveAt(index);
        }
        else
        {
          if ((double) vector3.sqrMagnitude > (double) num1)
            spawnWeightBoundsList.RemoveAt(index);
          if ((double) Vector3.Angle(vector3.normalized, characterObj.transform.forward) <= (double) landRogueSpawnRange[2])
            spawnWeightBounds.SetDynamicPriority(0);
        }
      }
    }
    return spawnWeightBoundsList;
  }

  private List<SpawnWeightBounds> SelectInverseSpawnBoundsWithDis()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return (List<SpawnWeightBounds>) null;
    List<SpawnWeightBounds> spawnWeightBoundsList = this.SelectSpawnBounds();
    if (LinqExtensions.IsNullOrEmpty<SpawnWeightBounds>((IList<SpawnWeightBounds>) spawnWeightBoundsList))
      return (List<SpawnWeightBounds>) null;
    if (!(this is ILinkSpawnerSht linkSpawnerSht))
    {
      LogManager.LogError($"此SpawnerGroup={this.name}无法配置InverseWeightWithCharaDistance 类型，");
      return (List<SpawnWeightBounds>) null;
    }
    SpawnerSht spawnerSht = linkSpawnerSht.spawnerSht;
    if (spawnerSht == null || spawnerSht.FarEnemyRange.Length < 2)
    {
      LogManager.LogError($"此SpawnerGroup={this.name}对应的SpawnerSht.ID={linkSpawnerSht.spawnerSht?.ID},FarEnemyRangeLength={spawnerSht?.FarEnemyRange.Length}");
      return (List<SpawnWeightBounds>) null;
    }
    int[] farEnemyRange = spawnerSht.FarEnemyRange;
    if (farEnemyRange.Length >= 3)
    {
      float num1 = Mathf.Pow((float) farEnemyRange[0], 2f);
      float num2 = Mathf.Pow((float) farEnemyRange[1], 2f);
      for (int index = spawnWeightBoundsList.Count - 1; index >= 0; --index)
      {
        SpawnWeightBounds spawnWeightBounds = spawnWeightBoundsList[index];
        spawnWeightBounds.ResetPriority();
        float sqrMagnitude = (spawnWeightBounds.spawner.transform.position - characterObj.transform.position).sqrMagnitude;
        if (((double) sqrMagnitude < (double) num1 ? 0 : ((double) sqrMagnitude <= (double) num2 ? 1 : 0)) == 0)
          spawnWeightBoundsList.RemoveAt(index);
      }
    }
    return spawnWeightBoundsList;
  }

  private List<SpawnWeightBounds> SelectSpawnBounds()
  {
    List<SpawnWeightBounds> spawnWeightBoundsList = IPool<SpawnWeightBounds>.Get();
    foreach (Spawner spawner in this.spawners)
    {
      if (spawner is SpawnWeigthInterface spawnWeigthInterface)
        spawnWeightBoundsList.Add(spawnWeigthInterface.weightBounds);
    }
    return spawnWeightBoundsList;
  }

  public List<Spawner> FindAvailableSpawners(SpawnableItemRef itemRef = null)
  {
    this.cachedAvailableSpawners.Clear();
    foreach (Spawner spawner in this.spawners)
    {
      if (itemRef != null && spawner.SpawnableMask.IsMasked(itemRef.ID))
        UltimateSpawner.Log("Exclude spawner: " + spawner.name);
      else if (spawner.IsAvailable)
        this.cachedAvailableSpawners.Add(spawner);
    }
    return this.cachedAvailableSpawners;
  }

  public virtual void UpdateSpawners()
  {
    List<Spawner> spawnerList = new List<Spawner>();
    foreach (Component component in this.transform)
    {
      Spawner[] components = component.GetComponents<Spawner>();
      spawnerList.AddRange((IEnumerable<Spawner>) components);
    }
    this.spawners = spawnerList.ToArray();
  }

  public bool IsSelectionModeTargetBased()
  {
    switch (this.spawnSelectionMode)
    {
      case SpawnMode.NearestTarget:
      case SpawnMode.NearestTargetWithTag:
      case SpawnMode.FarthestTarget:
      case SpawnMode.FarthestTargetWithTag:
        return true;
      default:
        return false;
    }
  }

  public bool IsSelectionModeTagBased()
  {
    switch (this.spawnSelectionMode)
    {
      case SpawnMode.NearestTargetWithTag:
      case SpawnMode.FarthestTargetWithTag:
        return true;
      default:
        return false;
    }
  }

  public bool IsSelectionModeNearestBased()
  {
    switch (this.spawnSelectionMode)
    {
      case SpawnMode.NearestTarget:
      case SpawnMode.NearestTargetWithTag:
        return true;
      default:
        return false;
    }
  }

  public virtual bool ChangeItemPos(Transform target)
  {
    Vector3 zero = Vector3.zero;
    return this.Spawn(target, ref zero);
  }

  public virtual bool ChangeItemPosBySpawner(Transform target, Spawner spawner)
  {
    return this.SpawnBySpawner(target, spawner);
  }

  protected virtual List<SpawnWeightBounds> GetWeightSpawnerItems()
  {
    return this.spawners.Cast<SpawnWeigthInterface>().Select<SpawnWeigthInterface, SpawnWeightBounds>((Func<SpawnWeigthInterface, SpawnWeightBounds>) (data => data.weightBounds)).ToList<SpawnWeightBounds>();
  }

  protected virtual void SetUID()
  {
    List<SpawnWeightBounds> weightSpawnerItems = this.GetWeightSpawnerItems();
    for (int index = 0; index < weightSpawnerItems.Count; ++index)
    {
      if (weightSpawnerItems[index] != null && Singleton<RORSpawnManager>.instance != null)
        weightSpawnerItems[index].UID = Singleton<RORSpawnManager>.instance.GetSpawnerWeightID();
    }
  }

  public void Spawn(GameObject obj)
  {
    Vector3 zero = Vector3.zero;
    this.Spawn(obj.transform, ref zero);
  }
}
